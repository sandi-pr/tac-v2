using MailKit.Net.Smtp;
using MimeKit;
using MoltenCore.Data.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace MoltenCore.Utility.Communication
{
    public  class SMTPProvider : IEmailProvider
    {
        public SMTPProvider(string server, int port, string username, string password, string senderaddress, string sendername, bool ssl)
        {
            Server = server;
            Port = port;
            Username = username;
            Password = password;
            Sender = senderaddress;
            SenderName = sendername;
            SSL = ssl;
        }
        public string Sender { get;  }
        public string SenderName { get; }
        private string Server { get; }
        private string Username { get;  }
        private string Password { get;  }
        private bool SSL { get;  }
        private int Port { get;  }

        public async Task<MailSender.SendMailResult> SendMail(string to, string subject, string message)
        {
            return await SendMail(new List<string>() { to }, subject, message);
        }

        public async Task<MailSender.SendMailResult> SendMail(List<string> to, string subject, string message)
        {
            try
            {
                var mimeMessage = new MimeMessage();

                mimeMessage.From.Add(new MailboxAddress(SenderName, Sender));

                foreach (var addr in to)
                {
                    mimeMessage.To.Add(new MailboxAddress(addr));
                }


                mimeMessage.Subject = subject;

                mimeMessage.Body = new TextPart("html")
                {
                    Text = message
                };
                using (var client = new SmtpClient())
                {
                    // For demo-purposes, accept all SSL certificates (in case the server supports STARTTLS)
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                    await client.ConnectAsync(Server, Port, SSL);

                    // Note: only needed if the SMTP server requires authentication
                    await client.AuthenticateAsync(Username, Password);

                    await client.SendAsync(mimeMessage);

                    await client.DisconnectAsync(true);
                    return new MailSender.SendMailResult()
                    {
                        Success = true,
                        Message = new MailSender.MailMessage()
                        {
                            Message = message,
                            Subject = subject,
                            To = to,

                        }
                    };
                }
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
        public async Task<MailSender.SendMailResult> SendMailWithAttatchments(List<string> to, string subject, string message, List<MailAttachment> files)
        {
            try
            {
                var mimeMessage = new MimeMessage();

                mimeMessage.From.Add(new MailboxAddress(SenderName, Sender));

                foreach (var addr in to)
                {
                    mimeMessage.To.Add(new MailboxAddress(addr));
                }


                mimeMessage.Subject = subject;

                var builder = new BodyBuilder();
                builder.HtmlBody = message;

                foreach (var attachment in files)
                {
                    if (attachment.File.Length > 0)
                    {
                        string fileName = Path.GetFileName(attachment.Filename);
                        builder.Attachments.Add(fileName, attachment.File);
                    }
                }
                mimeMessage.Body = builder.ToMessageBody();

                using (var client = new SmtpClient())
                {
                    // For demo-purposes, accept all SSL certificates (in case the server supports STARTTLS)
                    client.ServerCertificateValidationCallback = (s, c, h, e) => true;

                    await client.ConnectAsync(Server, Port, SSL);

                    // Note: only needed if the SMTP server requires authentication
                    await client.AuthenticateAsync(Username, Password);

                    await client.SendAsync(mimeMessage);

                    await client.DisconnectAsync(true);
                    return new MailSender.SendMailResult()
                    {
                        Success = true,
                        Message = new MailSender.MailMessage()
                        {
                            Message = message,
                            Subject = subject,
                            To = to,

                        }
                    };
                }
            }
            catch (Exception e)
            {
                return new MailSender.SendMailResult() { Error = e, Success = false };
            }
        }
    }
}
