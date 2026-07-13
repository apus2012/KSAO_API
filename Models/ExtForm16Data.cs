using System.ComponentModel.DataAnnotations;

namespace KSIA.FormService.Models
{
    public class ExtForm16Data
    {
        [Key]
        public DateTime Dt { get; set; }
        [Required]
        public decimal InternalTransportMass { get; set; }
        [Required]
        public decimal InternalTransportTurnover { get; set; }
        // Вычисляемые поля
        public decimal AverageMassPerDay => InternalTransportMass / 30; // Пример: среднее за месяц
        public decimal AverageTurnoverPerDay => InternalTransportTurnover / 30;
    }

    public class ExtForm16Response
    {
        public DateTime Date { get; set; }
        public ExtForm16Data Data { get; set; } = null!;
        public Form16Summary Summary { get; set; } = null!;
        public string SourceTable { get; set; } = "[KSAO].[dbo].[_get_12trub_p]";
    }

    public class Form16Summary
    {
        public decimal TotalMass { get; set; }
        public decimal TotalTurnover { get; set; }
        public decimal AverageDailyMass { get; set; }
        public decimal AverageDailyTurnover { get; set; }
    }
}