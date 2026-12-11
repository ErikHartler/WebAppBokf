using System;
using System.Collections.Generic;
using System.Linq;
using EfLibrary.EFModels;

#nullable enable
namespace WebAppCRUD.ViewModels
{
    public class MomsperioderReportViewModel
    {
        public Momsperioder Period { get; set; } = null!;
        public List<MomsperioderAccountReportRow> Accounts { get; set; } = [];
        public decimal AttBetala =>
            Accounts.Single(account => account.Kontonummer == "2611").Summa?? 0 -
            Accounts.Single(account => account.Kontonummer == "2641").Summa?? 0 ;
    }

    public class MomsperioderAccountReportRow
    {
        public string Kontonummer { get; set; } = string.Empty;
        public string? Benamning { get; set; }
        public decimal? Summa { get; set; }
    }
}
