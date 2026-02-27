using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands;
using WorkCare.Appointment.Application.Commands.CreateAppointment;
using WorkCare.Appointment.Application.Commands.DeleteAppointment;
using WorkCare.Appointment.Application.Commands.PatchUpdateAppointment;
using WorkCare.Appointment.Application.Commands.UpdateAppointment;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Application.Queries;
using WorkCare.Appointment.Application.Queries.GetAppointment;
using WorkCare.Appointment.Application.Queries.GetAppointments;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Function.Builders;
using WorkCare.Appointment.Function.Common;
using WorkCare.Appointment.Function.Dtos;
using WorkCare.Appointment.Function.Services;
using WorkCare.Lambda.ApiGateway;

namespace WorkCare.Appointment.Function.Controllers;

public class AppointmentController
{
    private readonly IAppCommandFactory _appCommandFactory;
    private readonly IAppQueryFactory _appQueryFactory;
    private readonly ILogger<AppointmentController> _logger;
    private readonly Services.IResponseFactory _responseFactory;
    private readonly IJsonService _jsonService;
    private readonly IUserService _userService;//
    private readonly IKinesisService _kinesisService;

    private const string _ID_PARAM_VALUE_NAME = "id";
    private const string _FREETEXT_QUERY_STRING_NAME = "querybyfreetext";
    private const string _FREETEXT_QUERY_EMPLOYEE_ID = "querybyemployeeid";
    private const string _FREETEXT_QUERY_AUTHORIZATION_NUMBER = "querybyauthorizationnumber";
    private const string _FREETEXT_QUERY_EMPLOYEE_IDS = "querybyemployeeids";
    private const string _FREETEXT_QUERY_APPOINTMENT_IDS = "querybyappointmentids";
    private const string _FREETEXT_QUERY_APPOINTMENTSTART_DATE = "appointmentstartdate";
    private const string _FREETEXT_QUERY_APPOINTMENTEND_DATE = "appointmentenddate";
    private const string _FREETEXT_QUERY_PROVIDER_ID = "querybyproviderid";
    private const string _IS_ENABLED_QUERY_STRING_NAME = "isenabled";
    private const string _PRIMARY_STATUS_ID = "primarystatus";
    private const string _PAGE_NUMBER_QUERY_STRING_NAME = "pagenumber";
    private const string _PAGE_SIZE_QUERY_STRING_NAME = "pagesize";
    private const string _AUTH_HEADER_NAME = "authorization";

    public AppointmentController(ILogger<AppointmentController> logger, IAppCommandFactory appCommandFactory, 
        IAppQueryFactory appQueryFactory, Services.IResponseFactory responseFactory, IJsonService jsonService, 
        IUserService userService, IKinesisService kinesisService)
    {
        _logger = logger;
        _appCommandFactory = appCommandFactory;
        _appQueryFactory = appQueryFactory;
        _responseFactory = responseFactory;
        _jsonService = jsonService;
        _userService = userService;
        _kinesisService = kinesisService;
    }

    public async Task<APIGatewayHttpApiV2ProxyResponse> PostAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        _logger.LogDebugFunMessage($"POST Request to {this.GetType().Name}");

        string errorMsg = string.Empty;

        try
        {
            if (request == null || string.IsNullOrEmpty(request.Body))
            {
                throw new ApplicationException("Unable to process your request due to an invalid request body.");
            }

            //get the security token
            var idToken = request.GetCurrentUserToken(_AUTH_HEADER_NAME);
            if (idToken == null)
            {
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotAuthorized());
            }

            //convert the json txt to an object
            var requestDto = _jsonService.Deserialize<AppointmentDto>(request.Body);
            if (requestDto.IsFailure)
            {
                throw new ApplicationException(requestDto.Error);
            }

            //check the business rules
            /*if (requestDto.Value.ValidatePOST(out errorMsg) == false)
            {
                errorMsg = $"Invalid request parameters. {errorMsg}";
                throw new ApplicationException(errorMsg);
            }*/

