using Amazon.Lambda.APIGatewayEvents;
using System.Security.Claims;

namespace WorkCare.Appointment.Function.Common;

public static class ProxyRequestExtensions
{
    /// <summary>
    /// Get parameter value from request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="parameterName"></param>
    /// <returns></returns>
    public static string? GetPathParameterValue(this APIGatewayHttpApiV2ProxyRequest request, string parameterName)
    {
        if (request.PathParameters != null && request.PathParameters.ContainsKey(parameterName))
        {
            return request.PathParameters[parameterName];
        }
        else
        {
            return null;
        }
    }

    /// <summary>
    /// Get query parameter value from request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="parameterName"></param>
    /// <returns></returns>
    public static string? GetQueryStringParameterValue(this APIGatewayHttpApiV2ProxyRequest request, string parameterName)
    {
        if (request.QueryStringParameters != null)
        {
            var parameterValues = new Dictionary<string, string>(request.QueryStringParameters, StringComparer.CurrentCultureIgnoreCase);

            if (parameterValues != null && parameterValues.ContainsKey(parameterName))
            {
                return parameterValues[parameterName];
            }
            else
            {
                return null;
            }
        }
        return null;
    }

    /// <summary>
    /// Get current user id from request
    /// </summary>
    /// <param name="request"></param>
    /// <returns></returns>
    public static ClaimsPrincipal GetCurrentUserId(this APIGatewayHttpApiV2ProxyRequest request)
    {
        var authorizer = request.RequestContext?.Authorizer;

        if (authorizer == null)
        {
            return ClaimsPrincipalBuilder.CreateUnauthenticated();
        }

        if (authorizer.Jwt.Claims != null && authorizer.Jwt.Claims.Count != 0)
        {
            //Todo: sub=>Property
            var subs = authorizer.Jwt.Claims.Where(c => c.Key.Equals("sub", StringComparison.Ordinal)).ToList();
            if (subs.Any())
            {
                //_logger.LogDebugCoreMessage("JWT authentication successful.");
                return ClaimsPrincipalBuilder.CreateFromJwtClaims(authorizer.Jwt.Claims);
            }
        }

        if (authorizer.IAM != null)
        {
            //_logger.LogDebugCoreMessage("IAM authentication successful.");
            return ClaimsPrincipalBuilder.CreateFromIam(authorizer.IAM.AccessKey);
        }

        throw new NotImplementedException();
    }


    /// <summary>
    /// Get current user token from request
    /// </summary>
    /// <param name="request"></param>
    /// <param name="paramName"></param>
    /// <returns></returns>
    public static string? GetCurrentUserToken(this APIGatewayHttpApiV2ProxyRequest request, string paramName)
    {
        var headerValues = new Dictionary<string, string>(request.Headers, StringComparer.CurrentCultureIgnoreCase);
        if (headerValues != null && headerValues.ContainsKey(paramName))
        {
            return headerValues[paramName];
        }
        else
        {
            return null;
        }
    }
}
