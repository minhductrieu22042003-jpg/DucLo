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
    public partial class DucLo_TacGia : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

            if (IsPostBack == false)
            {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT TacGia.ID_TacGia, TacGia.TenTacGia, TacGia.ChucDanh, TacGia.NoiLamViec, TacGia.Status\r\nFROM TacGia;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();

            OleDbDataAdapter ad1 = new OleDbDataAdapter("SELECT * FROM TacGia", conn);
            DataTable tb1 = new DataTable();
            ad1.Fill(tb1);
            DropDownList1.DataSource = tb1;
            DropDownList1.DataTextField = "TenTacGia";
            DropDownList1.DataValueField = "ID_TacGia";
            DropDownList1.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = string.Format(@"INSERT INTO TacGia(ID_TacGia, TenTacGia, ChucDanh, NoiLamViec, Status) VALUES('{0}','{1}','{2}','{3}','{4}')",
                TextBox1.Text, TextBox2.Text, TextBox3.Text,  TextBox4.Text, TextBox5.Text);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT TacGia.ID_TacGia, TacGia.TenTacGia, TacGia.ChucDanh, TacGia.NoiLamViec, TacGia.Status\r\nFROM TacGia;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = string.Format(@"SELECT * FROM TacGia WHERE ID_TacGia='{0}'", DropDownList1.SelectedValue);
            OleDbDataAdapter ad = new OleDbDataAdapter(sql, conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            if (tb.Rows.Count > 0)
            {
                TextBox1.Text = tb.Rows[0]["ID_TacGia"].ToString();
                TextBox2.Text = tb.Rows[0]["TenTacGia"].ToString();
                TextBox3.Text = tb.Rows[0]["ChucDanh"].ToString();
                TextBox4.Text = tb.Rows[0]["NoiLamViec"].ToString();
                TextBox5.Text = tb.Rows[0]["Status"].ToString();
            }
            conn.Close();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();

            string sql = string.Format(@"UPDATE TacGia SET TenTacGia='{0}', ChucDanh='{1}', NoiLamViec='{2}', Status='{3}' WHERE ID_TacGia='{4}'",
                            TextBox2.Text, TextBox3.Text, TextBox4.Text, TextBox5.Text, DropDownList1.SelectedValue);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT TacGia.ID_TacGia, TacGia.TenTacGia, TacGia.ChucDanh, TacGia.NoiLamViec, TacGia.Status\r\nFROM TacGia;\r\n", conn);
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
            string sql = string.Format(@"DELETE FROM TacGia WHERE ID_TacGia='{0}'", DropDownList1.SelectedValue);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT TacGia.ID_TacGia, TacGia.TenTacGia, TacGia.ChucDanh, TacGia.NoiLamViec, TacGia.Status\r\nFROM TacGia;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
        {   
        }
        protected void TextBox2_TextChanged(object sender, EventArgs e)
        {
        }
        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {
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

        protected void Button4_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = @"SELECT TacGia.ID_TacGia, TacGia.TenTacGia, TacGia.ChucDanh, TacGia.NoiLamViec, TacGia.Status FROM TacGia ";
            string dk = "1=1";
            if (TextBox1.Text.Trim() != "") dk = dk + string.Format(" and ID_TacGia='{0}'", TextBox1.Text);
            if (TextBox6.Text.Trim() != "") dk = dk + string.Format(" and TenTacGia='{0}'", TextBox6.Text);
            if (TextBox3.Text.Trim() != "") dk = dk + string.Format(" and ChucDanh='{0}'", TextBox3.Text);
            if (TextBox4.Text.Trim() != "") dk = dk + string.Format(" and NoiLamViec='{0}'", TextBox4.Text);
            sql = sql + " Where " + dk;
            OleDbDataAdapter ad = new OleDbDataAdapter(sql, conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }
    }
}