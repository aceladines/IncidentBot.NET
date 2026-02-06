using System;
using wiin.Abstractions.Email;

namespace wiin.Infrastructure.Email;

public class OutlookEmailProvider : IEmailProvider
{
    public string Provider => "Outlook";

    public void SendEmail(string to, string[] cc, string subject, string body)
    {
        // Outlook SMTP / API logic
    }
}
