using System;
using System.Collections.Generic;
using System.Text;

namespace MovieApp.DAL.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Design;

    namespace MovieApp.DAL.Data
    {
        public class MovieAppDbContextFactory : IDesignTimeDbContextFactory<MovieAppDbContext>
        {
            public MovieAppDbContext CreateDbContext(string[] args)
            {
                var optionsBuilder = new DbContextOptionsBuilder<MovieAppDbContext>();
                optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MovieAppDb;Trusted_Connection=True;");

                return new MovieAppDbContext(optionsBuilder.Options);
            }
        }
    }

}
