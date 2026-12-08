using System.Text.Json.Serialization;
using System.ComponentModel.DataAnnotations.Schema;

namespace PaaPinden.Models
{
    [NotMapped]
    public class RavelryYarn
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? Grams { get; set; }
        public double? Yardage { get; set; }
        public string? Texture { get; set; }

        [JsonPropertyName("yarn_company_name")]
        public string? CompanyName { get; set; }

        [JsonPropertyName("rating_average")]
        public double? RatingAverage { get; set; }

        [JsonPropertyName("machine_washable")]
        public bool? MachineWashable { get; set; }

        [JsonPropertyName("first_photo")]
        public RavelryPhoto? FirstPhoto { get; set; }

        [JsonPropertyName("yarn_weight")]
        public RavelryYarnWeight? YarnWeight { get; set; }
    }

    [NotMapped]
    public class RavelryPhoto
    {
        public int Id { get; set; }

        [JsonPropertyName("medium_url")]
        public string? ImageUrl { get; set; }

        [JsonPropertyName("square_url")]
        public string? SquareUrl { get; set; }

        [JsonPropertyName("thumbnail_url")]
        public string? ThumbnailUrl { get; set; }

        [JsonPropertyName("small_url")]
        public string? SmallUrl { get; set; }

        [JsonPropertyName("medium2_url")]
        public string? Medium2Url { get; set; }

        [JsonPropertyName("small2_url")]
        public string? Small2Url { get; set; }

        [JsonPropertyName("copyright_holder")]
        public string? CopyrightHolder { get; set; }
    }

    [NotMapped]
    public class RavelryYarnWeight
    {
        public string? Name { get; set; }
    }
}