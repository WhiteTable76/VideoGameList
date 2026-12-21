using VideoGameList.Models;

namespace VideoGameList.Services;

public interface IVideoGamesService
{
    Task<List<VideoGame>> GetAllVideoGamesAsync();
    Task<VideoGame?> GetVideoGameByIdAsync(int id);
    Task<VideoGame> AddVideoGameByIdAsync(VideoGame videoGame);
    Task<bool> UpdateVideoGameAsync(int id, VideoGame videogame);
    Task<bool> DeleteVideoGameAsync(int id);

}
