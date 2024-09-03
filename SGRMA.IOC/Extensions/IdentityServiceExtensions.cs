using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SGRMA.DAL.DbContext;
using SGRMA.Model;
using System;
using System.Text;

namespace SGRMA.IOC.Extensions
{
    public static class IdentityServiceExtensions
    {
        public static IServiceCollection AddIdentityServices(this IServiceCollection services, IConfiguration config)
        {
            services.AddDbContext<DbSgrmContext>(options =>
            {
                options.UseSqlServer(config.GetConnectionString("DbConn"));
            });
            var build = services.AddIdentityCore<ApplicationUser>(opt =>
            {
                //add identity options here
                opt.SignIn.RequireConfirmedEmail = true;
                opt.User.RequireUniqueEmail = true;
                opt.Password.RequireDigit = false;
                opt.Password.RequiredUniqueChars = 0;
                opt.Password.RequireLowercase = false;
                opt.Password.RequireNonAlphanumeric = false;
                opt.Password.RequireUppercase = false;
                //opt.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultProvider;
                //opt.Tokens.AuthenticatorTokenProvider = TokenOptions.DefaultAuthenticatorProvider;
                //opt.Tokens.PasswordResetTokenProvider = TokenOptions.DefaultProvider;

                // Configure token lifespan (default is 1 day)
                //opt.Tokens.PasswordResetTokenProvider = "CustomResetPasswordTokenProvider";

            });

            build = new IdentityBuilder(build.UserType, build.Services);
            build.AddEntityFrameworkStores<DbSgrmContext>();
            build.AddSignInManager<SignInManager<ApplicationUser>>()
                .AddDefaultTokenProviders(); 

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Token:Key"]!)),
                        ValidIssuer = config["Token:Issuer"],
                        ValidateIssuer = true,
                        ValidateAudience = false,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });

            services.AddAuthentication();
            return services;
        }
    }
}
