namespace Email.Abstractions;

/// <summary>
/// A file attached to an <see cref="EmailMessage"/>.
/// </summary>
public sealed record EmailAttachment
{
  /// <summary>
  /// The file name shown to the recipient, e.g. <c>invoice-2026-12.pdf</c>.
  /// </summary>
  public required string FileName { get; init; }

  /// <summary>
  /// The MIME content type, e.g. <c>application/pdf</c>.
  /// </summary>
  public required string ContentType { get; init; }

  /// <summary>
  /// The raw file bytes.
  /// </summary>
  public required byte[] Content { get; init; }
}
