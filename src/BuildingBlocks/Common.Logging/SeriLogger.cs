using Elasticsearch.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Serilog;
using System.Reflection;

namespace Common.Logging
{
    public static class SeriLogger
    {
        public static Action<IServiceProvider, LoggerConfiguration> Configure(IHostApplicationBuilder builder) =>
            (context, configuration) =>
                {
                    var elasticUri = builder.Configuration.GetValue<string>("ElasticConfiguration:Uri")!;
                    var elasticApi = builder.Configuration.GetValue<string>("ElasticConfiguration:Api")!;
                    configuration
                        .Enrich.FromLogContext()
                        .Enrich.WithMachineName()
                        .WriteTo.Debug()
                        .WriteTo.Console()
                        .WriteTo.Elasticsearch(
                            new Serilog.Sinks.Elasticsearch.ElasticsearchSinkOptions(
                                new Uri(elasticUri)
                            )
                            {
                                ModifyConnectionSettings = (x) =>
                                    x.ApiKeyAuthentication(new ApiKeyAuthenticationCredentials(elasticApi)),
                                IndexFormat = $"applog-{builder.Environment.ApplicationName?.ToLower().Replace(".", "-")}-{builder.Environment.EnvironmentName?.ToLower().Replace(".", "-")}-logs-{DateTime.Now:yyyy-MM}",
                                AutoRegisterTemplate = true,
                                NumberOfShards = 2,
                                NumberOfReplicas = 1
                            }
                        )
                        .Enrich.WithProperty("Environment", builder.Environment.EnvironmentName)
                        .Enrich.WithProperty("Environment", builder.Environment.ApplicationName)
                        .ReadFrom.Configuration(builder.Configuration)
                        ;
                };
    }
}
