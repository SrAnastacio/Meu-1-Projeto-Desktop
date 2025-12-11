using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SenacStore.Domain.Entities;

namespace SenacStore.Application.Interfaces
{
    public interface ICategoriaRepository
    {
        void Criar(Categoria categoria); // Metodo para criar uma nova categoria
        void Atualizar(Categoria categoria); // Metodo para atualizar uma categoria
        void Deletar(Guid id); // Metodo para deletar uma categoria pelo seu ID
        Categoria ObterPorId(Guid id); // Metodo para obter uma categoria pelo seu ID
        List<Categoria> ObterTodos(); // Metodo para obter todas as categorias
    }
}
// Esta parte é responsavel por definir o contrato para o repositório de categorias, incluindo métodos para criar, atualizar, deletar e obter categorias.