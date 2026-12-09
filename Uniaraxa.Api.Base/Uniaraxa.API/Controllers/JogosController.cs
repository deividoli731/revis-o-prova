
using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/jogos")]
public class JogosController(IJogoService service) : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
        => Ok(service.GetAll());

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var jogo = service.GetById(id);
        return jogo == null ? NotFound() : Ok(jogo);
    }

    [HttpGet("genero/{genero}")]
    public IActionResult GetByGenero(string genero)
        => Ok(service.GetByGenero(genero));

    [HttpGet("ativos")]
    public IActionResult GetAtivos()
        => Ok(service.GetAtivos());

    [HttpPost]
    public IActionResult Add(Jogo jogo)
    {
        try
        {
            service.Add(jogo);
            return StatusCode(201, jogo);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Jogo jogo)
    {
        try
        {
            return service.Update(id, jogo)
                ? NoContent()
                : NotFound();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
        => service.Delete(id) ? NoContent() : NotFound();
}
