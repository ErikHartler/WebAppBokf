using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfLibrary.EFModels
{
    [Index(nameof(Personalfunktion), nameof(Menyvalsnummer), IsUnique = true)]
    public partial class MenyvalPersFunkt
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Personalfunktion")]
        [MaxLength(20)]
        [Column(TypeName = "varchar(20)")] public string Personalfunktion { get; set; } = null!;
        [Display(Name = "Menyvalsnummer")]
        public int Menyvalsnummer { get; set; }


        public virtual Menyval MenyvalsnummerNavigation { get; set; }
        public virtual Personalfunktion PersonalfunktionNavigation { get; set; } = null!;
    }
}
