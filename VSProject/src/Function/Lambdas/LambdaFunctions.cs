using Amazon.Lambda.APIGatewayEvents;
using Amazon.Lambda.Core;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Extensions.Caching;
using Microsoft.Extensions.DependencyInjection;
using Serilog;
using Serilog.Formatting.Compact;
using WorkCare.Appointment.Application.Commands;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Application.Queries;
using WorkCare.Appointment.Function.Controllers;
using WorkCare.Appointment.Function.Services;
using WorkCare.Appointment.Infrastructure.Common;
using WorkCare.Appointment.Infrastructure.Data;
using WorkCare.Appointment.Infrastructure.Repositories;
using WorkCare.Appointment.Infrastructure.Services;
using WorkCare.KinesisDataStream.EventLibrary;
using WorkCare.Lambda.ApiGateway;
using IResponseFactory = WorkCare.Appointment.Function.Services.IResponseFactory;
using LogLevel = Microsoft.Extensions.Logging.LogLevel;
using ResponseFactory = WorkCare.Appointment.Function.Services.ResponseFactory;

// Assembly attribute to enable the Lambda function's JSON input to be converted into a .NET class.
[assembly: LambdaSerializer(typeof(Amazon.Lambda.Serialization.SystemTextJson.DefaultLambdaJsonSerializer))]

namespace WorkCare.Appointment.Function.Lambdas;

public class LambdaFunctions : BaseLambda
{
    #region Variables


    private const string _MED_EXAM_DB_SECRET_NAME_VAR = "MedExamDbSecretId";
    private const string _IDENTIFICATION_BASE_URL = "IdentificationBaseUrl";
    private const string _APPOINTMENT_SERVICE_URI_VAR = "AppointmentServiceUrl";
    private const string _EMPLOYEE_SERVICE_URI_VAR = "EmployeeServiceUrl";
    private const string _ENVIRONMENT_ID = "EnvironmentName";
    private const string _LOG_LEVEL_VAR = "LogLevel";
    private const string _IDENTIFICATION_SERVICE_URI_VAR = "IdentificationServiceUri";

    private readonly string _envId;
    private readonly string _identificationServiceUriVar;
    private readonly string _identificationBaseUrl;
    private readonly string _appointmentServiceUriVar;
    private readonly string _employeeServiceUriVar;
    private readonly LogLevel _logLevel;
    private readonly IServiceProvider _serviceProvider;

    #endregion Variables

    #region Default constructor

    /// <summary>
    /// Default constructor that Lambda will invoke.
    /// </summary>
    public LambdaFunctions()
    {
        var logLevelValue = GetEnvironmentVariable(_LOG_LEVEL_VAR);
        _envId = GetEnvironmentVariable(_ENVIRONMENT_ID);

        var dbSecretId = GetEnvironmentVariable(_MED_EXAM_DB_SECRET_NAME_VAR);
        _identificationBaseUrl = GetEnvironmentVariable(_IDENTIFICATION_BASE_URL);
        _appointmentServiceUriVar = GetEnvironmentVariable(_APPOINTMENT_SERVICE_URI_VAR);
        _employeeServiceUriVar = GetEnvironmentVariable(_EMPLOYEE_SERVICE_URI_VAR);

        var services = new ServiceCollection();
        _logLevel = GetLogLevel(logLevelValue);

        _identificationServiceUriVar = GetEnvironmentVariable(_IDENTIFICATION_SERVICE_URI_VAR);
        Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Is(ToSerilogLogLevel(_logLevel))
            .WriteTo.Console(new RenderedCompactJsonFormatter())
            .CreateLogger();

        services.AddLogging(configure =>
        {
            configure.AddSerilog(dispose: true);
        });

        services.AddSingleton<IJsonService, JsonService>();
        services.AddSingleton<IUserService, UserService>();
        services.AddSingleton<ITimeService, TimeService>();
        services.AddAWSService<IAmazonSecretsManager>();

        //AppCommand/Query
        services.AddScoped<IAppCommandFactory, AppCommandFactory>();
        services.AddScoped<IAppQueryFactory, AppQueryFactory>();

        //Identification Service
        services.AddTransient<IIdentificationService, IdentificationService>();

        //Database 
        services.AddScoped<AppointmentDB>();

        //Repositories
        services.AddTransient<IAppointmentRepository, AppointmentRepository>();
        services.AddTransient<IResponseFactory, ResponseFactory>();
        services.AddSingleton(_ =>
                new ConfigVars(dbSecretId, _identificationServiceUriVar, _appointmentServiceUriVar, _employeeServiceUriVar));

        services.AddSingleton<SecretsManagerCache>();

        services.AddAWSService<IAmazonSecretsManager>();
        services.AddTransient<ISecretsInformationProvider, SecretsInformationProvider>();

        //Appointment Document
        services.AddTransient<IMicroService, MicroService>();
        services.AddSingleton(typeof(IConfigVariable), typeof(ConfigVariables));
        services.AddTransient(typeof(IAppointmentDocumentRepository), typeof(AppointmentDocumentRepository));
        services.AddScoped<AppointmentDocumentController>();
        services.AddTransient(typeof(ILoggingService), typeof(LoggingService));

        //Appointment Request
        services.AddTransient<IMicroService, MicroService>();
        services.AddSingleton(typeof(IConfigVariable), typeof(ConfigVariables));
        services.AddTransient(typeof(IAppointmentRequestRepository), typeof(AppointmentRequestRepository));
        services.AddScoped<AppointmentRequestController>();
        services.AddTransient(typeof(ILoggingService), typeof(LoggingService));

        //Appointment Status
        services.AddTransient<IMicroService, MicroService>();
        services.AddSingleton(typeof(IConfigVariable), typeof(ConfigVariables));
        services.AddTransient(typeof(IAppointmentStatusRepository), typeof(AppointmentStatusRepository));
        services.AddScoped<AppointmentStatusController>();
        services.AddTransient(typeof(ILoggingService), typeof(LoggingService));

        //Http Client for API call
        services.AddHttpClient(HttpClientNames.Identification, c =>
        {
            c.Timeout = TimeSpan.FromSeconds(15);
        });

        services.AddSingleton<IKinesisDataStreamEventService, KinesisDataStreamEventService>();
        services.AddTransient<IKinesisService, KinesisService>();

        services.AddScoped<AppointmentController>();
        _serviceProvider = services.BuildServiceProvider();
    }

