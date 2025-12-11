using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SenacStore.Domain.Entities;

namespace SenacStore.Application.Interfaces
{
    public interface IProdutoRepository
    {
        void Criar(Produto produto);  // Metodo para criar um novo produto
        void Atualizar(Produto produto); // Metodo para atualizar um produto
        void Deletar(Guid id); // Metodo para deletar um produto pelo seu ID
        Produto ObterPorId(Guid id); // Metodo para obter um produto pelo seu ID
        List<Produto> ObterTodos(); // Metodo para obter todos os produtos
    }
}
// Esta interface define o contrato para o repositório de produtos, incluindo métodos para criar, atualizar, deletar e obter produtos por ID, além de obter todos os produtos.