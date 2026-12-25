namespace Email.Abstractions.Tests;

public sealed class EmailMessageAttachmentTests
{
  [Fact]
  public void Attachments_WhenNotSet_IsNull()
  {
    var message = new EmailMessage
    {
      To = new EmailRecipient { Address = "buyer@example.com" },
      FromAddress = "billing@example.com",
      Subject = "Your invoice",
    };

    var attachments = message.Attachments;

    attachments.Should().BeNull();
  }

  [Fact]
  public void Attachments_WithOneFile_KeepsFileNameContentTypeAndBytes()
  {
    var bytes = new byte[] { 0x25, 0x50, 0x44, 0x46 };
    var message = new EmailMessage
    {
      To = new EmailRecipient { Address = "buyer@example.com" },
      FromAddress = "billing@example.com",
      Subject = "Your invoice",
      Attachments = [new EmailAttachment { FileName = "invoice-2026-12.pdf", ContentType = "application/pdf", Content = bytes }],
    };

    var attachment = message.Attachments.Single();

    attachment.FileName.Should().Be("invoice-2026-12.pdf");
    attachment.ContentType.Should().Be("application/pdf");
    attachment.Content.Should().Equal(0x25, 0x50, 0x44, 0x46);
  }
}
