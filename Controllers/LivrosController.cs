using Microsoft.AspNetCore.Mvc;
using BibliotecaMongo.Models;
using BibliotecaMongo.Services;

namespace BibliotecaMongo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LivrosController : Controller
{
    private readonly LivrosRepository _repo;

    public LivrosController(LivrosRepository repo) => _repo = repo;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search, [FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var livros = await _repo.GetAllAsync(search, page, pageSize);
        return Ok(livros);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(string id)
    {
        var livro = await _repo.GetByIdAsync(id);
        return livro is null ? NotFound() : Ok(livro);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Livro livro)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _repo.CreateAsync(livro);
        return CreatedAtAction(nameof(GetById), new { id = livro.Id }, livro);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Livro livro)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        await _repo.UpdateAsync(id, livro);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _repo.DeleteAsync(id);
        return NoContent();
    }

    // MVC Actions
    [HttpGet("/Livros")]
    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var livros = await _repo.GetAllAsync(search, page);
        return View(livros);
    }

    [HttpGet("/Livros/Create")]
    public IActionResult CreateView() => View("Create", new Livro { Autores = new List<Autor>() { new Autor() } });

    [HttpPost("/Livros/Create")]
    public async Task<IActionResult> CreateViewPost(Livro livro)
    {
        if (!ModelState.IsValid) return View("Create", livro);
        await _repo.CreateAsync(livro);
        return RedirectToAction("Index");
    }

    [HttpGet("/Livros/Edit/{id}")]
    public async Task<IActionResult> Edit(string id)
    {
        var livro = await _repo.GetByIdAsync(id);
        return livro is null ? NotFound() : View("Edit", livro);
    }

    [HttpPost("/Livros/Edit/{id}")]
    public async Task<IActionResult> EditPost(string id, Livro livro)
    {
        if (!ModelState.IsValid) return View("Edit", livro);
        await _repo.UpdateAsync(id, livro);
        return RedirectToAction("Index");
    }

    [HttpGet("/Livros/Details/{id}")]
    public async Task<IActionResult> Details(string id)
    {
        var livro = await _repo.GetByIdAsync(id);
        return livro is null ? NotFound() : View("Details", livro);
    }

    [HttpGet("/Livros/Delete/{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var livro = await _repo.GetByIdAsync(id);
        return livro is null ? NotFound() : View("Delete", livro);
    }

    [HttpPost("/Livros/Delete/{id}")]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        await _repo.DeleteAsync(id);
        return RedirectToAction("Index");
    }
}
