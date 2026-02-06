using System;
using wiin.Abstractions.Email;

namespace wiin.Infrastructure.Email;

public class GmailEmailProvider : IEmailProvider
{
    public string Provider => "Gmail";

    public void SendEmail(string to, string[] cc, string subject, string body)
    {
        // Gmail SMTP / API logic
    }
}
