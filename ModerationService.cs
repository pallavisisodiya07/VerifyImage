using Amazon.Rekognition;
using Amazon.Rekognition.Model;
using Amazon.Comprehend;
using Amazon.Comprehend.Model;

namespace SmartModerator.Services;

public class ModerationService
{
    private readonly IAmazonRekognition _rekognitionClient;
    private readonly IAmazonComprehend _comprehendClient;

    public ModerationService(IAmazonRekognition rekognitionClient, IAmazonComprehend comprehendClient)
    {
        _rekognitionClient = rekognitionClient;
        _comprehendClient = comprehendClient;
    }

    public async Task<object> ScanContentAsync(IFormFile file, string comment)
    {
        using var memoryStream = new MemoryStream();
        await file.CopyToAsync(memoryStream);

        // 1. Image Moderation
        var imageRequest = new DetectModerationLabelsRequest
        {
            Image = new Image { Bytes = memoryStream }
        };
        var imageResponse = await _rekognitionClient.DetectModerationLabelsAsync(imageRequest);

        // 2. Text Sentiment
        var textRequest = new DetectSentimentRequest
        {
            Text = comment,
            LanguageCode = "en"
        };
        var textResponse = await _comprehendClient.DetectSentimentAsync(textRequest);

        return new
        {
            IsImageSafe = imageResponse.ModerationLabels.Count == 0,
            FlaggedLabels = imageResponse.ModerationLabels.Select(l => l.Name),
            TextSentiment = textResponse.Sentiment.Value,
            Timestamp = DateTime.UtcNow
        };
    }
}