using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace WorkCare.Appointment.Function.Common
{
    public static class ClaimsPrincipalBuilder
    {
        public static ClaimsPrincipal CreateUnauthenticated()
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, "UNAUTHENTICATED")
            };
            IIdentity unauthenticatedIdentity = new ClaimsIdentity(claims);
            return new ClaimsPrincipal(unauthenticatedIdentity);
        }
        /*
         * Purpose: 
         * Author: Sarath
         * Description:  
         *
         * Notes: I'm not sure what you mean by this..do you have an example?
         *
         */
        public static ClaimsPrincipal CreateFromJwtClaims(IDictionary<string, string> jwtClaims)
        {
            var claims = new List<Claim>();
            //Todo: sub=>Property
            //Notes: I'm not sure what you mean by this..do you have an example

            var subs = jwtClaims.Where(c => c.Key.Equals("sub", StringComparison.Ordinal)).ToList();
            claims.Add(new Claim(ClaimTypes.Name, subs[0].Value));

            //Todo: sub=>Property
            // Notes: I'm not sure what you mean by this..do you have an example?
            claims.AddRange(
                jwtClaims.Where(c => !c.Key.Equals("sub", StringComparison.Ordinal))
                    .Select(jwtClaim => new Claim(jwtClaim.Key, jwtClaim.Value)));

            IIdentity authenticatedIdentity = new ClaimsIdentity(claims, HttpAuthenticationType.Jwt);
            return new ClaimsPrincipal(authenticatedIdentity);
        }
        
        public static ClaimsPrincipal CreateFromIam(string accessKey)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, accessKey)
            };
            IIdentity authenticatedIdentity = new ClaimsIdentity(claims, HttpAuthenticationType.Iam);
            return new ClaimsPrincipal(authenticatedIdentity);
        }
    }
    public class HttpAuthenticationType
    {
        private const string _JWT = "JWT";
        private const string _IAM = "IAM";

        private HttpAuthenticationType(string authenticationType)
        {
            Value = authenticationType;
        }

        private string Value { get; }

        public static HttpAuthenticationType Jwt => new(_JWT);
        public static HttpAuthenticationType Iam => new(_IAM);

        public static implicit operator string(HttpAuthenticationType httpAuthenticationType)
        {
            return httpAuthenticationType.Value;
        }
    }
}
