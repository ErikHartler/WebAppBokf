using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Kortkod), nameof(Radnummer), IsUnique = true)]
    public partial class MallTransaktioner
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Kortkod")]
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string Kortkod { get; set; } = null!;
        [Display(Name = "Radnummer")]
        public int? Radnummer { get; set; }
        [Display(Name = "Debet procent")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? DebetProc { get; set; }
        [Display(Name = "Kredit procent")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? KreditProc { get; set; }
        [Display(Name = "Konto")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string Konto { get; set; }
        [Display(Name = "Kostnadsbärare")]
#nullable enable
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string? Kostnadsbarare { get; set; }
#nullable restore
        public virtual Konto KontoNavigation { get; set; }
        public virtual MallVerifikat KortkodNavigation { get; set; } = null!;
#nullable enable
        public virtual Kostnadsbarare? KostnadsbarareNavigation { get; set; }
#nullable restore
    }
}
