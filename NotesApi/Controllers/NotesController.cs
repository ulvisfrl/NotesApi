using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NotesApi.Models;

namespace NotesApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private static readonly List<Note> notes = new()
        {
            new(){Id = 1, Title = "title-1", Content="content-1"},
            new(){Id = 2, Title = "title-2", Content="content-2"},
            new(){Id = 3, Title = "title-3", Content="content-3"},
            new(){Id = 4, Title = "title-4", Content="content-4"}
        };

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(notes);
        }

        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var note =  notes.FirstOrDefault(x => x.Id == id);

            if(note is null)
                return NotFound("Note is not found");

            return Ok(note);

        }

        [HttpPost]
        public IActionResult Create(CreateNoteDto dto)
        {
            Note note = new()
            {
                Id = notes.Count == 0 ? 1 : notes.Max(x => x.Id) + 1,
                Title = dto.Title,
                Content = dto.Content
            };

            notes.Add(note);
            return Ok("note is added");
        }
    }
}
