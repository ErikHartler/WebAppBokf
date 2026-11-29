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
        public string Kortkod { get; set; } = null!;
        [Display(Name = "Konto 100 procent")]
        public string  Konto100Proc { get; set; }
        [Display(Name = "Debet 100 procent?")]
        public bool OmDebet100Proc { get; set; }
        [Display(Name = "Används")]
        public string  Anvands { get; set; }
#nullable enable
        [Display(Name = "Frekvens")]
        public string? Frekvens { get; set; }
#nullable restore
        [Display(Name = "Belopp 100 procent")]
        public decimal Belopp100Proc { get; set; }
        [Display(Name = "Specificera kundnummer?")]
        public bool OmKundnrSpec { get; set; }

        public virtual Konto Konto100ProcNavigation { get; set; }
        public virtual ICollection<MallTransaktioner> MallTransaktioners { get; set; }
    }
}
