<%@ Page Title="" Language="VB" MasterPageFile="~/MasterPage.master" MaintainScrollPositionOnPostback="true" AutoEventWireup="false" CodeFile="PurchaseOrder_Edit.aspx.vb" Inherits="PurchaseOrder_Edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript">
        var fooElement = document.getElementById("container");
        fooElement.style["width"] = "1600px";

        function OpenPopupVendor(ctrl1, ctrl2) {
            window.open("PopUp/PopVendor.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function OpenPopupCurrency(ctrl1, ctrl2) {
            window.open("PopUp/PopCurrency.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function OpenPopupBranch(ctrl1, ctrl2) {
            window.open("PopUp/PopBranch.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function OpenPopupPurchaseRequest(ctrl1, ctrl2) {
            window.open("PopUp/PopPurchaseRequest.aspx?ctrl1=" + ctrl1 + "&ctrl2=" + ctrl2 + "&Validation=" + document.getElementById('<%= hfItemGroup.ClientId %>').value, "List", "scrollbars=yes,resizable=no,status=no,menubar=no,toolbars=no,width=800,height=400");
            return false;
        }

        function getVendorValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function getCurrencyValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function getBranchValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
        }

        function getPurchaseRequestValue(ctrl1, ctrl2, val1, val2) {
            document.getElementById(ctrl1).value = val1;
            document.getElementById(ctrl2).value = val2;
            __doPostBack(ctrl2,'');
        }
    </script>
    <h2>Purchase - Purchase Order - Edit</h2>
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
                <td><asp:Label ID="txtCode" Width="400px" runat="server" CssClass="LblNoWidth" >[Auto Generate By System]</asp:Label></td>
                <td><b>Budget Status</b></td>
                <td><b>:
                    <asp:Label ID="lblBudgetStatus" runat="server"></asp:Label>
                    </b></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Date</b></td>
                <td colspan="3"><asp:Label ID="txtDate" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label></td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Branch</b></td>
                <td colspan="3">
                    <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfBranch" runat="server" />
                            <asp:Label ID="txtBranch" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Item Group</b></td>
                <td colspan="3">
                    <asp:UpdatePanel ID="UpdatePanel5" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfItemGroup" runat="server" />
                            <asp:Label ID="txtItemGroup" Width="400px" runat="server" CssClass="LblNoWidth"></asp:Label>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Vendor</b></td>
                <td width="500px">
                    <asp:UpdatePanel ID="UpdatePanel8" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfVendor" runat="server" />
                            <asp:TextBox ID="txtVendor" Width="400px" AutoPostBack="true" OnTextChanged="txtVendor_TextChanged" runat="server" CssClass="Txt" ></asp:TextBox>
                            <asp:Button ID="btnBrowseVendor" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td><b>Quote No</b></td>
                <td><asp:TextBox ID="txtQuoteNo" MaxLength="50" Width="400px" runat="server" CssClass="Txt"></asp:TextBox></td>
            </tr>
            <tr style="vertical-align:middle;">
                <td style="height: 30px"><b>Currency</b></td>
                <td style="height: 30px">
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfCurrency" runat="server" />
                            <asp:TextBox ID="txtCurrency" Width="400px" runat="server" CssClass="Txt"></asp:TextBox>
                            <asp:Button ID="btnBrowseCurrency" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td style="height: 30px"><b>Purchase Site</b></td>
                <td style="height: 30px">
                    <asp:UpdatePanel ID="UpdatePanel9" runat="server">
                        <ContentTemplate>
                            <asp:RadioButtonList ID="rdlPurchaseSite" runat="server" RepeatDirection="Horizontal" Height="16px" Width="261px">
                                <asp:ListItem Text="Head Office" Value="1" Selected="True" />                     
                                <asp:ListItem Text="Branch Office" Value="0" />
                            </asp:RadioButtonList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Delivered To</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel10" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDeliveredTo" runat="server" />
                            <asp:TextBox ID="txtDeliveredTo" Width="400px" runat="server" CssClass="Txt" />
                            <asp:Button ID="btnBrowseDeliveredTo" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
                <td><b>Purchase Payment</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel12" runat="server">
                        <ContentTemplate>
                            <asp:RadioButtonList ID="rdlPurchasePayment" runat="server" RepeatDirection="Horizontal" Width="259px" Height="24px">
                                <asp:ListItem Text="Head Office" Value="1" Selected="True" />
                                <asp:ListItem Text="Branch Office" Value="0" />
                            </asp:RadioButtonList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Delivered Invoice</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel11" runat="server">
                        <ContentTemplate>
                            <asp:HiddenField ID="hfDeliveredInvoiceTo" runat="server" />
                            <asp:TextBox ID="txtDeliveredInvoiceTo" Width="400px" runat="server" CssClass="Txt" />
                            <asp:Button ID="btnBrowseDeliveredInvoiceTo" runat="server" Text="..." CssClass="Btn" />
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td> 
                <td><b>Asset Type</b></td>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel4" runat="server">
                        <ContentTemplate>
                            <asp:RadioButtonList ID="rdlAssetType" runat="server" RepeatDirection="Horizontal" Height="19px" Width="292px">
                                <asp:ListItem Text="Amortized" Value="1" Selected="True" />
                                <asp:ListItem Text="Non Amortized" Value="0" />
                            </asp:RadioButtonList>
                        </ContentTemplate>
                    </asp:UpdatePanel>
                </td>
            </tr>
            <tr style="height:30px;vertical-align:middle;">
                <td><b>Description</b></td>
                <td colspan="3"><asp:TextBox ID="txtDescription" runat="server" Columns="100" 
                        Rows="5" TextMode="MultiLine" MaxLength="200" CssClass="Txt" Width="600px" ></asp:TextBox></td>
            </tr>
        </table>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Purchase Request</legend>
        <br />
        <asp:GridView ID="gvPurchaseRequest" runat="server" Width="100%" ShowFooter="True"
            AutoGenerateColumns="False" HorizontalAlign="Center" EmptyDataText="No Data Seleted"
            OnRowCommand="gvPurchaseRequest_RowCommand" OnRowEditing="gvPurchaseRequest_RowEditing"
            OnRowDeleting="gvPurchaseRequest_RowDeleting" OnRowUpdating="gvPurchaseRequest_RowUpdating"
            OnRowCancelingEdit="gvPurchaseRequest_RowCancelingEdit" 
            OnRowDataBound="gvPurchaseRequest_RowDataBound" >
            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
            <HeaderStyle CssClass="GvHeader" VerticalAlign="Middle" />
            <AlternatingRowStyle CssClass="GvRowAlternate" />
            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
            <Columns>
                <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                    </ItemTemplate>

<ItemStyle HorizontalAlign="Center" CssClass="GvItem" Width="30px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Purchase Request" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                    <ItemTemplate>
                        <asp:Label ID="lblPurchaseRequest" runat="server" Text='<%# Bind("Code_PurchaseRequest") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:HiddenField ID="hfPurchaseRequestEdit" Value='<%# Eval("Fk_PurchaseRequest") %>' runat="server" />
                        <asp:TextBox ID="txtPurchaseRequestEdit" Width="80%" runat="server" Text='<%# Eval("Code_PurchaseRequest") %>'></asp:TextBox>
                        <asp:Button ID="btnBrowsePurchaseRequestEdit" runat="server" Text="..." CssClass="Btn" />
                    </EditItemTemplate>
                    <FooterTemplate>
                        <asp:HiddenField ID="hfPurchaseRequest" runat="server" />
                        <asp:TextBox ID="txtPurchaseRequest" Width="80%" runat="server"></asp:TextBox>
                        <asp:Button ID="btnBrowsePurchaseRequest" runat="server" Text="..." CssClass="Btn" />
                    </FooterTemplate>

<ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                    <ItemTemplate>
                        <asp:Label ID="lblDatePurchaseRequest" runat="server" Text='<%# Bind("Date_PurchaseRequest") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="txtDatePurchaseRequestEdit" Width="80%" runat="server" Text='<%# Eval("Date_PurchaseRequest") %>'></asp:Label>
                    </EditItemTemplate>

<ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Item Group" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                    <ItemTemplate>
                        <asp:Label ID="lblItemGroup" runat="server" Text='<%# Bind("Name_ItemGroup") %>'></asp:Label>
                    </ItemTemplate>
                    <EditItemTemplate>
                        <asp:Label ID="txtItemGroupEdit" Width="80%" runat="server" Text='<%# Eval("Name_ItemGroup") %>'></asp:Label>
                    </EditItemTemplate>

<ItemStyle CssClass="GvItem" Width="250px"></ItemStyle>
                </asp:TemplateField>
                <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                    <EditItemTemplate>
                        <asp:LinkButton ID="lbUpdate" runat="server"
                            CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                        <asp:LinkButton ID="lbCancel" runat="server"
                            CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                    </EditItemTemplate>
                    <ItemTemplate>
                        <asp:LinkButton ID="lbEdit" runat="server"
                            CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                    </ItemTemplate>
                    <FooterTemplate>
                        <asp:LinkButton ID="lbAdd" runat="server"
                            CausesValidation="True" CommandName="AddNew" Text="Add"></asp:LinkButton>
                    </FooterTemplate>

<FooterStyle HorizontalAlign="Center"></FooterStyle>

<ItemStyle HorizontalAlign="Center" Width="80px"></ItemStyle>
                </asp:TemplateField>
                <asp:CommandField ItemStyle-HorizontalAlign="Center" ShowDeleteButton="true" 
                    DeleteText="Remove" >
<ItemStyle HorizontalAlign="Center" Width="80px"></ItemStyle>
                </asp:CommandField>
            </Columns>
        </asp:GridView>
    </fieldset>
    <br />
    <fieldset>
        <legend>List Of Item</legend>
        <br />
        <asp:UpdatePanel ID="UpdatePanel6" runat="server">
            <ContentTemplate>
                <asp:GridView ID="gvItem" runat="server" Width="100%"
                    AutoGenerateColumns="False" HorizontalAlign="Center" PageSize="50" 
                    EmptyDataText="No Data Available" OnRowEditing="gvItem_RowEditing"
                    OnRowUpdating="gvItem_RowUpdating" 
                    OnRowCancelingEdit="gvItem_RowCancelingEdit">
                    <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                    <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                    <AlternatingRowStyle CssClass="GvRowAlternate" />
                    <PagerStyle CssClass="GvPager" />
                    <Columns>
                        <asp:TemplateField HeaderText="No" ItemStyle-CssClass="GvItem" ItemStyle-Width="30px" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:Label ID="lblLevel" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                            <ItemStyle CssClass="GvItem" HorizontalAlign="Center" Width="30px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Purchase Request" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblPurchaseRequest" runat="server" Text='<%# Bind("Code_PurchaseRequest") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfPurchaseRequestEdit" Value='<%# Eval("Fk_PurchaseRequest") %>' runat="server" />
                                <asp:Label ID="txtPurchaseRequestEdit" Width="80%" runat="server" Text='<%# Eval("Code_PurchaseRequest") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Item" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblItem" runat="server" Text='<%# Bind("Name_Item") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfItemEdit" Value='<%# Eval("Fk_Item") %>' runat="server" />
                                <asp:Label ID="txtItemEdit" Width="80%" runat="server" Text='<%# Eval("Name_Item") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Name" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblName" runat="server" Text='<%# Bind("Name_PurchaseOrderDetail") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtNameEdit" MaxLength="100" Width="95%" runat="server" Text='<%# Eval("Name_PurchaseOrderDetail") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Needed Date" ItemStyle-CssClass="GvItem" ItemStyle-Width="125px">
                            <ItemTemplate>
                                <asp:Label ID="lblNeedDate" runat="server" Text='<%# Bind("NeedDate_PurchaseOrderDetail", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtNeedDateEdit" Width="80%" runat="server" Text='<%# Eval("NeedDate_PurchaseOrderDetail", "{0:dd-MMM-yyyy}") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="User" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblUser" runat="server" Text='<%# Bind("User_PurchaseOrderDetail") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtUserEdit" MaxLength="50" Width="95%" runat="server" Text='<%# Eval("User_PurchaseOrderDetail") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Section" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblSection" runat="server" Text='<%# Bind("Name_Section") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfSectionEdit" Value='<%# Eval("Fk_Section") %>' runat="server" />
                                <asp:Label ID="txtSectionEdit" Width="80%" runat="server" Text='<%# Eval("Name_Section") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Location" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblLocation" runat="server" Text='<%# Bind("Name_Location") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:HiddenField ID="hfLocationEdit" Value='<%# Eval("Fk_Location") %>' runat="server" />
                                <asp:Label ID="txtLocationEdit" Width="80%" runat="server" Text='<%# Eval("Name_Location") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Quantity" ItemStyle-CssClass="GvItem" ItemStyle-Width="125px">
                            <ItemTemplate>
                                <asp:Label ID="lblQuantity" runat="server" Text='<%# Bind("Qty_PurchaseOrderDetail") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:Label ID="txtQuantityEdit" Width="95%" runat="server" Text='<%# Eval("Qty_PurchaseOrderDetail") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="125px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Price" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                    <asp:Label ID="lblPrice" runat="server" Text='<%# String.Format("{0, 0:n0}",Eval("Price_PurchaseOrderDetail")) %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtPriceEdit" Width="95%" runat="server"  AutoPostBack="true"
                                    Text='<%# Eval("Price_PurchaseOrderDetail") %>' 
                                    ontextchanged="txtPriceEdit_TextChanged"></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Other Expense" ItemStyle-CssClass="GvItem" ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblOtherExpense" runat="server" Text='<%# String.Format("{0, 0:n0}",Eval("OtherExpense_PurchaseOrderDetail")) %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtOtherExpenseEdit" Width="95%" runat="server" Text='<%# Eval("OtherExpense_PurchaseOrderDetail") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Service Fee" ItemStyle-CssClass="GvItem" 
                            ItemStyle-Width="150px">
                            <ItemTemplate>
                                <asp:Label ID="lblServiceFee" runat="server" 
                                    Text='<%# Bind("ServiceFee_PurchaseOrderDetail","{0:n0}") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtServiceFeeEdit" Width="95%" runat="server" 
                                    Text='<%# Eval("ServiceFee_PurchaseOrderDetail") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="150px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sub Total" ItemStyle-CssClass="GvItem" ItemStyle-Width="200px">
                            <ItemTemplate>
                                <asp:Label ID="lblSubTotal" runat="server" Text='<%# String.Format("{0, 0:n0}",Eval("SubTotal_PurchaseOrderDetail")) %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtSubTotalEdit" Width="95%" runat="server" Text='<%# Eval("SubTotal_PurchaseOrderDetail") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="200px" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Description" ItemStyle-CssClass="GvItem" ItemStyle-Width="250px">
                            <ItemTemplate>
                                <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("Description_PurchaseOrderDetail") %>'></asp:Label>
                            </ItemTemplate>
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDescriptionEdit" Width="95%" runat="server" Text='<%# Eval("Description_PurchaseOrderDetail") %>'></asp:TextBox>
                            </EditItemTemplate>
                            <ItemStyle CssClass="GvItem" Width="250px" />
                        </asp:TemplateField>
                        <asp:TemplateField ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbUpdate" runat="server"
                                    CausesValidation="True" CommandName="Update" Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lbCancel" runat="server"
                                    CausesValidation="False" CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lbEdit" runat="server"
                                    CausesValidation="True" CommandName="Edit" Text="Edit"></asp:LinkButton>
                            </ItemTemplate>
                            <FooterStyle HorizontalAlign="Center" />
                            <ItemStyle HorizontalAlign="Center" Width="80px" />
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                 <table width="100%">
                    <caption>
                        <tr style="height:30px;vertical-align:middle;">
                            <%--<td width="200px"><b>Fee</b></td>--%>
                            <td colspan="2"><asp:TextBox ID="txtFee" Width="200px" runat="server" 
                                    CssClass="Txt" Visible = "false"></asp:TextBox></td>
                        </tr>
                        <tr style="height:30px;vertical-align:middle;">
                            <td width="200px">
                                <b>SubTotal</b></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtSubTotal" runat="server" CssClass="Txt" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="height:30px;vertical-align:middle;">
                            <td width="200px">
                                <b>Discount</b></td>
                            <td width="100px">
                                <asp:TextBox ID="txtDiscount" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="50px"></asp:TextBox>
                                %&nbsp;-&nbsp;</td>
                            <td>
                                <asp:TextBox ID="txtDiscountValue" runat="server" CssClass="Txt" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="vertical-align:middle;">
                            <td width="200px">
                                <b>PPN</b></td>
                            <td>
                                <asp:TextBox ID="txtPPN" runat="server" AutoPostBack="true" CssClass="Txt" 
                                    Width="50px"></asp:TextBox>
                                %&nbsp;-&nbsp;</td>
                            <td>
                                <asp:TextBox ID="txtPPNValue" runat="server" CssClass="Txt" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                        <tr style="height:30px;vertical-align:middle;">
                        <td width="200px"><b>PPH</b></td>
                        <td><asp:TextBox ID="txtPPH" AutoPostBack="true" Width="50px" runat="server" CssClass="Txt"></asp:TextBox>%&nbsp;-&nbsp;</td>
                        <td><asp:TextBox ID="txtPPHValue" Width="200px" runat="server" CssClass="Txt"></asp:TextBox></td>
                    </tr>
                        <tr style="height:30px;vertical-align:middle;">
                            <td width="200px">
                                <b>Grand Total</b></td>
                            <td colspan="2">
                                <asp:TextBox ID="txtGrandTotal" runat="server" CssClass="Txt" Width="200px"></asp:TextBox>
                            </td>
                        </tr>
                    </caption>
                </table>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    <fieldset>
        <legend>&nbsp;List of Term</legend>
        <asp:UpdatePanel ID="UpdatePanel7" runat="server">
            <ContentTemplate>
               <asp:GridView ID="gvTermIn" runat="server" AutoGenerateColumns="False" 
                            EnableModelValidation="True" HorizontalAlign="Center" 
                            OnRowCancelingEdit="gvTermIn_RowCancelingEdit" 
                            OnRowEditing="gvTermIn_RowEditing" 
                            OnRowUpdating="gvTermIn_RowUpdating"
                            OnRowDataBound="gvTermIn_RowDataBound" Width="100%" ShowFooter="True">
                            <RowStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <HeaderStyle CssClass="GvHeader" ForeColor="White" VerticalAlign="Middle" />
                            <AlternatingRowStyle CssClass="GvRowAlternate" />
                            <EmptyDataRowStyle Wrap="True" />
                            <FooterStyle CssClass="GvRow" VerticalAlign="Middle" />
                            <Columns>
                                <asp:TemplateField HeaderText="Due Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblDueDate_PO" runat="server" 
                                            Text='<%# Bind("DueDate_PurchaseOrderTerm","{0:dd-MMM-yyyy}") %>'></asp:Label>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtDueDate_POTerm" runat="server" Width="80%"></asp:TextBox>
                                        <input ID="btnDateCalendar" runat="server" 
                                            onclick="popUpCalendar(this, form1.btnNeedDate, 'dd-mmm-yyyy')" 
                                            style="border-right: #ffffff 0px solid; border-top: #ffffff 0px solid; font-size: 11px; border-left: #ffffff 0px solid; border-bottom: #ffffff 0px solid; height: 17px; background-image: url(Images/cal.gif); width: 16px;" 
                                            type="button" />
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Term Level">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTermLevel" runat="server" 
                                            Text="<%# Container.DataItemIndex + 1 %>"></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Term Description">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTermDescription" runat="server" CssClass="LblNoWidth" 
                                            Text='<%# Bind("Description_PurchaseOrderTerm") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtEditTermDescription" runat="server" 
                                            Text='<%# Eval("Description_PurchaseOrderTerm") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtDescription" runat="server"></asp:TextBox>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Percentage of Payment">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPercentTerm" runat="server" CssClass="LblNoWidth" 
                                            Text='<%# bind("PaymentPercent_PurchaseOrderTerm") %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:TextBox ID="txtEditTermPercent" runat="server" 
                                            Text='<%# Eval("PaymentPercent_PurchaseOrderTerm") %>'></asp:TextBox>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtPercentagePayment" runat="server"></asp:TextBox>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Value of Payment">
                                    <ItemTemplate>
                                        <asp:Label ID="lblValuePayment_POTerm" runat="server" 
                                            Text='<%# String.Format("{0, 0:n0}",Eval("PaymentValue_PurchaseOrderTerm")) %>'></asp:Label>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:Label ID="lblEditValuePayment" runat="server" 
                                            Text='<%# Bind("PaymentValue_PurchaseOrderTerm") %>'></asp:Label>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                        <asp:TextBox ID="txtValuePayment" runat="server" ReadOnly="True" 
                                            Visible="False"></asp:TextBox>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField ShowHeader="False">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbEdit" runat="server" CausesValidation="False" 
                                            CommandName="Edit" Text="Edit"></asp:LinkButton>
                                    </ItemTemplate>
                                    <EditItemTemplate>
                                        <asp:LinkButton ID="lbUpdate2" runat="server" CausesValidation="True" 
                                            CommandName="Update" Text="Update"></asp:LinkButton>
                                        <asp:LinkButton ID="lbCancel" runat="server" CausesValidation="False" 
                                            CommandName="Cancel" Text="Cancel"></asp:LinkButton>
                                    </EditItemTemplate>
                                    <FooterTemplate>
                                        <asp:LinkButton ID="lbAdd" runat="server" CausesValidation="True" CommandName="Add" Text="Add"></asp:LinkButton>
                                    </FooterTemplate>
                                </asp:TemplateField>
                                <asp:CommandField DeleteText="Remove" ShowDeleteButton="True" />
                            </Columns>
              </asp:GridView>
              <asp:Label ID="lblTotalPercentTerm" runat="server"></asp:Label>
            </ContentTemplate>
        </asp:UpdatePanel>
    </fieldset>
    <br />
    <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="Btn" />
    &nbsp;&nbsp;&nbsp;
    <asp:Button ID="btnBack" runat="server" Text="Back" CssClass="Btn" />
</asp:Content>