    #endregion Default constructor

    /// <summary>
    /// A Lambda function to respond to HTTP POST methods from API Gateway
    /// </summary>
    /// <param name="request"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    /// <exception cref="ApplicationException"></exception>
    public async Task<APIGatewayHttpApiV2ProxyResponse> PostAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetService<AppointmentController>();
        if (controller == null)
        {
            throw new ApplicationException("Controller could not be instantiated");
        }
        var response = await controller.PostAsync(request, context);
        return response;
    }

    /// <summary>
    /// A Lambda function to respond to HTTP PUT methods from API Gateway
    /// </summary>
    /// <param name="request"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    /// <exception cref="ApplicationException"></exception>
    public async Task<APIGatewayHttpApiV2ProxyResponse> PutAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));

        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetService<AppointmentController>();

        if (controller == null)
        {
            throw new ApplicationException("Controller could not be instantiated");
        }


        var response = await controller.PutAsync(request, context);
        return response;
    }

    /// <summary>
    /// A Lambda function to respond to HTTP PATCH methods from API Gateway
    /// </summary>
    /// <param name="request"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    /// <exception cref="ApplicationException"></exception>
    public async Task<APIGatewayHttpApiV2ProxyResponse> PatchAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetService<AppointmentController>();
        if (controller == null)
        {
            throw new ApplicationException("Controller could not be instantiated");
        }

        var response = await controller.PatchAsync(request, context);
        return response;
    }

    /// <summary>
    /// A Lambda function to respond to HTTP DELETE methods from API Gateway
    /// </summary>
    /// <param name="request"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    /// <exception cref="ApplicationException"></exception>
    public async Task<APIGatewayHttpApiV2ProxyResponse> DeleteAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetService<AppointmentController>();
        if (controller == null)
        {
            throw new ApplicationException("Controller could not be instantiated");
        }
        var response = await controller.DeleteAsync(request, context);
        return response;
    }

    /// <summary>
    /// A Lambda function to respond to HTTP GET methods from API Gateway
    /// </summary>
    /// <param name="request"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    /// <exception cref="ApplicationException"></exception>
    public async Task<APIGatewayHttpApiV2ProxyResponse> GetByIdAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetService<AppointmentController>();
        if (controller == null)
        {
            throw new ApplicationException("Controller could not be instantiated");
        }
        var response = await controller.GetByIdAsync(request, context);
        return response;
    }

    /// <summary>
    /// A Lambda function to respond to HTTP GET methods from API Gateway
    /// </summary>
    /// <param name="request"></param>
    /// <param name="context"></param>
    /// <returns></returns>
    /// <exception cref="ApplicationException"></exception>
    public async Task<APIGatewayHttpApiV2ProxyResponse> GetAllAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetService<AppointmentController>();
        if (controller == null)
        {
            throw new ApplicationException("Controller could not be instantiated");
        }
        var response = await controller.GetAllAsync(request, context);
        return response;
    }


    #region AppointmentDocument
    public async Task<APIGatewayHttpApiV2ProxyResponse> CreateAppointmentDocumentAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentDocumentController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.CreateAsync(request, context);
    }
    public async Task<APIGatewayHttpApiV2ProxyResponse> DeltaUpdateAppointmentDocumentAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentDocumentController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.DeltaUpdateAsync(request, context);
    }
    public async Task<APIGatewayHttpApiV2ProxyResponse> DeleteAppointmentDocumentAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentDocumentController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.DeleteAsync(request, context);
    }
    public async Task<APIGatewayHttpApiV2ProxyResponse> GetByIdAppointmentDocumentAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentDocumentController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.GetByIdAsync(request, context);
    }
    #endregion

    #region AppointmentStatus
    public async Task<APIGatewayHttpApiV2ProxyResponse> GetByIdAppointmentStatusAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentStatusController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.GetStatusByIdAsync(request, context);
    }
    #endregion

    #region AppointmentRequest
    public async Task<APIGatewayHttpApiV2ProxyResponse> CreateAppointmentRequestAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentRequestController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.CreateAsync(request, context);
    }
    public async Task<APIGatewayHttpApiV2ProxyResponse> DeltaUpdateAppointmentRequestAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentRequestController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.DeltaUpdateAsync(request, context);
    }
    public async Task<APIGatewayHttpApiV2ProxyResponse> DeleteAppointmentRequestAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentRequestController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.DeleteAsync(request, context);
    }
    public async Task<APIGatewayHttpApiV2ProxyResponse> GetByIdAppointmentRequestAsync(APIGatewayHttpApiV2ProxyRequest request, ILambdaContext context)
    {
        context.Logger.LogLine(GetContextForLogging(_envId, _identificationServiceUriVar, _logLevel));
        using var scope = _serviceProvider.CreateScope();
        var serviceProvider = scope.ServiceProvider;
        var controller = serviceProvider.GetRequiredService<AppointmentRequestController>();
        if (controller == null)
        {
            throw new Exception("Controller can't be null here.");
        }
        return await controller.GetByIdAsync(request, context);
    }
    #endregion
}