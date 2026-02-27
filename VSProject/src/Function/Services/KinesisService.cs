using System.Net;
using Amazon.SimpleSystemsManagement.Model;
using CSharpFunctionalExtensions;
using Microsoft.Extensions.Logging;
using WorkCare.Appointment.Application.Commands.CreateAppointment;
using WorkCare.Appointment.Application.Commands.CreateAppointmentRequest;
using WorkCare.Appointment.Application.Queries;
using WorkCare.Appointment.Application.Queries.GetAppointment;
using WorkCare.Appointment.Application.Queries.GetAppointmentRequest;
using WorkCare.Appointment.Domain.Entities;
using WorkCare.Appointment.Domain.Entities.AppointmentRequests;
using WorkCare.Appointment.Function.Builders;
using WorkCare.Appointment.Function.Dtos;
using WorkCare.Appointment.Function.Dtos.AppointmentRequests;
using WorkCare.Employer.Function.Builders;
using WorkCare.KinesisDataStream.EventLibrary;

namespace WorkCare.Appointment.Function.Services;

public class KinesisService : IKinesisService
{
    private readonly IKinesisDataStreamEventService _eventService;
    private readonly IAppQueryFactory _appQueryFactory;
    private readonly ILogger<KinesisService> _logger;

    public KinesisService(ILogger<KinesisService> logger, IKinesisDataStreamEventService eventService,
        IAppQueryFactory appQueryFactory)
    {
        _logger = logger;
        _eventService = eventService;
        _appQueryFactory = appQueryFactory;
    }

    public async Task<Result<bool>> PublishAppointmentAsync(string appointmentId, AppointmentEvent appointmentEvent, AppointmentDto dto)
    {
        try
        {
            var query = new GetAppointmentQuery(appointmentId);

            var appointmentResult = await _appQueryFactory.Build(query).Get();

            if (appointmentResult.IsFailure)
            {
                _logger.LogKinesisPublishingFailure(appointmentId, appointmentResult.Error);
                return Result.Failure<bool>(appointmentResult.Error);
            }

            if (appointmentResult.Value == Maybe<AppointmentRequestEntity>.None)
            {
                var error = $"Appointment entity with id: {appointmentId} not found";
                _logger.LogKinesisPublishingFailure(appointmentId, error);
                return Result.Failure<bool>(error);
            }

            var appointmentDto = appointmentResult.Value.Value.BuildDto();

            KinesisDataStreamEvent kinesisDataStreamEvent = new()
            {
                Type = appointmentEvent.Type,
                Action = appointmentEvent.Action,
                CorrelationId = Guid.NewGuid().ToString(),
                Raw = dto,
                Entity = appointmentDto,
                EntityId = appointmentDto.Id,
                ModifiedById = appointmentDto.ModifiedBy,
            };

            var eventResponse = await _eventService.PublishEvent(kinesisDataStreamEvent);

            if (!IsSuccessStatusCode(eventResponse))
            {
                var error = $"Publishing the appointment returned status code: {eventResponse}";
                _logger.LogKinesisPublishingFailure(appointmentId, error);
                return Result.Failure<bool>(error);
            }

            _logger.LogKinesisPublishSuccess(appointmentEvent.Type, appointmentEvent.Action, appointmentId);
            return Result.Success(true);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while publishing to Kinesis");
            return Result.Failure<bool>(e.Message);
        }
    }

    private static bool IsSuccessStatusCode(HttpStatusCode statusCode)
    {
        return ((int)statusCode >= 200) && ((int)statusCode <= 299);
    }

    public async Task<Result<bool>> PublishRequestAsync(string appointmentId, METAppointmentRequestEvent requestEvent, PostAppointmentRequestDto? dto)
    {
        try
        {
            var query = new GetRequestQuery(appointmentId, "all");
            
            //get the appointment requests
            var requestResult = await _appQueryFactory.Build(query).Get();
            if (requestResult.IsFailure)
            {
                _logger.LogKinesisPublishingFailure(appointmentId, requestResult.Error);
                return Result.Failure<bool>(requestResult.Error);
            }

            if (requestResult.Value == Maybe<Domain.Entities.AppointmentRequests.AppointmentRequestEntity>.None)
            {
                var error = $"Appointment Information Requests with AppointmentId of: {appointmentId} not found";
                _logger.LogKinesisPublishingFailure(appointmentId, error);
                return Result.Failure<bool>(error);
            }

            _logger.LogInformation($"Return an object");
            var requestDto = requestResult.Value.Value.ToDto();
            _logger.LogInformation($"requestDto Type: {requestDto.GetType()}");

            KinesisDataStreamEvent kinesisDataStreamEvent = new()
            {
                Type = requestEvent.Type,
                Action = requestEvent.Action,
                CorrelationId = Guid.NewGuid().ToString(),
                Version = "1",
                Raw = dto,
                Entity = requestDto,
                EntityId = appointmentId,
                ModifiedById = dto?.Requests?.FirstOrDefault()?.ModifiedBy
            };

            _logger.LogInformation($"READY TO PUBLISH");
            var eventResponse = await _eventService.PublishEvent(kinesisDataStreamEvent);
            _logger.LogInformation($"PUBLISHED");

            if (!IsSuccessStatusCode(eventResponse))
            {
                var error = $"Publishing the appointment information request returned status code: {eventResponse}";
                _logger.LogKinesisPublishingFailure(appointmentId, error);
                return Result.Failure<bool>(error);
            }

            _logger.LogKinesisPublishSuccess(requestEvent.Type, requestEvent.Action, appointmentId);
            return Result.Success(true);
        }
        catch (Exception e)
        {
            _logger.LogError(e, "Error occurred while publishing Appointment Information Request to Kinesis");
            return Result.Failure<bool>(e.Message);
        }
    }

}
