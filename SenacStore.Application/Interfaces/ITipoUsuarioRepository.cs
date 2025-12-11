using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SenacStore.Domain.Entities;

namespace SenacStore.Application.Interfaces
{
    public interface ITipoUsuarioRepository
    {
        void Criar(TipoUsuario tipo); // Metodo para criar um novo tipo de usuário
        void Atualizar(TipoUsuario tipo); // Metodo para atualizar um tipo de usuário
        void Deletar(Guid id); // Metodo para deletar um tipo de usuário pelo seu ID
        TipoUsuario ObterPorId(Guid id); // Metodo para obter um tipo de usuário pelo seu ID
        List<TipoUsuario> ObterTodos(); //  Metodo para obter todos os tipos de usuários

    }
}
// Aqui é definido o contrato para o repositório de tipos de usuários, incluindo métodos para criar, atualizar, deletar e obter tipos de usuários.