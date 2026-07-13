using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.Models
{
    public class ExtForm7Data
    {
        [Key]
        public DateTime Dt { get; set; }

        [Required]
        public decimal InternalTransportMass { get; set; }

        [Required]
        public decimal InternalTransportTurnover { get; set; }

        [Required]
        public decimal TransitAdamovoRusMass { get; set; }

        [Required]
        public decimal TransitBrodyRusMass { get; set; }

        [Required]
        public decimal transitAdamovoRusTurnover { get; set; }

        [Required]
        public decimal transitBrodyRusTurnover { get; set; }

        // Вычисляемые поля
        public decimal TotalTransitRusMass => TransitAdamovoRusMass + TransitBrodyRusMass;
        public decimal TotalTransitOtherTurnover => transitAdamovoRusTurnover + transitBrodyRusTurnover;
        public decimal TotalMass => InternalTransportMass + TransitAdamovoRusMass + TransitBrodyRusMass;
        public decimal TotalTurnover => InternalTransportTurnover + transitAdamovoRusTurnover + transitBrodyRusTurnover;
    }

    public class ExtForm7Response
    {
        public DateTime Date { get; set; }
        public ExtForm7Data Data { get; set; } = null!;
        public Summary Summary { get; set; } = null!;
        public string SourceTable { get; set; } = "[KSAO].[dbo].[_get_12trub_n]";
    }

    public class Summary
    {
        public decimal TotalMass { get; set; }
        public decimal TotalTurnover { get; set; }
        public decimal TotalTransitRusMass { get; set; }
        public decimal TotalTransitOtherTurnover { get; set; }
    }
}