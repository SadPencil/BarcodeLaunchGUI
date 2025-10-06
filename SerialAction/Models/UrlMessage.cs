using CommunityToolkit.Mvvm.Messaging.Messages;

namespace SerialAction.Models;

public class UrlMessage : ValueChangedMessage<string> {
    public UrlMessage(string url) : base(url) { }
}
