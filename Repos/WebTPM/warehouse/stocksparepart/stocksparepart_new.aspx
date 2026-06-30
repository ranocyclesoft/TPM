<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="stocksparepart_new.aspx.vb" Inherits="WebTPM.stocksparepart_new" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="container-fluid">
                <div class="row mb-2">
                    <div class="col-sm-6">
                        <h1 class="m-0">New Stock Sparepart</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Warehouse</a></li>
                            <li class="breadcrumb-item"><a href="#">Stock Sparepart</a></li>
                            <li class="breadcrumb-item active">Stock Sparepart New</li>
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
                        <h3 class="card-title">Stock Sparepart Information</h3>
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
                                    <label for="ddlItem">Item</label>
                                    <asp:DropDownList runat="server" ID="ddlItem" CssClass="form-control select2" Style="width: 100%;">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtPrice">Price</label>
                                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control text-right" MaxLength="20" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                </div>
                            </div> 
                        </div>
                        <div class="row"> 
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtQty">Qty</label><br />
                                    <asp:TextBox ID="txtQty" runat="server" CssClass="form-control text-right" MaxLength="3" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div> 
                        </div> 
                        <!-- /.row -->
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="stocksparepart_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
