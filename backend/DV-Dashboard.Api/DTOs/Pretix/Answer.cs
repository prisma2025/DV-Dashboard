using System.Text.Json.Serialization;

namespace DvDashboard.Api.DTOs.Pretix;

public class Answer
{
    [JsonPropertyName("question")]
    public int Question { get; set; }

    [JsonPropertyName("question_identifier")]
    public string QuestionIdentifier { get; set; }

    [JsonPropertyName("answer")]
    public string AnswerText { get; set; }

    [JsonPropertyName("option_identifiers")]
    public List<string> OptionIdentifiers { get; set; }

    [JsonPropertyName("options")]
    public List<int> Options { get; set; }
}
