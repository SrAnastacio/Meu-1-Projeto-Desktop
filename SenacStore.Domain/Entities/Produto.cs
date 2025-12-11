using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SenacStore.Domain.Entities
{
    public class Produto
    {
        public Guid Id { get; set; } = Guid.NewGuid(); // Propriedade para o ID do produto
        public string? Nome { get; set; } // Propriedade para o nome do produto
        public decimal Preco { get; set; } // Propriedade para o preço do produto

        public Guid CategoriaId { get; set; } // Propriedade para o ID da categoria associada
        public Categoria Categoria { get; set; } = null!; // Propriedade de navegação para a categoria associada permitendo acesso aos detalhes da categoria do produto o que facilita operações relacionadas à categoria.

        // Imagem do produto em formato URL - armazena apenas o caminho/Url da imagem
        public string FotoUrl { get; set; } = null!; // Propriedade para a URL da foto do produto 
    }
}
