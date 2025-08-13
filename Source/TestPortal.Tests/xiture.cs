/*using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;
using MoltenCore.Data.SQL;
using MoltenCore.TestPortal;
using MoltenCore.TestPortal.Data;
using MoltenCore.Web.Portal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPortal.Tests
{
    public class WebApplicationFactoryFixture : WebApplicationFactory<Program>
    {
        public WebApplicationFactoryFixture()
        {
        }
       
        protected override IHostBuilder? CreateHostBuilder()
        {
            return CorePortal<DB>.CreateHostBuilder(new string[] { }, typeof(MoltenCoreStartup));
        }
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseUrls("https://localhost:7290");
        }

        protected override IHost CreateHost(IHostBuilder builder)
        {
            BaseDB.InitialAssembly = typeof(Program).Assembly;
            // need to create a plain host that we can return.
            //var dummyHost = builder.Build();

            // configure and start the actual host.
           // builder.ConfigureWebHost(webHostBuilder => webHostBuilder.UseKestrel());

            var host = builder.Build();
            host.Start();
            return host;
            //return dummyHost;
        }
    }
}
*/