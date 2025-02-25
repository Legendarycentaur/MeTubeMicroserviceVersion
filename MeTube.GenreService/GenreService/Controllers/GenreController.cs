using System;
using MeTube.GenreService.Data;
using MeTube.GenreService.Entities;
using Microsoft.AspNetCore.Mvc;

namespace MeTube.GenreService.Controllers;
 [Route("[controller]")]
 [ApiController]
public class GenreController : ControllerBase
{
    private readonly ApplicationDbContext _context;

public GenreController(ApplicationDbContext context)
{
    _context = context;
}

[HttpGet]
public async Task<ActionResult<IEnumerable<Genre>>> GetGenres()
{
    var genres =  _context.Genres.ToList();
    return Ok(genres);
}
}
