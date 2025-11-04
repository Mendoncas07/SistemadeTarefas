using SistemaDeTarefas.Enums;

namespace SistemaDeTarefas.Models
{
    public class TarefaModel
    {

        public int PessoaId { get; set; }

        public string? Nome { get; set; }

        public string? Sobrenome { get; set; }

        public int Idade { get; set; }
        public string? Profissao { get; set; }
    }
}
