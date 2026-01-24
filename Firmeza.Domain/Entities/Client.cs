namespace Firmeza.Domain.Entities;

public class Client
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
}