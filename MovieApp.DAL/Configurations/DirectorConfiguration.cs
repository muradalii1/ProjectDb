using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieApp.DAL.Configurations
{
    public class DirectorConfiguration : IEntityTypeConfiguration<Director>
    {
        public void Configure(EntityTypeBuilder<Director> builder)
        {
            builder.Property(d => d.Name)
                .IsRequired()
                .HasMaxLength(100);
            builder.ToTable("Directors");
            builder.Property(d => d.Description)
                .HasMaxLength(500)
                .IsRequired();
            builder.Property(d => d.City)
                .IsRequired(false);
            builder.Property(d => d.Address)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(d => d.Age)
                .IsRequired();
            builder.HasData
                (
                  new Director
                  {
                      Id = 1,
                      Name = "Steven Spielberg",
                      Description = "An American filmmaker known for his work in blockbuster films.",
                      City = "Cincinnati",
                      Age = 74,
                      Address = "123 Hollywood Blvd, Los Angeles, CA"
                  },
                  new Director
                  {
                      Id = 2,
                      Name = "Martin Scorsese",
                      Description = "An American director known for his work in crime and drama films.",
                      City = "New York",
                      Age = 78,
                      Address = "456 Movie St, New York, NY"
                  },
                    new Director
                    {
                        Id = 3,
                        Name = "Christopher Nolan",
                        Description = "A British-American filmmaker known for his complex storytelling and visual style.",
                        City = "London",
                        Age = 50,
                        Address = "789 Cinema Ave, London, UK"
                    }



                );

        }
    }
}
