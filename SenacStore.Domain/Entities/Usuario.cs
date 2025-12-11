using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SenacStore.Domain.Entities
{
    public class Usuario
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string? Nome { get; set; }
        public string? Email { get; set; }
        public string? Senha { get; set; }

        public Guid TipoUsuarioId { get; set; }
        public TipoUsuario TipoUsuario { get; set; }

        // Foto do usuário em formato URL - armazena apenas o caminho/Url da imagem
        public string FotoUrl { get; set; } = null!;
    }
}
