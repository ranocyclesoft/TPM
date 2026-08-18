<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="coa_new.aspx.vb" Inherits="WebTPM.coa_new" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        $(function () {
            $('[data-mask]').inputmask();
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
                        <h1 class="m-0">New COA</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="#">COA</a></li>
                            <li class="breadcrumb-item active">COA New</li>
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
                        <h3 class="card-title">COA Information</h3>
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

                        <div class="alert alert-success alert-dismissible" id="Div1" runat="server" visible="false">
                            <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                            <h5><i class="icon fas fa-exclamation-triangle"></i>success</h5>
                            <asp:Label runat="server" ID="lblsuccess"></asp:Label>
                        </div>
                        <!-- row -->
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCOACode">COA Code</label>
                                    <asp:TextBox ID="txtCOACode" MaxLength="7" runat="server" CssClass="form-control" data-inputmask="'mask': ['999-999']" data-mask></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCOAName">COA Name</label>
                                    <asp:TextBox ID="txtCOAName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCOAMasterCode">COA Master Code</label>
                                    <asp:TextBox ID="txtCOAMasterCode" MaxLength="7" runat="server" CssClass="form-control" data-inputmask="'mask': ['999-999']" data-mask></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCOALevel">COA Level</label>
                                    <asp:DropDownList ID="ddlCOALevel" runat="server" CssClass="form-control select2">
                                        <asp:ListItem Selected="True" Value="1">1</asp:ListItem>
                                        <asp:ListItem Value="2">2</asp:ListItem>
                                        <asp:ListItem Value="3">3</asp:ListItem>
                                        <asp:ListItem Value="4">4</asp:ListItem>
                                        <asp:ListItem Value="5">5</asp:ListItem>
                                        <asp:ListItem Value="6">6</asp:ListItem>
                                        <asp:ListItem Value="7">7</asp:ListItem>
                                        <asp:ListItem Value="8">8</asp:ListItem>
                                        <asp:ListItem Value="9">9</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="rdoCOAType">COA Type</label>
                                     <asp:RadioButtonList ID="rdoCOAType" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="&nbsp&nbsp Master &nbsp" Value="1" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="&nbsp&nbsp Transaction" Value="2"></asp:ListItem>
                                    </asp:RadioButtonList> 
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCOAReport">COA Report</label>
                                    <asp:DropDownList ID="ddlCOAReport" CssClass="form-control select2" runat="server" Style="width: 100%;">
                                        <asp:ListItem Value="1" Selected="True">Balance Sheet</asp:ListItem>
                                        <asp:ListItem Value="2">Profit & Loss</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCOAPosition">COA Position</label>
                                    <asp:RadioButtonList ID="rbCOAPosition" runat="server" RepeatDirection="Horizontal">
                                        <asp:ListItem Text="&nbsp&nbsp Debet &nbsp" Value=" Debet" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="&nbsp&nbsp Credit" Value="Credit"></asp:ListItem>
                                    </asp:RadioButtonList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtCOADebit">COA Debit</label>
                                    <asp:TextBox ID="txtCOADebet" MaxLength="18" runat="server" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" CssClass="form-control text-right" Text="0"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtCOACredit">COA Credit</label>
                                    <asp:TextBox ID="txtCOACredit" MaxLength="18" runat="server" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" CssClass="form-control text-right" Text="0"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="coa_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
