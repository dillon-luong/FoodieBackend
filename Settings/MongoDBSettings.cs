using System.ComponentModel.DataAnnotations;

public class MongoDBSettings
{
    [Required]
    public string ConnectionString { get; set; } = null!;
    [Required]
    public string DatabaseName { get; set; } = null!;
}