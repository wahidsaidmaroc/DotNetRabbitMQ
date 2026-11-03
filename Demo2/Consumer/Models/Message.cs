namespace Demo1.Models;

public sealed class Message
{
    public Utilisateur Utilisateur { get; set; } = new();
    public string Contenu { get; set; } = string.Empty;
    public DateTimeOffset DateEnvoi { get; set; } = DateTimeOffset.Now;
}
