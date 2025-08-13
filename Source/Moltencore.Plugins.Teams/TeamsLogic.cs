using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Plugins.Teams
{
    public  class TeamsLogic
    {
        public TeamsLogic()
        {

        }
        public async Task<SendActionableCardResult> SendActionableCard(string hookUrl, string title, string message, string button = null, string buttonUrl = null)
        {
            var card = new ActionableCard() { 
                 context = "https://schema.org/extensions",
                 type = "MessageCard",
                 themeColor = "0072C6",
                 title = title,
                 text = message,
            };
            if(button != null && buttonUrl != null)
            {
                card.potentialAction = new ActionableCard.Potentialaction[] {
                    new ActionableCard.Potentialaction(){ type = "OpenUri", name = button, targets = new ActionableCard.Target[]{ new ActionableCard.Target() { os = "default", uri = buttonUrl } } }
                };
            }
            return await SendActionableCard(hookUrl, card);
        }

        public async Task<SendActionableCardResult> SendActionableCard(string hookUrl, ActionableCard card)
        {
            try
            {
                var client = new HttpClient();
                var json = JsonConvert.SerializeObject(card);
                var response = await client.PostAsync(hookUrl, new StringContent(json, Encoding.UTF8, "application/json"));
                if(response.IsSuccessStatusCode)
                {
                    return new SendActionableCardResult() { Success = true};
                }
                return new SendActionableCardResult() { Response = response };
            }
            catch(Exception ex)
            {
                return new SendActionableCardResult() { Success = true, Error = ex };
            }
        }
    }
}
