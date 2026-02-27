//using Amazon.Lambda.Core;
using Amazon;
//using Amazon.Lambda.Core;
using Amazon.SecretsManager;
using Amazon.SecretsManager.Model;
using Amazon.SimpleSystemsManagement;
using Amazon.SimpleSystemsManagement.Model;
using System;
using System.IO;
using System.Text.Json;
using WorkCare.Appointment.Application.Interfaces;
using WorkCare.Appointment.Infrastructure.Common;

namespace WorkCare.Appointment.Infrastructure.Services
{
    /// <summary>
    /// 
    /// </summary>
    public class AWSService : IAWSService
    {
        public static readonly string EnvironmentName = Environment.GetEnvironmentVariable("EnvironmentName");
        public static readonly string AWSRegionName = Environment.GetEnvironmentVariable("AWS_REGION");
        //put in environmental variables
        public static readonly string MySqlDatabase = Environment.GetEnvironmentVariable("MedExamDbSecretId");

        /// <summary>
        /// This method will read value from AWS Simple System Manager
        /// </summary>
        /// <param name="path"></param>
        /// <returns>String</returns>
        public static string SystemManagerValue(string path)
        {
            //LambdaLogger.Log($"EnvironmentName : { EnvironmentName} | AWS Region : {AWSRegionName} ");
            string paramValue = string.Empty;
            try
            {
                GetParameterRequest GetParameterRequest = new GetParameterRequest()
                {
                    Name = $"/{EnvironmentName}/{path}"
                };
                using (var client = new AmazonSimpleSystemsManagementClient(RegionEndpoint.GetBySystemName(AWSRegionName)))
                {
                    var response = client.GetParameterAsync(GetParameterRequest).GetAwaiter().GetResult();
                    paramValue = response.Parameter.Value;
                }
                return paramValue;
            }
            catch (Exception ex)
            {
                throw new Exception("SSM Exception", ex);
            }
        }

        public static string GetConnectionString(string secretName)
        {
            string connectionString = string.Empty;

            var data = JsonSerializer.Deserialize<DBSecretModel>(SecretManagerValue(secretName));

            //DBType myEnum = (DBType)Enum.Parse(typeof(DBType), data.Engine.ToLower());

            if ("sqlserver" == data.Engine.ToLower())
            {
                connectionString = $"Data Source={data.Host};Initial Catalog={data.Dbname};User ID={data.Username};Password={data.Password}";
                //LambdaLogger.Log($"Connection : Data Source={data.Host};Initial Catalog={data.Dbname};User ID={data.Username};Password=*********** ");
            }
            else if ("mysql" == data.Engine.ToLower())
            {
                connectionString = $"server={data.Host}; user={data.Username}; password={data.Password}; port={data.Port}; database={data.Dbname};Allow User Variables=True;";
                //LambdaLogger.Log($"Connection : server={data.Host}; user={data.Username}; password= **********; port={data.Port}; database={data.Dbname};Allow User Variables=True;");
            }

            return connectionString;
        }

        public static string GetCustomSecret(string secretName)
        {
            return SecretManagerValue(secretName);
        }

        /// <summary>
        /// This method will read value from AWS Secret Manager
        /// </summary>
        /// <param name="secretName"></param>
        /// <returns>JSON</returns>
        private static string SecretManagerValue(string secretName)
        {
            //LambdaLogger.Log($"EnvironmentName : { EnvironmentName} | AWS Region : {AWSRegionName} ");
            secretName = $"/{EnvironmentName}/{secretName}";
            string secret = "";
            MemoryStream memoryStream = new MemoryStream();
            IAmazonSecretsManager client = new AmazonSecretsManagerClient(RegionEndpoint.GetBySystemName(AWSRegionName));

            GetSecretValueRequest request = new GetSecretValueRequest();
            request.SecretId = secretName;
            request.VersionStage = "AWSCURRENT"; // VersionStage defaults to AWSCURRENT if unspecified.

            GetSecretValueResponse response = null;

            // In this sample we only handle the specific exceptions for the 'GetSecretValue' API.
            // See https://docs.aws.amazon.com/secretsmanager/latest/apireference/API_GetSecretValue.html
            // We rethrow the exception by default.
            try
            {
                response = client.GetSecretValueAsync(request).Result;
                // Decrypts secret using the associated KMS CMK.
                // Depending on whether the secret is a string or binary, one of these fields will be populated.
                if (response.SecretString != null)
                {
                    secret = response.SecretString;
                }
                else
                {
                    memoryStream = response.SecretBinary;
                    StreamReader reader = new StreamReader(memoryStream);
                    secret = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(reader.ReadToEnd()));
                }
            }
            catch (Exception ex)
            {
                // Secrets Manager can't decrypt the protected secret text using the provided KMS key.
                // Deal with the exception here, and/or rethrow at your discretion.
                throw new Exception("SecretManager Exception", ex);
            }
            return secret;
        }
    }
}
