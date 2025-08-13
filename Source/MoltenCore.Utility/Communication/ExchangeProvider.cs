using Microsoft.Exchange.WebServices.Data;
using MailKit.Net.Smtp;
using MimeKit;
using MoltenCore.Data.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace MoltenCore.Utility.Communication
{
    public  class ExchangeProvider : IEmailProvider
    {
        ExchangeService ExchangeService;
        public ExchangeProvider(string username, string password, string url = "https://outlook.office365.com/EWS/Exchange.asmx")
        {
            Username = username;
            Password = password;
            Url = url;

            try
            {
                ExchangeService = new ExchangeService
                {
                    Credentials = new WebCredentials(Username, Password)
                };
                ExchangeService.Url = new Uri(Url);
            }
            catch (Exception e)
            {
                throw new Exception("Failed to init service - " + e.Message);
            }
        }

        private string Url { get; }
        private string Username { get; }
        private string Password { get;  }

        public async Task<MailSender.SendMailResult> SendMail(string to, string subject, string message)
        {
            return await SendMail(new List<string>() { to }, subject, message);
        }

        public async Task<MailSender.SendMailResult> SendMail(List<string> tos, string subject, string message)
        {
            try
            {
                EmailMessage email = new EmailMessage(ExchangeService);
                foreach(var to in tos)
                {
                    email.ToRecipients.Add(to);
                }
                email.Subject = subject;
                email.Body = new MessageBody(BodyType.HTML, message);
                email.Send();
                return new MailSender.SendMailResult()
                {
                    Success = true,
                    Message = new MailSender.MailMessage()
                    {
                        Message = message,
                        Subject = subject,
                        To = tos,

                    }
                };
            }
            catch (Exception e)
            {
                return new MailSender.SendMailResult() { Error = e, Success = false };
            }
        }

        public async Task<MailSender.SendMailResult> SendMailWithAttatchments(string to, string subject, string message, List<MailAttachment> files)
        {
            return await SendMailWithAttatchments(new List<string>() { to }, subject, message, files);
        }
        public async Task<MailSender.SendMailResult> SendMailWithAttatchments(List<string> tos, string subject, string message, List<MailAttachment> files)
        {
            try
            {
                EmailMessage email = new EmailMessage(ExchangeService);
                foreach (var to in tos)
                {
                    email.ToRecipients.Add(to);
                }
                foreach(var file in files)
                {
                    email.Attachments.AddFileAttachment(file.Filename, file.File);
                }
                email.Subject = subject;
                email.Body = new MessageBody(BodyType.HTML, message);
                email.Send();
                return new MailSender.SendMailResult()
                {
                    Success = true,
                    Message = new MailSender.MailMessage()
                    {
                        Message = message,
                        Subject = subject,
                        To = tos,

                    }
                };
            }
            catch (Exception e)
            {
                return new MailSender.SendMailResult() { Error = e, Success = false };
            }
        }
    }
}
