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
        public string Rapport { get; set; } = null!;
        [Display(Name = "Radnummer")]
        public double Radnummer { get; set; }
        [Display(Name = "Konto från")]
#nullable enable
        public string? KontoFrom { get; set; }
        [Display(Name = "Konto till")]
        public string? KontoTom { get; set; }
        [Display(Name = "Rad från/till")]
        public string? RadFromTom { get; set; }
        [Display(Name = "Radbenämning")]
        public string? Radbenamning { get; set; }

#nullable restore
        [Display(Name = "Addera ingående balans?")]
        public bool OmAdderaIb { get; set; }

        public virtual Rapport RapportNavigation { get; set; } = null!;
    }
}
