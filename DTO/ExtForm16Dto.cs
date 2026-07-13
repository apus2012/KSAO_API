using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.DTOs
{
    public class ExtForm16RequestDto
    {
        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
    }

    public class ExtForm16ResponseDto
    {
        public DateTime Date { get; set; }
        public DateTime DataDate { get; set; }
        public decimal InternalTransportMass { get; set; }
        public decimal InternalTransportTurnover { get; set; }
        public decimal AverageMassPerDay { get; set; }
        public decimal AverageTurnoverPerDay { get; set; }
        public string SourceTable { get; set; } = string.Empty;
        public DateTime RetrievedAt { get; set; }
    }

    public class ExtForm16RangeResponseDto
    {
        public DateTime Date { get; set; }
        public decimal InternalTransportMass { get; set; }
        public decimal InternalTransportTurnover { get; set; }
        public decimal CumulativeMass { get; set; }
        public decimal CumulativeTurnover { get; set; }
        public decimal DailyGrowthMass { get; set; }
        public decimal DailyGrowthTurnover { get; set; }
    }
}