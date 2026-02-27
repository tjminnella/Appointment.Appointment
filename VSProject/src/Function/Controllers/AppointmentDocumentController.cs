using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Application.Queries;
using WorkCare.Employer.Function.Builders;
using WorkCare.Appointment.Function.Common;
using WorkCare.Appointment.Function.Dtos.AppointmentDocuments;
using WorkCare.Lambda.ApiGateway;
using IResponseFactory = WorkCare.Appointment.Function.Services.IResponseFactory;
using WorkCare.Appointment.Application.Queries.GetAppointmentDocument;

namespace WorkCare.Appointment.Function.Controllers
{
    public class AppointmentDocumentController
    {

        #region readonly's


        private readonly IJsonService _jsonService;
        private readonly ITimeService _timeService;
        private readonly IResponseFactory _responseFactory;
        private readonly ILogger<AppointmentDocumentController> _logger;
        private readonly IAppCommandFactory _appCommandFactory;
        private readonly IAppQueryFactory _appQueryFactory;
        private readonly IUserService _userService;

        #endregion

        #region constants
        private const string ID_PARAM_VALUE_NAME = "id";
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

        public AppointmentDocumentController(IAppCommandFactory appCommandFactory, IAppQueryFactory appQueryFactory,
            ITimeService timeService, IJsonService jsonService
               , IResponseFactory responseFactory, ILogger<AppointmentDocumentController> logger, IUserService userService)
        {
            _appCommandFactory = appCommandFactory;
            _appQueryFactory = appQueryFactory;
            _jsonService = jsonService;
            _timeService = timeService;
            _logger = logger;
            _responseFactory = responseFactory;
            _userService = userService;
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
                var requestModel = _jsonService.Deserialize<PostAppointmentDocumentDto>(_request.Body);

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

                var baseDto = AppointmentDocumentBuild.From(modifiedUserId, _timeService.Now.ToDateTimeUtc(), true);

                var command = AppointmentDocumentBuild.From(requestModel.Value, idToken, baseDto, appointmentId);

                var response = await _appCommandFactory.Build(command).Execute();

                if (response.IsFailure)
                {
                    _logger.LogErrorFunUnhandledError(response.Error, null);
                    throw new ApplicationException(response.Error);
                }

                if (response.Value.HasNoValue)
                {
                    _logger.LogErrorFunUnhandledError($"Record not found", null);
                    return _responseFactory.NotFound("Resource not found.");
                }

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
                var requestModel = _jsonService.Deserialize<PatchAppointmentDocumentDto>(_request.Body);

                if (requestModel.IsFailure || requestModel.Value == null)
                {
                    throw new ArgumentNullException($"Invalid request body.{requestModel.Error}");
                }

                var modifiedUserId = _userService.GetUser(_request).GetEmployeeId().Value;
                var baseDto = AppointmentDocumentBuild.From(modifiedUserId, _timeService.Now.ToDateTimeUtc(), true);

                if (!requestModel.Value.ValidatePATCH(out string errorMsg))
                {
                    _logger.LogErrorFunUnhandledError($"PATCH: Invalid request data. {errorMsg}", null);
                    return _responseFactory.BadRequest($"Invalid request data. {errorMsg}");
                }
                var command = AppointmentDocumentBuild.From(requestModel.Value, idToken, baseDto, appointmentId);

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
                var idToken = _request.GetCurrentUserToken(AUTH_HEADER_NAME);

                if (idToken == null)
                {
                    throw new ApplicationException("Authorization Token Not Found !!.");
                }

                var query = new GetQuery(appointmentId, idToken);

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

                var responseDto = AppointmentDocumentBuild.ToDto(response.Value.Value);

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
        public async Task<APIGatewayHttpApiV2ProxyResponse> DeleteAsync(APIGatewayHttpApiV2ProxyRequest _request, ILambdaContext _context)
        {
            _logger.LogDebugFunMessage("DELETE Request to employer controller");
            try
            {
                if (_request == null || _request.PathParameters == null)
                {
                    _logger.LogErrorFunUnhandledError($"GET by Id: Invalid request", null);
                    return _responseFactory.Success("Invalid request.");
                }

                var appointmentId = _request.GetPathParameterValue(ID_PARAM_VALUE_NAME);

                if (string.IsNullOrWhiteSpace(appointmentId))
                {
                    throw new ApplicationException("Unable to process your request due to an invalid request parameter.");
                }

                _logger.LogDebugFunMessage($"PathParameter({ID_PARAM_VALUE_NAME}) : {appointmentId}");

                var idToken = _request.GetCurrentUserToken(AUTH_HEADER_NAME);

                if (idToken == null)
                {
                    throw new ApplicationException("Authorization Token Not Found !!.");
                }

                var modifiedUserId = _userService.GetUser(_request).GetEmployeeId().Value;

                var command = AppointmentDocumentBuild.From(appointmentId, modifiedUserId, _timeService.Now.ToDateTimeUtc(), false, idToken);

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

                return _responseFactory.Success(new { id = response.Value.Value.Id });

            }
            catch (ApplicationException ex)
            {
                _logger.LogErrorFunUnhandledError("PATCH", ex);
                return _responseFactory.BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogErrorFunUnhandledError("DELETE", ex);
                return _responseFactory.InternalServerError($"Error occurred.");
            }
        }
        #endregion


    }
}
