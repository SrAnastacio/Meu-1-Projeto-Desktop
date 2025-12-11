using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SenacStore.Application.Interfaces;
using SenacStore.Domain.Entities;
using SenacStore.UI.Navigation;

namespace SenacStore.UI.UserControls
{
    public partial class ucCategorias : UserControl
    {

        private readonly ICrudNavigator _nav;
        private readonly ICategoriaRepository _repo; // Injeção de dependência do repositório
        private readonly Guid? _id;

        public ucCategorias(ICrudNavigator nav, ICategoriaRepository repo, Guid? id = null)
        {
            InitializeComponent();
            _nav = nav;
            _repo = repo;
            _id = id;

            if (_id.HasValue)
            {
                CarregarCategoria(_id.Value); // Carrega dados da categoria para edição
            }
        }

        // Carrega os dados da categoria para edição
        private void CarregarCategoria(Guid id)
        {
            var c = _repo.ObterPorId(id); // Obtém a categoria do repositório
            if (c == null) return; // Se não encontrada, sai do método
            txtNome.Text = c.Nome; // Preenche o campo de texto com o nome da categoria

        }



        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                //MessageBox.Show("Nome obrigatório !!!");
                mdMessage.Show("Nome obrigatório !!!");
                return;
            }
            if (_id.HasValue)
            {
                var c = _repo.ObterPorId(_id.Value);
                c.Nome = txtNome.Text.Trim();
                _repo.Atualizar(c);
            }
            else
            {
                var novo = new Categoria
                {
                    Id = Guid.NewGuid(), // Gerar um novo ID único
                    Nome = txtNome.Text.Trim() // Atribuir o nome da categoria a partir do TextBox
                };
                _repo.Criar(novo);
            }

            _nav.Voltar(); // Navegar de volta após salvar
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            _nav.Voltar(); // Navegar de volta ao cancelar
        }
    }
}


