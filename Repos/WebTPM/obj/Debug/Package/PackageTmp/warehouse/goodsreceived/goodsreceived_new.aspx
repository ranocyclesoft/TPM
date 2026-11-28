<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="goodsreceived_new.aspx.vb" Inherits="WebTPM.goodsreceived_new" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#GRDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy',
                defaultDate: new Date()
            });
        })
        function showMsgWarning(msg) {
            document.getElementById('pnlWarningDetail').style.display = 'block';
            document.getElementById('lblWarningDetail').innerHTML = msg;
            $('.select2').select2();
        }
        function hideMsgWarning() {
            document.getElementById('pnlWarningDetail').style.display = 'none';
            document.getElementById('lblWarningDetail').innerHTML = '';
            $('.select2').select2();
        }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="container-fluid">
                <div class="row mb-2">
                    <div class="col-sm-6">
                        <h1 class="m-0">Goods Received</h1>
                    </div>
                </div>
            </div>
        </div>
        <!-- /.content-header -->
        <!-- Main content -->
        <section class="content">
            <div class="container-fluid">
                <div class="card card-default">
                    <div class="card-header">
                        <h3 class="card-title">Goods Received Information</h3>
                    </div>
                    <!-- /.card-header -->
                    <div class="card-body">
                        <div class="alert alert-danger alert-dismissible" id="pnlAlert" runat="server" visible="false">
                            <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                            <h5><i class="icon fas fa-ban"></i>Alert!</h5>
                            <asp:Label runat="server" ID="lblAlert"></asp:Label>
                        </div>
                        <div class="alert alert-warning alert-dismissible" id="pnlWarning" runat="server" visible="false">
                            <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                            <h5><i class="icon fas fa-exclamation-triangle"></i>Warning!</h5>
                            <asp:Label runat="server" ID="lblWarning"></asp:Label>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtGRDate">GR Date</label>
                                    <div class="input-group date" id="GRDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtGRDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#GRDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlVendor">Vendor</label>
                                    <asp:DropDownList runat="server" ID="ddlVendor" CssClass="form-control select2" Style="width: 100%;">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNotesCode">Reference Number</label>
                                    <asp:TextBox ID="txtNotesCode" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->                        
                        <asp:HiddenField ID="hdnTotalQty" runat="server" />
                        <asp:HiddenField ID="hdnTotalPrice" runat="server" />
                        <div class="card-header">
                            <h3 class="card-title">Details</h3>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="alert alert-warning alert-dismissible" id="pnlWarningDetail" style="display: none">
                                    <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                                    <h5><i class="icon fas fa-exclamation-triangle"></i>Warning!</h5>
                                    <label id="lblWarningDetail"></label>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:UpdatePanel ID="UpdatePanelDatatable" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row" style="margin-top: 20px">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="ddlItem">Item Sparepart</label>
                                            <asp:DropDownList runat="server" ID="ddlItem" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label for="txtQty">Qty</label>
                                            <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" MaxLength="3" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                        </div>
                                        <asp:HiddenField runat="server" ID="hdnNo" />
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtUnitPrice">Unit Price</label>
                                            <asp:TextBox ID="txtUnitPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <asp:Button runat="server" ID="btnAdd" Text="Add" CssClass="btn btn-primary" OnClick="btnAdd_Click" Style="margin-bottom: 20px; margin-top: 20px" />
                                <asp:Button runat="server" ID="btnCancel" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" Style="margin-bottom: 20px; margin-top: 20px" />
                                <div class="card-body table-responsive p-0" style="width: auto;">
                                    <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                        <HeaderTemplate>
                                            <table id="datatable" class="table table-striped table-bordered">
                                                <thead>
                                                    <tr class="text-center">
                                                        <th>No</th>
                                                        <th>Item</th>
                                                        <th>Unit Price</th>
                                                        <th>Qty</th>
                                                        <th>Item Price</th>
                                                        <th class="text-center">Action</th>
                                                    </tr>
                                                </thead>

                                                <tbody>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <asp:HiddenField ID="hdnItem" runat="server" Value='<%# Eval("Fk_Item") %>' />
                                                <td class="text-center">
                                                    <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblItemName" Width="200px" Text='<%# Eval("Name_Item") %>' runat="server" Height="18px"></asp:Label></td>
                                                <td class="text-right">
                                                    <asp:Label ID="lblUnitPrice" Width="100px" Text='<%# String.Format("{0, 0:n0}", Eval("UnitPrice")) %>' runat="server" Height="18px"></asp:Label></td>
                                                <td class="text-center">
                                                    <asp:Label ID="lblQty" Width="50px" Text='<%# Eval("Qty") %>' runat="server" Height="18px"></asp:Label></td>
                                                <td class="text-right">
                                                    <asp:Label ID="lblItemPrice" Width="100px" Text='<%# String.Format("{0, 0:n0}", Eval("ItemPrice")) %>' runat="server" Height="18px"></asp:Label></td>
                                                <td class="text-center">
                                                    <asp:LinkButton runat="server" ID="lbEdit" CausesValidation="True" Text="Edit" CommandName="Edit" />
                                                    <asp:LinkButton runat="server" ID="lbDelete" CausesValidation="True" Text="| Delete" CommandName="Delete" />
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                        <FooterTemplate>
                                            </tbody> 
                                    <tr class="text-right">
                                        <td></td>
                                        <td></td>
                                        <td></td>
                                        <td>
                                            <strong>Total:</strong></td>
                                        <td>
                                            <asp:Label ID="lblTotalPrice" runat="server" />
                                        </td>
                                        <td></td>
                                    </tr>
                                            </table>
                                        </FooterTemplate>
                                    </asp:Repeater>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" Style="margin-top: 20px" />
                        <a href="goodsreceived_view" class="btn btn-secondary" style="margin-top: 20px">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
