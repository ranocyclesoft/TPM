<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="custom_emklprice_new.aspx.vb" Inherits="WebTPM.custom_emklprice_new" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">  

        function LCL() { 
            var txtMinTonase = document.getElementById("<%= txtMinTonase.ClientID %>");
            // Disable the element 
            txtMinTonase.disabled = false; 
            $('.select2').select2();
        }

        function NonLCL() { 
            var txtMinTonase = document.getElementById("<%= txtMinTonase.ClientID %>");
            // Disable the element 
            txtMinTonase.disabled = true;             
            document.getElementById('<%= txtMinTonase.ClientID %>').value = "0";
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
                        <h1 class="m-0">New Custom EMKL Price</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="#">Custom EMKL Price</a></li>
                            <li class="breadcrumb-item active">Custom EMKL Price New</li>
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
                        <h3 class="card-title">Custom EMKL Price Information</h3>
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
                        <div class="alert alert-success alert-dismissible" id="pnlSuccess" runat="server" visible="false">
                            <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                            <h5><i class="icon fas fa-exclamation-triangle"></i>success</h5>
                            <asp:Label runat="server" ID="lblsuccess"></asp:Label>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblCustomEMKLPriceCode">EMKL Code</label><br />
                                    <asp:Label ID="lblCustomEMKLPriceCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="ddlCustomerFrom">Customer</label>
                                    <asp:DropDownList runat="server" ID="ddlCustomer" CssClass="form-control select2"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="txtSize">Size</label>
                                            <asp:DropDownList runat="server" ID="ddlSize" CssClass="form-control select2" OnSelectedIndexChanged="ddlSize_OnSelectedIndexChanged" AutoPostBack="true">
                                                <asp:ListItem Selected="True" Value="20">20</asp:ListItem>
                                                <asp:ListItem Value="40">40</asp:ListItem>
                                                <asp:ListItem Value="LCL">LCL</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <%--<asp:Panel runat="server" ID="pnlNonLCL" Enable="false">--%>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtCustomFirst">Custom First</label>
                                        <asp:TextBox ID="txtCustomFirst" MaxLength="20" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtCustomNext">Custom Next</label>
                                        <asp:TextBox ID="txtCustomNext" MaxLength="20" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                       <%-- </asp:Panel>--%>
                       <%-- <asp:Panel runat="server" ID="pnlLCL" Enable="false">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtLCLFirst">LCL First</label>
                                        <asp:TextBox ID="txtLCLFirst" MaxLength="20" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtLCLNext">LCL Next</label>
                                        <asp:TextBox ID="txtLCLNext" MaxLength="20" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                        </asp:Panel>--%>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtMinTonase">Minimal Tonase</label>
                                    <asp:TextBox ID="txtMinTonase" MaxLength="1" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' Enabled="false"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" MaxLength="250" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="custom_emklprice_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
