using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Benamning) , IsUnique = true)]
    public partial class Rapport
    {
        public Rapport()
        {
            RapportRads = new HashSet<RapportRad>();
        }

        [Display(Name = "Rapport")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string Rapport1 { get; set; } = null!;
        [Display(Name = "Benämning")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string Benamning { get; set; }
        [Display(Name = "Teckenvändning?")]
        public bool OmTeckenvandning { get; set; }
        [Display(Name = "Kolumn 2 ingående balans")]
        public bool OmKol2Ib { get; set; }

#nullable enable
        [Display(Name = "Kommentar")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Kommentar { get; set; }
#nullable restore
        public virtual ICollection<RapportRad> RapportRads { get; set; }
    }
}
