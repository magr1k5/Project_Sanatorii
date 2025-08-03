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
    public partial class DobavUsluga : Form
    {
        private readonly Client _info;
        Datalayer dtable_ = new Datalayer();
        public DobavUsluga(Client info)
        {
            _info = info;
            InitializeComponent();
        }

        private void DobavUsluga_Load(object sender, EventArgs e)
        {
            dtable_.connect();
            string Sql = "select  id_uslugi,nazv from uslugi";
            NpgsqlCommand cmd = new NpgsqlCommand(Sql, dtable_.GetConnection());
            DataTable dt = new DataTable();
            NpgsqlDataAdapter adapter_log = new NpgsqlDataAdapter(cmd);
            adapter_log.Fill(dt);
            comboNAZV.DataSource = dt.AsDataView();
            comboNAZV.DisplayMember = "nazv";
            comboNAZV.ValueMember = "id_uslugi";
            NpgsqlDataReader DR = cmd.ExecuteReader();
            int IDA = (int)comboNAZV.SelectedValue;
            while (DR.Read())
            {
                //comboNAZV.Items.Add(DR[0].ToString());

            }
            dtable_.disconnect();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            User vhod = new User(_info);
            vhod.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dtable_.connect();
            int num;
            var sotr = txtNumVrach.Text;
            int IDA = (int)comboNAZV.SelectedValue;
            if (int.TryParse(textBox1NUM.Text, out num))
            {
                var AddQUery = $"insert into raspisanie (id_raspisanie, vrachi, ulsugi) values ('{num}', '{sotr}', '{IDA}')";
                var AddQuery3 = $"refresh MATERIALIZED view 	 newmview_1  ";
                var command = new NpgsqlCommand(AddQUery, dtable_.GetConnection());
                var command3 = new NpgsqlCommand(AddQuery3, dtable_.GetConnection());
                command.ExecuteNonQuery();
                command3.ExecuteNonQuery();

                MessageBox.Show("Запись успешно добавлена!", "Здорово!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Ошибка в добавлении записи!", "Провал!", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            dtable_.disconnect();
        }

        private void textBox1NUM_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }

        private void txtNumVrach_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNumVrach_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((char)e.KeyChar == (Char)Keys.Back) return;
            if (char.IsDigit(e.KeyChar)) return;
            e.Handled = true;
        }
    }
}
