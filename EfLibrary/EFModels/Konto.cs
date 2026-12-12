using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(Kontonummer),   IsUnique = true)]
    public partial class Konto
    {
        public Konto()
        {
            InstallningarKontoFordranFromNavigations = new HashSet<Installningar>();
            InstallningarKontoFordranKundNavigations = new HashSet<Installningar>();
            InstallningarKontoFordranTomNavigations = new HashSet<Installningar>();
            InstallningarKontoIngMomsNavigations = new HashSet<Installningar>();
            InstallningarKontoIntakterFromNavigations = new HashSet<Installningar>();
            InstallningarKontoIntakterKundNavigations = new HashSet<Installningar>();
            InstallningarKontoIntakterTomNavigations = new HashSet<Installningar>();
            InstallningarKontoMomsAvstamningNavigations = new HashSet<Installningar>();
            InstallningarKontoUtgMomsNavigations = new HashSet<Installningar>();
            MallTransaktioners = new HashSet<MallTransaktioner>();
            MallVerifikats = new HashSet<MallVerifikat>();
            Transaktions = new HashSet<Transaktion>();
        }

        [Display(Name = "Kontonummer")]
        [MaxLength(10)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(10)")] public string Kontonummer { get; set; } = null!;

        [Display(Name = "Debetkonto?")]
        public bool OmDebet { get; set; }


#nullable enable
        [Display(Name = "Årsredovisningsrad")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Arsredovisningsrad { get; set; }
        [Display(Name = "Benämning")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Benamning { get; set; }
        [Display(Name = "Ingående debet kr")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? IbDebetKr { get; set; }
        [Display(Name = "Ingående kredit kr")]
        [DisplayFormat(DataFormatString = "{0:F2}", ApplyFormatInEditMode = true)]
        public decimal? IbKreditKr { get; set; }

        [Display(Name = "Skattekonto")]
        [MaxLength(255)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(255)")] public string? Skattekonto { get; set; }
        [Display(Name = "Skattedeklarationskod")]
        [MaxLength(4)]
        [System.ComponentModel.DataAnnotations.Schema.Column(TypeName = "varchar(4)")] public string? Skattekod { get; set; }

        public virtual Skattedeklarationskod? SkattekodNavigation { get; set; }
#nullable restore
        public virtual ICollection<Installningar> InstallningarKontoFordranFromNavigations { get; set; }
        public virtual ICollection<Installningar> InstallningarKontoFordranKundNavigations { get; set; }
        public virtual ICollection<Installningar> InstallningarKontoFordranTomNavigations { get; set; }
        public virtual ICollection<Installningar> InstallningarKontoIngMomsNavigations { get; set; }
        public virtual ICollection<Installningar> InstallningarKontoIntakterFromNavigations { get; set; }
        public virtual ICollection<Installningar> InstallningarKontoIntakterKundNavigations { get; set; }
        public virtual ICollection<Installningar> InstallningarKontoIntakterTomNavigations { get; set; }
        public virtual ICollection<Installningar> InstallningarKontoMomsAvstamningNavigations { get; set; }
        public virtual ICollection<Installningar> InstallningarKontoUtgMomsNavigations { get; set; }
        public virtual ICollection<MallTransaktioner> MallTransaktioners { get; set; }
        public virtual ICollection<MallVerifikat> MallVerifikats { get; set; }
        public virtual ICollection<Transaktion> Transaktions { get; set; }
    }
}
