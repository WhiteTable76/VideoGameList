using VideoGameList.Models;

namespace VideoGameList.Services
{
    public class VideoGamesService : IVideoGamesService
    {
        static List<VideoGame> VideoGames = new List<VideoGame>
            {
                new Models.VideoGame {Id = 1, Name =" Silent Hill", Genre = "Survival Horror", Platform = "ps2"},
                new Models.VideoGame {Id = 2, Name =" Resident EVil", Genre = "Survival Horror", Platform = "ps2"},
                new Models.VideoGame {Id = 3, Name =" Haunting Ground", Genre = "Survival Horror", Platform = "ps2"},
                new Models.VideoGame {Id = 4, Name =" Rule of Rose", Genre = "Survival Horror", Platform = "ps2"}
            };

        public Task<VideoGame> AddVideoGameByIdAsync(VideoGame VideoGame)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteVideoGameAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<List<VideoGame>> GetAllVideoGamesAsync()
        => await Task.FromResult(VideoGames);

        public async Task<VideoGame?> GetVideoGameByIdAsync(int id)
        {
            var result = VideoGames.FirstOrDefault(v => v.Id == id);
            return await Task.FromResult(result);
        }

        public Task<bool> UpdateVideoGameAsync(int id, VideoGame videogame)
        {
            throw new NotImplementedException();
        }
    }
}
