using Microsoft.AspNetCore.Identity;
using PrintHub.Api.Constants;

namespace PrintHub.Api.Services;

public class RoleInitializationService
{
    private readonly RoleManager<IdentityRole<Guid>> _roles;

    public RoleInitializationService(
        RoleManager<IdentityRole<Guid>> roles)
    {
        _roles = roles;
    }

    public async Task InitializeAsync()
    {
        foreach (string roleName in EmployeeRoles.All)
        {
            if (!await _roles.RoleExistsAsync(roleName))
            {
                IdentityResult result =
                    await _roles.CreateAsync(
                        new IdentityRole<Guid>(roleName));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Unable to create role: {roleName}");
                }
            }
        }
    }
}
