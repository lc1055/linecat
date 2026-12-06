using LineCat.Core;
using LineCat.Core.Dependency;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using MimeKit;
using MimeKit.Text;

namespace LineCat.Web
{
    public interface EmailService : IScopeDependency
    {
        Task SendMail(string title, string bodyText, Dictionary<string, string> receivers, string textFormat = "text");
    }

    public class EmailServiceImpl : EmailService
    {
        private readonly ILogger<EmailServiceImpl> _logger;
        private readonly IServiceProvider _service;

        public EmailServiceImpl(ILogger<EmailServiceImpl> logger, IServiceProvider service) {

            _logger = logger;
            _service = service;
        }


        public async Task SendMail(string title, string bodyText, Dictionary<string, string> receivers, string textFormat = "text")
        {
            if (string.IsNullOrWhiteSpace(bodyText))
            {
                _logger.LogWarning("邮件正文不能为空");
                return;
            }

            if(receivers == null || receivers.Count == 0)
            {
                _logger.LogWarning("邮件接收人不能为空");
                return;
            }
    
            var conf = _service.GetLineCatOptions()?.MailSender;
            if (conf == null)
            {
                _logger.LogWarning("未配置邮件发送参数");
                return;
            }

            if (string.IsNullOrWhiteSpace(conf.SmtpServer))
            {
                _logger.LogWarning("发送参数中缺少[SmtpServer]smtp服务器地址");
                return;
            }
            if (conf.SmtpPort == 0)
            {
                _logger.LogWarning("发送参数中缺少[SmtpPort]smtp服务器端口");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(conf.SenderEmailAddr))
            {
                _logger.LogWarning("发送参数中缺少[SenderEmailAddr]发送人邮箱地址");
                return;
            }
            if (string.IsNullOrWhiteSpace(conf.SenderName))
            {
                conf.SenderName = conf.SenderEmailAddr;
            }

            if (string.IsNullOrWhiteSpace(conf.SenderAccount))
            {
                _logger.LogWarning("发送参数中缺少[SenderAccount]邮箱系统账号");
                return;
            }
            if (string.IsNullOrWhiteSpace(conf.SenderPassword))
            {
                _logger.LogWarning("发送参数中缺少[SenderPassword]邮箱系统密码");
                return;
            }


            var messageToSend = new MimeMessage
            {
                Sender = new MailboxAddress(conf.SenderName, conf.SenderEmailAddr),
                Subject = title,
            };

            messageToSend.From.Add(new MailboxAddress(conf.SenderName, conf.SenderEmailAddr));
            if(textFormat == "html")
            {
                messageToSend.Body = new TextPart(TextFormat.Html) { Text = bodyText };
            }
            else
            {
                messageToSend.Body = new TextPart(TextFormat.Plain) { Text = bodyText };
            }

            foreach (var i in receivers)
            {
                messageToSend.To.Add(new MailboxAddress(i.Value, i.Key));
            }

            using (var smtp = new MailKit.Net.Smtp.SmtpClient())
            {
                smtp.MessageSent += (sender, args) => { };
                smtp.ServerCertificateValidationCallback = (s, c, h, e) => true;
                await smtp.ConnectAsync(conf.SmtpServer, conf.SmtpPort, SecureSocketOptions.Auto);
                await smtp.AuthenticateAsync(conf.SenderAccount, conf.SenderPassword);
                await smtp.SendAsync(messageToSend);
                await smtp.DisconnectAsync(true);
            }
        }
    }
}
