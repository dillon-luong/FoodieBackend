using Microsoft.Extensions.Options;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// register db
// bind mongoDB config section to settings class, pulled from appSettings json files
builder.Services.Configure<MongoDBSettings>(builder.Configuration.GetSection("MongoDB"));
// register singleton MongoClient (how I talk to Mongo db)
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDBSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

// register repos and services
builder.Services.AddScoped<IPlaceRepository, PlaceRepository>();
builder.Services.AddScoped<PlaceService>();

builder.Services.AddControllers(); // scan and register controllers
builder.Services.AddEndpointsApiExplorer(); // required for swagger to discover endpoints
builder.Services.AddSwaggerGen(); // register swagger generator

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger(); // serve generated swagger at a JSON endpoint
    app.UseSwaggerUI(); // turn generated swagger into html, css, etc.
}

app.UseHttpsRedirection();
// app.UseAuthentication();
// app.UseAuthorization();
app.UseMiddleware<ExceptionMiddleware>();
app.MapControllers(); // connect registered controllers to routing system

app.Run();