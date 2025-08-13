using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPortal.Tests.General
{
    public class CP3 
    {
        public CP3()
        {
            
        }

        [Fact]
        public async Task Login_Check()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true,
            });
            var context = await browser.NewContextAsync();
            // Open new page
            await Login(context, browser);
        }

        async Task Login(IBrowserContext context, IBrowser browser)
        {
            var page = await context.NewPageAsync();
            // Go to https://cp3-dev.risksolved.com/account/login
            await page.GotoAsync("https://cp3-dev.risksolved.com/account/login?org=QBEEO");
            // Click [placeholder="Username"]
            await page.Locator("[placeholder=\"Username\"]").ClickAsync();
            // Fill [placeholder="Username"]
            await page.Locator("[placeholder=\"Username\"]").FillAsync("gary.smart");
            // Press Tab
            await page.Locator("[placeholder=\"Username\"]").PressAsync("Tab");
            // Fill [placeholder="Password"]
            await page.Locator("[placeholder=\"Password\"]").FillAsync("Test!234");
            // Press Enter
            await page.RunAndWaitForNavigationAsync(async () =>
            {
                await page.Locator("[placeholder=\"Password\"]").PressAsync("Enter");
            });
        }

        [Fact]
        public async Task Check_Client()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = true,
            });
            var context = await browser.NewContextAsync();
            await Login(context,browser);
            var page = await context.NewPageAsync();

            // Go to https://cp3-dev.risksolved.com/
            await page.GotoAsync("https://cp3-dev.risksolved.com/");
            // Click text=Clients
            await page.Locator("text=Clients").ClickAsync();
            await Task.Delay(2500);
            // Assert.AreEqual("https://cp3-dev.risksolved.com/client/index", page.Url);
            // Click text=Risk Solved QBE EO Gary Smart Client 1 Customer Number ... City 1 County / State >> [placeholder="Search\.\."]
            await page.Locator("text=Risk Solved QBE EO Gary Smart Client 1 Customer Number ... City 1 County / State >> [placeholder=\"Search\\.\\.\"]").ClickAsync();
            // Fill text=Risk Solved QBE EO Gary Smart Client 1 Customer Number ... City 1 County / State >> [placeholder="Search\.\."]
            await page.Locator("text=Risk Solved QBE EO Gary Smart Client 1 Customer Number ... City 1 County / State >> [placeholder=\"Search\\.\\.\"]").FillAsync("heli");
            await Task.Delay(3500);
            // Click text=Hill Helicopters
            await page.Locator("text=Hill Helicopters").ClickAsync();
            // Click text=View Details
            await page.Locator("text=View Details").ClickAsync();
            // Assert.AreEqual("https://cp3-dev.risksolved.com/client/details/2d332e2a-064f-47d4-92dd-ae4501076516", page.Url);
            await Task.Delay(2500);
            // Click text=Contacts
            await page.Locator("text=Contacts").ClickAsync();
            await Task.Delay(2500);
            // Click text=Jason Hill
            await page.Locator("text=Jason Hill").ClickAsync();
            await Task.Delay(2500);
            // Click text=History
            await page.Locator("text=History").ClickAsync();
            await Task.Delay(2500);
            // Click text=Combined Risk Assessment support@risksolved.com.eml
            await page.Locator("text=Combined Risk Assessment support@risksolved.com.eml").ClickAsync();
            await Task.Delay(2500);
            // Click a[role="tab"]:has-text("Policies")
            await page.Locator("a[role=\"tab\"]:has-text(\"Policies\")").ClickAsync();
            await Task.Delay(2500);
            // Click text=QBE.238939932
            await page.Locator("text=QBE.238939932").ClickAsync();
            await Task.Delay(2500);
            // Click a[role="tab"]:has-text("Locations")
            await page.Locator("a[role=\"tab\"]:has-text(\"Locations\")").ClickAsync();
            await Task.Delay(2500);
            // Click text=Head Office >> nth=1
            await page.Locator("text=Head Office").Nth(1).ClickAsync();
            await Task.Delay(2500);
            // Click a[role="tab"]:has-text("Activities")
            await page.Locator("a[role=\"tab\"]:has-text(\"Activities\")").ClickAsync();
            await Task.Delay(2500);
            // Click text=Combined Assessment Assigned to Assigned to Admin Report Due Date 30/05/2022 SLA >> span
            await page.Locator("text=Combined Assessment Assigned to Assigned to Admin Report Due Date 30/05/2022 SLA >> span").ClickAsync();
            await Task.Delay(2500);
            // Click a[role="tab"]:has-text("Risk Improvements")
            await page.Locator("a[role=\"tab\"]:has-text(\"Risk Improvements\")").ClickAsync();
            await Task.Delay(2500);
            // Click span:has-text("Business Continuity Planning") >> nth=0
            await page.Locator("span:has-text(\"Business Continuity Planning\")").First.ClickAsync();
        }
    }
}
