using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
namespace Sanatorii
{

    public partial class Registration : Form
    {
        private readonly Client _info;
        Datalayer dl;
        DataTable dtable_ = new DataTable();
        public Registration(Client info)

        {
            _info = info;
            dl = new Datalayer();
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 vhod = new Form1();
            vhod.Show();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {



            if ((txtname.Text != "") && (txtfam.Text != "") && (txtcity.Text != "") && (txtgod_r.Text != "") && (txtlogincreate.Text != "") && (text_paswword.Text != "") && (txtPUTEVKA.Text != "")
                && (text_paswword.Text != "")) 
                //Regex.IsMatch(text_paswword.Text, "^(?=.*?[A-Z])(?=.*?[a-z])(?=.*?[0-9]).{8,}$"))
            {
                var login = txtlogincreate.Text;
                var password = Hashing.toSHA256(text_paswword.Text);
                string s_id;

                string qry = "insert into public.client_p (fam,name,gorod,god_r,password,username,is_admin,putevka" +
                ") values('" + txtname.Text + "','" + txtfam.Text + "','" + txtcity.Text + "','" + txtgod_r.Text + "','" + password + "','" + login + "','" + "user" + "','" + txtPUTEVKA.Text + "')";
                MessageBox.Show(dl.InsertUpdateDeleteCreate(qry), "Message");
                this.Hide();
                Form1 logMain = new Form1();
                logMain.Show();
            }

            else

            {

                MessageBox.Show("Данные введены некорректно. Пароль только на латинскими буквами, также он должен быть длиной не менее 8 символов и содержать заглавные буквы и цифры", "Error"

                , MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void Registration_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            {
                if (checkBox1.Checked)
                {
                    text_paswword.UseSystemPasswordChar = false;
                }
                else
                {
                    text_paswword.UseSystemPasswordChar = true;
                }
            }
        }

        private void text_paswword_TextChanged(object sender, EventArgs e)
        {
            text_paswword.UseSystemPasswordChar = true;

        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtfam_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtname_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsLetter(e.KeyChar))  return;
            e.Handled = true;
        }

        private void txtfam_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsLetter(e.KeyChar)) return;
            e.Handled = true;
        }

        private void txtcity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsLetter(e.KeyChar)) return;
            e.Handled = true;
        }

        private void txtPUTEVKA_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPUTEVKA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }

        private void txtgod_r_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
