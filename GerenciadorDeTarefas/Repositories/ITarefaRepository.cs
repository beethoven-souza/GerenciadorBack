using TarefasApi.Models;

namespace TarefasApi.Repositories
{
  public interface ITarefaRepository
  {
    Task<IEnumerable<Tarefa>> GetTarefasAsync();
    Task<Tarefa?> GetTarefaByIdAsync(int id);
    Task<Tarefa> CreateTarefaAsync(Tarefa tarefa);
    Task UpdateTarefaAsync(Tarefa tarefa);
    Task DeleteTarefaAsync(int id);
  }
}
