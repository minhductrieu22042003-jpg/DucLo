using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;
using System.Reflection.Emit;

namespace DucLo
{
    public partial class DucLo_TraSach : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT MuonSach.ID_Muon, MuonSach.NgayMuon, MuonSach.NgayHenTra, MuonSach.NgayTra, MuonSach.TinhTrang, MuonSach.SoTienPhat FROM MuonSach WHERE (((MuonSach.Tra)=Yes))", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        public void updateDLSachT(int SLSachMuon, string id_Sach)
        {
            OleDbConnection conn = new OleDbConnection();
            string sql = string.Format("UPDATE Sach SET SoBan = SoBan + {0} WHERE ID_Sach = '{1}'", SLSachMuon, id_Sach);
            using (OleDbCommand cmd = new OleDbCommand(sql, conn))
            {
                try
                {
                    int rowsAffected = cmd.ExecuteNonQuery();                    
                }
                catch (OleDbException ex)
                {         
                }
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            /*int giasach = Data.Name; // Replace Data.Name with appropriate value
            int num = 0;

            DateTime dval = DateTime.ParseExact(TextBox4.Text, "dd/MM/yyyy", CultureInfo.InvariantCulture);
            TimeSpan t = dval - Data.Age; // Replace Data.Age with appropriate DateTime value
            int p = 0;

            if (string.IsNullOrEmpty(TextBox2.Text))
            {
                p = 0;
            }

            if (t.Days > 0)
            {
                num = (int)(giasach * 0.1) * t.Days + p;
            }

            string demo = "Yes";
            string connectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=your_database.mdb";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();
                string sql = @"UPDATE MuonSach SET SoTienPhat = ?, TinhTrang = ?, NgayTra = ?, Tra = ? WHERE ID_Muon = ?";
                using (OleDbCommand cmd = new OleDbCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@p1", num);
                    cmd.Parameters.AddWithValue("@p2", TextBox1.Text);
                    cmd.Parameters.AddWithValue("@p3", dval.ToString("dd/MM/yyyy"));
                    cmd.Parameters.AddWithValue("@p4", demo);
                    //cmd.Parameters.AddWithValue("@p5", label4.Text);

                    cmd.ExecuteNonQuery();
                }
            }*/

            int giasach = int.Parse(Request.QueryString["Name"]); // Get data from query string or session state
            int num = 0;

            DateTime dval = TextBox4.Text; // Ensure you have an ASP.NET control for date selection

            TimeSpan t = dval - DateTime.Parse(Request.QueryString["Age"]); // Get data from query string or session state
            int p = string.IsNullOrEmpty(TextBox1.Text) ? 0 : int.Parse(TextBox1.Text);

            if (t.Days > 0)
            {
                num = (int)(giasach * 0.1) * t.Days + p;
            }

            string demo = "Yes";
            string updateSql = string.Format(@"UPDATE MuonSach SET SoTienPhat = {0}, TinhTrang = '{1}', NgayTra = '{2}', Tra = '{3}' WHERE ID_Muon = '{4}'",
                num, TextBox1.Text, dval.ToString("dd/MM/yyyy"), demo, TextBox4.Text);

            string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\Library_Management_3rd_Ses2.accdb";
            using (OleDbConnection conn = new OleDbConnection(connectionString))
            {
                conn.Open();

            }
        }

        protected void GridView1_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName == "Select")
            {
                // Lấy số dòng (index) của hàng được nhấn
                int index = Convert.ToInt32(e.CommandArgument);

                // Lấy hàng tương ứng trong GridView
                GridViewRow selectedRow = GridView1.Rows[index];

                // Lấy giá trị từ ô đầu tiên (hoặc ô mong muốn)
                string selectedData2 = selectedRow.Cells[5].Text;
                string selectedData1 = selectedRow.Cells[1].Text;
                string selectedData3 = selectedRow.Cells[6].Text;
                string selectedData4 = selectedRow.Cells[4].Text;

                // Hiển thị giá trị trong TextBox
                TextBox1.Text = selectedData2;
                TextBox3.Text = selectedData1;
                TextBox2.Text = selectedData3;
                TextBox4.Text = selectedData4;
            }
        }
    }
}