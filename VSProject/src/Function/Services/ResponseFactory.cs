using Amazon.Lambda.APIGatewayEvents;
using System.Collections.Generic;
using System.Net;
using WorkCare.Appointment.Application.Common;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Function.Dtos;

namespace WorkCare.Appointment.Function.Services
{
    public class ResponseFactory : IResponseFactory
    {
        private readonly IJsonService _jsonService;

        public ResponseFactory(IJsonService jsonService)
        {
            _jsonService = jsonService;
        }

        public APIGatewayHttpApiV2ProxyResponse ErrorResponse(Error error)
        {
            int codeValue=0;
            if(!string.IsNullOrEmpty(error.Code))
            {
                if (error.Code == "bad_request" || error.Code == "unexpected_error" || error.Code == "invalid_id" || error.Code == "missing_required" || error.Code == "dup_name")
                    codeValue = 400;
                else if (error.Code == "no_authenticated_user" || error.Code == "not_authorized")
                    codeValue = 401;               
                else if (error.Code == "not_found")
                    codeValue = 404;
                else if (error.Code == "service_unavailable")
                    codeValue = 503;
            }
            else
            {
                codeValue =  500;
            }
            return new APIGatewayHttpApiV2ProxyResponse
            {
                StatusCode = codeValue,
                Body = MessageJson(error.Message),
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse Success(AppointmentDto value)
        {
            var body = _jsonService.Serialize(value);

            return new APIGatewayHttpApiV2ProxyResponse
            {
                StatusCode = (int)HttpStatusCode.OK,
                Body = body,
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse Success(AppointmentsDto value)
        {
            var body = _jsonService.Serialize(value);

            return new APIGatewayHttpApiV2ProxyResponse
            {
                StatusCode = (int)HttpStatusCode.OK,
                Body = body,
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse Success(object value)
        {
            var body = _jsonService.Serialize(value);

            return new APIGatewayHttpApiV2ProxyResponse
            {
                StatusCode = (int)HttpStatusCode.OK,
                Body = body,
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse BadRequest(string error)
        {
            return new APIGatewayHttpApiV2ProxyResponse
            {
                StatusCode = (int)HttpStatusCode.BadRequest,
                Body = MessageJson(error),
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse Created(object value)
        {
            var body = _jsonService.Serialize(value);

            return new APIGatewayHttpApiV2ProxyResponse
            {
                StatusCode = (int)HttpStatusCode.Created,
                Body = body,
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse Success(string message)
        {
            return new APIGatewayHttpApiV2ProxyResponse
            {
                StatusCode = (int)HttpStatusCode.OK,
                Body = MessageJson(message),
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse NoContent()
        {
            return new APIGatewayHttpApiV2ProxyResponse()
            {
                StatusCode = (int)HttpStatusCode.NoContent,
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse NotFound(string msg)
        {
            return new APIGatewayHttpApiV2ProxyResponse()
            {
                StatusCode = (int)HttpStatusCode.NotFound,
                Body = MessageJson(msg),
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        public APIGatewayHttpApiV2ProxyResponse InternalServerError(string message)
        {

            return new APIGatewayHttpApiV2ProxyResponse
            {
                StatusCode = (int)HttpStatusCode.InternalServerError,
                Body = MessageJson(message),
                Headers = new Dictionary<string, string> { { "Content-Type", "application/json" } }
            };
        }
        private string MessageJson(string error)
        {
            return _jsonService.Serialize(new { message = error });
        }
    }
}
