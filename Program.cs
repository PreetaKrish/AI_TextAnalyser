using Azure;
using Azure.AI.TextAnalytics;
using Azure.Identity;
using System.Net;
using Azure.AI.Vision.ImageAnalysis;


Console.WriteLine("Hello, Azure AI services!");

// 1. Text Analytics (Sentiment Analysis)
var ta_Endpoint = new Uri("https://textanalyzer-preeth01.cognitiveservices.azure.com/");

//var textClient = new TextAnalyticsClient(textEndpoint, new DefaultAzureCredential());


// Use either Key1 or Key2 from the portal
        var apiKey = new AzureKeyCredential("mykey");

var ta_client = new TextAnalyticsClient(ta_Endpoint, apiKey);

//This comes from UI
//string input = "The product quality is excellent!Colour could be changed bright.";
string input = "The product quality is poor!Colour could be changed bright.";

//Overall predicted sentiment and confidence scores for the document.
//It also includes per-sentence sentiment prediction.
DocumentSentiment sentiment = ta_client.AnalyzeSentiment(input);

Console.WriteLine($"Overall Sentiment: {sentiment.Sentiment}");

Console.WriteLine($"Positive: {sentiment.ConfidenceScores.Positive:0.00}");
Console.WriteLine($"Neutral: {sentiment.ConfidenceScores.Neutral:0.00}");
Console.WriteLine($"Negative: {sentiment.ConfidenceScores.Negative:0.00}");

Console.WriteLine("\nSentence-level analysis:");
foreach (var sentence in sentiment.Sentences)
{
    Console.WriteLine($"Text: {sentence.Text}");
    Console.WriteLine($"Sentiment: {sentence.Sentiment}");
    Console.WriteLine($"Scores → Pos:{sentence.ConfidenceScores.Positive:0.00}, Neu:{sentence.ConfidenceScores.Neutral:0.00}, Neg:{sentence.ConfidenceScores.Negative:0.00}");
    Console.WriteLine();
}