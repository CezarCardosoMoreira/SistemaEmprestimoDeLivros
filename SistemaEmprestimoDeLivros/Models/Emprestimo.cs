using System;
using System.Collections.Generic;
using System.Text;

namespace SistemaEmprestimoDeLivros.Models
{
    class Emprestimo
    {
        public int Id { get; set; }
        public int LivroId { get; set; }
        public int UsuarioId { get; set; }
        public DateTime DataEmprestimo { get; set; } = DateTime.Now;
        public DateTime? DataDevolucao { get; set; }
    }
}
