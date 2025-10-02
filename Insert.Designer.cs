namespace CRUD
{
    partial class Insert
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
            dataGridView1 = new DataGridView();
            btn_cadastrar = new Button();
            btn_selecionar = new Button();
            btn_voltar = new Button();
            btn_confirmar = new Button();
            lbl_nome = new Label();
            txt_email = new TextBox();
            lbl_email = new Label();
            txt_nome = new TextBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(161, 40);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(439, 136);
            dataGridView1.TabIndex = 0;
            // 
            // btn_cadastrar
            // 
            btn_cadastrar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btn_cadastrar.Location = new Point(161, 196);
            btn_cadastrar.Name = "btn_cadastrar";
            btn_cadastrar.Size = new Size(211, 55);
            btn_cadastrar.TabIndex = 1;
            btn_cadastrar.Text = "Cadastrar";
            btn_cadastrar.UseVisualStyleBackColor = true;
            btn_cadastrar.Click += btn_cadastrar_Click;
            // 
            // btn_selecionar
            // 
            btn_selecionar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btn_selecionar.Location = new Point(387, 196);
            btn_selecionar.Name = "btn_selecionar";
            btn_selecionar.Size = new Size(213, 55);
            btn_selecionar.TabIndex = 2;
            btn_selecionar.Text = "Mostrar Dados: ";
            btn_selecionar.UseVisualStyleBackColor = true;
            btn_selecionar.Click += btn_selecionar_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btn_voltar.Location = new Point(387, 346);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(213, 55);
            btn_voltar.TabIndex = 9;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // btn_confirmar
            // 
            btn_confirmar.Enabled = false;
            btn_confirmar.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            btn_confirmar.Location = new Point(161, 346);
            btn_confirmar.Name = "btn_confirmar";
            btn_confirmar.Size = new Size(211, 55);
            btn_confirmar.TabIndex = 8;
            btn_confirmar.Text = "Confirmar";
            btn_confirmar.UseVisualStyleBackColor = true;
            btn_confirmar.Click += btn_confirmar_Click;
            // 
            // lbl_nome
            // 
            lbl_nome.Enabled = false;
            lbl_nome.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lbl_nome.Location = new Point(161, 272);
            lbl_nome.Name = "lbl_nome";
            lbl_nome.Size = new Size(159, 23);
            lbl_nome.TabIndex = 3;
            lbl_nome.Text = "Informe o nome: ";
            // 
            // txt_email
            // 
            txt_email.Enabled = false;
            txt_email.Location = new Point(310, 308);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(290, 23);
            txt_email.TabIndex = 6;
            // 
            // lbl_email
            // 
            lbl_email.Enabled = false;
            lbl_email.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            lbl_email.Location = new Point(161, 307);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(159, 23);
            lbl_email.TabIndex = 5;
            lbl_email.Text = "Informe o E-mail: ";
            // 
            // txt_nome
            // 
            txt_nome.Enabled = false;
            txt_nome.Location = new Point(310, 272);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(290, 23);
            txt_nome.TabIndex = 4;
            // 
            // Insert
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 498);
            Controls.Add(btn_voltar);
            Controls.Add(btn_confirmar);
            Controls.Add(txt_email);
            Controls.Add(lbl_email);
            Controls.Add(txt_nome);
            Controls.Add(lbl_nome);
            Controls.Add(btn_selecionar);
            Controls.Add(btn_cadastrar);
            Controls.Add(dataGridView1);
            Name = "Insert";
            Text = "Insert";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btn_cadastrar;
        private Button btn_selecionar;
        private Button btn_voltar;
        private Button btn_confirmar;
        private Label lbl_nome;
        private TextBox txt_email;
        private Label lbl_email;
        private TextBox txt_nome;
    }
}