using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.DTOs
{
    public class ExtForm22RequestDto
    {
        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
    }

    public class ExtForm22ResponseDto
    {
        public DateTime RequestedDate { get; set; }
        public List<ExtForm22RecordDto> Records { get; set; } = new();
        public string SourceTable { get; set; } = string.Empty;
        public DateTime RetrievedAt { get; set; }
        public int RecordCount { get; set; }
    }

    public class ExtForm22RecordDto
    {
        public int CurrId { get; set; }
        public DateTime CurrDt { get; set; }
        public string CurrYear { get; set; } = string.Empty;
        public string CurrMonth { get; set; } = string.Empty;
        public string GroupCode { get; set; } = string.Empty;
        public string CurrC1 { get; set; } = string.Empty;
        public string CurrC2 { get; set; } = string.Empty;
        public string CurrC3 { get; set; } = string.Empty;
        public string CurrC4 { get; set; } = string.Empty;
        public string CurrC5 { get; set; } = string.Empty;
        public string PrevC1 { get; set; } = string.Empty;
        public string PrevC2 { get; set; } = string.Empty;
        public string PrevC3 { get; set; } = string.Empty;
        public string PrevC4 { get; set; } = string.Empty;
        public string PrevC5 { get; set; } = string.Empty;
    }

    public class ExtForm22DatesResponseDto
    {
        public List<DateTime> Dates { get; set; } = new();
        public DateTime RetrievedAt { get; set; }
        public int Count { get; set; }
        public string SourceTable { get; set; } = string.Empty;
    }

    public class ExtForm22HealthResponseDto
    {
        public bool TableExists { get; set; }
        public string TableName { get; set; } = string.Empty;
        public DateTime CheckedAt { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}