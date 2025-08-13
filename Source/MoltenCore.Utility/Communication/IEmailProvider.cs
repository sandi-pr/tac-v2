using MoltenCore.Data.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Utility.Communication
{
    public  interface IEmailProvider
    {
        Task<MailSender.SendMailResult> SendMail(string to, string subject, string message);
        Task<MailSender.SendMailResult> SendMail(List<string> to, string subject, string message);
        Task<MailSender.SendMailResult> SendMailWithAttatchments(string to, string subject, string message, List<MailAttachment> files);
        Task<MailSender.SendMailResult> SendMailWithAttatchments(List<string> to, string subject, string message, List<MailAttachment> files);
    }
}
