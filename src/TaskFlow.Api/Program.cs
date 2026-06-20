using TaskFlow.Api.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddTaskFlowServices(builder.Configuration);

var app = builder.Build();

app.ConfigureTaskFlowPipeline();

app.Run();
