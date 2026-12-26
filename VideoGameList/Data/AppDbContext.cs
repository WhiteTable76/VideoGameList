using Microsoft.EntityFrameworkCore;
using VideoGameList.Models;

namespace VideoGameList.Data;


public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<VideoGame> VideoGames => Set<VideoGame>(); 
}
