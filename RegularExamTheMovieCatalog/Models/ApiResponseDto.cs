using System.Text.Json.Serialization;
namespace RegularExamTheMovieCatalog.Models;
public class ApiResponseDto
{
    
    [JsonPropertyName("msg")]
    public string Msg { get; set; }

    [JsonPropertyName("movie")]
    public MovieDto Movie { get; set; }
    
}