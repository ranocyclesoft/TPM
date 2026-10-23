<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="item_edit.aspx.vb" Inherits="WebTPM.item_edit" %>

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
                        <h1 class="m-0">Edit Item</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="#">Item</a></li>
                            <li class="breadcrumb-item active">Item Edit</li>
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
                        <h3 class="card-title">Item Information</h3> 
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
                                    <label for="lblItemCode">Item Code</label><br />
                                    <asp:Label ID="lblItemCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblItemCode">Item Code</label><br />
                                    <asp:DropDownList ID="ddlItemCode" CssClass="form-control select2" runat="server">
                                        <asp:ListItem Selected="True" Value="A">A : ALAT</asp:ListItem> 
                                        <asp:ListItem Value="B">B : BUNTUT</asp:ListItem>
                                        <asp:ListItem Value="H">H : HINO</asp:ListItem>
                                        <asp:ListItem Value="N">N : NISSAN, EURO, PKC</asp:ListItem>
                                        <asp:ListItem Value="F">F : FUSO/MITSUBISHI</asp:ListItem>
                                        <asp:ListItem Value="AX"> AX : MERCY AXOR</asp:ListItem>
                                        <asp:ListItem Value="IG">IG : ISUZU GIGA</asp:ListItem>
                                        <asp:ListItem Value="T">T : BAN</asp:ListItem>
                                        <asp:ListItem Value="MR">MR : MINYAK REM</asp:ListItem>
                                        <asp:ListItem Value="OG">OG : OLI GARDAN</asp:ListItem>
                                        <asp:ListItem Value="OM">OM : OLI MESIN</asp:ListItem>
                                        <asp:ListItem Value="OS">OS : OLI SEAL</asp:ListItem>
                                        <asp:ListItem Value="OPS"> OPS : OLI POWER STEERING</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtItemName">Item Name</label>
                                    <asp:TextBox ID="txtItemName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBrand">Brand</label>
                                    <asp:DropDownList ID="ddlBrand" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlItemCategory">Item Category</label>
                                    <asp:DropDownList ID="ddlItemCategory" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlUOM">UOM</label>
                                    <asp:DropDownList ID="ddlUOM" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlLocation">Location</label>
                                    <asp:DropDownList ID="ddlLocation" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="item_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
