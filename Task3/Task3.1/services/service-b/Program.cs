using OpenTelemetry.Exporter;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);

const string serviceName = "service-b";

builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(x => x.AddService(serviceName))
    .WithTracing(tracerBuilder =>
    {
        tracerBuilder
            .AddSource("source-b")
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

app.MapGet("/", () => Results.Ok($"Response from {serviceName}"));
 
app.Run("http://+:8080");