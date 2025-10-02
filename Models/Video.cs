namespace Youtube.Models
{
    public class Video
    {
        public int Id { get; set; }  // PK do banco
        public string YouTubeId { get; set; }
        public string Titulo { get; set; }
        public string Descricao { get; set; }
        public string ThumbnailUrl { get; set; }
    }
}
