using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands;
using WorkCare.Appointment.Application.Commands.DeleteAppointment;
using WorkCare.Appointment.Application.Commands.DeleteAppointmentRequest;
using WorkCare.Appointment.Application.Commands.DeltaUpdateAppointmentRequest;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Application.Queries;
using WorkCare.Appointment.Application.Queries.GetAppointmentRequest;
using WorkCare.Appointment.Function.Builders;
using WorkCare.Appointment.Function.Common;
using WorkCare.Appointment.Function.Dtos;
using WorkCare.Appointment.Function.Dtos.AppointmentRequests;
using WorkCare.Appointment.Function.Services;
using WorkCare.Employer.Function.Builders;
using WorkCare.Lambda.ApiGateway;
using IResponseFactory = WorkCare.Appointment.Function.Services.IResponseFactory;

namespace WorkCare.Appointment.Function.Controllers
{
    public class AppointmentRequestController
    {

        #region readonly's


        private readonly IJsonService _jsonService;
        private readonly ITimeService _timeService;
        private readonly IResponseFactory _responseFactory;
        private readonly ILogger<AppointmentRequestController> _logger;
        private readonly IAppCommandFactory _appCommandFactory;
        private readonly IAppQueryFactory _appQueryFactory;
        private readonly IUserService _userService;
        private readonly IKinesisService _kinesisService;

        #endregion

        #region constants 
        private const string ID_PARAM_VALUE_NAME = "id";
        private const string REQUESTID_PARAM_VALUE_NAME = "requestid";
        private const string FREETEXT_QUERY_STRING_NAME = "querybyfreetext";
        private const string ISENABLED_QUERY_STRING_NAME = "isenabled";
        private const string PAGENUMBER_QUERY_STRING_NAME = "pagenumber";
        private const string PAGESIZE_QUERY_STRING_NAME = "pagesize";
        private const string AUTH_HEADER_NAME = "authorization";
        private const string EXTERNALID_QUERY_STRING_NAME = "querybyexternalid";
        private const string EXTERNALTYPEID_QUERY_STRING_NAME = "externaltypeid";
        private const string EMPLOYER_IDS_QUERY_STRING_NAME = "querybylistofids";
        #endregion

        #region constructor

        public AppointmentRequestController(IAppCommandFactory appCommandFactory, IAppQueryFactory appQueryFactory,
            ITimeService timeService, IJsonService jsonService
               , IResponseFactory responseFactory, ILogger<AppointmentRequestController> logger, IUserService userService, IKinesisService kinesisService)
        {
            _appCommandFactory = appCommandFactory;
            _appQueryFactory = appQueryFactory;
            _jsonService = jsonService;
            _timeService = timeService;
            _logger = logger;
            _responseFactory = responseFactory;
            _userService = userService;
            _kinesisService = kinesisService;
        }

        #endregion

        #region Methods

