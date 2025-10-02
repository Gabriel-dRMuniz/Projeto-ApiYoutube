using Microsoft.EntityFrameworkCore;
using Youtube.Models;

namespace Youtube.Context
{
    public class YoutubeContext : DbContext
    {
        public YoutubeContext(DbContextOptions<YoutubeContext> options) : base(options) { }

        public DbSet<Video> Videos { get; set; }
    }
}
