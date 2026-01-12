using System.ComponentModel.DataAnnotations;

namespace TarefasApi.Models
{
  public class Tarefa
  {
    [Key]
    public int Id { get; set; }

    [Required(ErrorMessage = "O nome da tarefa é obrigatório")]
    [MaxLength(100, ErrorMessage = "O nome não pode exceder 100 caracteres")]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Descricao { get; set; } // Pode ser nulo

    public bool Concluida { get; set; } = false; // Padrão é não concluída
  }
}
