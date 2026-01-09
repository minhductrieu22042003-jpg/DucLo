<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeBehind="DucLo_Sach.aspx.cs" Inherits="DucLo.DucLo_Sach" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
  
  
</head>
    <link href="Sach1.css" rel="stylesheet" type="text/css" />
<body>
    <form id="form1" runat="server">
        <div>
            <div class="id">
            <asp:Label ID="Label1" runat="server" Text="Book"></asp:Label>
            </div>
            <br />
            <br />
           <div class="search">
           <i class="fa-solid fa-magnifying-glass"></i>
           <asp:TextBox ID="TextBox10" runat="server" placeholder="Search...." CssClass="textSearch"></asp:TextBox>
           <asp:Button ID="Button4" runat="server" OnClick="Button4_Click" Text="Search" CssClass="bd" />
           </div>
           
            <br />
            <br />
            <asp:Label ID="Label2" runat="server" Text="ID Sách"></asp:Label>
            <asp:Label ID="Label3" runat="server" Text="Tên Sách" CssClass="l1"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox1" runat="server" CssClass="l" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
            <asp:DropDownList ID="DropDownList4" AutoPostBack="true" runat="server" OnSelectedIndexChanged="DropDownList4_SelectedIndexChanged" CssClass="l">
            </asp:DropDownList>
            <asp:TextBox ID="TextBox2" runat="server" CssClass="t1"></asp:TextBox>
            <br />
            <br />
            <asp:Label ID="Label4" runat="server" Text="Ảnh Sách"></asp:Label>
            <asp:Label ID="Label5" runat="server" Text="Tên NXB" CssClass="l2"></asp:Label>
            <asp:Label ID="Label6" runat="server" Text="Tên Tác Giả" CssClass="l3"></asp:Label>
            <asp:Label ID="Label7" runat="server" Text="Thể Loại" CssClass="l4"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox3" runat="server" CssClass="l" OnTextChanged="TextBox3_TextChanged"></asp:TextBox>
            <asp:DropDownList ID="DropDownList1" AutoPostBack="true" runat="server" CssClass="t2">
            </asp:DropDownList>
            <asp:DropDownList ID="DropDownList2" AutoPostBack="true" runat="server" CssClass="t3" OnSelectedIndexChanged="DropDownList2_SelectedIndexChanged">
            </asp:DropDownList>
            <asp:DropDownList ID="DropDownList3" AutoPostBack="true" runat="server" CssClass="t6" OnSelectedIndexChanged="DropDownList3_SelectedIndexChanged">
            </asp:DropDownList>
            <br />
            <br />
            <asp:Label ID="Label8" runat="server" Text="Năm Xuất Bản"></asp:Label>
            <asp:Label ID="Label9" runat="server" Text="Số Bản" CssClass="l5"></asp:Label>
            <asp:Label ID="Label10" runat="server" Text="Số Trang" CssClass="l6"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox4" runat="server" CssClass="l"></asp:TextBox>
            <asp:TextBox ID="TextBox5" runat="server" CssClass="t5" OnTextChanged="TextBox5_TextChanged"></asp:TextBox>
            <asp:TextBox ID="TextBox6" runat="server" CssClass="t5"></asp:TextBox>
            <br />
            <br />
            <asp:Label ID="Label11" runat="server" Text="Khổ Sách"></asp:Label>
            <asp:Label ID="Label12" runat="server" Text="Giá Sách" CssClass="l2"></asp:Label>
            <asp:Label ID="Label13" runat="server" Text="Status" CssClass="l8"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox7" runat="server" CssClass="l" OnTextChanged="TextBox7_TextChanged"></asp:TextBox>
            <asp:TextBox ID="TextBox8" runat="server" CssClass="t2"></asp:TextBox>
            <asp:TextBox ID="TextBox9" runat="server" CssClass="t8"></asp:TextBox>
            <br />
            <br />
            <div class="id5">
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Add" CssClass="bd1" Width="100px" />
            <br />
            <asp:Button ID="Button2" runat="server" Text="Edit" OnClick="Button2_Click" CssClass="bd1" Width="101px" />
            <br />
            <asp:Button ID="Button3" runat="server" Text="Delete" OnClick="Button3_Click" CssClass="bd1" Width="100px" />
</div>
            <br />

            <div class="id100">
               <div class="grid0">
    <div class="grid">
        <asp:GridView ID="GridView1" runat="server" CssClass="custom-gridview" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowCommand="GridView1_RowCommand">
            <Columns>
                 <asp:ButtonField ButtonType="Button" Text="choose" CommandName="Select"/>
            </Columns>
        </asp:GridView>
    </div>
</div>
</div>
        </div>
    </form>
</body>
</html>
