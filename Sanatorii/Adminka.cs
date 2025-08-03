using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;
namespace Sanatorii
{
    public partial class Adminka : Form
    {
        private readonly Client _info;
        Datalayer dtable_ = new Datalayer();
        public Adminka(Client info)
        {
            _info = info;
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            dtable_.connect();

            int num;
            var stoim = textBox2Count.Text;
            var nazv = textBox3Name.Text;
            var fam = textBox4FamV.Text;
            var name = textBox5NameV.Text;
            var spets = textBox6Spets.Text;

            var id_sotr = textBox1IDsotr.Text;
            var otch = textBox2Otch.Text;
            var god_r = txtgod_rS.Text;
            var raspis = textBox1NUmRaspis.Text;

            if (int.TryParse(textBox1Number.Text, out num))
            {
                var AddQUery = $"insert into uslugi (id_uslugi, cena, nazv) values ('{num}', '{stoim}', '{nazv}')";
                var AddQuery2 = $"insert into sotrudniki (id_sotrudnik, fam, name ,otchestvo, god_r, dolznost,raspisanie) values ('{id_sotr}','{fam}','{name}','{otch}','{god_r}','{spets}','{raspis}')";
                var AddQueryRas = $"insert into raspisanie (id_raspisanie, vrachi, ulsugi) values ('{raspis}','{id_sotr}','{num}')";
                var AddQuery3 = $"refresh MATERIALIZED view 	 newmview  ";
                
                var command = new NpgsqlCommand(AddQUery,  dtable_.GetConnection());
                var commandRas = new NpgsqlCommand(AddQueryRas, dtable_.GetConnection());
                var command2 = new NpgsqlCommand(AddQuery2, dtable_.GetConnection());

                var command3 = new NpgsqlCommand(AddQuery3, dtable_.GetConnection());
                
                command.ExecuteNonQuery();
                commandRas.ExecuteNonQuery();

                command2.ExecuteNonQuery();
                command3.ExecuteNonQuery();

                MessageBox.Show("Запись успешно добавлена!", "Здорово!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ошибка в добавлении записи!", "Провал!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            dtable_.disconnect();

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Main vhod = new Main(_info);
            vhod.Show();
        }

        private void textBox1NUmRaspis_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2Count_TextChanged(object sender, EventArgs e)
        {

        }

        private void Adminka_Load(object sender, EventArgs e)
        {

        }

        private void textBox4FamV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsLetter(e.KeyChar)) return;
            e.Handled = true;
        }

        private void textBox5NameV_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox5NameV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsLetter(e.KeyChar)) return;
            e.Handled = true;
        }

        private void textBox2Otch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsLetter(e.KeyChar)) return;
            e.Handled = true;
        }

        private void textBox6Spets_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsLetter(e.KeyChar)) return;
            e.Handled = true;
        }

        private void textBox3Name_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsLetter(e.KeyChar)) return;
            e.Handled = true;
        }

        private void textBox1IDsotr_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }

        private void textBox1Number_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBox1Number_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }

        private void textBox2Count_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }

        private void textBox1NUmRaspis_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }
    }
}
