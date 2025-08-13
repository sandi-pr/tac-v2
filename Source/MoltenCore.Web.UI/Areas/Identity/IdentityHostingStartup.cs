using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MoltenCore.Data.SQL;
using MoltenCore.Web.UI.Services;

[assembly: HostingStartup(typeof(MoltenCore.Web.Areas.Identity.IdentityHostingStartup))]
namespace MoltenCore.Web.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
                services.AddSingleton<IEmailSender, EmailService>();
            });
        }
    }
}