using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Verifikation), nameof(Radnummer), IsUnique = true)]
    public partial class Transaktion
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Verifikation")]
        public int? Verifikation { get; set; }
        [Display(Name = "Radnummer")]
        public int Radnummer { get; set; }
        [Display(Name = "Debet kr")]

        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string Konto { get; set; }
        [Display(Name = "Kostnadsbärare")]

#nullable enable
        public decimal? DebetKr { get; set; }
        [Display(Name = "Konto")]
       
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string? Kostnadsbarare { get; set; }
        [Display(Name = "Kredit kr")]
        public decimal? KreditKr { get; set; }
#nullable restore
        public virtual Konto KontoNavigation { get; set; }

#nullable enable
        public virtual Kostnadsbarare? KostnadsbarareNavigation { get; set; }
#nullable restore
        public virtual Verifikation VerifikationNavigation { get; set; }
    }
}
