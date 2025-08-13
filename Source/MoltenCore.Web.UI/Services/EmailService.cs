using Microsoft.AspNetCore.Identity.UI.Services;
using MoltenCore.Data;
using MoltenCore.Logic;
using MoltenCore.Utility.Communication;
using MoltenCore.Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.Services
{
    public class EmailService : IEmailSender
    {
        public async Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            var client = EmailLogic.MailSender(null, null);
            var result = await client.SendMail(email, subject, htmlMessage);
        }
    }
}
