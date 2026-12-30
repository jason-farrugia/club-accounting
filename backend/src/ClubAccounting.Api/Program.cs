using ClubAccounting.Api.Authentication;
using ClubAccounting.Application;
using ClubAccounting.Infrastructure;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSigningSettings();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddBearerSecurity();
builder.Services.AddControllers();

var app = builder.Build();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
