using System;
using System.Collections.Generic;
using System.Text;
using MovieApp.DAL.Models;
using MovieApp.DAL.Data;
using Microsoft.EntityFrameworkCore;
using MovieApp.DAL.Entities;







namespace MovieApp.BLL.Services
{
    public class DirectorService(MovieAppDbcontext context)
    {
        public List<Director> GetAllDirectors() => 
            context.Directors.ToList();
        public async Task<List<Director>> GetAllDirectorsAsync() => 
            await context.Directors.ToListAsync();
    }
}
