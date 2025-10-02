namespace CRUD
{
    partial class Select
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
            btn_selecionar = new Button();
            btn_voltar = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(179, 71);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(458, 159);
            dataGridView1.TabIndex = 0;
            // 
            // btn_selecionar
            // 
            btn_selecionar.Font = new Font("Segoe UI", 14F);
            btn_selecionar.Location = new Point(179, 283);
            btn_selecionar.Name = "btn_selecionar";
            btn_selecionar.Size = new Size(219, 61);
            btn_selecionar.TabIndex = 1;
            btn_selecionar.Text = "Selecionar";
            btn_selecionar.UseVisualStyleBackColor = true;
            btn_selecionar.Click += btn_selecionar_Click;
            // 
            // btn_voltar
            // 
            btn_voltar.Font = new Font("Segoe UI", 14F);
            btn_voltar.Location = new Point(418, 283);
            btn_voltar.Name = "btn_voltar";
            btn_voltar.Size = new Size(219, 61);
            btn_voltar.TabIndex = 2;
            btn_voltar.Text = "Voltar";
            btn_voltar.UseVisualStyleBackColor = true;
            btn_voltar.Click += btn_voltar_Click;
            // 
            // Select
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_voltar);
            Controls.Add(btn_selecionar);
            Controls.Add(dataGridView1);
            Name = "Select";
            Text = "Select";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private Button btn_selecionar;
        private Button btn_voltar;
    }
}