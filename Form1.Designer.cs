namespace ExemploBDUpdate
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            bnt_AtivarBusca = new Button();
            btn_MostrarDados = new Button();
            btn_Buscar = new Button();
            lbl_Codigo = new Label();
            txt_Codigo = new TextBox();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(106, 62);
            dataGridView1.Margin = new Padding(3, 2, 3, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(462, 141);
            dataGridView1.TabIndex = 0;
            // 
            // bnt_AtivarBusca
            // 
            bnt_AtivarBusca.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            bnt_AtivarBusca.Location = new Point(106, 225);
            bnt_AtivarBusca.Margin = new Padding(3, 2, 3, 2);
            bnt_AtivarBusca.Name = "bnt_AtivarBusca";
            bnt_AtivarBusca.Size = new Size(224, 44);
            bnt_AtivarBusca.TabIndex = 1;
            bnt_AtivarBusca.Text = "Ativar Exclusão";
            bnt_AtivarBusca.UseVisualStyleBackColor = true;
            bnt_AtivarBusca.Click += bnt_AtivarBusca_Click;
            // 
            // btn_MostrarDados
            // 
            btn_MostrarDados.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btn_MostrarDados.Location = new Point(343, 225);
            btn_MostrarDados.Margin = new Padding(3, 2, 3, 2);
            btn_MostrarDados.Name = "btn_MostrarDados";
            btn_MostrarDados.Size = new Size(221, 44);
            btn_MostrarDados.TabIndex = 2;
            btn_MostrarDados.Text = "Mostrar Dados";
            btn_MostrarDados.UseVisualStyleBackColor = true;
            btn_MostrarDados.Click += btn_MostrarDados_Click;
            // 
            // btn_Buscar
            // 
            btn_Buscar.Enabled = false;
            btn_Buscar.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            btn_Buscar.Location = new Point(106, 328);
            btn_Buscar.Margin = new Padding(3, 2, 3, 2);
            btn_Buscar.Name = "btn_Buscar";
            btn_Buscar.Size = new Size(224, 35);
            btn_Buscar.TabIndex = 5;
            btn_Buscar.Text = "Excluir";
            btn_Buscar.UseVisualStyleBackColor = true;
            btn_Buscar.Click += btn_Buscar_Click;
            // 
            // lbl_Codigo
            // 
            lbl_Codigo.AutoSize = true;
            lbl_Codigo.Enabled = false;
            lbl_Codigo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lbl_Codigo.Location = new Point(106, 287);
            lbl_Codigo.Name = "lbl_Codigo";
            lbl_Codigo.Size = new Size(103, 19);
            lbl_Codigo.TabIndex = 8;
            lbl_Codigo.Text = "Id do Usuário:";
            // 
            // txt_Codigo
            // 
            txt_Codigo.Enabled = false;
            txt_Codigo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            txt_Codigo.Location = new Point(259, 285);
            txt_Codigo.Margin = new Padding(3, 2, 3, 2);
            txt_Codigo.Name = "txt_Codigo";
            txt_Codigo.Size = new Size(306, 26);
            txt_Codigo.TabIndex = 9;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            button1.Location = new Point(340, 328);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(224, 35);
            button1.TabIndex = 10;
            button1.Text = "Voltar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 396);
            Controls.Add(button1);
            Controls.Add(txt_Codigo);
            Controls.Add(lbl_Codigo);
            Controls.Add(btn_Buscar);
            Controls.Add(btn_MostrarDados);
            Controls.Add(bnt_AtivarBusca);
            Controls.Add(dataGridView1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button bnt_AtivarBusca;
        private Button btn_MostrarDados;
        private Button btn_Buscar;
        private Label lbl_Codigo;
        private TextBox txt_Codigo;
        private Button button1;
    }
}
