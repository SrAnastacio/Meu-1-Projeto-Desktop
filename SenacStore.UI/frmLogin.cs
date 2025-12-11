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
using SenacStore.Infrastructure.IoC;

namespace SenacStore.UI
{
    public partial class frmLogin : Form
    {

        private readonly IUsuarioRepository _usuarioRepository;

        public frmLogin(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
            InitializeComponent();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {

        }

        private void não_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel1_Click(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
            frmUsuarios formularioCadastro = new frmUsuarios(IoC.UsuarioRepository(),IoC.TipoUsuarioRepository());
            formularioCadastro.Show();
        }

        private void btnFechar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
