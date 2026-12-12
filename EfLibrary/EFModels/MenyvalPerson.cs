using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfLibrary.EFModels
{
    [Index(nameof(Anvandare), nameof(Menyvalsnummer), IsUnique = true)]
    public partial class MenyvalPerson
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Användare")]
        [MaxLength(10)]
        [Column(TypeName = "varchar(10)")] public string Anvandare { get; set; }
        [Display(Name = "Menyvalsnummer")]
        public int   Menyvalsnummer { get; set; }

#nullable enable

        [Display(Name = "Användningsantal")]
        public int? AnvandAntal { get; set; }
        [Display(Name = "Senast använd")]
        public DateTime? AnvandSenast { get; set; }

#nullable restore

        [Display(Name = "Skapa kommando")]
        public bool MakeCmd { get; set; }

        public virtual Personal AnvandareNavigation { get; set; }
        public virtual Menyval MenyvalsnummerNavigation { get; set; }
    }
}
