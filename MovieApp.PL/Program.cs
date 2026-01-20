// See https://aka.ms/new-console-template for more information
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MovieApp.DAL.Data;

var serviceCollection = new ServiceCollection();
serviceCollection.AddDbContext<MovieAppDbContext>(options =>
    options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MovieAppDb;Trusted_Connection=True;"));
var serviceProvider = serviceCollection.BuildServiceProvider();
using var context = serviceProvider.GetRequiredService<MovieAppDbContext>();