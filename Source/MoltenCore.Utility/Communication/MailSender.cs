using MailKit.Net.Smtp;
using MimeKit;
using MoltenCore.Data.DTO;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace MoltenCore.Utility.Communication
{
    public class MailSender
    {
        public class SendMailResult
        {
            public MailMessage Message { get; set; }
            public bool Success { get; set; }
            public Exception Error { get; set; }
        }

        public class MailMessage
        {
            public List<string> To { get; set; }
            public string Subject { get; set; }
            public string Message { get; set; }
        }

        IEmailProvider Provider { get; set; }

        public MailSender(IEmailProvider providerType)
        {
            Provider = providerType;
        }

        public async Task<SendMailResult> SendMail(string to, string subject, string message)
        {
            return await Provider.SendMail(to, subject, message);
        }
        public async Task<SendMailResult> SendMail(List<string> to, string subject, string message)
        {
            return await Provider.SendMail(to, subject, message);
        }
        public async Task<SendMailResult> SendMailWithAttatchments(string to, string subject, string message, List<MailAttachment> files)
        {
            return await Provider.SendMailWithAttatchments(to, subject, message, files);
        }
        public async Task<SendMailResult> SendMailWithAttatchments(List<string> to, string subject, string message, List<MailAttachment> files)
        {
            return await Provider.SendMailWithAttatchments(to,subject,message,files);
        }

        public static string GetContentType(string path)
        {
            string contentType;
            string fileExtension = Path.GetExtension(path);
            switch (fileExtension.ToLower())
            {
                case ".doc":
                    contentType = @"application/msword";
                    break;
                case ".docx":
                    contentType = @"application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                    break;
                case ".xla":
                case ".xlc":
                case ".xlm":
                case ".xls":
                case ".xlt":
                case ".xlw":
                    contentType = @"application/vnd.ms-excel";
                    break;
                case ".xlsx":
                    contentType = @"application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    break;
                case ".pdf":
                    contentType = @"application/pdf";
                    break;
                case ".jpeg":
                case ".jpg":
                    contentType = @"image/jpeg";
                    break;
                case ".png":
                    contentType = @"image/png";
                    break;
                default:
                    contentType = @"application/octet-stream";
                    break;
            }
            return contentType;
        }

    }
}
