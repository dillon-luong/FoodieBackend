using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);

// register db
// bind mongoDB config section to settings class, pulled from appSettings json files
// class makes vals strongly typed, typo free, and restrictions ensure deployment requires these are set properly
builder.Services.AddOptions<MongoDBSettings>()
    .Bind(builder.Configuration.GetSection("MongoDB"))
    .ValidateDataAnnotations()
    .ValidateOnStart();
builder.Services.AddOptions<GoogleSettings>()
    .Bind(builder.Configuration.GetSection("Google"))
    .ValidateDataAnnotations()
    .ValidateOnStart();
// register singleton MongoClient (how I talk to Mongo db)
builder.Services.AddSingleton<IMongoClient>(sp =>
{
    var settings = sp.GetRequiredService<IOptions<MongoDBSettings>>().Value;
    return new MongoClient(settings.ConnectionString);
});

// register repos and services
builder.Services.AddScoped<IPlaceRepository, PlaceRepository>();
builder.Services.AddScoped<PlaceService>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddHttpClient<GooglePlaceService>();

// defines rules for what is a valid auth token
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JWT:Issuer"],
            ValidAudience = builder.Configuration["JWT:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]!))
        };
    });

builder.Services.AddAuthorization();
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
app.UseAuthentication(); // decode JWT token
app.UseAuthorization(); // enforce [Authorize] attribute
app.UseMiddleware<ExceptionMiddleware>();
app.MapControllers(); // connect registered controllers to routing system

app.Run();