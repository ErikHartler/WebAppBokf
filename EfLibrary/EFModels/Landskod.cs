using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    [Index(nameof(Land), IsUnique = true)]
    public partial class Landskod
    {
        public Landskod()
        {
            Fakturas = new HashSet<Faktura>();
            Kunds = new HashSet<Kund>();
            Leverantors = new HashSet<Leverantor>();
        }

        [Display(Name = "Kod")]
        [MaxLength(5)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(5)")] public string Kod { get; set; } = null!;
        [Display(Name = "Land")]
        [MaxLength(100)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(100)")] public string Land { get; set; }

        public virtual ICollection<Faktura> Fakturas { get; set; }
        public virtual ICollection<Kund> Kunds { get; set; }
        public virtual ICollection<Leverantor> Leverantors { get; set; }
    }
}
