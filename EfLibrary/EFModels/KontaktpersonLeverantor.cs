using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Leverantorsnummer), nameof(Radnummer), IsUnique = true)]
    public partial class KontaktpersonLeverantor
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Leverantörsnummer")]
        public int Leverantorsnummer { get; set; }
        [Display(Name = "Radnummer")]
        public int Radnummer { get; set; }
        [Display(Name = "Förnamn")]

#nullable enable
        public string? Fornamn { get; set; }
        [Display(Name = "Efternamn")]
        public string? Efternamn { get; set; }
        [Display(Name = "Direkttelefon")]
        public string? TelefonDirekt { get; set; }
        [Display(Name = "Hemtelefon")]
        public string? TelefonHem { get; set; }
        [Display(Name = "Mobiltelefon")]
        public string? TelefonMobil { get; set; }

        public virtual Leverantor? LeverantorsnummerNavigation { get; set; }
#nullable restore
    }
}
