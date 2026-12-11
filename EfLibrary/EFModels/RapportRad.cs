using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Rapport), nameof(Radnummer), IsUnique = true)]
    public partial class RapportRad
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Rapport")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string Rapport { get; set; } = null!;
        [Display(Name = "Radnummer")]
        public double Radnummer { get; set; }
        [Display(Name = "Konto från")]
#nullable enable
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoFrom { get; set; }
        [Display(Name = "Konto till")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? KontoTom { get; set; }
        [Display(Name = "Rad från/till")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? RadFromTom { get; set; }
        [Display(Name = "Radbenämning")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Radbenamning { get; set; }

#nullable restore
        [Display(Name = "Addera ingående balans?")]
        public bool OmAdderaIb { get; set; }

        public virtual Rapport RapportNavigation { get; set; } = null!;
    }
}
