namespace CRUD
{
    partial class selectId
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
            txt_id = new TextBox();
            txt_nome = new TextBox();
            txt_email = new TextBox();
            lbl_id = new Label();
            lbl_nome = new Label();
            lbl_email = new Label();
            button1 = new Button();
            btn_atualizar = new Button();
            btn_voltar = new Button();
            SuspendLayout();
            // 
            // txt_id
            // 
            txt_id.Location = new Point(341, 91);
            txt_id.Name = "txt_id";
            txt_id.Size = new Size(195, 23);
            txt_id.TabIndex = 0;
            // 
            // txt_nome
            // 
            txt_nome.Location = new Point(341, 142);
            txt_nome.Name = "txt_nome";
            txt_nome.ReadOnly = true;
            txt_nome.Size = new Size(195, 23);
            txt_nome.TabIndex = 1;
            // 
            // txt_email
            // 
            txt_email.Location = new Point(341, 191);
            txt_email.Name = "txt_email";
            txt_email.ReadOnly = true;
            txt_email.Size = new Size(195, 23);
            txt_email.TabIndex = 2;
            // 
            // lbl_id
            // 
            lbl_id.Font = new Font("Segoe UI", 12F);
            lbl_id.Location = new Point(151, 89);
            lbl_id.Name = "lbl_id";
            lbl_id.Size = new Size(159, 23);
            lbl_id.TabIndex = 3;
            lbl_id.Text = "Insira o ID do usuário";
            // 
            // lbl_nome
            // 
            lbl_nome.Font = new Font("Segoe UI", 12F);
            lbl_nome.Location = new Point(151, 142);
            lbl_nome.Name = "lbl_nome";
            lbl_nome.Size = new Size(159, 23);
            lbl_nome.TabIndex = 4;
            lbl_nome.Text = "Nome usuário";
            // 
            // lbl_email
            // 
            lbl_email.Font = new Font("Segoe UI", 12F);
            lbl_email.Location = new Point(151, 191);
            lbl_email.Name = "lbl_email";
            lbl_email.Size = new Size(159, 23);
            lbl_email.TabIndex = 5;
            lbl_email.Text = "E-mail usuário";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 14F);
            button1.Location = new Point(151, 300);
            button1.Name = "button1";
            button1.Size = new Size(219, 63);
            button1.TabIndex = 6;
            button1.Text = "Pesquisar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btn_atualizar
            // 
            btn_atualizar.Font = new Font("Segoe UI", 14F);
            btn_atualizar.Location = new Point(376, 300);
            btn_atualizar.Name = "btn_atualizar";
            btn_atualizar.Size = new Size(219, 63);
            btn_atualizar.TabIndex = 7;
            btn_atualizar.Text = "Atualizar";
            btn_atualizar.UseVisualStyleBackColor = true;
            btn_atualizar.Click += btn_atualizar_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 14F);
            btn_voltar.Location = new Point(151, 369);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(444, 63);
            btn_voltar.TabIndex = 8;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // selectId
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_voltar);
            Controls.Add(btn_atualizar);
            Controls.Add(button1);
            Controls.Add(lbl_email);
            Controls.Add(lbl_nome);
            Controls.Add(lbl_id);
            Controls.Add(txt_email);
            Controls.Add(txt_nome);
            Controls.Add(txt_id);
            Name = "selectId";
            Text = "selectId";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_id;
        private TextBox txt_nome;
        private TextBox txt_email;
        private Label lbl_id;
        private Label lbl_nome;
        private Label lbl_email;
        private Button button1;
        private Button btn_atualizar;
        private Button btn_voltar;
    }
}