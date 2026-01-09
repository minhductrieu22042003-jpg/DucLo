<%@ Page Language="C#" AutoEventWireup="true" ValidateRequest="false" CodeBehind="DucLo_NXB.aspx.cs" Inherits="DucLo.DucLo_NXB" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    
    <link href="NXB1.css" rel="stylesheet" type="text/css" />
    
</head>
<body>
    <form id="form1" runat="server">
<asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>

        <div>
            <div class="id10">
            <asp:Label ID="Label1" runat="server" Text="Publisher"></asp:Label>
</div>
            <br />
            <br />
           <div class="search">
           <i class="fa-solid fa-magnifying-glass"></i>
            <asp:TextBox ID="TextBox6" runat="server" placeholder="Search...." CssClass="textSearch" Height="37px" Width="439px"></asp:TextBox>
            <asp:Button ID="Button4" runat="server" Text="Search" OnClick="Button4_Click" CssClass="bd" />
            </div>
          
            <br />
            <br />
            <asp:Label ID="Label2" runat="server" Text="ID NXB"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox1" runat="server" OnTextChanged="TextBox1_TextChanged" CssClass="bd"></asp:TextBox>
            <asp:DropDownList ID="DropDownList1" AutoPostBack="true" runat="server" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged" CssClass="bd">
            </asp:DropDownList>
            <br />
            <br />
            <div class="id">
            <asp:Label ID="Label3" runat="server" Text="Tên NXB"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox2" runat="server" OnTextChanged="TextBox2_TextChanged" CssClass="bd"></asp:TextBox>
</div>
            <br />
            <br />
            <div class="id1">
            <asp:Label ID="Label4" runat="server" Text="Địa Chỉ"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox3" runat="server" CssClass="bd"></asp:TextBox>
</div>
            <br />
            <asp:Label ID="Label5" runat="server" Text="Ngày Thành Lập"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox4" runat="server" CssClass="bd"></asp:TextBox>
            <div class="id2">
            <asp:Label ID="Label6" runat="server" Text="Status"></asp:Label>
            <br />
            <asp:TextBox ID="TextBox5" runat="server" OnTextChanged="TextBox5_TextChanged" CssClass="bd"></asp:TextBox>
</div>
           
            <ajaxToolkit:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="TextBox4" />
            <br />
            <br />
            <div class="id5">
            <asp:Button ID="Button1" runat="server" OnClick="Button1_Click" Text="Add" Width="100px" CssClass="bd1" />
            <br />
            <asp:Button ID="Button2" runat="server" Text="Edit" OnClick="Button2_Click" Width="100px" CssClass="bd1" />
            <br />
            <asp:Button ID="Button3" runat="server" Text="Delete" OnClick="Button3_Click" Width="100px" CssClass="bd1" />
</div>
            <br />
            <br />
            <br />
            <br />
            <div class="id6">
            <div class="grid0">
            <div class="grid">
                <asp:GridView ID="GridView1" runat="server" CssClass="custom-gridview" OnRowCommand="GridView1_RowCommand">
                    <Columns>
                         <asp:ButtonField ButtonType="Button" Text="choose" CommandName="Select"/>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
</div>
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
            <br />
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
