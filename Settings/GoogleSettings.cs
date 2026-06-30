using System.ComponentModel.DataAnnotations;

public class GoogleSettings
{
    [Required]
    public string ApiKey { get; set; } = null!;
}