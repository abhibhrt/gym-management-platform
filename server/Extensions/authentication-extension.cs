using System.Security.Claims;
using System.Text;
using Gym_Management.Data;
using Gym_Management.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Gym_Management.Extensions;

public static class JwtAuthenticationExtensions
{
    public static IServiceCollection AddJwtAuthentication(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!)
                    )
                };

                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var token = context.Request.Cookies["jwt"];

                        if (string.IsNullOrEmpty(token))
                        {
                            token = context.Request.Headers["Authorization"]
                                .ToString().Replace("Bearer ", "");
                        }

                        if (!string.IsNullOrEmpty(token))
                        {
                            context.Token = token;
                        }

                        return Task.CompletedTask;
                    },

                    OnTokenValidated = async context =>
                    {
                        var dbContext = context.HttpContext.RequestServices
                            .GetRequiredService<ApplicationDbContext>();

                        var userIdStr = context.Principal?.FindFirst(ClaimTypes.NameIdentifier)?.Value 
                                        ?? context.Principal?.FindFirst("UserId")?.Value;

                        if (!Guid.TryParse(userIdStr, out var userId))
                        {
                            context.Fail("Invalid token user identifier.");
                            return;
                        }

                        var userStatus = await dbContext.Users
                            .AsNoTracking()
                            .Where(u => u.Id == userId)
                            .Select(u => u.Status)
                            .FirstOrDefaultAsync();

                        if (userStatus != UserStatus.Active)
                        {
                            context.Fail("Your account has been suspended or deactivated.");
                        }
                    }
                };
            });

        return services;
    }
}