using Jobooki.Domain.Common;

namespace Jobooki.Domain.Entities;

public class RefreshToken : BaseEntity
{
    public string Token { get; set; } = null!;
    public DateTime ExpiresAt { get; set; }
    public bool IsRevoked { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;

    public override void Validate()
    {
        if (string.IsNullOrWhiteSpace(Token))
            throw new ArgumentException("Token is required.");

        if (UserId == Guid.Empty)
            throw new ArgumentException("UserId is required.");

        if (ExpiresAt <= DateTime.UtcNow)
            throw new ArgumentException("Expiration date is invalid.");
    }
}