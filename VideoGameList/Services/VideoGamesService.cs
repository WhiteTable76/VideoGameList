using Microsoft.EntityFrameworkCore;
using VideoGameList.Data;
using VideoGameList.Models;

namespace VideoGameList.Services
{
    public class VideoGameService(AppDbContext context) : IVideoGameService
    {

        public Task<VideoGame> AddVideoGameByIdAsync(VideoGame videoGame)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteVideoGameAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<VideoGame>> GetAllVideoGamesAsync()
            => await context.VideoGames.ToListAsync();

        public async Task<VideoGame?> GetVideoGameByIdAsync(int id)
        {
            var result = await context.VideoGames.FindAsync(id);
            return result;
        }

        public Task<bool> UpdateVideoGameAsync(int id, VideoGame videogame)
        {
            throw new NotImplementedException();
        }
    }
}
