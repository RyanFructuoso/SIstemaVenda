using SistemaVenda.controle;
using SistemaVenda.Controller;
using SistemaVenda.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SistemaVenda.formulario
{
    public partial class frmRelatorio : Form
    {
        private VendaControle vendaControle;
        private Relatorio relatorio;
        public frmRelatorio()
        {
            InitializeComponent();
            vendaControle = new VendaControle();
            relatorio = new Relatorio();
        }

        private void btnGerarRelatorio_Click(object sender, EventArgs e)
        {
            int mes = Convert.ToInt32(this.lblMes.Text);
            int ano = Convert.ToInt32(this.lblAno.Text);
            try
            {
                List<Venda> lista = vendaControle.listarVendaMes(mes, ano);
                var documento = relatorio.gerarRelatorioMensal(lista);
                relatorio.salvarPdf(documento);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Data invalida");
            }
        }
    }
}
