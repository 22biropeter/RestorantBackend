using IdentityTest.Models.Identity;
using Microsoft.AspNetCore.Identity;

public class NoOpEmailSender : IEmailSender<User>
{
    public Task SendConfirmationLinkAsync(User user, string email, string confirmationLink)
    {
        // Identity HTML-encodes '&' as '&amp;'. Decode it so the copied URL has valid query parameters.
        Console.WriteLine(System.Net.WebUtility.HtmlDecode(confirmationLink));
        return Task.CompletedTask;
    }

    public Task SendPasswordResetLinkAsync(User user, string email, string resetLink)
    {
        Console.WriteLine(resetLink);
        return Task.CompletedTask;
    }

    public Task SendPasswordResetCodeAsync(User user, string email, string resetCode)
    {
        Console.WriteLine(System.Net.WebUtility.HtmlDecode(resetCode));
        return Task.CompletedTask;
    }
}
