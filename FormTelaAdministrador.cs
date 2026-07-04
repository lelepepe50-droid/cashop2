using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Car_Shop
{
    public partial class FormTelaAdministrador : Form
    {
        public FormTelaAdministrador()
        {
            InitializeComponent();
        }

        private void btnGerenciamentoCliente_Click(object sender, EventArgs e)
        {
            FormClientes tela = new FormClientes();
            tela.ShowDialog();
        }

        private void btnGerenciamentoVendedor_Click(object sender, EventArgs e)
        {
            FormVendedor tela = new FormVendedor();
            tela.ShowDialog();
        }

        private void btnGerenciamentoVeiculos_Click(object sender, EventArgs e)
        {
            FormVeiculos tela = new FormVeiculos();
            tela.ShowDialog();
        }

        private void btnEncerreSessao_Click(object sender, EventArgs e)
        {
            Form1 login = new Form1();

            this.Hide();
            login.Show();
            this.Close();
        }
    }
}