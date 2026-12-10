using System;

namespace WebAppCRUD.ViewModels
{
    public class MomsperioderReportViewModel
    {
        public int PeriodId { get; set; }
        public DateTime Startdatum { get; set; }
        public DateTime Slutdatum { get; set; }
        public string Kontonummer { get; set; } = string.Empty;
        public string? Benamning { get; set; }
        public decimal NettoBelopp { get; set; }
    }
}
