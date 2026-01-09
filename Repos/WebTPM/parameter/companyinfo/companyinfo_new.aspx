<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="companyinfo_new.aspx.vb" Inherits="WebTPM.companyinfo_new" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        $(function () {
            //Date picker
            $('#datePicker').datetimepicker({
                format: 'DD MMM yyyy'
            });

            $('[data-mask]').inputmask();
        });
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
                        <h1 class="m-0">New Company Info</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="#">Company Info</a></li>
                            <li class="breadcrumb-item active">Company Info New</li>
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
                <!-- SELECT2 EXAMPLE -->
                <div class="card card-default">
                    <div class="card-header">
                        <h3 class="card-title">Company Info Information</h3>

                        <div class="card-tools">
                            <button type="button" class="btn btn-tool" data-card-widget="collapse">
                                <i class="fas fa-minus"></i>
                            </button>
                            <button type="button" class="btn btn-tool" data-card-widget="remove">
                                <i class="fas fa-times"></i>
                            </button>
                        </div>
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
                        <div class="row">
                             <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCompanyCode">Company Code</label>
                                    <asp:TextBox ID="txtCompanyCode" MaxLength="5" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCompanyInfoName">Company Info Name</label>
                                    <asp:TextBox ID="txtCompanyInfoName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAddress">Address</label>
                                    <asp:TextBox ID="txtAddress" MaxLength="50" TextMode="MultiLine" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtZipCode">Zip Code</label>
                                    <asp:TextBox ID="txtZipCode" MaxLength="5" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtPhone">Phone</label>
                                    <asp:TextBox ID="txtPhone" runat="server" MaxLength="15" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtEmail">Email</label>
                                    <asp:TextBox ID="txtEmail" TextMode="Email" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBank">Bank</label>
                                    <asp:DropDownList runat="server" ID="ddlBank" CssClass="form-control select2"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAccNo">ACC No.</label>
                                    <asp:TextBox ID="txtAccNo" MaxLength="20" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNPWPNo">NPWP No.</label>
                                    <asp:TextBox ID="txtNPWPNo" runat="server" MaxLength="16" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNPWPDate">NPWP Date</label>
                                    <div class="input-group date" id="datePicker" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtNPWPDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#datePicker" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNPWPSigning">NPWP Signing</label>
                                    <asp:TextBox ID="txtNPWPSigning" runat="server" MaxLength="50" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBranch">Branch</label>
                                    <asp:DropDownList runat="server" ID="ddlBranch" CssClass="form-control select2"></asp:DropDownList>
                                </div>
                            </div>
                        </div> 
                        <div class="row">                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCOACode">COA Code</label>
                                    <asp:TextBox ID="txtCOACode" runat="server" MaxLength="10" CssClass="form-control" data-inputmask="'mask': ['999-999']" data-mask></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <!-- /.row -->
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="companyinfo_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
