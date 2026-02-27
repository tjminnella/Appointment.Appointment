using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Infrastructure.Common;
using WorkCare.Appointment.Infrastructure.Model;

namespace WorkCare.Appointment.Infrastructure.Services;

public class IdentificationService : IIdentificationService
{
    private readonly ILogger<IdentificationService> _logger;
    private readonly HttpClient _httpClient;
    private readonly ConfigVars _configVars;
    private readonly IJsonService _jsonService;

    public IdentificationService(ILogger<IdentificationService> logger, IHttpClientFactory httpClientFactory, ConfigVars configVars,
        IJsonService jsonService)
    {
        _logger = logger;
        _httpClient = httpClientFactory.CreateClient(HttpClientNames.Identification);
        _configVars = configVars;
        _jsonService = jsonService;
    }

    public async Task<Result<string>> GetId(string context, string idToken)
    {
        var uri = new Uri(_configVars.IdentificationServiceUri);

        _logger.LogInformation(HttpClientNames.Identification, uri);

        var requestDto = new IdentificationApiRequestModel()
        {
            Context = context
        };

        using var request = new HttpRequestMessage(HttpMethod.Post, uri);

        var requestJson = _jsonService.Serialize(requestDto);

        request.Content = new StringContent(requestJson);
        if (!string.IsNullOrEmpty(idToken))
        {
            request.Headers.TryAddWithoutValidation("Authorization", idToken);
        }

        var response =await _httpClient.SendAsync(request);
       

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError(HttpClientNames.Identification, response);

            return Result.Failure<string>($"Call to {HttpClientNames.Identification} APIs GET failed. ");
        }

        var responseContent = response.Content.ReadAsStringAsync().Result;

        var serviceResult = _jsonService.Deserialize<IdentificationApiResponseModel>(responseContent);


        if (serviceResult.IsFailure)
        {
            _logger.LogError(serviceResult.Error);

            return Result.Failure<string>(serviceResult.Error);
        }

        if (string.IsNullOrWhiteSpace(serviceResult.Value.Id))
        {
            _logger.LogError("API returned an empty Id");

            return Result.Failure<string>("API returned an empty Id");
        }

        return Result.Success(serviceResult.Value.Id);
    }

}
