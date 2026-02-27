using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using System.Net;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Infrastructure.Common;

namespace WorkCare.Appointment.Infrastructure.Services
{
    public class MicroService : IMicroService
    {
        private readonly ILogger<MicroService> _logger;
        private readonly HttpClient _httpClient;
        private readonly ConfigVars _configVars;
        private readonly IJsonService _jsonService;
        public MicroService(ILogger<MicroService> logger, HttpClient httpClient, ConfigVars configVars, IJsonService jsonService)
        {
            _logger = logger;
            _httpClient = httpClient;
            _configVars = configVars;
            _jsonService = jsonService;
        }

        public async Task<Result<bool>> IsAppointmentExist(string appointmentId, string idToken)
        {
            var uri = new Uri($"{_configVars.AppointmentServiceUri}{appointmentId}");

            _logger.LogInformation(HttpClientNames.Appointment, uri);

            using var request = new HttpRequestMessage(HttpMethod.Get, uri);

            if (!string.IsNullOrEmpty(idToken))
            {
                request.Headers.TryAddWithoutValidation("Authorization", idToken);
            }

            var response = await _httpClient.SendAsync(request);

            if (response.IsSuccessStatusCode)
            {
                _logger.LogError(HttpClientNames.Appointment, response);
                return Result.Success(true);
            }
            else if (response.StatusCode == HttpStatusCode.NotFound)
            {
                _logger.LogError(HttpClientNames.Appointment, response);
                return Result.Success(false);
            }
            else
            {
                _logger.LogError(HttpClientNames.Appointment, response);
                return Result.Failure<bool>($"Call to {HttpClientNames.Appointment} APIs GET failed. ");
            }
        }
    }
}
