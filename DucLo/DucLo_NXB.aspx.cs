using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace DucLo
{
    public partial class DucLo_NXB : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {
                OleDbConnection conn = new OleDbConnection();
                conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
                conn.Open();
                OleDbDataAdapter ad = new OleDbDataAdapter("SELECT NXB.ID_NXB, NXB.TenNXB, NXB.DiaChi, NXB.NgayThanhLap, NXB.Status\r\nFROM NXB;\r\n", conn);
                DataTable tb = new DataTable();
                ad.Fill(tb);
                GridView1.DataSource = tb;
                GridView1.DataBind();

                OleDbDataAdapter ad1 = new OleDbDataAdapter("SELECT * FROM NXB", conn);
                DataTable tb1 = new DataTable();
                ad1.Fill(tb1);
                DropDownList1.DataSource = tb1;
                DropDownList1.DataTextField = "TenNXB";
                DropDownList1.DataValueField = "ID_NXB";
                DropDownList1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = string.Format(@"INSERT INTO NXB(ID_NXB, TenNXB, DiaChi, NgayThanhLap, Status) VALUES('{0}','{1}','{2}','{3}','{4}')",
                TextBox1.Text, TextBox2.Text, TextBox3.Text, TextBox4.Text, TextBox5.Text);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT NXB.ID_NXB, NXB.TenNXB, NXB.DiaChi, NXB.NgayThanhLap, NXB.Status\r\nFROM NXB;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void Calendar1_SelectionChanged(object sender, EventArgs e)
        {
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = string.Format(@"SELECT * FROM NXB WHERE ID_NXB='{0}'", DropDownList1.SelectedValue);
            OleDbDataAdapter ad = new OleDbDataAdapter(sql, conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            if (tb.Rows.Count > 0)
            {
                TextBox1.Text = tb.Rows[0]["ID_NXB"].ToString();
                TextBox2.Text = tb.Rows[0]["TenNXB"].ToString();
                TextBox3.Text = tb.Rows[0]["DiaChi"].ToString();
                TextBox4.Text = tb.Rows[0]["NgayThanhLap"].ToString();
                TextBox5.Text = tb.Rows[0]["Status"].ToString();
            }
            conn.Close();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();

            string sql = string.Format(@"UPDATE NXB SET TenNXB='{0}', DiaChi='{1}', NgayThanhLap='{2}', Status='{3}' WHERE ID_NXB='{4}'",
                            TextBox2.Text, TextBox3.Text, TextBox4.Text, TextBox5.Text, DropDownList1.SelectedValue);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT NXB.ID_NXB, NXB.TenNXB, NXB.DiaChi, NXB.NgayThanhLap, NXB.Status\r\nFROM NXB;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = string.Format(@"DELETE FROM NXB WHERE ID_NXB='{0}'", DropDownList1.SelectedValue);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT NXB.ID_NXB, NXB.TenNXB, NXB.DiaChi, NXB.NgayThanhLap, NXB.Status\r\nFROM NXB;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {

        }
        protected void TextBox5_TextChanged(object sender, EventArgs e)
        {

        }


        protected void Button4_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = @"SELECT NXB.ID_NXB, NXB.TenNXB, NXB.DiaChi, NXB.NgayThanhLap, NXB.Status FROM NXB";
            string dk = "1=1";
            if (TextBox1.Text.Trim() != "") dk = dk + string.Format(" and ID_NXB='{0}'", TextBox1.Text);
            if (TextBox6.Text.Trim() != "") dk = dk + string.Format(" and TenNXB='{0}'", TextBox6.Text);
            if (TextBox3.Text.Trim() != "") dk = dk + string.Format(" and DiaChi='{0}'", TextBox3.Text);
            if (TextBox4.Text.Trim() != "") dk = dk + string.Format(" and NgayThanhLap='{0}'", TextBox4.Text);
            sql = sql + " Where " + dk;
            OleDbDataAdapter ad = new OleDbDataAdapter(sql, conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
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
                string selectedData1 = selectedRow.Cells[1].Text;
                string selectedData2 = selectedRow.Cells[2].Text;
                string selectedData3 = selectedRow.Cells[3].Text;
                string selectedData4 = selectedRow.Cells[4].Text;
                string selectedData5 = selectedRow.Cells[5].Text;

                // Hiển thị giá trị trong TextBox
                TextBox1.Text = selectedData1;
                TextBox2.Text = selectedData2;
                TextBox3.Text = selectedData3;
                TextBox4.Text = selectedData4;
                TextBox5.Text = selectedData5;
            }
        }
    }
}