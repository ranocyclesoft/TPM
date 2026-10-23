<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="customer_edit.aspx.vb" Inherits="WebTPM.customer_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .myFileUpload {
            background-color: #f0f0f0;
            border: 1px solid #ccc;
            padding: 5px;
            font-family: Arial, sans-serif;
            color: #333;
        }

        .button-label {
            background-color: #007bff;
            color: white;
            padding: 8px 16px;
            border-radius: 4px;
            display: inline-block;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="container-fluid">
                <div class="row mb-2">
                    <div class="col-sm-6">
                        <h1 class="m-0">Edit Customer</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="#">Customer</a></li>
                            <li class="breadcrumb-item active">Customer Edit</li>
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
                        <h3 class="card-title">Customer Information</h3>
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
                                    <label for="lblCustomerCode">Customer Code</label><br />
                                    <asp:Label ID="lblCustomerCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCustomerName">Customer Name</label>
                                    <asp:TextBox ID="txtCustomerName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAddress">Address</label>
                                    <asp:TextBox ID="txtAddress" MaxLength="250" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtPhone">Phone</label>
                                    <asp:TextBox ID="txtPhone" runat="server" MaxLength="15" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtEmail">Email Adress</label>
                                    <asp:TextBox ID="txtEmail" runat="server" MaxLength="15" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtPICName">PIC Name</label>
                                    <asp:TextBox ID="txtPICName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlLetterHead">Letter Head</label>
                                    <asp:DropDownList ID="ddlLetterHead" CssClass="form-control select2" runat="server">
                                        <asp:ListItem Value="TPM">TPM</asp:ListItem>
                                        <asp:ListItem Value="TPE">TPE</asp:ListItem>
                                        <asp:ListItem Value="PMS">PMS</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBankInvoice">Bank Invoice</label>
                                    <asp:DropDownList ID="ddlBankInvoice" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAccCompanyInvoice">Acc. No. Company Invoice</label>
                                    <asp:TextBox ID="txtAccCompanyInvoice" MaxLength="20" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBankDebitNote1">Bank Debit Note 1 </label>
                                    <asp:DropDownList ID="ddlBankDebitNote1" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAccCompanyDebitNote1">Acc. Company Debit Note 1</label>
                                    <asp:TextBox ID="txtAccCompanyDebitNote1" MaxLength="20" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBankDebitNote2">Bank Debit Note 2 </label>
                                    <asp:DropDownList ID="ddlBankDebitNote2" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAccCompanyDebitNote2">Acc. No. Company Debit Note 2 </label>
                                    <asp:TextBox ID="txtAccCompanyDebitNote2" MaxLength="20" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNPWP">NPWP No</label>
                                    <asp:TextBox ID="txtNPWP" MaxLength="16" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNPWPDoc">NPWP Doc</label>
                                    <br />
                                    <asp:FileUpload ID="FileUpload1" runat="server" CssClass="button-label" />
                                    <span>
                                        <asp:HyperLink ID="lnkViewFileUpload" runat="server" Target="_blank" Text="View Current File" Visible="false" /></span>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="chbIsAdmin">Is PPH </label>
                                    <br />
                                    <input type="checkbox" runat="server" id="chbPPh" name="my-checkbox" checked data-bootstrap-switch>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="customer_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>

    </div>

</asp:Content>
