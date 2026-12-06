
namespace LineCat.Core.Options
{
    public class MailSenderOptions
    {
        public string SmtpServer { get; set; }
        public int SmtpPort { get; set; }

        /// <summary>
        /// 发送人的名称
        /// </summary>
        public string SenderName { get; set; }
        /// <summary>
        /// 发送人的邮箱地址，可能与邮箱系统账号不同
        /// </summary>
        public string SenderEmailAddr { get; set; }
        /// <summary>
        /// 邮箱系统的账号，可能与邮箱地址不同
        /// </summary>
        public string SenderAccount { get; set; }
        /// <summary>
        /// 邮箱系统的登录密码
        /// </summary>
        public string SenderPassword { get; set; }

    }
}
