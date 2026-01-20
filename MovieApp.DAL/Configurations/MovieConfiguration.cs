using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MovieApp.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MovieApp.DAL.Configurations
{
    public class MovieConfiguration
    {
        public void Configure(EntityTypeBuilder<Movie> builder)
        {
            builder.ToTable("Movies");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Title).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Description).HasMaxLength(1000);
            builder.Property(x => x.ReleaseYear).IsRequired().HasDefaultValue(DateTime.UtcNow);
            builder.Property(x => x.Duration).IsRequired();
            builder.Property(builder => builder.Imdb).IsRequired().HasColumnType("decimal(18,2)");
            builder.HasOne(m=> m.Director)
                   .WithMany(d => d.Movies)
                   .HasForeignKey(m => m.DirectorId)
                   .OnDelete(DeleteBehavior.Cascade);
            builder.HasData
                (
                 new Movie
                 {
                     Id = 1,
                     Title = "Inception",
                     Description = "A mind-bending thriller about dream invasion.",
                     ReleaseYear = new DateTime(2010, 7, 16),
                     Duration = 148,
                     Imdb = 8.8m,
                     DirectorId = 1
                 },
                    new Movie
                    {
                        Id = 2,
                        Title = "The Dark Knight",
                        Description = "Batman faces the Joker in Gotham City.",
                        ReleaseYear = new DateTime(2008, 7, 18),
                        Duration = 152,
                        Imdb = 9.0m,
                        DirectorId = 1
                    },new Movie
                    {
                        Id = 3,
                        Title = "Pulp Fiction",
                        Description = "Interwoven stories of crime in Los Angeles.",
                        ReleaseYear = new DateTime(1994, 10, 14),
                        Duration = 154,
                        Imdb = 8.9m,
                        DirectorId = 2
                    }


                );
        }
    }
}
