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
    enum RowState1
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }
    public partial class User : Form
    {
        Client _info;
        Datalayer dtable_ = new Datalayer();
        Datalayer dl;
        DataSet dset_ = new DataSet();
        int selectedRow;
        public User(Client info)
        {
            _info = info;
            InitializeComponent();
        }
        private void CreateColumns()
        {
            dataGridView1.Columns.Add("id_c", "Ваш_Номер");
            dataGridView1.Columns.Add("id_sotrudnik", "Номер_Сотрудника");
            dataGridView1.Columns.Add("uslovia", "Условия");
            dataGridView1.Columns.Add("nazv", "Название_Санатория");
            dataGridView1.Columns.Add("nazv", "Название_Услуги");
            dataGridView1.Columns.Add("cena", "Цена");
            dataGridView1.Columns.Add("IsNew", String.Empty);
        }
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetInt32(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetInt32(5), RowState1.ModifiedNew);
        }
        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string queryREf = "refresh materialized view newmview_1";
            NpgsqlCommand command1 = new NpgsqlCommand(queryREf, dtable_.GetConnection());
            dtable_.connect();
            NpgsqlDataReader reader1 = command1.ExecuteReader();
            while (reader1.Read())
            {
                ReadSingleRow(dgw, reader1);
            }
            reader1.Close();

            dgw.Rows.Clear();
           
            string queryString = $"select * from newmview_1 where Ваш_Номер = {_info.id_c}";
            NpgsqlCommand command = new NpgsqlCommand(queryString, dtable_.GetConnection());
            dtable_.connect();
            NpgsqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }

            reader.Close();
        }
        private void User_Load(object sender, EventArgs e)
        {
            label3.Text = $"{_info.name}";
            label2.Text = $"{_info.fam}";
            label1.Text = $"{_info.is_admin}";
            CreateColumns();
            RefreshDataGrid(dataGridView1);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 vhod = new Form1();
            vhod.Show();
        }
        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string search = $"select * from newmview_1 where concat (Ваш_Номер,Номер_Сотрудника,Условия, Название_Санатория, Название_Услуги,Цена) like '%" + txtSearchBox.Text + "%'";
            NpgsqlCommand com = new NpgsqlCommand(search, dtable_.GetConnection());

            dtable_.connect();

            NpgsqlDataReader read = com.ExecuteReader();

            while (read.Read())
            {
                ReadSingleRow(dgw, read);
            }
            read.Close();
        }
        private void CleareColumns()
        {
            txtUNIC_ID.Text = "";
            txtID_SOTR.Text = "";
            txtUSLOVIA.Text = "";
            txtNAZVSANA.Text = "";
            txtNAZVUSLUGI.Text = "";
            txtCENA.Text = "";
        }
        private void txtSearchBox_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView1);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            selectedRow = e.RowIndex;
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                txtUNIC_ID.Text = row.Cells[0].Value.ToString();
                txtID_SOTR.Text = row.Cells[1].Value.ToString();
                txtUSLOVIA.Text = row.Cells[2].Value.ToString();
                txtNAZVSANA.Text = row.Cells[3].Value.ToString();
                txtNAZVUSLUGI.Text = row.Cells[4].Value.ToString();
                txtCENA.Text = row.Cells[5].Value.ToString();

            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void button6_Refresh_Click(object sender, EventArgs e)
        {
            CleareColumns();
            RefreshDataGrid(dataGridView1);
        }

        private void buttonCLear_Click(object sender, EventArgs e)
        {
            CleareColumns();
        }

        private void buttonNewRow_Click(object sender, EventArgs e)
        {
            this.Hide();
            DobavUsluga logMain = new DobavUsluga(_info);
            logMain.Show();
        }
    }
}
