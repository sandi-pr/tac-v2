using System;
using System.Collections.Generic;
using System.Text;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace MoltenCore.Utility.Communication
{
    public class SMSProvider
    {
        public string TwilioSId { get; set; }
        public string TwilioToken { get; set; }
        public string FromNumber { get; set; }
        public SMSProvider(string sid, string token, string number)
        {
            TwilioSId = sid;
            TwilioToken = token;
            FromNumber = number;
        }

        public class SendResult
        {
            public bool Success { get; set; }
            public Exception Error { get; internal set; }
        }

        public SendResult Send(string message, string number)
        {
            TwilioClient.Init(TwilioSId, TwilioToken);
            try
            {
                var msg = MessageResource.Create(
                    body: message,
                    from: new Twilio.Types.PhoneNumber("+44 7380 319034"),
                    to: new Twilio.Types.PhoneNumber(number)
                );

                return new SendResult()
                {
                    Success = true
                };
            }
            catch (Exception e)
            {
                return new SendResult() { Error = e };

            };
        }
    }
}
