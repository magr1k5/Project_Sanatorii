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
using System.Data.Common;
using System.Collections;
using iTextSharp.text.pdf;
using iTextSharp.text;
using System.IO;
//using System.Data.SqlClient;
namespace Sanatorii
{
   enum RowState
    {
        Existed,
        New,
        Modified,
        ModifiedNew,
        Deleted
    }

    public partial class Main : Form
    {
       
        Client _info;
        Datalayer dtable_ = new Datalayer();
        Datalayer dl;
        DataSet dset_ = new DataSet();
        int selectedRow;
        public Main(Client info)
        {
            _info = info;
            InitializeComponent();
        }
        
        private void CreateColumns()
        {
            dataGridView1.Columns.Add("id_uslugi", "Номер");
            dataGridView1.Columns.Add("cena", "Стоимость");
            dataGridView1.Columns.Add("nazv", "Название");
            dataGridView1.Columns.Add("fam", "Фамилия");
            dataGridView1.Columns.Add("name", "Имя");
            dataGridView1.Columns.Add("dolznost", "Специальность");
            dataGridView1.Columns.Add("IsNew", String.Empty);
        }
        
        private void ReadSingleRow(DataGridView dgw, IDataRecord record)
        {
            dgw.Rows.Add(record.GetInt32(0), record.GetInt32(1), record.GetString(2), record.GetString(3), record.GetString(4), record.GetString(5), RowState.ModifiedNew);
        }

        private void RefreshDataGrid(DataGridView dgw)
        {
            dgw.Rows.Clear();
            string queryREf = "refresh materialized view newmview";
            NpgsqlCommand command1 = new NpgsqlCommand(queryREf, dtable_.GetConnection());
            dtable_.connect();
            NpgsqlDataReader reader1 = command1.ExecuteReader();
            while (reader1.Read())
            {
                ReadSingleRow(dgw, reader1);
            }
            reader1.Close();

            dgw.Rows.Clear();
            
            string queryString = $"select * from newmview";
            NpgsqlCommand command = new NpgsqlCommand(queryString, dtable_.GetConnection());
            dtable_.connect();
            NpgsqlDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                ReadSingleRow(dgw, reader);
            }
            