        /// <summary>
        /// Validate request model and other params, 
        /// builds the command and send it to the application, 
        /// maps the response entity to the response dto and 
        /// build the APIGatewayHttpApiV2ProxyResponse
        /// </summary>
        /// <returns>APIGatewayHttpApiV2ProxyResponse</returns>
        public async Task<APIGatewayHttpApiV2ProxyResponse> CreateAsync(APIGatewayHttpApiV2ProxyRequest _request, ILambdaContext _context)
        {
            _logger.LogDebugFunMessage("POST Request to employer controller");
            if (_request == null || string.IsNullOrWhiteSpace(_request.Body))
            {
                _logger.LogErrorFunUnhandledError($"POST: Invalid request ", null);
                return _responseFactory.BadRequest("Invalid request.");
            }
            try
            {
                _logger.LogDebugFunMessage($"Request Body : {_request.Body}");

                var idToken = _request.GetCurrentUserToken(AUTH_HEADER_NAME);

                if (idToken == null)
                {
                    throw new ApplicationException("Authorization Token Not Found !!.");
                }
                var requestModel = _jsonService.Deserialize<PostAppointmentRequestDto>(_request.Body);

                if (requestModel.IsFailure || requestModel.Value == null)
                {
                    throw new ArgumentNullException($"Invalid request body. {requestModel.Error}");
                }

                if (!requestModel.Value.ValidatePOST(out string errorMsg))
                {
                    _logger.LogErrorFunUnhandledError($"POST: Invalid request data. {errorMsg}", null);
                    return _responseFactory.BadRequest($"Invalid request data. {errorMsg}");
                }

                var appointmentId = _request.GetPathParameterValue(ID_PARAM_VALUE_NAME);

                if (string.IsNullOrWhiteSpace(appointmentId))
                {
                    throw new ApplicationException("Unable to process your request due to an invalid request parameter.");
                }
                
                var modifiedUserId = _userService.GetUser(_request).GetEmployeeId().Value;

                var baseDto = AppointmentRequestBuild.From(modifiedUserId, _timeService.Now.ToDateTimeUtc(), true);

                var command = AppointmentRequestBuild.From(requestModel.Value, idToken, baseDto, appointmentId);
                
                var response = await _appCommandFactory.Build(command).Execute();

                if (response.IsFailure)
                {
                    throw new ApplicationException(response.Error);
                }

                if (response.Value.HasNoValue)
                {
                    return _responseFactory.NotFound("Resource not found.");
                }

                await _kinesisService.PublishRequestAsync(response.Value.Value.Id, METAppointmentRequestEvent.Created, requestModel.Value);

                return _responseFactory.Success(new { id = response.Value.Value.Id });
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogErrorFunUnhandledError("POST", ex);
                return _responseFactory.BadRequest($"{ex.Message}");
            }
            catch (ApplicationException ex)
            {
                _logger.LogErrorFunUnhandledError("POST", ex);
                return _responseFactory.BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogErrorFunUnhandledError("POST", ex);
                return _responseFactory.InternalServerError($"Error occurred.");
            }

        }

