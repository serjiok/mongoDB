using Lab5.Application;
using Lab5.Database;
using Lab5.WebApi;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration.SetBasePath(AppContext.BaseDirectory);
builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.ConfigureWebApp(builder.Configuration);

builder.Services.ConfigureMongoDB(builder.Configuration).ConfigureApp(builder.Configuration);

var app = builder.Build();
app.MapOpenApi();
app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();


await app.Services.GetRequiredService<InitData>().InitAsync();

app.Run();
