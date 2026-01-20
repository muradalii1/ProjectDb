using Microsoft.EntityFrameworkCore;

namespace MovieApp.BLL.Services
{
    public class MovieAppDbcontext : DbContext
    {
        public object Directors { get; internal set; }
    }
}