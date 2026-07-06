namespace SmartPhotoHub.Models;

public class PhotoTag
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int PhotoId { get; set; }
    public Photo Photo { get; set; } = null!;
}