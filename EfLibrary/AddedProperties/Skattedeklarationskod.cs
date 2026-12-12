using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EfLibrary.EFModels
{
    public partial class Skattedeklarationskod
    {
        public static void SeedData(ModelBuilder modelBuilder)
        {
            var skattekoder = new List<Skattedeklarationskod>
            {
                new() { Kod = "2.19", Benamning = "Kundfordringar" },//7251
                new() { Kod = "2.26", Benamning = "Kassa, bank och redovisningsmedel" },//7281
                new() { Kod = "2.27", Benamning = "Bundet eget kapital" },//7301
                new() { Kod = "2.48", Benamning = "Övr skulder" },//8026
                new() { Kod = "2.49", Benamning = "Skatteskulder" },//7368
                new() { Kod = "3.1", Benamning = "Nettoomsättning" },//7410
                new() { Kod = "3.16", Benamning = "Övriga ränteintäkter och liknande resultatposter" },//7417
                new() { Kod = "3.8", Benamning = "Personalkostnader" },//7514
                new() { Kod = "3.11", Benamning = "Övriga rörelsekostnader" },//7517
                new() { Kod = "3.18", Benamning = "Räntekostnader och liknande resultatposter" },//7522
                new() { Kod = "3.26", Benamning = "Skatt på årets resultat" },//7528
                new() { Kod = "3.27", Benamning = "Årets resultat" },//7650,7670
            };
             
            modelBuilder.Entity<Skattedeklarationskod>().HasData(skattekoder);
        }
    }
}
