<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" AutoEventWireup="false" CodeFile="PurchaseOrder_Delete.aspx.vb" Inherits="PurchaseOrder_Delete" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";
    </script>
    <h2>Purchase - Purchase Order - Delete</h2>
    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
        <ContentTemplate>
            <asp:ValidationSummary ID="vsErrorMessage" HeaderText="Warning : " CssClass="validation" DisplayMode="List" runat="server" />
            <asp:CustomValidator ID="cvErrorMessage" runat="server" Display="None" />
        </ContentTemplate>
    </asp:UpdatePanel>
    <br />
    <fieldset>
        <legend>Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>Purchase Order Code</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="txtCode" Width="400px" runat="server" CssClass="LblNoWidth" >[Auto Generate By System]</asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="txtDate" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Branch</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="txtBranch" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Item Group</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="txtItemGroup" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Vendor</b></td>
                <td><b>:</b></td>
                <td width="500px"><asp:Label ID="txtVendor" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                <td><b>Quote No</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="txtQuoteNo" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Currency</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="txtCurrency" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                <td><b>Currency Rate</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="txtCurrencyRate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="txtDescription" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>Approval Detail</legend>
        <br />
        <table width="100%">
            <tr style="height:30px;vertical-align:middle;">
                <td width="200px"><b>Created By</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblCreatedBy" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
                <td width="200px"><b>Last Approval Status</b></td>
                <td><b>:</b></td>
                <td><asp:Label ID="lblLastApprovalStatus" Width="400px" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Last Approved By</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovedBy" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Last Approval Date</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblLastApprovalDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Approval Remarks</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblApprovalRemarks" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Finish Workflow</b></td>
                <td><b>:</b></td>
                <td colspan="4"><asp:Label ID="lblFinishWorflow" runat="server" CssClass="LblNoWidth" ></asp:Label></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Purchase Request</legend>
        <br />
        <asp:UpdatePanel ID="UpdatePanel1" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvPurchaseRequest" runat="server" Width="100%" AllowSorting="False"
                    AutoGenerateColumns="false" HorizontalAlign="Center" PageSize="50" AllowPaging="False" 
                    EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="250px" DataField="Code_PurchaseRequest" SortExpression="Code_PurchaseRequest" HeaderText="Purchase Request" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="250px" DataField="Date_PurchaseRequest" SortExpression="Date_PurchaseRequest" HeaderText="Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="250px" DataField="Name_ItemGroup" SortExpression="Name_ItemGroup" HeaderText="Item Group" />
                    </Columns>
                </asp:GridView>
                
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Item</legend>
        <br />
        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvItem" runat="server" Width="100%" AllowSorting="False"
                    AutoGenerateColumns="false" HorizontalAlign="Center" PageSize="50" AllowPaging="False" 
                    EmptyDataText="No Data Available">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="250px" DataField="Code_PurchaseRequest" SortExpression="Code_PurchaseRequest" HeaderText="Purchase Request" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="250px" DataField="Name_Item" SortExpression="Name_Item" HeaderText="Item" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="Name_PurchaseOrderDetail" SortExpression="Name_PurchaseOrderDetail" HeaderText="Name" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="125px" DataField="NeedDate_PurchaseOrderDetail" SortExpression="NeedDate_PurchaseOrderDetail" HeaderText="Needed Date" DataFormatString="{0:dd-MMM-yyyy}" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="User_PurchaseOrderDetail" SortExpression="User_PurchaseOrderDetail" HeaderText="User" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="250px" DataField="Name_Section" SortExpression="Name_Section" HeaderText="Section" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="250px" DataField="Name_Location" SortExpression="Name_Location" HeaderText="Location" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="125px" DataField="Qty_PurchaseOrderDetail" SortExpression="Qty_PurchaseOrderDetail" HeaderText="Quantity" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="Price_PurchaseOrderDetail" SortExpression="Price_PurchaseOrderDetail" HeaderText="Price" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="OtherExpense_PurchaseOrderDetail" SortExpression="OtherExpense_PurchaseOrderDetail" HeaderText="Other Expense" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="150px" DataField="ServiceFee_PurchaseOrderDetail" SortExpression="ServiceFee_PurchaseOrderDetail" HeaderText="Service Fee" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="200px" DataField="SubTotal_PurchaseOrderDetail" SortExpression="SubTotal_PurchaseOrderDetail" HeaderText="SubTotal" />
                        <asp:BoundField ItemStyle-CssClass="GvItem" ItemStyle-Width="250px" DataField="Description_PurchaseOrderDetail" SortExpression="Description_PurchaseOrderDetail" HeaderText="Description" />
                    </Columns>
                </asp:GridView>
                
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    <fieldset>
        <legend>&nbsp;</legend>
        <br />
        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
            <ContentTemplate>
                <table width="100%">
                    <tr style="height:30px;vertical-align:middle;">
                        <%--<td width="200px"><b>Fee</b></td>--%>
                        <td colspan="2"><asp:TextBox ID="txtFee" Width="200px" runat="server" 
                                CssClass="Txt" Visible = "false"></asp:TextBox></td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                        <td width="200px"><b>SubTotal</b></td>
                        <td><b>:</b></td>
                        <td colspan="2"><asp:Label ID="txtSubTotal" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                        <td width="200px"><b>Discount</b></td>
                        <td><b>:</b></td>
                        <td width="100px"><asp:Label ID="txtDiscount" runat="server" CssClass="LblNoWidth"></asp:Label>%&nbsp;-&nbsp;</td>
                        <td><asp:Label ID="txtDiscountValue" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                        <td width="200px"><b>PPN</b></td>
                        <td><b>:</b></td>
                        <td><asp:Label ID="txtPPN" runat="server" CssClass="LblNoWidth"></asp:Label>%&nbsp;-&nbsp;</td>
                        <td><asp:Label ID="txtPPNValue" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                        <td width="200px"><b>PPH</b></td>
                        <td><b>:</b></td>
                        <td><asp:Label ID="txtPPH" runat="server" CssClass="LblNoWidth"></asp:Label>%&nbsp;-&nbsp;</td>
                        <td><asp:Label ID="txtPPHValue" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                    </tr>
                    <tr style="height:30px;vertical-align:middle;">
                        <td width="200px"><b>Grand Total</b></td>
                        <td><b>:</b></td>
                        <td colspan="2"><asp:Label ID="txtGrandTotal" runat="server" CssClass="LblNoWidth"></asp:Label></td>
                    </tr>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

