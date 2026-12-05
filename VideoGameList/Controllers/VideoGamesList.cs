using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoGameList.Models;

namespace VideoGameList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGamesListController : ControllerBase
    {
            static List<VideoGame> VideoGames = new List<VideoGame>
            {
                new Models.VideoGame {Id = 1, Name =" Silent Hill", Genre = "Survival Horror", Platform = "ps2"},
                new Models.VideoGame {Id = 2, Name =" Resident EVil", Genre = "Survival Horror", Platform = "ps2"},
                new Models.VideoGame {Id = 3, Name =" Haunting Ground", Genre = "Survival Horror", Platform = "ps2"}
            };

        [HttpGet]
        public async Task<ActionResult<List<VideoGame>>> GetVideoGames() 
            => await Task.FromResult(Ok(VideoGames));
        
    }
}
