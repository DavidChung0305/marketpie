using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using prjMarketPie.Services.Exceptions;
using System.Net.Sockets;

namespace prjMarketPie.Services
{
    public class CEmailService
    {
        private readonly IConfiguration _configuration;

        public CEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // 共用寄信方法
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {   // 讀取 User Secrets 中的 Gmail 設定
            string host = _configuration["EmailSettings:SmtpHost"] ?? "";
            int port = _configuration.GetValue<int>("EmailSettings:SmtpPort");
            string senderEmail = _configuration["EmailSettings:SenderEmail"] ?? "";
            string appPassword = _configuration["EmailSettings:AppPassword"] ?? "";

            if (string.IsNullOrWhiteSpace(host) ||
                port <= 0 || port > 65535 ||
                string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(appPassword))
            {
                throw new CEmailSendException("SMTP 寄信設定不完整");
            }

            // 建立 Email
            var message = new MimeMessage();

            message.From.Add(MailboxAddress.Parse(senderEmail));
            message.To.Add(MailboxAddress.Parse(toEmail));
            message.Subject = subject;

            message.Body = new BodyBuilder
            {
                HtmlBody = body
            }.ToMessageBody();

            // 透過 Gmail SMTP 寄信
            try
            {
                using var client = new SmtpClient();

                await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);

                await client.AuthenticateAsync(senderEmail, appPassword);

                await client.SendAsync(message);

                await client.DisconnectAsync(true);
            }
            catch (SmtpCommandException ex)
            {
                throw new CEmailSendException("SMTP 伺服器拒絕寄送信件", ex);
            }
            catch (SmtpProtocolException ex)
            {
                throw new CEmailSendException("SMTP 通訊發生錯誤", ex);
            }
            catch (MailKit.Security.AuthenticationException ex)
            {
                throw new CEmailSendException("SMTP 身分驗證失敗", ex);
            }
            catch (System.Security.Authentication.AuthenticationException ex)
            {
                throw new CEmailSendException("SMTP TLS 安全驗證失敗", ex);
            }
            catch (SocketException ex)
            {
                throw new CEmailSendException("無法連線至 SMTP 伺服器", ex);
            }
            catch (TimeoutException ex)
            {
                throw new CEmailSendException("SMTP 連線逾時", ex);
            }
            catch (System.IO.IOException ex)
            {
                throw new CEmailSendException("SMTP 網路通訊失敗", ex);
            }
        }
    }
}