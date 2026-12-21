using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VideoGameList.Models;
using VideoGameList.Services;

namespace VideoGameList.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoGamesListController(IVideoGamesService service) : ControllerBase
    {

        [HttpGet]
        public async Task<ActionResult<List<VideoGame>>> GetVideoGames()
            => Ok(await service.GetAllVideoGamesAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<VideoGame>> GetVideoGame(int id)
        {
            var VideoGame = await service.GetVideoGameByIdAsync(id);
            return VideoGame is null ? NotFound("No such video game") : Ok(VideoGame);
        }


    }
}
