using Microsoft.AspNetCore.Mvc;
using TarefasApi.Models;
using TarefasApi.Repositories;

namespace TarefasApi.Controllers
{
  [Route("api/[controller]")]
  [ApiController]
  public class TarefasController : ControllerBase
  {
    private readonly ITarefaRepository _repository;

    public TarefasController(ITarefaRepository repository)
    {
      _repository = repository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Tarefa>>> GetTarefas()
    {
      var tarefas = await _repository.GetTarefasAsync();
      return Ok(tarefas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Tarefa>> GetTarefa(int id)
    {
      var tarefa = await _repository.GetTarefaByIdAsync(id);
      if (tarefa == null) return NotFound();
      return Ok(tarefa);
    }

    [HttpPost]
    public async Task<ActionResult<Tarefa>> PostTarefa(Tarefa tarefa)
    {
      var novaTarefa = await _repository.CreateTarefaAsync(tarefa);
      return CreatedAtAction(nameof(GetTarefa), new { id = novaTarefa.Id }, novaTarefa);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutTarefa(int id, Tarefa tarefa)
    {
      if (id != tarefa.Id) return BadRequest();
      await _repository.UpdateTarefaAsync(tarefa);
      return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTarefa(int id)
    {
      await _repository.DeleteTarefaAsync(id);
      return NoContent();
    }
  }
}
