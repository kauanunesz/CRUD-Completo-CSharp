namespace CRUD
{
    partial class Update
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
            button1 = new Button();
            btn_select = new Button();
            lbl_id = new Label();
            txt_id = new TextBox();
            lbl_email = new Label();
            lbl_nome = new Label();
            txt_nome = new TextBox();
            txt_email = new TextBox();
            btn_atualizar = new Button();
            btn_voltar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(165, 38);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(437, 143);
            dataGridView1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 14F);
            button1.Location = new Point(165, 202);
            button1.Name = "button1";
            button1.Size = new Size(212, 64);
            button1.TabIndex = 1;
            button1.Text = "Ativar atualização";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btn_select
            // 
            btn_select.Font = new Font("Segoe UI", 14F);
            btn_select.Location = new Point(390, 202);
            btn_select.Name = "btn_select";
            btn_select.Size = new Size(212, 64);
            btn_select.TabIndex = 2;
            btn_select.Text = "Mostrar todos os dados";
            btn_select.UseVisualStyleBackColor = true;
            btn_select.Click += btn_select_Click;
            // 
            // lbl_id
            // 
            lbl_id.Enabled = false;
            lbl_id.Font = new Font("Segoe UI", 14F);
            lbl_id.Location = new Point(165, 288);
            lbl_id.Name = "lbl_id";
            lbl_id.Size = new Size(141, 23);
            lbl_id.TabIndex = 3;
            lbl_id.Text = "Id do Usuário:";
            // 
            // txt_id
            // 
            txt_id.Enabled = false;
            txt_id.Location = new Point(333, 292);
            txt_id.Name = "txt_id";
            txt_id.Size = new Size(269, 23);
            txt_id.TabIndex = 4;
            // 
            // lbl_email
            // 
            lbl_email.Enabled = false;
            lbl_email.Font = new Font("Segoe UI", 14F);
            lbl_email.Location = new Point(165, 362);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(170, 23);
            lbl_email.TabIndex = 5;
            lbl_email.Text = "E-mail do Usuário:";
            // 
            // lbl_nome
            // 
            lbl_nome.Enabled = false;
            lbl_nome.Font = new Font("Segoe UI", 14F);
            lbl_nome.Location = new Point(165, 326);
            lbl_nome.Name = "lbl_nome";
            lbl_nome.Size = new Size(170, 23);
            lbl_nome.TabIndex = 6;
            lbl_nome.Text = "Nome do Usuário:";
            // 
            // txt_nome
            // 
            txt_nome.Enabled = false;
            txt_nome.Location = new Point(333, 331);
            txt_nome.Name = "txt_nome";
            txt_nome.Size = new Size(269, 23);
            txt_nome.TabIndex = 7;
            // 
            // txt_email
            // 
            txt_email.Enabled = false;
            txt_email.Location = new Point(333, 367);
            txt_email.Name = "txt_email";
            txt_email.Size = new Size(269, 23);
            txt_email.TabIndex = 8;
            // 
            // btn_atualizar
            // 
            btn_atualizar.Enabled = false;
            btn_atualizar.Font = new Font("Segoe UI", 14F);
            btn_atualizar.Location = new Point(154, 405);
            btn_atualizar.Name = "btn_atualizar";
            btn_atualizar.Size = new Size(223, 64);
            btn_atualizar.TabIndex = 9;
            btn_atualizar.Text = "Atualizar";
            btn_atualizar.UseVisualStyleBackColor = true;
            btn_atualizar.Click += btn_atualizar_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 14F);
            btn_voltar.Location = new Point(383, 405);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(223, 64);
            btn_voltar.TabIndex = 10;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // Update
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 489);
            Controls.Add(btn_voltar);
            Controls.Add(btn_atualizar);
            Controls.Add(txt_email);
            Controls.Add(txt_nome);
            Controls.Add(lbl_nome);
            Controls.Add(lbl_email);
            Controls.Add(txt_id);
            Controls.Add(lbl_id);
            Controls.Add(btn_select);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Name = "Update";
            Text = "Update";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Button button1;
        private Button btn_select;
        private Label lbl_id;
        private TextBox txt_id;
        private Label lbl_email;
        private Label lbl_nome;
        private TextBox txt_nome;
        private TextBox txt_email;
        private Button btn_atualizar;
        private Button btn_voltar;
    }
}