using System;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace EfLibrary.EFModels
{
    [Index(nameof(MomsperiodStart) , IsUnique = true)]
    public partial class Momsperioder
    {
        [Display(Name = "Id")]
        public int Id { get; set; }
        [Display(Name = "Momsperiod start")]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? MomsperiodStart { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Momsperiod slut")]
        public DateTime? MomsperiodSlut { get; set; }
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Senaste inbetalningsdatum")]
        public DateTime? SenasteInbetDatum { get; set; }
        [Display(Name = "Verifikationsnummer")]
        public int? Verifikationsnr { get; set; }
#nullable enable
        public virtual Verifikation? VerifikationsnrNavigation { get; set; }
#nullable restore
    }
}
