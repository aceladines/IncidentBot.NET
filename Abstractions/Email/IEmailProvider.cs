using System;

namespace wiin.Abstractions.Email;

public interface IEmailProvider
{
    string Provider { get; }
    void SendEmail(string to, string[] cc, string subject, string body);
}
