namespace VideoGameList.Models
{
    public class VideoGames
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string platform { get; set; } = string.Empty;
    }
}
