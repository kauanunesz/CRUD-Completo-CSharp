using ExemploBDUpdate;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD
{
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void btn_applicationDie_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_select_Click(object sender, EventArgs e)
        {
            Select selectApp = new Select();
            this.Hide();
            selectApp.ShowDialog();
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            Form1 delete = new Form1();
            this.Hide();
            delete.ShowDialog();
        }

        private void btn_selectId_Click(object sender, EventArgs e)
        {
            selectId selectId = new selectId();
            this.Hide();
            selectId.ShowDialog();
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            Update update = new Update();
            this.Hide();
            update.ShowDialog();
        }

        private void btn_insert_Click(object sender, EventArgs e)
        {
            Insert insert = new Insert();
            this.Hide();
            insert.ShowDialog();
        }
    }
}
