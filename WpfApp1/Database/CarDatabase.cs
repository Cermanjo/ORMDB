using Microsoft.EntityFrameworkCore;
using ORMDB.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace ORMDB.Database
{
    public class CarDatabase : DbContext
    {
        public CarDatabase()
        {
            Database.EnsureCreated(); //automaticky vytvori databazi ve wpf
        }

        public DbSet<Car> Cars {  get; set; }// do te tabulky nahraje hodnoty

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source = CarsDB.db"); //vytvori soubor 
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Car>().HasData(
                new Car { ID = 1, Brand = "Lexus", CarModel = "Infinity"},
                new Car { ID = 2, Brand = "VW", CarModel = "Bug"}
                );
        }



    }
}
