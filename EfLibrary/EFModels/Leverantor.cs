using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;


namespace EfLibrary.EFModels
{
    [Index(nameof(Namn), IsUnique = true)]
    public partial class Leverantor
    {
        public Leverantor()
        {
            Betalnings = new HashSet<Betalning>();
            KontaktpersonLeverantors = new HashSet<KontaktpersonLeverantor>();
            ProjektAktivitets = new HashSet<ProjektAktivitet>();
        }

        [Display(Name = "Leverantörsnummer")]
        public int Leverantorsnummer { get; set; }
        [Display(Name = "Namn")]
        public string Namn { get; set; }

#nullable enable
        [Display(Name = "Adress")]
        public string? Adress { get; set; }
        [Display(Name = "Postnummer")]
        public string? Postnummer { get; set; }
        [Display(Name = "Ort")]
        public string? Ort { get; set; }
        [Display(Name = "Land")]
        public string? Land { get; set; }
        [Display(Name = "Telefonnummer")]
        public string? Telefonnummer { get; set; }
        [Display(Name = "Telefax")]
        public string? Telefax { get; set; }

        public virtual Landskod? LandNavigation { get; set; }
#nullable restore
        public virtual ICollection<Betalning> Betalnings { get; set; }
        public virtual ICollection<KontaktpersonLeverantor> KontaktpersonLeverantors { get; set; }
        public virtual ICollection<ProjektAktivitet> ProjektAktivitets { get; set; }
    }
}
