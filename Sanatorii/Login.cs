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
using NpgsqlTypes;
namespace Sanatorii
{
    public partial class Login : Form
    {
        DataSet dset_ = new DataSet();
        public Login()
        {
            InitializeComponent();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 vhod1 = new Form1();
            vhod1.Show();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Datalayer dtable_ = new Datalayer();
            var login = LogTxt.Text;
            string password = Hashing.toSHA256(LogPass.Text);
           
            Client clientINFO = new Client();
            dtable_.connect();

            string qry = "select * from client_p where password='" + Hashing.toSHA256(LogPass.Text) + "' and username='" + login + "'";
            DataTable table = new DataTable();

            NpgsqlCommand comm_log = new NpgsqlCommand(qry, dtable_.GetConnection());
            NpgsqlDataAdapter adapter_log = new NpgsqlDataAdapter();

            comm_log.Parameters.Add("@username", NpgsqlTypes.NpgsqlDbType.Varchar).Value = LogTxt.Text;
            comm_log.Parameters.Add("@password", NpgsqlTypes.NpgsqlDbType.Varchar).Value = LogPass.Text;

            adapter_log.SelectCommand = comm_log;
            adapter_log.Fill(table);

            NpgsqlDataReader read_sql_log = null;
            read_sql_log = comm_log.ExecuteReader();
                
            try
            {
                while (read_sql_log.Read())
                {
                    clientINFO.id_c = Convert.ToInt32(read_sql_log["id_c"].ToString());
                    clientINFO.fam = read_sql_log["fam"].ToString();
                    clientINFO.name = read_sql_log["name"].ToString();
                    clientINFO.gorod = read_sql_log["gorod"].ToString();
                    clientINFO.god_r = read_sql_log["god_r"].ToString();
                    clientINFO.putevka = Convert.ToInt32(read_sql_log["putevka"].ToString());
                    clientINFO.password = read_sql_log["password"].ToString();
                    clientINFO.username = read_sql_log["username"].ToString();
                    clientINFO.is_admin = read_sql_log["is_admin"].ToString();

                }
            }
            catch (Exception Ex)
            {
                dtable_.disconnect();
                MessageBox.Show(Ex.Message);

            }
            
            dtable_.disconnect();
            dtable_.connect();
            string sotr_data = "refresh materialized view newmview ; select * from client_p where username = @username;";
            DataTable table_data = new DataTable();
            NpgsqlCommand comm_data_user = new NpgsqlCommand(sotr_data, dtable_.GetConnection());
            NpgsqlDataAdapter adapter_data_user = new NpgsqlDataAdapter();

            comm_data_user.Parameters.Add("@username", NpgsqlTypes.NpgsqlDbType.Varchar).Value = LogTxt.Text;


            adapter_data_user.SelectCommand = comm_data_user;
            adapter_data_user.Fill(table_data);



            NpgsqlDataReader read_sql_data_user = null;
            read_sql_data_user = comm_data_user.ExecuteReader();
            try
            {
                while (read_sql_data_user.Read())
                {
                    
                    clientINFO.fam = read_sql_log["fam"].ToString();
                    clientINFO.name = read_sql_log["name"].ToString();
                    clientINFO.gorod = read_sql_log["gorod"].ToString();
                    clientINFO.god_r = read_sql_log["god_r"].ToString();
                    clientINFO.putevka = Convert.ToInt32(read_sql_log["putevka"].ToString());
                    clientINFO.password = read_sql_log["password"].ToString();
                    clientINFO.username = read_sql_log["username"].ToString();
                    clientINFO.is_admin = read_sql_log["is_admin"].ToString();
                }
            }
            catch (Exception Ex)
            {
                dtable_.disconnect();
                MessageBox.Show(Ex.Message);
            }

            if (table.Rows.Count > 0 && table_data.Rows.Count > 0)

            {
                MessageBox.Show($"{clientINFO.fam}, добро пожаловать!");
                dtable_.disconnect();
                this.Hide();
            }
            else
            {
                dtable_.disconnect();

                MessageBox.Show("Такого пользователя не существует");
            }
            switch (clientINFO.is_admin)
            {
                case "admin":
                    Main admin = new Main(clientINFO);
                    admin.Show();
                    break;
                case "user":
                    User form_ruk = new User(clientINFO);
                    form_ruk.Show();
                    break;
                default:
                    Console.WriteLine("non_role");

                    break;
            }
        }
        
        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                LogPass.UseSystemPasswordChar = false;
            }
            else
            {
                LogPass.UseSystemPasswordChar = true;
            }
        }

        private void LogPass_TextChanged(object sender, EventArgs e)
        {
            LogPass.UseSystemPasswordChar = true;

        }
    }
        
  
}