        /// <summary>
        /// Validate request model and other params, 
        /// builds the command and send it to the application, 
        /// maps the response entity to the response dto and 
        /// build the APIGatewayHttpApiV2ProxyResponse
        /// </summary>
        /// <returns>APIGatewayHttpApiV2ProxyResponse</returns>
        public async Task<APIGatewayHttpApiV2ProxyResponse> DeltaUpdateAsync(APIGatewayHttpApiV2ProxyRequest _request, ILambdaContext _context)
        {
            _logger.LogDebugFunMessage("PATCH Request to employer controller");
            if (_request == null || string.IsNullOrWhiteSpace(_request.Body))
            {
                _logger.LogErrorFunUnhandledError($"PATCH: Invalid request", null);
                return _responseFactory.BadRequest("Invalid request.");
            }
            try
            {
                _logger.LogDebugFunMessage($"Request Body : {_request.Body}");

                var appointmentId = _request.GetPathParameterValue(ID_PARAM_VALUE_NAME);

                if (string.IsNullOrWhiteSpace(appointmentId))
                {
                    throw new ApplicationException("Unable to process your request due to an invalid request parameter.");
                }

                var idToken = _request.GetCurrentUserToken(AUTH_HEADER_NAME);

                if (idToken == null)
                {
                    throw new ApplicationException("Authorization Token Not Found !!.");
                }
                var requestDto = _jsonService.Deserialize<PostAppointmentRequestDto>(_request.Body);

                if (requestDto.IsFailure || requestDto.Value == null || requestDto.Value.Requests == null)
                {
                    throw new ArgumentNullException($"Invalid request body.{requestDto.Error}");
                }

                _logger.LogInformation($"REQUESTEDBYEMPLOYEEID {requestDto.Value.Requests?.FirstOrDefault()?.RequestedByEmployeeId}");

                var modifiedUserId = _userService.GetUser(_request).GetEmployeeId().Value;
                var baseDto = AppointmentRequestBuild.From(modifiedUserId, _timeService.Now.ToDateTimeUtc(), true);

                /*if (!requestModel.Value.ValidatePATCH(out string errorMsg))
                {
                    _logger.LogErrorFunUnhandledError($"PATCH: Invalid request data. {errorMsg}", null);
                    return _responseFactory.BadRequest($"Invalid request data. {errorMsg}");
                }*/
                //var command = AppointmentRequestBuild.From(requestModel.Value, idToken, baseDto, appointmentId);

                var requestList = new List<Domain.ValueObjects.Request>();

                if (requestDto.Value.Requests != null)
                {
                    foreach (var request in requestDto.Value.Requests)
                    {
                        var requestEntity = new Domain.ValueObjects.Request(
                                                    request.Id,
                                                    request.RequesterEmployeeId,
                                                    request.RequestDate,
                                                    request.IsRequestOpen,
                                                    request.InformationRequestType,
                                                    request.ContactStatus,
                                                    request.Note,
                                                    request.RequestedByEmployeeId,
                                                    request.ContactDate,
                                                    request.ContactorEmployeeId,
                                                    true);
                        requestList.Add(requestEntity);
                    }
                }

                var command = new DeltaUpdateRequestCommand(appointmentId, requestList, true, modifiedUserId, _timeService.Now.ToDateTimeUtc(), idToken);
                //var command = DeltaUpdateRequestCommand

                var response = await _appCommandFactory.Build(command).Execute();

                if (response.IsFailure)
                {
                    throw new ApplicationException(response.Error);
                }
                if (response.Value.HasNoValue)
                {
                    _logger.LogErrorFunUnhandledError($"Record not found", null);
                    return _responseFactory.NotFound("Resource not found.");
                }

                var responseDto = new { id = response.Value.Value.Id };

                await _kinesisService.PublishRequestAsync(response.Value.Value.Id, METAppointmentRequestEvent.Updated, requestDto.Value);

                return _responseFactory.Success(responseDto);
            }
            catch (ArgumentNullException ex)
            {
                _logger.LogErrorFunUnhandledError("PATCH", ex);
                return _responseFactory.BadRequest($"{ex.Message}");
            }
            catch (ApplicationException ex)
            {
                _logger.LogErrorFunUnhandledError("PATCH", ex);
                return _responseFactory.BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogErrorFunUnhandledError("PATCH", ex);
                return _responseFactory.InternalServerError($"Error occurred.");
            }
        }

        /// <summary>
        /// Validate request model and other params, 
        /// builds the query and send it to the application, 
        /// maps the response entity to the response dto and 
        /// build the APIGatewayHttpApiV2ProxyResponse
        /// </summary>
        /// <returns>APIGatewayHttpApiV2ProxyResponse</returns>
        public async Task<APIGatewayHttpApiV2ProxyResponse> GetByIdAsync(APIGatewayHttpApiV2ProxyRequest _request, ILambdaContext _context)
        {
            _logger.LogDebugFunMessage("Get by id Request to employer controller");
            try
            {
                if (_request == null || _request.PathParameters == null)
                {
                    _logger.LogErrorFunUnhandledError($"GET by Id: Invalid request", null);
                    return _responseFactory.Success("Invalid request.");
                }

                _logger.LogDebugFunMessage($"PathParameter({ID_PARAM_VALUE_NAME}) : {_request.PathParameters[ID_PARAM_VALUE_NAME]}");

                var appointmentId = _request.GetPathParameterValue(ID_PARAM_VALUE_NAME);

                if (string.IsNullOrWhiteSpace(appointmentId))
                {
                    throw new ApplicationException("Unable to process your request due to an invalid request parameter.");
                }

                /*_rowStatus = new Dictionary<string, string>
                {
                    { "enabled", "enabled" },
                    { "disabled", "disabled" },
                    { "all", "all" }
                };*/
                //default to enabled
                var isEnabled = _request.GetQueryStringParameterValue(ISENABLED_QUERY_STRING_NAME);

                if (string.IsNullOrWhiteSpace(isEnabled))
                {
                    isEnabled = "enabled";
                }

                var idToken = _request.GetCurrentUserToken(AUTH_HEADER_NAME);

                if (idToken == null)
                {
                    throw new ApplicationException("Authorization Token Not Found !!.");
                }

                var query = new GetRequestQuery(appointmentId, isEnabled);

                var response = await _appQueryFactory.Build(query).Get();

                if (response.IsFailure)
                {
                    throw new ApplicationException(response.Error);
                }

                if (response.Value.HasNoValue)
                {
                    _logger.LogErrorFunUnhandledError($"Record not found", null);
                    return _responseFactory.NotFound("Resource not found.");
                }

                var responseDto = AppointmentRequestBuild.ToDto(response.Value.Value);

                return _responseFactory.Success(responseDto);
            }
            catch (ApplicationException ex)
            {
                _logger.LogErrorFunUnhandledError("PATCH", ex);
                return _responseFactory.BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogErrorFunUnhandledError("GET by id", ex);
                return _responseFactory.InternalServerError($"Error occurred.");
            }

        }

