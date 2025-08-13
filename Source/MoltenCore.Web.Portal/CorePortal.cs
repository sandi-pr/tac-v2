using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity; 
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration; 
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Data.SQL;
using MoltenCore.Utility.Communication;
using MoltenCore.Web.Models; 
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Http.Extensions;
using System.Threading.Tasks;
using System.Net;
using MoltenCore.Data;
using Microsoft.EntityFrameworkCore.Storage;
using MoltenCore.Attributes;
using MoltenCore.Constants;
using Microsoft.Extensions.Hosting;
using MoltenCore.Logic;
using System.Threading;
using Microsoft.AspNetCore.Components.Server.Circuits;
using System.Collections.Concurrent;
using MoltenCore.Constants.Enums;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
using MoltenCore.Web.Portal.Hubs;
using static MoltenCore.Web.Portal.Hubs.ChatHub;
using Microsoft.AspNetCore.Mvc.Formatters;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MoltenCore.Data.DTO.Mobile.UI;
using System.Text.Json;
using System.Linq;
using Newtonsoft.Json;

namespace MoltenCore.Web.Portal
{
    public class CoreHost
    {
        public Action<IServiceCollection> ConfigureServices = (services) => { };
        public static IServiceCollection Services { get; set; }
        public Action<IApplicationBuilder, IWebHostEnvironment> Configure = (app, env) => { };
    }
    public class CorePortal<T> where T : BaseDB
    {
        public static CoreHost HostingApp { get; set; }
        public static IHostBuilder CreateHostBuilder(string[] args, Type type, CoreHost hostApp = null) 
        {
           HostingApp = hostApp ?? new CoreHost();
            return Host.CreateDefaultBuilder(args).ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseStartup(type);
            }).ConfigureServices(services =>
            {

                services.AddHostedService<CoreLogic.CoreService>();
                services.AddScoped<ISessionService, SessionService>();
            });
        } 

        public CorePortal(IConfiguration configuration)
        {
            TypeMeta.Preferences = () => { return MetaPreferences.Current().Types; };
            PropMeta.Preferences = () => { return MetaPreferences.Current().Properties; };

            Configuration = configuration;
            UI = new CoreUI(configuration);
        }

        

        public IConfiguration Configuration { get; }
        public CoreUI UI { get; set; }
        public void ConfigureServices(IServiceCollection services)
        {
            BaseDB.SystemDBContextType = typeof(T);
            services.AddSingleton(services);
            services.AddSingleton<IDIService, DIService>();
            CoreHost.Services = services;
            
            if (Settings.Current().Platform.DatabaseType == DatabaseType.MySQL)
            {
                //services.AddDbContext<T>(options =>
                //options.UseMySql(Settings.Current().ConnectionString(), ServerVersion.AutoDetect(Settings.Current().ConnectionString()), options => {
                 //   options.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                //}).EnableSensitiveDataLogging().AddInterceptors(new CoreCommandInterceptor()));
            }
            else
            {
                services.AddDbContext<T>(options =>
               
              options.UseSqlServer(Settings.Current().ConnectionString(),  options => {
                  options.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
              }).EnableSensitiveDataLogging().AddInterceptors(new CoreCommandInterceptor()));
            }

            services.AddDefaultIdentity<DBUser>(options =>
            {
                options.Password.RequireDigit = Settings.Current().Security.PasswordRequireDigit;
                options.Password.RequireLowercase = Settings.Current().Security.PasswordRequireLowercase;
                options.Password.RequiredLength = Settings.Current().Security.PasswordRequiredLength;
                options.Password.RequireNonAlphanumeric = Settings.Current().Security.PasswordRequireNonAlphanumeric;
                options.Password.RequireUppercase = Settings.Current().Security.PasswordRequireUppercase;
                options.Password.RequiredUniqueChars = Settings.Current().Security.PasswordRequiredUniqueChars;
                
                options.Lockout.DefaultLockoutTimeSpan = Settings.Current().Security.DefaultLockoutTimeSpan;
                options.Lockout.MaxFailedAccessAttempts = Settings.Current().Security.MaxFailedAccessAttempts;

                options.SignIn.RequireConfirmedAccount = Settings.Current().Security.RequireConfirmedAccount;
                options.SignIn.RequireConfirmedEmail = Settings.Current().Security.RequireConfirmedEmail;
                options.SignIn.RequireConfirmedPhoneNumber = Settings.Current().Security.RequireConfirmedPhoneNumber;


            }).AddRoles<IdentityRole>().AddEntityFrameworkStores<T>();
            services.AddControllersWithViews();
            services.AddRazorPages();
            services.AddServerSideBlazor(options =>
            {
                options.DisconnectedCircuitMaxRetained = 25;
                options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromSeconds(60);
                options.DetailedErrors = true;
            });

            if (Settings.Current().Security.JWTEnabled)
            {
                //services.AddScoped<CustomCookieAuthenticationEvents>();
                services.AddAuthentication().AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.RequireHttpsMetadata = false;
                    options.TokenValidationParameters = new TokenValidationParameters()
                    {
                        ValidateIssuer = Settings.Current().Security.JWTValidateIssuer,
                        ValidateAudience = Settings.Current().Security.JWTValidateAudience,
                        ValidAudience = Settings.Current().Security.JWTValidAudience,
                        ValidIssuer = Settings.Current().Security.JWTValidIssuer,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(Settings.Current().Security.JWTSecret))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnMessageReceived = context =>
                        {
                            var accessToken = context.Request.Query["access_token"];
                            var path = context.HttpContext.Request.Path;
                            if (!string.IsNullOrEmpty(accessToken) && (path.ToString().Contains("/hubs/")))
                            {
                                context.Token = accessToken;
                            }
                            return Task.CompletedTask;
                        }
                    };
                });
            }


            services.AddHttpContextAccessor();
            services.AddScoped<SessionService>();
            services.AddSignalR(e =>
            {
                e.MaximumReceiveMessageSize = 102400000;
            }).AddNewtonsoftJsonProtocol();
            
            UI.ConfigureServices(services);
            services.AddControllers();
            services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory));
            services.AddSingleton<CircuitHandler, CircuitManager>();

            services.PostConfigure<Microsoft.AspNetCore.Antiforgery.AntiforgeryOptions>(options => {
                options.Cookie.Name = "Core.AntiTamper";
            });
            services.PostConfigure<CookieAuthenticationOptions>(IdentityConstants.ApplicationScheme, options =>
            {
                options.SlidingExpiration = Settings.Current().Security.SlidingTimeout;
                options.Cookie.Name = "Core.Identity";
                options.Cookie.IsEssential = true;
                options.ExpireTimeSpan = TimeSpan.FromHours(Settings.Current().Security.SessionTimeoutHours);
            });

            ChatHubInit.Init(services);

            services.AddControllers(options => {
                options.AllowEmptyInputInBodyModelBinding = true;
                foreach (var formatter in options.InputFormatters)
                {
                    if (formatter.GetType() == typeof(SystemTextJsonInputFormatter))
                        ((SystemTextJsonInputFormatter)formatter).SupportedMediaTypes.Add(
                            Microsoft.Net.Http.Headers.MediaTypeHeaderValue.Parse("text/plain"));
                }
                options.Filters.Add(typeof(CoreRequest));
                options.Filters.Add(typeof(CoreResult));


            }).AddNewtonsoftJson(options =>
            {
                //options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
                options.SerializerSettings.Formatting = Newtonsoft.Json.Formatting.Indented;
                //options.SerializerSettings.Converters.Add(new MobileUIConverter());
                options.SerializerSettings.NullValueHandling = Newtonsoft.Json.NullValueHandling.Ignore;
                //options.JsonSerializerOptions.IgnoreNullValues = true;
                //options.JsonSerializerOptions.PropertyNamingPolicy = null;
            });
            //services.AddSingleton<IUserIdProvider, NameUserIdProvider>();
            HostingApp.ConfigureServices(services);
            CoreUI.AccountingViews.InitStandardUI();

            Core.GetUserValues = () => {
                try
                {
                    var http = CoreHost.Services?.BuildServiceProvider()?.GetService<IHttpContextAccessor>();
                    if(http!= null && http.HttpContext != null)
                    {
                        /*
                        var dic = new Dictionary<string, string>();
                        if(http.CurrentUser != null)
                        {
                            dic.Add("Id", http.CurrentUser.Id);
                        }
                        if(http.CurrentTenant != null)
                        {
                            dic.Add("TenantId", http.Data.TenantId.ToString());
                        }
                        //dic.Add("TenantId", http.Data.TenantId.ToString());
                        //dic.Add("Id", http.CurrentUser.Id);
                        return dic.ToList();*/

                        return http?.HttpContext?.User?.Claims?.Select(s => new KeyValuePair<string, string>(s.Type, s.Value)).ToList();// ?? new KeyValuePair<string, string>();
                    }
                    return new List<KeyValuePair<string, string>>();/*
                    if(http?.HttpContext != null)
                    {
                        var ret = new List<KeyValuePair<string, string>>();// http?.HttpContext.User.Claims.Select(s => new KeyValuePair<string, string>(s.Type, s.Value)).ToList();
                        if(http.HttpContext.Request.Cookies.ContainsKey("Core.Token"))
                        {
                            var cookies = http.HttpContext.Request.Cookies["Core.Token"];
                            if(cookies != null)
                            {
                                var val = Encoding.UTF8.GetString(Convert.FromBase64String(cookies));// MoltenCore.Data.DTO.Encryption.Decrypt(cookies, "22l3jh423jh42ln34o28c4SDGKSss234@#$@#$Csfclihcm323@");
                                var json = JsonConvert.DeserializeObject<Dictionary<string,string>>(val);
                                foreach(var v in json)
                                {
                                    ret.Add(v);
                                }
                            }
                        }
                       
                        return ret;
                    }*/
                    return new List<KeyValuePair<string, string>>();
                }
                catch { return new List<KeyValuePair<string, string>>(); }
            };
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            app.Use((context, next) => {
                // Ignore requests that don't point to static files.
                if (!context.Request.Path.StartsWithSegments("/private") && !context.Request.Path.StartsWithSegments("/backups"))
                {
                    return next();
                }

                // Stop processing the request and return a 401 response.
                context.Response.StatusCode = 401;
                return Task.FromResult(0);
            });
            if (Settings.Current().Platform.DebugMode)// (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseDatabaseErrorPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
  
            app.UseEndpoints(endpoints =>
            {


                endpoints.MapControllers();
                endpoints.MapBlazorHub();
                endpoints.MapControllerRoute(
              name: "core_pages",
              pattern: "core/view/{group}/{name}/{id?}",
              defaults: new { controller = "DynamicData", action = "pages" }
              );
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Home}/{action=Index}/{id?}");
                endpoints.MapControllerRoute(
                    name: "core",
                    pattern: "core/{type}/{action}/{id?}",
                    defaults: new { controller = "DynamicData", action = "index" }
                    );


                endpoints.MapControllerRoute(
                name: "core_file",
                pattern: "core/file/{id?}",
                defaults: new { controller = "DynamicData", action = "file" }
                );
                endpoints.MapRazorPages();

                endpoints.MapHub<CoreHub>("/hubs/core", (x) => {

                });
                endpoints.MapHub<ChatHub>("/hubs/chat");
                endpoints.MapHub<UserHub>("/hubs/user");
                endpoints.MapHub<SessionHub>("/hubs/session");
            });
            HostingApp.Configure(app, env);
        }
    }
}
