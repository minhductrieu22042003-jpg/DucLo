<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeBehind="DucLo_TacGia.aspx.cs" Inherits="DucLo.DucLo_TacGia" %>

<%@ Register assembly="System.Web.DataVisualization,  Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link href="TacGia1.css" rel="stylesheet" type="text/css" />

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div class="id">
            <asp:Label ID="Label1" runat="server" Text="Author"></asp:Label>
            </div>
            <br />
            <br />
            <div class="search">
    <i class="fa-solid fa-magnifying-glass"></i>
    <asp:TextBox ID="TextBox6" runat="server" placeholder="Search docgia, hoten...." CssClass="textSearch" Height="39px" Width="404px"></asp:TextBox>

                <asp:Button ID="Button4" runat="server" CssClass="bd" Text="Search" OnClick="Button4_Click" />

</div>

            <br />
            <br />
            <div>
            <asp:Label ID="Label2" runat="server" Text="ID Tác Giả"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox1" runat="server" OnTextChanged="TextBox1_TextChanged" CssClass="bd"></asp:TextBox>
            <asp:DropDownList ID="DropDownList1" AutoPostBack="true" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" CssClass="bd">
            </asp:DropDownList>
</div>
            <br />
            <div class="id1">
            <asp:Label ID="Label3" runat="server" Text="Tên Tác Giả"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox2" runat="server" OnTextChanged="TextBox2_TextChanged" CssClass="bd"></asp:TextBox>
</div>
            <br />
            <div class="id2">
            <asp:Label ID="Label4" runat="server" Text="Chức Danh"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox3" runat="server" CssClass="bd"></asp:TextBox>
</div>
            <br />
            <br />
            <div class="id3">
            <asp:Label ID="Label5" runat="server" Text="Nơi Làm Việc"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox4" runat="server" CssClass="bd"></asp:TextBox>
</div>
            <br />
            <br />
            <div class="id4">
            <asp:Label ID="Label6" runat="server" Text="Status"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox5" runat="server" CssClass="bd"></asp:TextBox>
</div>
            <br />
            <br />
            <div class="id5">            
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Add" CssClass="bd1" Width="100px" />
            <br />
            <asp:Button ID="Button2" runat="server" Text="Edit" OnClick="Button2_Click" CssClass="bd1" Width="100px" />
            <br />
            <asp:Button ID="Button3" runat="server" Text="Delete" OnClick="Button3_Click" CssClass="bd1" Width="100px" />
</div>
            <br />
            <br />
            <br />
            <br />
            <div class="grid0">
            <div class="grid">
                <asp:GridView ID="GridView1" runat="server" CssClass="custom-gridview" OnRowCommand="GridView1_RowCommand" Width="910px">
                    <Columns>
                         <asp:ButtonField ButtonType="Button" Text="choose" CommandName="Select"/>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
        </div>
    </form>
</body>
</html>