        /// <summary>
        /// Validate request model and other params, 
        /// builds the command and send it to the application, 
        /// maps the response entity to the response dto and 
        /// build the APIGatewayHttpApiV2ProxyResponse
        /// </summary>
        /// <returns>APIGatewayHttpApiV2ProxyResponse</returns>
        public async Task<APIGatewayHttpApiV2ProxyResponse> DeleteAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
        {
            _logger.LogDebugFunMessage($"DELETE Request to {this.GetType().Name}");

            try
            {
                if (request == null || request.PathParameters == null)
                {
                    throw new ApplicationException("Unable to process your request due to an invalid request body.");
                }
                var id = request.GetPathParameterValue(REQUESTID_PARAM_VALUE_NAME);
                var idToken = request.GetCurrentUserToken(AUTH_HEADER_NAME);

                var requestId = request.GetPathParameterValue(REQUESTID_PARAM_VALUE_NAME);

                if (string.IsNullOrWhiteSpace(requestId))
                {
                    throw new ApplicationException("Unable to process your request due to an invalid requestId parameter.");
                }

                //get the modifiedBy
                //var modifiedBy = request.GetCurrentUserId().Identity?.Name;
                var claimId = _userService.GetUser(request).GetEmployeeId();
                var modifiedBy = claimId.Value;

                var command = new DeleteRequestCommand(requestId.BuildEntity(modifiedBy), idToken);
                //var command = new DeleteAppointmentCommand(id.BuildEntity(modifiedBy), idToken);

                var response = await _appCommandFactory.Build(command).Execute();
                if (string.IsNullOrWhiteSpace(response.Value.Value.Id))
                {
                    return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotFound());
                }

                if (response.IsFailure)
                {
                    throw new ApplicationException(response.Error);
                }

                var requests = new PostAppointmentRequestDto();
                var req = new RequestDto() 
                    {   Id = command.Appointment.Id!= null? command.Appointment.Id: response.Value.Value.Id,
                        IsEnabled = command.Appointment.IsEnabled,
                        ModifiedBy = command.Appointment.ModifiedBy,
                        ModifiedDatetime= command.Appointment.ModifiedDatetime
                    };
                requests.Requests = new List<RequestDto>();
                requests.Requests.Add(req);

                await _kinesisService.PublishRequestAsync(response.Value.Value.Id, METAppointmentRequestEvent.Deleted, requests);

                return _responseFactory.Success(response.Value.Value.Id);
            }
            catch (ApplicationException ex)
            {
                _logger.LogInformation("PATCH", ex);

                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.BadRequest(ex.Message));
            }
            catch (Exception ex)
            {
                _logger.LogErrorFunUnhandledError("PATCH", ex);

                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.UnhandledError(ex.Message));
            }
        }
        #endregion


    }
}
