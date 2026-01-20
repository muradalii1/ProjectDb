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

        }
    }
}
