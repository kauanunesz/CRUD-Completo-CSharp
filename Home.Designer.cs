namespace CRUD
{
    partial class Home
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
            btn_selectId = new Button();
            btn_insert = new Button();
            btn_update = new Button();
            btn_delete = new Button();
            btn_select = new Button();
            btn_applicationDie = new Button();
            SuspendLayout();
            // 
            // btn_selectId
            // 
            btn_selectId.Font = new Font("Segoe UI", 14F);
            btn_selectId.Location = new Point(144, 128);
            btn_selectId.Name = "btn_selectId";
            btn_selectId.Size = new Size(236, 70);
            btn_selectId.TabIndex = 0;
            btn_selectId.Text = "Consulta por ID";
            btn_selectId.UseVisualStyleBackColor = true;
            btn_selectId.Click += btn_selectId_Click;
            // 
            // btn_insert
            // 
            btn_insert.Font = new Font("Segoe UI", 14F);
            btn_insert.Location = new Point(386, 128);
            btn_insert.Name = "btn_insert";
            btn_insert.Size = new Size(236, 70);
            btn_insert.TabIndex = 1;
            btn_insert.Text = "Inserir dados";
            btn_insert.UseVisualStyleBackColor = true;
            btn_insert.Click += btn_insert_Click;
            // 
            // btn_update
            // 
            btn_update.Font = new Font("Segoe UI", 14F);
            btn_update.Location = new Point(144, 204);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(236, 70);
            btn_update.TabIndex = 2;
            btn_update.Text = "Atualizar dados";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
            // 
            // btn_delete
            // 
            btn_delete.Font = new Font("Segoe UI", 14F);
            btn_delete.Location = new Point(386, 204);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(236, 70);
            btn_delete.TabIndex = 3;
            btn_delete.Text = "Deletar dados";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += btn_delete_Click;
            // 
            // btn_select
            // 
            btn_select.Font = new Font("Segoe UI", 14F);
            btn_select.Location = new Point(144, 52);
            btn_select.Name = "btn_select";
            btn_select.Size = new Size(478, 70);
            btn_select.TabIndex = 4;
            btn_select.Text = "Mostrar todos os dados";
            btn_select.UseVisualStyleBackColor = true;
            btn_select.Click += btn_select_Click;
            // 
            // btn_applicationDie
            // 
            btn_applicationDie.Font = new Font("Segoe UI", 14F);
            btn_applicationDie.Location = new Point(144, 280);
            btn_applicationDie.Name = "btn_applicationDie";
            btn_applicationDie.Size = new Size(478, 70);
            btn_applicationDie.TabIndex = 5;
            btn_applicationDie.Text = "Sair da aplicação";
            btn_applicationDie.UseVisualStyleBackColor = true;
            btn_applicationDie.Click += btn_applicationDie_Click;
            // 
            // Home
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_applicationDie);
            Controls.Add(btn_select);
            Controls.Add(btn_delete);
            Controls.Add(btn_update);
            Controls.Add(btn_insert);
            Controls.Add(btn_selectId);
            Name = "Home";
            Text = "Home";
            ResumeLayout(false);
        }

        #endregion

        private Button btn_selectId;
        private Button btn_insert;
        private Button btn_update;
        private Button btn_delete;
        private Button btn_select;
        private Button btn_applicationDie;
    }
}