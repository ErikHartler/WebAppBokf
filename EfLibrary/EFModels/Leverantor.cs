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
        [MaxLength(40)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(40)")] public string Namn { get; set; }

#nullable enable
        [Display(Name = "Adress")]
        [MaxLength(40)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(40)")] public string? Adress { get; set; }
        [Display(Name = "Postnummer")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string? Postnummer { get; set; }
        [Display(Name = "Ort")]
        [MaxLength(40)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(40)")] public string? Ort { get; set; }
        [Display(Name = "Land")]
        [MaxLength(5)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(5)")] public string? Land { get; set; }
        [Display(Name = "Telefonnummer")]
        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string? Telefonnummer { get; set; }
        [Display(Name = "Telefax")]
        [MaxLength(20)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(20)")] public string? Telefax { get; set; }

        public virtual Landskod? LandNavigation { get; set; }
#nullable restore
        public virtual ICollection<Betalning> Betalnings { get; set; }
        public virtual ICollection<KontaktpersonLeverantor> KontaktpersonLeverantors { get; set; }
        public virtual ICollection<ProjektAktivitet> ProjektAktivitets { get; set; }
    }
}
