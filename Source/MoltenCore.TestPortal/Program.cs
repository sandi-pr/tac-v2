using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using MoltenCore.Plugins.Xero;
using MoltenCore.TestPortal;
using MoltenCore.TestPortal.Data;
using MoltenCore.Web.Portal;
using MoltenCore.Web.UI;
using MoltenCore.Web.UI.Components.RefData;
using System.Threading.Tasks;

namespace MoltenCore.TestPortal
{
    public class Program
    {

        public static async Task Main(string[] args)
        {
        
            CoreUI.UserViews.RegisterTab(CoreUI.UserViews.UserActionLocations.Home, new MoltenCore.Web.UI.ViewContext.DetailsViewTab("Boards", WebIcon.Duotone.Columns, (com) =>
            {
                return new MoltenCore.Web.UI.ViewContext.DetailsBlazorTabView(typeof(EntityManagerComponent));
            }), (session) => { return true; });

            BaseDB.InitialAssembly = typeof(Program).Assembly;
            CorePortal<DB>.CreateHostBuilder(args, typeof(MoltenCoreStartup)).Build().Run();
        }
    }

    public class MoltenCoreStartup
    {
        public MoltenCoreStartup(IConfiguration configuration)
        {
            PluginBase.RegisterPlugin(typeof(XeroPlugin));
            XeroSystemSettings.DefaultSettings.CallbackUrl = "https://localhost:5001/xero/loginreturn";
            XeroSystemSettings.DefaultSettings.AppName = "Trivaeo Test";
            XeroSystemSettings.DefaultSettings.ClientId = "FD224E0D53704990A28281E3C306A193";
            XeroSystemSettings.DefaultSettings.ClientSecret = "ywAL0n5H7jm5zee3pKA5JdlqRWdKc4j5ZGHnCIKVTjhVOMnS";
            XeroSystemSettings.DefaultSettings.Scope = "offline_access accounting.contacts accounting.attachments accounting.transactions accounting.settings.read openid profile email";
            XeroSystemSettings.DefaultSettings.State = "";
            Configuration = configuration;
            Core = new CorePortal<DB>(configuration);
            
        }

        public IConfiguration Configuration { get; }
        public CorePortal<DB> Core { get; }

        public void ConfigureServices(IServiceCollection services)
        {
            Core.ConfigureServices(services);
        }

        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            Core.Configure(app, env);
        }
    }
}
