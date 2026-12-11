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
        [MaxLength(30)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(30)")] public string? Fornamn { get; set; }
        [Display(Name = "Efternamn")]
        [MaxLength(30)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(30)")] public string? Efternamn { get; set; }
        [Display(Name = "Direkttelefon")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? TelefonDirekt { get; set; }
        [Display(Name = "Hemtelefon")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? TelefonHem { get; set; }
        [Display(Name = "Mobiltelefon")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? TelefonMobil { get; set; }

        public virtual Leverantor? LeverantorsnummerNavigation { get; set; }
#nullable restore
    }
}
