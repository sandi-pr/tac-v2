using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestPortal.Tests.General
{
    public class Login_Works 
    {
        public Login_Works()
        {
            
        }

        [Fact]
        public async Task Login_Check()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
            });
            var context = await browser.NewContextAsync();
            // Open new page
            await Login(context, browser);
        }

        async Task Login(IBrowserContext context, IBrowser browser)
        {
            var page = await context.NewPageAsync();
            // Go to https://servicedesk.risksolved.com/Identity/Account/Login?ReturnUrl=%2Fcore%2Fview%2Fuser%2Fhome
            await page.GotoAsync("https://servicedesk.risksolved.com/Identity/Account/Login?ReturnUrl=%2Fcore%2Fview%2Fuser%2Fhome");
            // Click input[name="Input\.Email"]
            await page.Locator("input[name=\"Input\\.Email\"]").ClickAsync();
            // Fill input[name="Input\.Email"]
            await page.Locator("input[name=\"Input\\.Email\"]").FillAsync("james.roche@moltenmouse.co.uk");
            // Click text=Next
            await page.Locator("text=Next").ClickAsync();
            // Assert.AreEqual("https://servicedesk.risksolved.com/Identity/Account/Login?ReturnUrl=%2Fcore%2Fview%2Fuser%2Fhome", page.Url);
            // Click input[name="Input\.Password"]
            await page.Locator("input[name=\"Input\\.Password\"]").ClickAsync();
            // Fill input[name="Input\.Password"]
            await page.Locator("input[name=\"Input\\.Password\"]").FillAsync("Oliver90!");
            // Click text=Login
            await page.Locator("text=Login").ClickAsync();
            // Assert.AreEqual("https://servicedesk.risksolved.com/core/view/user/home", page.Url);
            // Go to https://servicedesk.risksolved.com/core/view/user/home?mode=Kanban&page=0&pagesize=15&tab=0
            await page.GotoAsync("https://servicedesk.risksolved.com/core/view/user/home?mode=Kanban&page=0&pagesize=15&tab=0");
        }

        [Fact]
        public async Task Can_Edit_UserSettings_FirstName()
        {
            using var playwright = await Playwright.CreateAsync();
            await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false,
            });
            var context = await browser.NewContextAsync();
            await Login(context,browser);
            var page = await context.NewPageAsync();
            // Go to https://servicedesk.risksolved.com/core/view/user/settings?tab=1
            await page.GotoAsync("https://servicedesk.risksolved.com/core/view/user/settings?tab=1");
            await Task.Delay(3000);
            // Click input[type="text"] >> nth=0
            await page.Locator("input[type=\"text\"]").First.ClickAsync();
            // Fill input[type="text"] >> nth=0
            await page.Locator("input[type=\"text\"]").First.FillAsync("Test");
            // Click text=Save
                await page.Locator("text=Save").ClickAsync();
            await Task.Delay(3000);
            await page.GotoAsync("https://servicedesk.risksolved.com/core/view/user/settings?tab=1");
            await Task.Delay(3000);
            // Click input[type="text"] >> nth=0
            var midval = (await page.Locator("input[type=\"text\"]").First.InputValueAsync());
            await page.Locator("input[type=\"text\"]").First.ClickAsync();
            // Fill input[type="text"] >> nth=0
            await page.Locator("input[type=\"text\"]").First.FillAsync("James");
            // Click text=Save
            await page.Locator("text=Save").ClickAsync();
            await page.Locator("input[type=\"text\"]").First.ClickAsync();
            Assert.True(midval == "Test");
        }
    }
}
