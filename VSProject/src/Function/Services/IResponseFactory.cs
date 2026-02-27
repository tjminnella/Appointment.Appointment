using Amazon.Lambda.APIGatewayEvents;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Function.Dtos;

namespace WorkCare.Appointment.Function.Services;

public interface IResponseFactory
{
    APIGatewayHttpApiV2ProxyResponse ErrorResponse(Error error);
    APIGatewayHttpApiV2ProxyResponse Success(AppointmentDto value);
    APIGatewayHttpApiV2ProxyResponse Success(AppointmentsDto value);
    APIGatewayHttpApiV2ProxyResponse Success(string value);
    APIGatewayHttpApiV2ProxyResponse Success(object value);
    APIGatewayHttpApiV2ProxyResponse BadRequest(string error);
    APIGatewayHttpApiV2ProxyResponse Created(object value);
    APIGatewayHttpApiV2ProxyResponse NoContent();
    APIGatewayHttpApiV2ProxyResponse NotFound(string msg);
    APIGatewayHttpApiV2ProxyResponse InternalServerError(string message);

}
