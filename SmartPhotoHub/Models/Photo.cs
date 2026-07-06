namespace SmartPhotoHub.Models;

public class Photo
{
    public int Id { get; set; }

    public string UrlPath { get; set; } = string.Empty;

    public string Caption { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PhotoTag> Tags { get; set; } = new List<PhotoTag>();
}