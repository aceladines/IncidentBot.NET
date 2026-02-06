using System;

namespace wiin.Abstractions.Notifications;

public interface INotificationSender
{
    string Channel { get; }
    void Send(string title, string message);
}
