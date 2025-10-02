using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Youtube.Context;
using Youtube.Models;
using Youtube.DTOs;
using Google.Apis.YouTube.v3;
using Google.Apis.Services;
using YtVideo = Youtube.Models.Video;

namespace Youtube.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class YouTubeController : ControllerBase
    {
        private readonly YoutubeContext _context;
        private readonly string _apiKey = "SUA_API_KEY_AQUI";

        public YouTubeController(YoutubeContext context)
        {
            _context = context;
        }

        // Pesquisa e salva vídeos do YouTube
        [HttpGet("search")]
        public async Task<IActionResult> Search(string query)
        {
            var youtubeService = new YouTubeService(new BaseClientService.Initializer()
            {
                ApiKey = _apiKey,
                ApplicationName = "YoutubeApi"
            });

            var searchRequest = youtubeService.Search.List("snippet");
            searchRequest.Q = query;
            searchRequest.MaxResults = 5;

            var searchResponse = await searchRequest.ExecuteAsync();

            var videos = searchResponse.Items
                .Where(item => item.Id.Kind == "youtube#video")
                .Select(item => new YtVideo
                {
                    YouTubeId = item.Id.VideoId,
                    Titulo = item.Snippet.Title,
                    Descricao = item.Snippet.Description,
                    ThumbnailUrl = item.Snippet.Thumbnails.Default__.Url
                })
                .ToList();

            _context.Videos.AddRange(videos);
            await _context.SaveChangesAsync();

            var videosDto = videos.Select(v => new VideoReadDto
            {
                YouTubeId = v.YouTubeId,
                Titulo = v.Titulo,
                Descricao = v.Descricao,
                ThumbnailUrl = v.ThumbnailUrl
            }).ToList();

            return Ok(videosDto);
        }

        // Lista vídeos salvos no banco
        [HttpGet("local")]
        public async Task<IActionResult> GetLocalVideos()
        {
            var videos = await _context.Videos
                .Select(v => new VideoReadDto
                {
                    YouTubeId = v.YouTubeId,
                    Titulo = v.Titulo,
                    Descricao = v.Descricao,
                    ThumbnailUrl = v.ThumbnailUrl
                })
                .ToListAsync();

            return Ok(videos);
        }

        // Adiciona vídeo manualmente
        [HttpPost("add")]
        public async Task<IActionResult> AddVideo([FromBody] VideoCreateDto dto)
        {
            var videoId = ExtractId(dto.YouTubeId);

            var video = new YtVideo
            {
                YouTubeId = videoId,
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                ThumbnailUrl = $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg"
            };

            _context.Videos.Add(video);
            await _context.SaveChangesAsync();

            var videoDto = new VideoReadDto
            {
                YouTubeId = video.YouTubeId,
                Titulo = video.Titulo,
                Descricao = video.Descricao,
                ThumbnailUrl = video.ThumbnailUrl
            };

            return Ok(videoDto);
        }

        // Deletar vídeo (aceita ID puro ou URL completa)
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteVideo(string id)
        {
            var videoId = ExtractId(id);

            var video = await _context.Videos.FirstOrDefaultAsync(v => v.YouTubeId == videoId);
            if (video == null)
                return NotFound("Vídeo não encontrado.");

            _context.Videos.Remove(video);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // Extrai ID do YouTube de URL ou retorna se já for ID puro
        private string ExtractId(string url)
        {
            var regExp = @"^.*(youtu\.be\/|v\/|watch\?v=|&v=)([^#&?]*).*";
            var match = System.Text.RegularExpressions.Regex.Match(url, regExp);
            return (match.Success && match.Groups[2].Value.Length == 11) ? match.Groups[2].Value : url;
        }
    }
}
