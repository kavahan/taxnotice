<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TaxNotice.aspx.cs" Inherits="TaxDemandNotice.TaxNotice" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Expired Vehicle Fitness Notice</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .grid { border-collapse: collapse; width: 100%; margin-top: 10px; }
        .grid th, .grid td { border: 1px solid #ccc; padding: 8px; text-align: center; }
        .grid th { background-color: #f2f2f2; }
        .btn { margin-top: 15px; padding: 8px 15px; background-color: darkblue; color: white; border: none; cursor: pointer; }
        .btn:hover { background-color: navy; }
    </style>
    <script type="text/javascript">
        function toggleSelectAll(source) {
            var checkboxes = document.querySelectorAll('input[type="checkbox"][id*="chkSelect"]');
            for (var i = 0; i < checkboxes.length; i++) {
                checkboxes[i].checked = source.checked;
            }
        }
   
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <h2>Expired Vehicle Fitness List</h2>

        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="grid">
            <Columns>
                <asp:TemplateField HeaderText="Select">
                    <HeaderTemplate>
                        <asp:CheckBox ID="chkSelectAll" runat="server" onclick="toggleSelectAll(this)" /> Select All
                    </HeaderTemplate>
                    <ItemTemplate>
                        <asp:CheckBox ID="chkSelect" runat="server" />
                    </ItemTemplate>
                </asp:TemplateField>

                <asp:BoundField DataField="regnNo" HeaderText="Registration No" />
                <asp:BoundField DataField="regnDate" HeaderText="Registration Date" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:BoundField DataField="owner" HeaderText="Owner Name" />
                <asp:BoundField DataField="expiry" HeaderText="Fitness Expiry" DataFormatString="{0:dd/MM/yyyy}" />
            </Columns>
        </asp:GridView>

        <asp:Button ID="btnPrintSelected" runat="server" Text="Print Selected Rows" CssClass="btn" OnClick="btnPrint_Click" />
    </form>
</body>
</html>
