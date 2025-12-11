using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SenacStore.Application.Interfaces;
using SenacStore.Domain.Entities;

namespace SenacStore.UI
{
    public partial class frmUsuarios : Form
    {

        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ITipoUsuarioRepository _tipoUsuarioRepository;

        // Armazena o caminho relativo da foto do usuário
        private string _fotoRelativa;

        //Contrutor: recebe os repositórios com injeção manual via IoC
        public frmUsuarios(IUsuarioRepository usuarioRepo, ITipoUsuarioRepository tipoRepo)
        {
            InitializeComponent();
            guna2BorderlessForm1.ResizeForm = false;
            _usuarioRepository = usuarioRepo;
            _tipoUsuarioRepository = tipoRepo;
        }

        private void frmUsuarios_Load_1(object sender, EventArgs e)
        {
            var tipos = _tipoUsuarioRepository.ObterTodos(); // Obtém todos os tipos do repositório
            cboTipoUsuario.DataSource = tipos;               // Atribui DataSource ao ComboBox
            cboTipoUsuario.DisplayMember = "Nome";           // Propriedade exibida
            cboTipoUsuario.ValueMember = "Id";               // Valor associado (use para salvar)

        }

        private void pbFoto_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog();                       // Cria OpenFileDialog
            ofd.Filter = "Imagens|*.jpg;*.jpeg;*.png;*.bmp";             // Filtra tipos permitidos
            ofd.Title = "Selecione a foto do usuário";                  // Título do diálogo
            if (ofd.ShowDialog() != DialogResult.OK) return;            // Se cancelar, sai sem fazer nada

            try
            {
                // Carrega a imagem do ficheiro sem manter o ficheiro bloqueado
                using var imgTemp = Image.FromFile(ofd.FileName); // Abre arquivo (pode lançar)
                var img = new Bitmap(imgTemp);                   // Cria cópia (evita lock em arquivo)
                pbFoto.Image = img;                              // Mostra no PictureBox

                // Prepara nome do ficheiro usando o nome do utilizador (ou nome do ficheiro se nome vazio)
                var usuarioNome = string.IsNullOrWhiteSpace(txtNome.Text)
                    ? Path.GetFileNameWithoutExtension(ofd.FileName)
                    : txtNome.Text;
                var safeName = MakeSafeFileName(usuarioNome) + ".jpg"; // Gera nome seguro + .jpg

                // Pasta relativa dentro do diretório do executável: img/usuarios
                var pastaRelativa = Path.Combine("img", "usuarios");
                var pastaFisica = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, pastaRelativa);

                // Garante que a pasta física exista
                if (!Directory.Exists(pastaFisica))
                    Directory.CreateDirectory(pastaFisica);

                var destinoFisico = Path.Combine(pastaFisica, safeName); // Caminho físico final

                // Salva a imagem como JPG no destino (sobrescreve se já existir)
                img.Save(destinoFisico, ImageFormat.Jpeg);

                // Guarda o caminho relativo que será persistido no banco (usa '/' como separador)
                _fotoRelativa = Path.Combine(pastaRelativa, safeName).Replace('\\', '/');
            }
            catch (Exception ex)
            {
                // Mostra mensagem de erro caso ocorra qualquer exceção ao carregar/salvar imagem
                mdMessage.Show($"Erro ao carregar imagem: {ex.Message}", "Erro");
            }
        }
        // Função utilitária: substitui caracteres inválidos para nomes de ficheiro
        private static string MakeSafeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars(); // Caracteres que não são permitidos no nome de ficheiro
            var safe = new string(name.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()); // Substitui por '_'
                                                                                                 // Remove espaços no início/fim e troca espaços por underscore para evitar problemas
            return safe.Trim().Replace(' ', '_');
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            var usuario = new Usuario
            {
                Nome = txtNome.Text.Trim(),                         // Nome do usuário do TextBox
                Email = txtEmail.Text.Trim(),                       // Email do TextBox
                Senha = txtSenha.Text,                              // Senha (atenção: em claro aqui)
                TipoUsuarioId = (Guid)cboTipoUsuario.SelectedValue, // Tipo selecionado (GUID)
                FotoUrl = _fotoRelativa                              // Caminho relativo da foto (pode ser null)
            };

            _usuarioRepository.Criar(usuario); // Persiste usuário no repositório (DB)

            mdMessage.Show("Usuário salvo com sucesso!"); // Feedback ao usuário
        }
    }

}