            //get the ModifiedBy UserId
            var claimId = _userService.GetUser(request).GetEmployeeId();
            var employeeId = claimId.Value; 
            requestDto.Value.ModifiedBy = employeeId;

            //Move the data from the Json Object DTO to the Entity Object
            var command = new CreateAppointmentCommand(requestDto.Value.BuildEntity(),idToken);

            //set off the Create
            var response = await _appCommandFactory.Build(command).Execute();

            if (response.IsFailure)
            {
                throw new ApplicationException(response.Error);
            }

            await _kinesisService.PublishAppointmentAsync(response.Value.Id, AppointmentEvent.Created, requestDto.Value);
            
            return _responseFactory.Success(response.Value.Id);
        }
        catch (ApplicationException ex)
        {
            _logger.LogInformation("POST", ex);
            _logger.LogDebug("POST: " + ex);

            return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.BadRequest(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogDebug("POST: " + ex);
            _logger.LogErrorFunUnhandledError("POST", ex);

            return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.UnhandledError(ex.Message));
        }
    }

    public async Task<APIGatewayHttpApiV2ProxyResponse> PutAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        //_logger.LogDebug($"PUT Request to {this.GetType().Name}");

        string errorMsg = string.Empty;

        try
        {
            //tjm I added this, should this be added to everything?????
            var idToken = request.GetCurrentUserToken(_AUTH_HEADER_NAME);
            if (idToken == null)
            {
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotAuthorized());
            }

            if (request == null || string.IsNullOrEmpty(request.Body))
            {
                throw new ApplicationException("Unable to process your request due to an invalid request body.");
            }

            //must have an ID parameter 
            var id = request.GetPathParameterValue(_ID_PARAM_VALUE_NAME);
            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ApplicationException("Unable to process your request due to an invalid request parameter.");
            }

            //Deserialize this.


            var requestDto = _jsonService.Deserialize<AppointmentDto>(request.Body);
            if (requestDto.IsFailure)
            {
                throw new ApplicationException(requestDto.Error);
            }


            requestDto.Value.Id = id;
            //requestDto.Value.ModifiedBy = request.GetCurrentUserId().Identity?.Name;
            var claimId = _userService.GetUser(request).GetEmployeeId();
            var employeeId = claimId.Value;
            requestDto.Value.ModifiedBy = employeeId;

            if (requestDto.Value == null || requestDto.Value.ValidatePOST(out errorMsg) == false)
            {
                _logger.LogDebug($"DID NOT FIND THE PARAMATER id");
                errorMsg = $"Invalid request parameters. {errorMsg}";
                throw new ApplicationException(errorMsg);
            }

            var command = new UpdateAppointmentCommand(requestDto.Value.BuildEntity(), idToken);

            var response = await _appCommandFactory.Build(command).Execute();

            if (string.IsNullOrWhiteSpace(response.Value.Id))
            {
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotFound());
            }

            if (string.IsNullOrWhiteSpace(response.Value.Id))
            {
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotFound());
            }

            if (response.IsFailure)
            {
                throw new ApplicationException(response.Error);
            }
            
            await _kinesisService.PublishAppointmentAsync(response.Value.Id, AppointmentEvent.Updated, requestDto.Value);
            
            return _responseFactory.Success(response.Value.Id);
        }
        catch (ApplicationException ex)
        {
            _logger.LogInformation("PUT", ex);

            return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.BadRequest(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogErrorFunUnhandledError("PUT", ex);

            return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.UnhandledError(ex.Message));
        }
    }

    public async Task<APIGatewayHttpApiV2ProxyResponse> PatchAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        _logger.LogDebugFunMessage($"PATCH Request to {this.GetType().Name}");

        string errorMsg = string.Empty;

        try
        {
            var idToken = request.GetCurrentUserToken(_AUTH_HEADER_NAME);
            if (idToken == null)
            {
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotAuthorized());
            }


            if (request == null || string.IsNullOrEmpty(request.Body))
            {
                throw new ApplicationException("Unable to process your request due to an invalid request body.");
            }

            var id = request.GetPathParameterValue(_ID_PARAM_VALUE_NAME);

            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ApplicationException("Unable to process your request due to an invalid request parameter.");
            }
            var requestDto = _jsonService.Deserialize<AppointmentDto>(request.Body);
            if (requestDto.IsFailure)
            {

               throw new ApplicationException(requestDto.Error);
            }

            //Use the id sent as a parameter even if this is populated
            requestDto.Value.Id = id;
            //get the users identity here
            requestDto.Value.ModifiedBy = request.GetCurrentUserId().Identity?.Name; //ToDo: FIX THIS

            //no validation required
            /*
            if (requestDto.Value == null || requestDto.Value.ValidatePATCH(out errorMsg) == false)
            {
                _logger.LogDebug($"INVALID PATCH REQUEST");
                errorMsg = $"Invalid request parameters. {errorMsg}";

                throw new ApplicationException(errorMsg);
            }
            */
         
            var command = new PatchUpdateAppointmentCommand(requestDto.Value.BuildEntity(), idToken);

            var response = await _appCommandFactory.Build(command).Execute();

            if (string.IsNullOrWhiteSpace(response.Value.Id))
            {
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotFound());
            }

            if (response.IsFailure)
            {
                _logger.LogDebug($"RESPONSE INDICATED A FAILURE");
                throw new ApplicationException(response.Error);
            }
            


            await _kinesisService.PublishAppointmentAsync(response.Value.Id, AppointmentEvent.Updated, requestDto.Value);
            
            return _responseFactory.Success(response.Value.Id);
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

    public async Task<APIGatewayHttpApiV2ProxyResponse> DeleteAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        _logger.LogDebugFunMessage($"DELETE Request to {this.GetType().Name}");

        try
        {
            if (request == null || request.PathParameters == null)
            {
                throw new ApplicationException("Unable to process your request due to an invalid request body.");
            }
            var id = request.GetPathParameterValue(_ID_PARAM_VALUE_NAME);
            var idToken = request.GetCurrentUserToken(_AUTH_HEADER_NAME);

            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ApplicationException("Unable to process your request due to an invalid request parameter.");
            }

            //get the modifiedBy
            //var modifiedBy = request.GetCurrentUserId().Identity?.Name;
            var claimId = _userService.GetUser(request).GetEmployeeId();
            var modifiedBy = claimId.Value;

            var command = new DeleteAppointmentCommand(id.BuildEntity(modifiedBy), idToken);

            var response = await _appCommandFactory.Build(command).Execute();

            if (string.IsNullOrWhiteSpace(response.Value.Id))
            {
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotFound());
            }

            if (response.IsFailure)
            {
                throw new ApplicationException(response.Error);
            }
            
            await _kinesisService.PublishAppointmentAsync(response.Value.Id, AppointmentEvent.Deleted, new AppointmentDto {Id = response.Value.Id });
            
            return _responseFactory.Success(response.Value.Id);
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

    public async Task<APIGatewayHttpApiV2ProxyResponse> GetAllAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        _logger.LogDebugFunMessage($"GET All Request to {this.GetType().Name}");

        try
        {
            if (request == null)
            {
                throw new ApplicationException("Unable to process your request due to an invalid request.");
            }

            var freeText = request.GetQueryStringParameterValue(_FREETEXT_QUERY_STRING_NAME);
            var pageNumber = request.GetQueryStringParameterValue(_PAGE_NUMBER_QUERY_STRING_NAME);
            var pageSize = request.GetQueryStringParameterValue(_PAGE_SIZE_QUERY_STRING_NAME);
            var isEnabled = request.GetQueryStringParameterValue(_IS_ENABLED_QUERY_STRING_NAME);
            var employeeId = request.GetQueryStringParameterValue(_FREETEXT_QUERY_EMPLOYEE_ID);
            var primaryStatus = request.GetQueryStringParameterValue(_PRIMARY_STATUS_ID);
            var authorizationNumber = request.GetQueryStringParameterValue(_FREETEXT_QUERY_AUTHORIZATION_NUMBER);
            var employeeIds = request.GetQueryStringParameterValue(_FREETEXT_QUERY_EMPLOYEE_IDS);
            var appointmentIds = request.GetQueryStringParameterValue(_FREETEXT_QUERY_APPOINTMENT_IDS);
            var appointmentStartDate = request.GetQueryStringParameterValue(_FREETEXT_QUERY_APPOINTMENTSTART_DATE);
            var appointmentEndDate = request.GetQueryStringParameterValue(_FREETEXT_QUERY_APPOINTMENTEND_DATE);
            var providerId = request.GetQueryStringParameterValue(_FREETEXT_QUERY_PROVIDER_ID);


            var requestDto = new GetAllAppointmentsDto(freeText, pageSize, pageNumber, isEnabled,employeeId, providerId, primaryStatus, authorizationNumber, employeeIds, appointmentIds, appointmentStartDate, appointmentEndDate);
            var query = new GetAppointmentsQuery(requestDto.Querybyfreetext, requestDto.PageSize, requestDto.PageNumber, requestDto.Offset, requestDto.IsEnabled,requestDto.QueryByEmployeeId, requestDto.QueryByProviderId, requestDto.PrimaryStatus, requestDto.AuthorizationNumber, requestDto.EmployeeIds, requestDto.AppointmentIds, requestDto.AppointmentStartDate, requestDto.AppointmentEndDate);
            var result = await _appQueryFactory.Build(query).Get();

            if (result.IsFailure)
            {
                //_logger.LogDebugFunMessage($"IT IS A FAILURE");
                throw new ApplicationException(result.Error);
            }
            
           
            if (result.Value == Maybe<AppointmentsEntity>.None)
            {
                //_logger.LogDebugFunMessage($"THERE IS AN ERROR");
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotFound());
            }
