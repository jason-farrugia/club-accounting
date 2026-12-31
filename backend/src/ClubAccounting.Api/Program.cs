using ClubAccounting.Api.Authentication;
using ClubAccounting.Api.Departments;
using ClubAccounting.Api.Roles;
using ClubAccounting.Api.Users;
using ClubAccounting.Application;
using ClubAccounting.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment.IsDevelopment());
builder.Services.AddApiAuthentication();

var app = builder.Build();

app.UseAuthentication();
app.UseAuthorization();
app.MapLogin();
app.MapCurrentUser();
app.MapRoles();
app.MapDepartments();
app.MapUsers();
app.MapUserPhotos();

app.Run();
