namespace Firmeza.Application.DTOs;

public class ClientDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = null!;
    public string Email { get; set; } = null!;
}