using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Application.Queries;
using WorkCare.Appointment.Application.Queries.GetAppointmentStatus;
using WorkCare.Appointment.Function.Builders;
using WorkCare.Appointment.Function.Common;
using WorkCare.Appointment.Function.Dtos;
using WorkCare.Appointment.Function.Services;
using WorkCare.Employer.Function.Builders;
using WorkCare.Lambda.ApiGateway;
using IResponseFactory = WorkCare.Appointment.Function.Services.IResponseFactory;

namespace WorkCare.Appointment.Function.Controllers
{
    public class AppointmentStatusController
    {

        #region readonly's


        private readonly IJsonService _jsonService;
        private readonly ITimeService _timeService;
        private readonly IResponseFactory _responseFactory;
        private readonly ILogger<AppointmentStatusController> _logger;
        private readonly IAppCommandFactory _appCommandFactory;
        private readonly IAppQueryFactory _appQueryFactory;
        private readonly IUserService _userService;
        private readonly IKinesisService _kinesisService;

        #endregion

        #region constants 
        private const string ID_PARAM_VALUE_NAME = "id";
        private const string STATUSTYPE_QUERY_STRING_NAME = "statustype";
        private const string ISENABLED_QUERY_STRING_NAME = "isenabled";
        private const string PAGENUMBER_QUERY_STRING_NAME = "pagenumber";
        private const string PAGESIZE_QUERY_STRING_NAME = "pagesize";
        private const string AUTH_HEADER_NAME = "authorization";
        #endregion

        #region constructor

        public AppointmentStatusController(IAppCommandFactory appCommandFactory, IAppQueryFactory appQueryFactory,
            ITimeService timeService, IJsonService jsonService
               , IResponseFactory responseFactory, ILogger<AppointmentStatusController> logger, IUserService userService, IKinesisService kinesisService)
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

        #region Functions
        /// <summary>
        /// Validate request model and other params, 
        /// builds the query and send it to the application, 
        /// maps the response entity to the response dto and 
        /// build the APIGatewayHttpApiV2ProxyResponse
        /// </summary>
        /// <returns>APIGatewayHttpApiV2ProxyResponse</returns>
        public async Task<APIGatewayHttpApiV2ProxyResponse> GetStatusByIdAsync(APIGatewayHttpApiV2ProxyRequest _request, ILambdaContext _context)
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

                var statusType = _request.GetQueryStringParameterValue(STATUSTYPE_QUERY_STRING_NAME);
                if (string.IsNullOrWhiteSpace(statusType))
                {
                    statusType = "all";
                }
                statusType = statusType.ToLower();
                //primary, secondary, tertiary, all
                string[] statusTypes = { "primary", "secondary", "tertiary", "all" };
                if (!statusTypes.Contains(statusType))
                {
                    statusType = "all";
                }
                
                var idToken = _request.GetCurrentUserToken(AUTH_HEADER_NAME);

                if (idToken == null)
                {
                    throw new ApplicationException("Authorization Token Not Found !!.");
                }

                var query = new GetStatusQuery(appointmentId, statusType);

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

                var responseDto = AppointmentStatusBuild.ToDto(response.Value.Value);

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

        
        #endregion


    }
}
