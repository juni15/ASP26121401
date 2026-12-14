using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP26121401.Models;
using ASP26121401.Data;
using Microsoft.AspNetCore.Http.Connections;
using Microsoft.AspNetCore.Http.Metadata;

namespace ASP26121401.Controllers;
[Route("api/[controller]")]
[ApiController]
public class BoardGamesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    public BoardGamesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/boardgame
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BoardGame>>> GetBoardGames()

    {
        return await _context.BoardGames.OrderBy(g => g.Title).ToListAsync();
    }

    // GET: api/boardgame/4
    [HttpGet("players/{count:int}")]
    public async Task<ActionResult<IEnumerable<BoardGame>>> GetBoardGamesForPlayers(int count)
    {
        return await _context.BoardGames.Where(g => g.IsAvailable && g.MinPlayers <= count && count <= g.MaxPlayers).OrderBy(g=>g.PlayingTime).ThenBy(g=>g.Title).ToListAsync();
    }

    // GET: api/boardgame/5
    [HttpGet("{id:int}")]
    public async Task<ActionResult<BoardGame>> GetBoardGame(int id)
    {
        var boardgame = await _context.BoardGames.FindAsync(id);

        if (boardgame == null)
        {
            return NotFound();
        }

        return boardgame;
    }

    // PUT: api/boardgame/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id:int}")]
    public async Task<IActionResult> PutBoardGame(int id, UpdateBoardGameDTO dto)
    {
        var boardGame = await _context.BoardGames.FindAsync(id);
        if(boardGame==null)
        {
            return NotFound();
        }
        boardGame.Title = dto.Title;
        boardGame.Publisher = dto.Publisher;
        boardGame.MinPlayers = dto.MinPlayers;
        boardGame.MaxPlayers= dto.MaxPlayers;
        boardGame.PlayingTime = dto.PlayingTIme;
        boardGame.MinAge = dto.MinAge;
        boardGame.IsAvailable = dto.IsAvailable;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // POST: api/boardgame
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<BoardGame>> PostBoardGame(CreateBoardGameDTO dto)
    {
        var boardgame = new BoardGame
        {
            Title = dto.Title,
            Publisher = dto.Publisher,
            MinPlayers = dto.MinPlayers,
            MaxPlayers = dto.MaxPlayers,
            MinAge = dto.MinAge,
            IsAvailable = true

        };
        _context.BoardGames.Add(boardgame);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetBoardGame), new { id = boardgame.Id }, boardgame);
    }

    // DELETE: api/boardgame/5
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBoardGame(int id)
    {
        var boardgame = await _context.BoardGames.FindAsync(id);
        if (boardgame == null)
        {
            return NotFound();
        }

        _context.BoardGames.Remove(boardgame);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool BoardGameExists(int id)
    {
        return _context.BoardGames.Any(e => e.Id == id);
    }
}
