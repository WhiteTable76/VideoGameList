using Microsoft.EntityFrameworkCore;

namespace VideoGameList.Data;


public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{

}
