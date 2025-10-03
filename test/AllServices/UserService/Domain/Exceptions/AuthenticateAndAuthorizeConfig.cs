using test.AllServices.CommonServices.Application.Contracts.Dtos;
using test.AllServices.CommonServices.Domain.Config;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Text.Json;
using test.AllServices.UserService.Infrastructure.Data.Config;

namespace test.AllServices.UserService.Domain.Exceptions
{
    public static class AuthenticateAndAuthorizeConfig
    {
        public static void MyAddAuthentication(this IServiceCollection services, IConfiguration _Configuration, CookieOptionList cookieOptionList)
        {
            // calling appsetting to get jwt config

            Setting.jwtConfig = _Configuration.GetSection("JwtSettings").Get<JwtConfig>();


            services.AddAuthentication(Options =>
            {
                //Options.DefaultAuthenticateScheme = "Bearer";
                Options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                Options.DefaultScheme = "Bearer";
                Options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

            })
           .AddJwtBearer(cfg =>
           {
               cfg.Events = new JwtBearerEvents();
               cfg.RequireHttpsMetadata = false;
               cfg.TokenValidationParameters = TokenValidationParams.GetInstance(Setting.jwtConfig);
               //new TokenValidationParameters
               //{
               //    ValidateIssuerSigningKey = true,
               //    ValidateIssuer = false,
               //    ValidateAudience = false,
               //    ValidateLifetime = true,
               //    //ValidIssuer = jwtOptions.jwtIssuer,
               //    //ValidAudience = jwtOptions.jwtIssuer,
               //    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.jwtKey)),
               //    TokenDecryptionKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.jwtPayloadEncKey)),
               //};
               cfg.Events.OnChallenge = context =>
               {
                   // Skip the default logic.
                   context.HandleResponse();
                   var resultDto = new ResultDto()

                   {
                       IsSuccess = false,
                       Message = "شما مجوز این کار را ندارید :" + context.Error
                   };
                   context.Response.ContentType = "application/json";
                   context.Response.StatusCode = 401;
                   return context.Response.WriteAsync(JsonSerializer.Serialize(resultDto));
                   //return context.Response.WriteAsync(resultDto.ToString());
               };
               cfg.RequireHttpsMetadata = false;
               cfg.Events.OnMessageReceived = context =>
               {
                   if (context.Request.Cookies.Any() && context.Request.Cookies != null)
                   {
                       if (context.Request.Path.Value.EndsWith("SetPass"))
                       {
                           context.Token = context.Request.Cookies[Setting.cookieOptionList.SetPass.name];
                       }
                       else
                       if (context.Request.Path.Value.EndsWith("VerifyPhone"))
                       {
                           context.Token = context.Request.Cookies[Setting.cookieOptionList.VerifyPhone.name];
                           if (string.IsNullOrWhiteSpace(context.Token))
                           {
                               context.Token = context.Request.Cookies[Setting.cookieOptionList.VerifyEmail.name];
                           }
                       }
                       //else if (context.Request.Path.Value.EndsWith("VerifyCode"))
                       //{

                       //    context.Token = context.Request.Cookies[cookieOptionList.C_VerifyEmail.Name];
                       //}
                       //else if (context.Request.Cookies.ContainsKey(cookieOptionList.C_EnterPhone.Name))
                       //    {
                       //        context.Token = context.Request.Cookies[cookieOptionList.C_EnterPhone.Name];
                       //    }
                       if (context.Request.Cookies.ContainsKey(Setting.cookieOptionList.Access.name))
                       {
                           context.Token = context.Request.Cookies[Setting.cookieOptionList.Access.name];
                       }
                       //else if (context.Request.Path.Value.EndsWith("GoogleAuthCode") || context.Request.Path.Value.EndsWith("GoogleAuthSetUpCode"))
                       //{
                       //    context.Token = context.Request.Cookies[cookieOptionList.C_EnterGoogleAuth.Name];
                       //}
                       //else
                       if (context.Request.Path.Value.EndsWith("EnterPass"))
                       {
                           context.Token = context.Request.Cookies[Setting.cookieOptionList.EnterPass.name];
                       }
                       //else if (context.Request.Path.Value.EndsWith("PreVerifyAccountUpdate"))
                       //{
                       //    context.Token = context.Request.Cookies[cookieOptionList.C_preEmailVerification.Name];
                       //}
                   }
                   return Task.CompletedTask;
               };
           });

        }

        public static void MyAddAuthorization(this IServiceCollection services)
        {
            services.AddAuthorization(options =>
            {
                //options.AddPolicy(TokenType.AccessAndGoogleAuth.ToString(), policy =>
                // policy.RequireClaim("Type", TokenType.access.ToString(), TokenType.EnterGoogleAuth.ToString()));

                //options.AddPolicy(TokenType.emailverification.ToString(), policy =>
                //  policy.RequireClaim("Type", TokenType.emailverification.ToString()));

                options.AddPolicy(TokenType.AccessToken.ToString(), policy =>
                  policy.RequireClaim("Type", DotNetOpenAuth.OAuth.ChannelElements.TokenType.AccessToken.ToString()));

                options.AddPolicy(TokenType.RefreshToken.ToString(), policy =>
                  policy.RequireClaim("Type", TokenType.RefreshToken.ToString()));

                //options.AddPolicy(TokenType.passwordReset.ToString(), policy =>
                //  policy.RequireClaim("Type", TokenType.passwordReset.ToString()));

                //options.AddPolicy(TokenType.preAccountVerification.ToString(), policy =>
                //  policy.RequireClaim("Type", TokenType.preAccountVerification.ToString()));

                options.AddPolicy(TokenType.VerifyPhone.ToString(), policy =>
                 policy.RequireClaim("Type", TokenType.VerifyPhone.ToString()));

                options.AddPolicy(TokenType.VerifyEmail.ToString(), policy =>
                policy.RequireClaim("Type", TokenType.VerifyEmail.ToString()));

                options.AddPolicy(TokenType.EnterPass.ToString(), policy =>
                 policy.RequireClaim("Type", TokenType.EnterPass.ToString()));

                //options.AddPolicy(TokenType.EnterGoogleAuth.ToString(), policy =>
                //policy.RequireClaim("Type", TokenType.EnterGoogleAuth.ToString()));

                options.AddPolicy(TokenType.SetPass.ToString(), policy =>
                policy.RequireClaim("Type", TokenType.SetPass.ToString()));

                //options.AddPolicy(TokenType.enterPhone.ToString(), policy =>
                //policy.RequireClaim("Type", TokenType.enterPhone.ToString()));

            });
        }
    }
}
