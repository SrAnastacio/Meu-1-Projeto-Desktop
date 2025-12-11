using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SenacStore.Domain.Entities
{
    public class Categoria
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Propriedade para o ID da categoria
        public string? Nome { get; set; } // Propriedade para o nome da categoria
    }
}
// Esta classe representa a entidade Categoria no domínio do SenacStore, contendo propriedades para o ID e o nome da categoria.