using VideoGameList.Models;

namespace VideoGameList.Services;

public interface IVideoGameService
{
    Task<List<VideoGame>> GetAllVideoGamesAsync();
    Task<VideoGame?> GetVideoGameByIdAsync(int id);
    Task<VideoGame> AddVideoGameByIdAsync(VideoGame videoGame);
    Task<bool> UpdateVideoGameAsync(int id, VideoGame videogame);
    Task<bool> DeleteVideoGameAsync(int id);

}
