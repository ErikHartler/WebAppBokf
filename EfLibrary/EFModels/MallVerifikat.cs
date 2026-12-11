using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Kortkod), IsUnique = true)]
    public partial class MallVerifikat
    {
        public MallVerifikat()
        {
            MallTransaktioners = new HashSet<MallTransaktioner>();
        }

        [Display(Name = "Kortkod")]
        [MaxLength(15)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(15)")] public string Kortkod { get; set; } = null!;
        [Display(Name = "Konto 100 procent")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string  Konto100Proc { get; set; }
        [Display(Name = "Debet 100 procent?")]
        public bool OmDebet100Proc { get; set; }
        [Display(Name = "Används")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string  Anvands { get; set; }
#nullable enable
        [Display(Name = "Frekvens")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Frekvens { get; set; }
#nullable restore
        [Display(Name = "Belopp 100 procent")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal Belopp100Proc { get; set; }
        [Display(Name = "Specificera kundnummer?")]
        public bool OmKundnrSpec { get; set; }

        public virtual Konto Konto100ProcNavigation { get; set; }
        public virtual ICollection<MallTransaktioner> MallTransaktioners { get; set; }
    }
}
