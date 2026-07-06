using Azure;
using Azure.AI.Vision.ImageAnalysis;

namespace SmartPhotoHub.Services;

public class VisionService
{
    private readonly ImageAnalysisClient _client;

    public VisionService(IConfiguration config)
    {
        var endpoint = config["AzureVision:Endpoint"]
            ?? throw new InvalidOperationException("AzureVision:Endpoint не налаштовано.");
        var key = config["AzureVision:Key"]
            ?? throw new InvalidOperationException("AzureVision:Key не налаштовано.");

        _client = new ImageAnalysisClient(new Uri(endpoint), new AzureKeyCredential(key));
    }
    public async Task<(string Caption, IReadOnlyList<string> Tags)> AnalyzeAsync(Stream imageStream)
    {
        var result = await _client.AnalyzeAsync(
            BinaryData.FromStream(imageStream),
            VisualFeatures.Caption | VisualFeatures.Tags,
            new ImageAnalysisOptions { GenderNeutralCaption = true }
        );

        var caption = result.Value.Caption?.Text ?? string.Empty;

        var tags = result.Value.Tags?.Values
            .Where(t => t.Confidence >= 0.5)
            .Select(t => t.Name.ToLowerInvariant())
            .ToList() ?? new List<string>();

        return (caption, tags);
    }
}