<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="sparepartrequest_edit.aspx.vb" Inherits="WebTPM.sparepartrequest_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#SparepartRequestDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
        })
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
                        <h1 class="m-0">New Sparepart Request</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Mechanic</a></li>
                            <li class="breadcrumb-item"><a href="#">Sparepart Request</a></li>
                            <li class="breadcrumb-item active">Sparepart Request New</li>
                        </ol>
                    </div>
                    <!-- /.col -->
                </div>
                <!-- /.row -->
            </div>
            <!-- /.container-fluid -->
        </div>
        <!-- /.content-header -->
        <!-- Main content -->
        <section class="content">
            <div class="container-fluid">
                <div class="card card-default">
                    <div class="card-header">
                        <h3 class="card-title">Sparepart Request Information</h3>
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
                                    <label for="lblSparepartRequestCode">Sparepart Request Code</label><br />
                                    <asp:Label ID="lblSparepartRequestCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtSparepartRequestDate">Sparepart Request Date</label>
                                    <div class="input-group date" id="SparepartRequestDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtSparepartRequestDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#SparepartRequestDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlVehicle">Vehicle</label>
                                    <asp:DropDownList runat="server" ID="ddlVehicle" CssClass="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlVehicle_OnSelectedIndexChanged">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblSize">Size</label><br />
                                    <asp:Label ID="lblSize" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblGarage">Garage</label><br />
                                    <asp:Label ID="lblGarage" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlEmployee">Mechanic</label>
                                    <asp:DropDownList runat="server" ID="ddlEmployee" CssClass="form-control select2" Style="width: 100%;">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlDriver">Driver</label>
                                    <asp:DropDownList runat="server" ID="ddlDriver" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <div class="card-header">
                            <h3 class="card-title">Details</h3>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlItem">Item Sparepart</label>
                                    <asp:DropDownList runat="server" ID="ddlItem" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="txtQty">Qty</label>
                                    <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" MaxLength="3" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                </div>
                                <asp:HiddenField runat="server" id="hdnNo"/>
                            </div>
                        </div>
                        <asp:Button runat="server" ID="btnAdd" Text="Add" CssClass="btn btn-primary" OnClick="btnAdd_Click" />

                        <br />
                        <br />
                        <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                            <HeaderTemplate>
                                <table id="datatable" class="table table-striped table-bordered">
                                    <thead>
                                        <tr class="text-center">
                                            <th>No</th>
                                            <th>Item</th>
                                            <th>Qty</th>
                                            <th class="text-center">Action</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <tr>
                                    <asp:HiddenField ID="hdnItem" runat="server" Value='<%# Eval("Fk_Item") %>' />
                                    <td class="text-center"><asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server" ></asp:Label></td>
                                    <td>
                                        <asp:Label ID="lblItemName" Width="400px" Text='<%# Eval("Name_Item") %>' runat="server" Height="18px"></asp:Label></td>
                                    <td class="text-center">
                                        <asp:Label ID="lblQty" Width="400px" Text='<%# Eval("Qty") %>' runat="server" Height="18px"></asp:Label></td>
                                    <td class="text-center">
                                        <asp:LinkButton runat="server" ID="lbEdit" CausesValidation="True" Text="Edit" CommandName="Edit" />
                                        <asp:LinkButton runat="server" ID="lbDelete" CausesValidation="True" Text="| Delete" CommandName="Delete" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody> 
                                                    </table>
                            </FooterTemplate>
                        </asp:Repeater>
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="sparepartrequest_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
