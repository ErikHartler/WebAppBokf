using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
namespace EfLibrary.EFModels
{
    [Index(nameof(Projektnummer), nameof(Aktivitetsnummer), IsUnique = true)]
    public partial class ProjektAktivitet
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Projektnummer")]
        public int? Projektnummer { get; set; }
        [Display(Name = "Aktivitetsnummer")]
        public int? Aktivitetsnummer { get; set; }
        [Display(Name = "Leverantörsnummer")]
        public int? Leverantorsnummer { get; set; }
        [Display(Name = "Startdatum")]
        public DateTime? StartFrom { get; set; }
        [Display(Name = "Slutdatum")]
        public DateTime? TillOchMed { get; set; }

        public virtual Leverantor LeverantorsnummerNavigation { get; set; }
        public virtual Projekt ProjektnummerNavigation { get; set; }
    }
}
