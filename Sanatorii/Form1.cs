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
    public partial class Form1 : Form
    {
       private readonly Client _info;
        public Form1()
        {
           
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Registration registerForm = new Registration(_info);
            registerForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            Login loginForm = new Login();
            loginForm.Show();



        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }

    public class Datalayer
    {


        
        NpgsqlCommand cmd_;
        NpgsqlConnection conn_;
        NpgsqlDataReader reader_;
        DataTable dtable_;
        // DataSet dset_;
        private DataSet dset_ = null;

        public string getmessage { get; set; }
        public Datalayer()
        {

            conn_ = new NpgsqlConnection("User Id=st0902;Host=172.20.8.6;Database=SanatoriyUriadnickov;Port=5432;password=pwd0902;");
            cmd_ = new NpgsqlCommand();
            dtable_ = new DataTable();
            dset_ = new DataSet();


        }

        public bool connect()
        {
            try
            {
                conn_.Open();
                getmessage = "Успшеное подключение";
                return true;

            }
            catch (Exception ex)
            {
                getmessage = "Ошибка подключения" + ex.Message;
                return false;
            }

        }
        public bool disconnect()
        {
            try
            {
                conn_.Close();
                return true;
            }
            catch (Exception ex)
            {

                return false;
            }
        }
        public NpgsqlConnection GetConnection()
        {
            return conn_;
        }

        public string InsertUpdateDeleteCreate(string query)
        {
            string ret = "";
            string allquerys = query.ToLower();

            try
            {
                cmd_.CommandText = query.ToLower();
                cmd_.Connection = conn_;
                connect();
                cmd_.ExecuteNonQuery();

                if (allquerys.ToLower().Contains("insert into"))
                {
                    ret = getmessage = (" Успешно добавлено ");
                }
                else if (allquerys.Contains("Delete from"))
                {
                    ret = getmessage = ("Успешно удалено");
                }
                else if (allquerys.Contains("Update into") && allquerys.Contains("set"))
                {
                    ret = getmessage = ("Успешно Обновлено");
                }
                else if (allquerys.Contains("Creat table"))
                {
                    ret = getmessage = ("Успешное создание таблицы");
                }

            }
            catch (Exception exp)
            {

                ret = getmessage = "failed to execute" + query + "\n resoin :" + exp.Message;
            }
            finally { disconnect(); }
            return ret;
        }


        public string getsingleColumnValueByIndex(string query, out string columndata, int index)

        {

            string ret, val = null;

            try
            {

                cmd_.Connection = conn_;
                cmd_.CommandText = query;

                connect();
                reader_ = cmd_.ExecuteReader();

                while (reader_.Read())
                {

                    val = reader_[index].ToString();

                }


                ret = "Операция прошла успешно!";
                getmessage = "values successfully got from getSingleValueAsArrayByindex() function";
            }
            catch (Exception exp)
            {
                ret = "Error in datalayer -> getSingleValueAsArrayByIndex() Reason:" + exp.Message;
                getmessage = "Error in datalayer getSingleValueAsArrayByIndex() for reader_ \n" + exp.Message;

            }
            finally
            {
                disconnect();
            }
            
            columndata = val;
            return ret;
            
        }

    }
    
   
}
