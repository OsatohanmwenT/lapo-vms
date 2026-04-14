using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, ct) =>
    {
        document.Info.Title = "VMS API";
        document.Info.Version = "v1";
        document.Info.Description = "Lapo Visitor's Management API";
        return Task.CompletedTask;
    });
});

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapOpenApi();
app.MapScalarApiReference();

app.MapGet("/", () => "Hello World!").WithName("HelloWorld").WithSummary("Returns a greeting message").WithDescription("This endpoint returns a simple greeting message to the caller.");

app.Run();
