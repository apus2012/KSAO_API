using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace KSIA.FormService.Models
{
    public class ExtForm22Data
    {
        [Key]
        public int CurrId { get; set; }

        [Required]
        [JsonPropertyName("curr_dt")]
        public DateTime CurrDt { get; set; }

        [Required]
        [MaxLength(50)]
        [JsonPropertyName("curr_year")]
        public string CurrYear { get; set; }

        [Required]
        [MaxLength(50)]
        [JsonPropertyName("curr_month")]
        public string CurrMonth { get; set; }

        [Required]
        [MaxLength(50)]
        [JsonPropertyName("groupcode")]
        public string GroupCode { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        [JsonPropertyName("curr_c1")]
        public string? CurrC1 { get; set; }

        [Required]
        [JsonPropertyName("curr_c2")]
        public string? CurrC2 { get; set; }

        [Required]
        [JsonPropertyName("curr_c3")]
        public string? CurrC3 { get; set; }

        [Required]
        [JsonPropertyName("curr_c4")]
        public string? CurrC4 { get; set; }

        [Required]
        [JsonPropertyName("curr_c5")]
        public string? CurrC5 { get; set; }

        [Required]
        [JsonPropertyName("prev_c1")]
        public string? PrevC1 { get; set; }

        [Required]
        [JsonPropertyName("prev_c2")]
        public string? PrevC2 { get; set; }

        [Required]
        [JsonPropertyName("prev_c3")]
        public string? PrevC3 { get; set; }

        [Required]
        [JsonPropertyName("prev_c4")]
        public string? PrevC4 { get; set; }

        [Required]
        [JsonPropertyName("prev_c5")]
        public string? PrevC5 { get; set; }
    }
}