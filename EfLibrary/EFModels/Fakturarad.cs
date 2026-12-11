using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Fakturanummer), nameof(Radnummer), IsUnique = true)]
    public partial class Fakturarad
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Fakturanummer")]
        public int? Fakturanummer { get; set; }
        [Display(Name = "Radnummer")]
        public int? Radnummer { get; set; }
        [Display(Name = "Produkt/tjänst")]
        [MaxLength(50)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(50)")] public string ProduktTjanst { get; set; }
        [Display(Name = "Enhetspris")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal Enhetspris { get; set; }
        [Display(Name = "Enhet")]
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string Enhet { get; set; }
        [Display(Name = "Summa kr")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal SummaKr { get; set; }
        [Display(Name = "Antal")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public double Antal { get; set; }

        public virtual Enhet EnhetNavigation { get; set; }
#nullable enable
        public virtual Faktura? FakturanummerNavigation { get; set; }
#nullable restore
    }
}
