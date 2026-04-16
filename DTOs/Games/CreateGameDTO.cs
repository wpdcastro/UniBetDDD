namespace UniBet.DTOs.Games
{
    public class CreateGameDTO
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }
        public string ATeam { get; set; }
        public string BTeam { get; set; }
    }
}
