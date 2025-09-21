using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

const string serviceName = "service-a";
const string servicebName = "service-b";

builder.Services.AddHttpClient(servicebName, client => client.BaseAddress = new Uri("http://service-b:8080"));

builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(x => x.AddService(serviceName))
    .WithTracing(
        tracerBuilder =>
        {
            tracerBuilder
                .AddSource("source-a")
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddOtlpExporter(
                    otlpOptions =>
                    {
                        otlpOptions.Endpoint = new Uri("http://simplest-collector:4318/v1/traces");
                        otlpOptions.Protocol = OtlpExportProtocol.HttpProtobuf;
                    })
                .AddConsoleExporter();
        });

var app = builder.Build();

app.MapGet(
    "/",
    async (IHttpClientFactory httpClientFactory) => await httpClientFactory.CreateClient(servicebName).GetAsync("/"));

app.Run("http://+:8080");