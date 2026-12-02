namespace SistemaVenda.formulario
{
    partial class frmRelatorio
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnGerarRelatorio = new Button();
            lblMes = new TextBox();
            lblAno = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnGerarRelatorio
            // 
            btnGerarRelatorio.Location = new Point(320, 192);
            btnGerarRelatorio.Name = "btnGerarRelatorio";
            btnGerarRelatorio.Size = new Size(118, 74);
            btnGerarRelatorio.TabIndex = 0;
            btnGerarRelatorio.Text = "Relatório";
            btnGerarRelatorio.UseVisualStyleBackColor = true;
            btnGerarRelatorio.Click += btnGerarRelatorio_Click;
            // 
            // lblMes
            // 
            lblMes.Location = new Point(241, 152);
            lblMes.Name = "lblMes";
            lblMes.PlaceholderText = "ex: 10";
            lblMes.Size = new Size(118, 23);
            lblMes.TabIndex = 1;
            lblMes.Tag = "";
            // 
            // lblAno
            // 
            lblAno.Location = new Point(394, 152);
            lblAno.Name = "lblAno";
            lblAno.PlaceholderText = "ex: 2026";
            lblAno.Size = new Size(118, 23);
            lblAno.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(282, 134);
            label1.Name = "label1";
            label1.Size = new Size(29, 15);
            label1.TabIndex = 3;
            label1.Text = "Mês";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(435, 134);
            label2.Name = "label2";
            label2.Size = new Size(29, 15);
            label2.TabIndex = 4;
            label2.Text = "Ano";
            // 
            // frmRelatorio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblAno);
            Controls.Add(lblMes);
            Controls.Add(btnGerarRelatorio);
            Name = "frmRelatorio";
            Text = "Relatório";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGerarRelatorio;
        private TextBox lblMes;
        private TextBox lblAno;
        private Label label1;
        private Label label2;
    }
}