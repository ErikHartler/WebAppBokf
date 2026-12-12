using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using EfLibrary.EFModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Xunit;

namespace XUnitTestProject1
{
    [Trait("Type", "Db")]
    public class EfModelsCoverageTests
    {
        public static TheoryData<Type> ModelTypes
        {
            get
            {
                var data = new TheoryData<Type>();

                foreach (var type in typeof(Betalsatt).Assembly
                    .GetTypes()
                    .Where(type => type.Namespace == typeof(Betalsatt).Namespace && type.IsClass && !type.IsAbstract)
                    .OrderBy(type => type.Name))
                {
                    data.Add(type);
                }

                return data;
            }
        }



        [Theory]
        [MemberData(nameof(ModelTypes))]
        public void PublicPropertiesCanBeSetAndRead(Type modelType)
        {
            object model = Activator.CreateInstance(modelType);
            Assert.NotNull(model);

            var properties = modelType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(property => property.GetMethod?.IsPublic == true && property.SetMethod?.IsPublic == true)
                .ToArray();
            Assert.NotEmpty(properties);

            foreach (var property in properties)
            {
                object value = CreateSampleValue(property.PropertyType);
                property.SetValue(model, value);
                Assert.Equal(value, property.GetValue(model));
            }
        }

        [Theory]
        [MemberData(nameof(ModelTypes))]
        public void NavigationCollectionsAreInitialized(Type modelType)
        {
            object model = Activator.CreateInstance(modelType);
            Assert.NotNull(model);

            var collectionProperties = modelType.GetProperties(BindingFlags.Instance | BindingFlags.Public)
                .Where(property => property.PropertyType != typeof(string)
                    && typeof(IEnumerable).IsAssignableFrom(property.PropertyType)
                    && property.PropertyType.IsGenericType)
                .ToArray();

            foreach (var property in collectionProperties)
            {
                var collection = property.GetValue(model) as IEnumerable;
                Assert.NotNull(collection);
                Assert.Empty(collection);
            }
        }

        [Fact]
        public void LookupSeedDataIsRegistered()
        {
            var modelBuilder = new ModelBuilder(new ConventionSet());

            modelBuilder.Entity<Skattedeklarationskod>().HasKey(s => s.Kod);
            modelBuilder.Entity<Skattedeklarationskod>().Property(s => s.Benamning);
            modelBuilder.Entity<Valuta>().HasKey(v => v.Kod);
            modelBuilder.Entity<Valuta>().Property(v => v.Benamning);

            //Betalsatt.SeedData(modelBuilder);
            Enhet.SeedData(modelBuilder);
            Landskod.SeedData(modelBuilder);
            Skattedeklarationskod.SeedData(modelBuilder);
            Valuta.SeedData(modelBuilder);

           
            Assert.Equal(2, modelBuilder.Model.FindEntityType(typeof(Enhet))!.GetSeedData().Count());
            Assert.Equal(3, modelBuilder.Model.FindEntityType(typeof(Landskod))!.GetSeedData().Count());
            var skattekoder = modelBuilder.Model.FindEntityType(typeof(Skattedeklarationskod))!.GetSeedData().ToArray();
            Assert.Equal(12, skattekoder.Length);
            Assert.Contains(skattekoder, item => (string)item[nameof(Skattedeklarationskod.Kod)] == "2.49" &&
                (string)item[nameof(Skattedeklarationskod.Benamning)] == "Skatteskulder");
            Assert.Contains(skattekoder, item => (string)item[nameof(Skattedeklarationskod.Kod)] == "3.27" &&
                (string)item[nameof(Skattedeklarationskod.Benamning)] == "Årets resultat");
            var valutor = modelBuilder.Model.FindEntityType(typeof(Valuta))!.GetSeedData().ToArray();
            Assert.Equal(2, valutor.Length);
            Assert.Contains(valutor, item => (string)item[nameof(Valuta.Kod)] == "SEK" &&
                (string)item[nameof(Valuta.Benamning)] == "Svenska kronor");
            Assert.Contains(valutor, item => (string)item[nameof(Valuta.Kod)] == "EUR" &&
                (string)item[nameof(Valuta.Benamning)] == "Euros");
        }

        private static object CreateSampleValue(Type propertyType)
        {
            var valueType = Nullable.GetUnderlyingType(propertyType) ?? propertyType;

            if (valueType == typeof(string))
            {
                return "coverage";
            }

            if (valueType == typeof(DateTime))
            {
                return new DateTime(2020, 1, 2);
            }

            if (valueType.IsGenericType && typeof(IEnumerable).IsAssignableFrom(valueType))
            {
                var collectionType = typeof(HashSet<>).MakeGenericType(valueType.GetGenericArguments()[0]);
                return valueType.IsAssignableFrom(collectionType)
                    ? Activator.CreateInstance(collectionType)
                    : null;
            }

            return valueType.IsValueType ? Activator.CreateInstance(valueType) : null;
        }
    }
}