            reader.Close();
        }
        private void CleareColumns()
        {
            txtUpdNumber.Text = "";
            txtUpdCena.Text = "";
            txtUpdNazv.Text = "";
            txtUpdFam.Text = "";
            txtUpdName.Text = "";
            txtUpdSpets.Text = "";

        }
      

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 vhod = new Form1();
            vhod.Show();
        }

        private void Main_Load(object sender, EventArgs e)
        {
            label3.Text = $"{_info.fam}";
            label2.Text = $"{_info.name}";
            label1.Text = $"{_info.is_admin}";
            CreateColumns();
            RefreshDataGrid(dataGridView1);
           


        }

        private void button4_Click(object sender, EventArgs e)
        {
            
        }

        private void buttonNewRow_Click(object sender, EventArgs e)
        {
            this.Hide();
            Adminka logMain = new Adminka(_info);
            logMain.Show();

        }

        private void button6_Refresh_Click(object sender, EventArgs e)
        {
            RefreshDataGrid(dataGridView1);
            CleareColumns();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
            selectedRow = e.RowIndex;
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[selectedRow];

                txtUpdNumber.Text = row.Cells[0].Value.ToString();
                txtUpdCena.Text = row.Cells[1].Value.ToString();
                txtUpdNazv.Text = row.Cells[2].Value.ToString();
                txtUpdFam.Text = row.Cells[3].Value.ToString();
                txtUpdName.Text = row.Cells[4].Value.ToString();
                txtUpdSpets.Text = row.Cells[5].Value.ToString();

            }


        }
        private void Search(DataGridView dgw)
        {
            dgw.Rows.Clear();

            string search = $"select * from newmview where concat (Номер_Услуги, Стоимость, Название_Услуги, Фамилия_Врача, Имя_врача, Специальнность) like '%" + txtSearchBox.Text + "%'";
            NpgsqlCommand com = new NpgsqlCommand(search, dtable_.GetConnection());

            dtable_.connect();

            NpgsqlDataReader read = com.ExecuteReader();

            while(read.Read())
            {
                ReadSingleRow(dgw, read);
            }
            read.Close(); 
        }
        private void deleteRow()
        {
            int index = dataGridView1.CurrentCell.RowIndex;

            dataGridView1.Rows[index].Visible = false;

            if(dataGridView1.Rows[index].Cells[0].Value.ToString() == string.Empty)
            {
                dataGridView1.Rows[index].Cells[6].Value = RowState.Deleted;
                return;
            }
            dataGridView1.Rows[index].Cells[6].Value = RowState.Deleted;
        }
        private void Update()
        {
            dtable_.connect();

            for (int index = 0; index < dataGridView1.Rows.Count; index++)
            {
                var rowState = (RowState)dataGridView1.Rows[index].Cells[6].Value;

                if (rowState == RowState.Existed)
                    continue;
                if (rowState == RowState.Deleted)
                {
                    var id2 = Convert.ToInt16(dataGridView1.Rows[index].Cells[0].Value);
                    var deleteQuery2 = $"delete from uslugi u using raspisanie r, sotrudniki s where u.id_uslugi = r.ulsugi and r.id_raspisanie = s.raspisanie and id_uslugi = { id2 }";
                    var comman = new NpgsqlCommand(deleteQuery2, dtable_.GetConnection());
                    comman.ExecuteNonQuery();
                }
                if(rowState == RowState.Modified)
                {
                    var id = dataGridView1.Rows[index].Cells[0].Value.ToString();
                    var cena = dataGridView1.Rows[index].Cells[1].Value.ToString();
                    var nazv = dataGridView1.Rows[index].Cells[2].Value.ToString();
                    var fam = dataGridView1.Rows[index].Cells[3].Value.ToString();
                    var name = dataGridView1.Rows[index].Cells[4].Value.ToString();
                    var spets = dataGridView1.Rows[index].Cells[5].Value.ToString();



                    var changeQuery = $"update uslugi set cena = '{cena}', nazv = '{nazv}'  where id_uslugi = '{id}'";
                    var changeQuery2 = $"update sotrudniki set fam = '{fam}', name = '{name}'  where dolznost = '{spets}'";

                    var commandUpd = new NpgsqlCommand(changeQuery, dtable_.GetConnection());
                    commandUpd.ExecuteNonQuery();

                    var commandUpd2 = new NpgsqlCommand(changeQuery2, dtable_.GetConnection());
                    commandUpd2.ExecuteNonQuery();
                    
                }
                    
            }
            dtable_.disconnect();
        }


        private void txtSearchBox_TextChanged(object sender, EventArgs e)
        {
            Search(dataGridView1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            deleteRow();
           
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Update();
            
        }

        private void txtSearchBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
        private void Change()
        {
            var selectedRow = dataGridView1.CurrentCell.RowIndex;
            int id;
            var cena = txtUpdCena.Text;
            var nazv = txtUpdNazv.Text;
            var fam = txtUpdFam.Text;
            var name = txtUpdName.Text;
            var spets = txtUpdSpets.Text;

            if (dataGridView1.Rows[selectedRow].Cells[0].Value.ToString() != string.Empty)
            {
                if(int.TryParse(txtUpdNumber.Text, out id))
                {
                    dataGridView1.Rows[selectedRow].SetValues(id, cena, nazv, fam, name, spets);
                    dataGridView1.Rows[selectedRow].Cells[6].Value = RowState.Modified;
                }
                else
                {
                    MessageBox.Show("Цена и Номер должны быть числовыми");
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Change();
        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void buttonCLear_Click(object sender, EventArgs e)
        {
            CleareColumns();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            PdfPTable table = new PdfPTable(dataGridView1.ColumnCount);
            string FONT_LOCATION = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "times.ttf");
            BaseFont baseFont = BaseFont.CreateFont(FONT_LOCATION, BaseFont.IDENTITY_H, BaseFont.NOT_EMBEDDED);
            iTextSharp.text.Font text = new iTextSharp.text.Font(baseFont, 14, iTextSharp.text.Font.NORMAL);
            foreach (DataGridViewColumn column in dataGridView1.Columns)
            {
                PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, text));
                cell.BackgroundColor = new iTextSharp.text.BaseColor(240, 240, 240);
                table.AddCell(cell);
            }
            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(dataGridView1.Rows[i].Cells[j].Value.ToString(), text));
                    table.AddCell(cell);
                }
            }
            string folderPath = Path.Combine(Application.StartupPath, "DataGridViewExport.pdf");
            using (FileStream stream = new FileStream(folderPath + "DataGridViewExport.pdf", FileMode.Create))
            {
                Document pdfDoc = new Document(PageSize.A2, 10f, 10f, 10f, 0f);
                PdfWriter.GetInstance(pdfDoc, stream);
                pdfDoc.Open();
                pdfDoc.Add(table);
                pdfDoc.Close();
                stream.Close();
            }
        }

        private void txtUpdNumber_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
