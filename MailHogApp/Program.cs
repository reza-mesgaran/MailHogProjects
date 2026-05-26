using System.Net.Mail;

try
{
    // Set the SMTP client
    SmtpClient smtpClient = new SmtpClient("localhost", 1025);  // MailHog listens on port 1025 for SMTP

    // Create the email message

    MailAddress senderAddress = new MailAddress("sender@example.com");
    MailAddress recipientAddress = new MailAddress("recipient@example.com");

    MailMessage mailMessage = new MailMessage
    {
        From = senderAddress,    // type: MailAddress
        Subject = "Test Email from .NET Framework",
        Body = "This is a test email sent using MailHog SMTP server.",
        To = { recipientAddress }  // type: MailAddressCollection (collection of MailAddress)
    };

    // Send the email
    smtpClient.Send(mailMessage);
    Console.WriteLine(smtpClient.Host);
    Console.WriteLine(smtpClient.TargetName);
    Console.WriteLine(smtpClient.UseDefaultCredentials);
    Console.WriteLine(smtpClient.ClientCertificates);
    Console.WriteLine(smtpClient.Credentials);

    Console.WriteLine("Email sent successfully.");
}
catch (Exception ex)
{
    Console.WriteLine($"Failed to send email. Error: {ex.Message}");
}
