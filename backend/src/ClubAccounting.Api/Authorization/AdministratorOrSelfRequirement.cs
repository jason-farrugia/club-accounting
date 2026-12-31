using Microsoft.AspNetCore.Authorization;

namespace ClubAccounting.Api.Authorization;

public class AdministratorOrSelfRequirement : IAuthorizationRequirement;
