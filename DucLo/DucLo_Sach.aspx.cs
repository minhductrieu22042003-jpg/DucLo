using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Globalization;

namespace DucLo
{
    public partial class DucLo_Sach : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack == false)
            {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT Sach.ID_Sach, Sach.TenSach, Sach.Cover_Image, NXB.TenNXB, TacGia.TenTacGia, TheLoai.TheLoai, Sach.NamXB, Sach.SoBan, Sach.SoTrang, Sach.KhoSach, Sach.GiaSach, Sach.Status\r\nFROM ((Sach INNER JOIN TheLoai ON Sach.ID_TheLoai = TheLoai.ID_TheLoai) INNER JOIN TacGia ON Sach.ID_TacGia = TacGia.ID_TacGia) INNER JOIN NXB ON Sach.ID_NXB = NXB.ID_NXB;\r\n", conn);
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

            OleDbDataAdapter ad2 = new OleDbDataAdapter("SELECT * FROM TacGia", conn);
            DataTable tb2 = new DataTable();
            ad2.Fill(tb2);
            DropDownList2.DataSource = tb2;
            DropDownList2.DataTextField = "TenTacGia";
            DropDownList2.DataValueField = "ID_TacGia";
            DropDownList2.DataBind();

            OleDbDataAdapter ad3 = new OleDbDataAdapter("SELECT * FROM TheLoai", conn);
            DataTable tb3 = new DataTable();
            ad3.Fill(tb3);
            DropDownList3.DataSource = tb3;
            DropDownList3.DataTextField = "TheLoai";
            DropDownList3.DataValueField = "ID_TheLoai";
            DropDownList3.DataBind();

            OleDbDataAdapter ad4 = new OleDbDataAdapter("SELECT * FROM Sach", conn);
            DataTable tb4 = new DataTable();
            ad4.Fill(tb4);
            DropDownList4.DataSource = tb4;
            DropDownList4.DataTextField = "TenSach";
            DropDownList4.DataValueField = "ID_Sach";
            DropDownList4.DataBind();
            }
        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = string.Format(@"INSERT INTO Sach(ID_Sach, TenSach, Cover_Image, ID_NXB, ID_TacGia, ID_TheLoai, NamXB, SoBan, SoTrang, KhoSach, GiaSach, Status) VALUES('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}','{8}','{9}','{10}','{11}')",
                TextBox1.Text, TextBox2.Text, TextBox3.Text, DropDownList1.SelectedValue, DropDownList2.SelectedValue, DropDownList3.SelectedValue, TextBox4.Text, TextBox5.Text, TextBox6.Text, TextBox7.Text, TextBox8.Text, TextBox9.Text);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT Sach.ID_Sach, Sach.TenSach, Sach.Cover_Image, NXB.TenNXB, TacGia.TenTacGia, TheLoai.TheLoai, Sach.NamXB, Sach.SoBan, Sach.SoTrang, Sach.KhoSach, Sach.GiaSach, Sach.Status\r\nFROM ((Sach INNER JOIN TheLoai ON Sach.ID_TheLoai = TheLoai.ID_TheLoai) INNER JOIN TacGia ON Sach.ID_TacGia = TacGia.ID_TacGia) INNER JOIN NXB ON Sach.ID_NXB = NXB.ID_NXB;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();

            string sql = string.Format(@"UPDATE Sach SET TenSach='{0}', Cover_Image='{1}', ID_NXB='{2}', ID_TacGia='{3}', ID_TheLoai='{4}', NamXB='{5}', SoBan='{6}', SoTrang='{7}', KhoSach='{8}', GiaSach='{9}', Status='{10}' WHERE ID_Sach='{11}'",
                            TextBox2.Text, TextBox3.Text, DropDownList1.SelectedValue, DropDownList2.SelectedValue, DropDownList3.SelectedValue, TextBox4.Text, TextBox5.Text, TextBox6.Text, TextBox7.Text, TextBox8.Text, TextBox9.Text, DropDownList4.SelectedValue);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT Sach.ID_Sach, Sach.TenSach, Sach.Cover_Image, NXB.TenNXB, TacGia.TenTacGia, TheLoai.TheLoai, Sach.NamXB, Sach.SoBan, Sach.SoTrang, Sach.KhoSach, Sach.GiaSach, Sach.Status\r\nFROM ((Sach INNER JOIN TheLoai ON Sach.ID_TheLoai = TheLoai.ID_TheLoai) INNER JOIN TacGia ON Sach.ID_TacGia = TacGia.ID_TacGia) INNER JOIN NXB ON Sach.ID_NXB = NXB.ID_NXB;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void DropDownList4_SelectedIndexChanged(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = string.Format(@"SELECT * FROM Sach WHERE ID_Sach='{0}'", DropDownList4.SelectedValue);
            OleDbDataAdapter ad = new OleDbDataAdapter(sql, conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            if (tb.Rows.Count > 0)
            {
                TextBox1.Text = tb.Rows[0]["ID_Sach"].ToString();
                TextBox2.Text = tb.Rows[0]["TenSach"].ToString();
                TextBox3.Text = tb.Rows[0]["Cover_Image"].ToString();
                DropDownList1.SelectedValue = tb.Rows[0]["ID_NXB"].ToString();
                DropDownList2.SelectedValue = tb.Rows[0]["ID_TacGia"].ToString();
                DropDownList3.SelectedValue = tb.Rows[0]["ID_TheLoai"].ToString();
                TextBox4.Text = tb.Rows[0]["NamXB"].ToString();
                TextBox5.Text = tb.Rows[0]["SoBan"].ToString();
                TextBox6.Text = tb.Rows[0]["SoTrang"].ToString();
                TextBox7.Text = tb.Rows[0]["KhoSach"].ToString();
                TextBox8.Text = tb.Rows[0]["GiaSach"].ToString();
                TextBox9.Text = tb.Rows[0]["Status"].ToString();
            }
            conn.Close();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = string.Format(@"DELETE FROM Sach WHERE ID_Sach='{0}'", DropDownList4.SelectedValue);
            OleDbCommand cmd = new OleDbCommand(sql, conn);
            cmd.ExecuteNonQuery();

            OleDbDataAdapter ad = new OleDbDataAdapter("SELECT Sach.ID_Sach, Sach.TenSach, Sach.Cover_Image, NXB.TenNXB, TacGia.TenTacGia, TheLoai.TheLoai, Sach.NamXB, Sach.SoBan, Sach.SoTrang, Sach.KhoSach, Sach.GiaSach, Sach.Status\r\nFROM ((Sach INNER JOIN TheLoai ON Sach.ID_TheLoai = TheLoai.ID_TheLoai) INNER JOIN TacGia ON Sach.ID_TacGia = TacGia.ID_TacGia) INNER JOIN NXB ON Sach.ID_NXB = NXB.ID_NXB;\r\n", conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            OleDbConnection conn = new OleDbConnection();
            conn.ConnectionString = @"Provider = Microsoft.ACE.OLEDB.12.0; Data Source = D:\Library_Management_3rd_Ses2.accdb";
            conn.Open();
            string sql = @"SELECT Sach.ID_Sach, Sach.TenSach, Sach.Cover_Image, NXB.TenNXB, TacGia.TenTacGia, TheLoai.TheLoai, Sach.NamXB, Sach.SoBan, Sach.SoTrang, Sach.KhoSach, Sach.GiaSach, Sach.Status
                         FROM ((Sach INNER JOIN TheLoai ON Sach.ID_TheLoai = TheLoai.ID_TheLoai) INNER JOIN TacGia ON Sach.ID_TacGia = TacGia.ID_TacGia) INNER JOIN NXB ON Sach.ID_NXB = NXB.ID_NXB ";
            string dk = "1=1";
            if (TextBox1.Text.Trim() != "") dk = dk + string.Format(" and ID_Sach='{0}'", TextBox1.Text);
            if (TextBox10.Text.Trim() != "") dk = dk + string.Format(" and TenSach='{0}'", TextBox10.Text);
            if (TextBox3.Text.Trim() != "") dk = dk + string.Format(" and Cover_Image='{0}'", TextBox3.Text);
            //if (DropDownList1.SelectedIndex >= 0) dk = dk + string.Format(" and NXB.TenNXB = '{0}'", DropDownList1.SelectedValue);
            //if (DropDownList2.SelectedIndex >= 0) dk = dk + string.Format(" and TacGia.TenTacGia = '{0}'", DropDownList2.SelectedValue);
            //if (DropDownList3.SelectedIndex >= 0) dk = dk + string.Format(" and TheLoai.TheLoai = '{0}'", DropDownList3.SelectedValue);
            if (TextBox4.Text.Trim() != "") dk = dk + string.Format(" and NamXB='{0}'", TextBox4.Text);
            if (TextBox5.Text.Trim() != "") dk = dk + string.Format(" and SoBan='{0}'", TextBox5.Text);
            if (TextBox6.Text.Trim() != "") dk = dk + string.Format(" and SoTrang='{0}'", TextBox6.Text);
            if (TextBox7.Text.Trim() != "") dk = dk + string.Format(" and KhoSach='{0}'", TextBox7.Text);
            if (TextBox8.Text.Trim() != "") dk = dk + string.Format(" and GiaSach='{0}'", TextBox8.Text);

            sql = sql + " Where " + dk;
            OleDbDataAdapter ad = new OleDbDataAdapter(sql, conn);
            DataTable tb = new DataTable();
            ad.Fill(tb);
            GridView1.DataSource = tb;
            GridView1.DataBind();
        }

        protected void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }
        protected void DropDownList2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        protected void TextBox7_TextChanged(object sender, EventArgs e)
        {

        }
        protected void TextBox5_TextChanged(object sender, EventArgs e)
        {

        }
        protected void TextBox3_TextChanged(object sender, EventArgs e)
        {

        }
        protected void DropDownList3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void GridView1_SelectedIndexChanged(object sender, EventArgs e)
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
                //string selectedData4 = selectedRow.Cells[4].Text;
                //string selectedData5 = selectedRow.Cells[5].Text;
                //string selectedData6 = selectedRow.Cells[6].Text;
                string selectedData7 = selectedRow.Cells[7].Text;
                string selectedData8 = selectedRow.Cells[8].Text;
                string selectedData9 = selectedRow.Cells[9].Text;
                string selectedData10 = selectedRow.Cells[10].Text;
                string selectedData11 = selectedRow.Cells[11].Text;
                string selectedData12 = selectedRow.Cells[12].Text;

                // Hiển thị giá trị trong TextBox
                TextBox1.Text = selectedData1;
                TextBox2.Text = selectedData2;
                TextBox3.Text = selectedData3;
                //DropDownList1.SelectedIndex = index;
                //DropDownList2.SelectedIndex = index;
                //DropDownList3.SelectedIndex = index;
                TextBox4.Text = selectedData7;
                TextBox5.Text = selectedData8;
                TextBox6.Text = selectedData9;
                TextBox7.Text = selectedData10;
                TextBox8.Text = selectedData11;
                TextBox9.Text = selectedData12;
            }
        }
    }
}