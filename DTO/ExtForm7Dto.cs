using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.DTOs
{
    public class ExtForm7RequestDto
    {
        [Required(ErrorMessage = "Date is required")]
        [DataType(DataType.Date)]
        public DateTime Date { get; set; }
    }

    public class ExtForm7ResponseDto
    {
        public DateTime Date { get; set; }
        public DateTime DataDate { get; set; }
        public decimal InternalTransportMass { get; set; }
        public decimal InternalTransportTurnover { get; set; }
        public decimal TransitAdamovoRusMass { get; set; }
        public decimal TransitBrodyRusMass { get; set; }
        public decimal transitAdamovoRusTurnover { get; set; }
        public decimal transitBrodyRusTurnover { get; set; }
        public decimal TotalTransitRusMass { get; set; }
        public decimal TotalTransitOtherTurnover { get; set; }
        public decimal TotalMass { get; set; }
        public decimal TotalTurnover { get; set; }
        public string SourceTable { get; set; } = string.Empty;
        public DateTime RetrievedAt { get; set; }
    }
}