;
            var responseDto = result.Value.Value.BuildDto();

            return _responseFactory.Success(responseDto);
        }
        catch (ApplicationException ex)
        {
            _logger.LogInformation("GET-ALL", ex);

            return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.BadRequest(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogErrorFunUnhandledError("GET-ALL", ex);

            return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.UnhandledError(ex.Message));
        }
    }

    public async Task<APIGatewayHttpApiV2ProxyResponse> GetByIdAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        _logger.LogDebugFunMessage($"GET All Request to {this.GetType().Name}");

        try
        {
            if (request == null || request.PathParameters == null)
            {
                throw new ApplicationException("Unable to process your request due to an invalid request.");
            }

            var id = request.GetPathParameterValue(_ID_PARAM_VALUE_NAME);

            if (string.IsNullOrWhiteSpace(id))
            {
                throw new ApplicationException("Unable to process your request due to an invalid request parameter.");
            }

            //get the AppointmentId
            var query = new GetAppointmentQuery(id);

            //return a AppointmentEntity with all the needed data
            var result = await _appQueryFactory.Build(query).Get();

            if (result.IsFailure)
            {
                throw new ApplicationException(result.Error);
            }

            //If it's not a AppointmentEntity, send a not found response
            if (result.Value == Maybe<Domain.Entities.AppointmentEntity>.None)
            {
                return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.NotFound());
            }

            //Convert the Entity to a Dto
            var responseDto = result.Value.Value.BuildDto();

            return _responseFactory.Success(responseDto);
        }
        catch (ApplicationException ex)
        {
            _logger.LogInformation("GET-BY-ID", ex);

            return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.BadRequest(ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogErrorFunUnhandledError("GET-BY-ID", ex);

            return _responseFactory.ErrorResponse(WorkCare.Appointment.Application.Common.Error.UnhandledError(ex.Message));
        }
    }
}
