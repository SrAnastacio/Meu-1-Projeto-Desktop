using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SenacStore.Domain.Entities;

namespace SenacStore.Application.Interfaces
{
    public interface IUsuarioRepository
    {
        void Criar(Usuario usuario); // Metodo para criar um novo usuário
        void Atualizar(Usuario usuario); // Metodo para atualizar um usuário
        void Deletar(Guid id); // Metodo para deletar um usuário pelo seu ID
        Usuario ObterPorId(Guid id);  // Metodo para obter um usuário pelo seu ID
        Usuario ObterPorEmail(string email); // Metodo para obter um usuário pelo seu email
        List<Usuario> ObterTodos(); // Metodo para obter todos os usuários
    }
}
// Esta interface define o contrato para o repositório de usuários, incluindo métodos para criar, atualizar, deletar e obter usuários por ID ou email, além de obter todos os usuários.