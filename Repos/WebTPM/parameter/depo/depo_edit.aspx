<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="depo_edit.aspx.vb" Inherits="WebTPM.depo_edit" %>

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
                        <h1 class="m-0">Edit Depo</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="#">Depo</a></li>
                            <li class="breadcrumb-item active">Depo Edit</li>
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
                        <h3 class="card-title">Depo Information</h3>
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
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDepoCode">Depo Code</label><br />
                                    <asp:Label ID="lblDepoCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtDepoName">Depo Name</label>
                                    <asp:TextBox ID="txtDepoName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">                            
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="txtRefundDuration">Refund Duration</label>
                                    <asp:TextBox ID="txtRefundDuration" MaxLength="3" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-1">
                                <div class="form-group">
                                    <label for="txtRefundDuration">&nbsp</label><br />
                                    <label for="txtRefundDuration">days</label>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="txtReprintDuration">Reprint Duration</label>
                                    <asp:TextBox ID="txtReprintDuration" MaxLength="3" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-1">
                                <div class="form-group">
                                    <label for="txtReprintDuration">&nbsp</label><br />
                                    <label for="txtReprintDuration">days</label>
                                </div>
                            </div>                                                       
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="txtRevisiDuration">Revisi Duration</label>
                                    <asp:TextBox ID="txtRevisiDuration" MaxLength="3" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-1">
                                <div class="form-group">
                                    <label for="txtRevisiDuration">&nbsp</label><br />
                                    <label for="txtRevisiDuration">days</label>
                                </div>
                            </div>
                        </div>
                        <div class="row"> 
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAddress">Address</label>
                                    <asp:TextBox ID="txtAddress" MaxLength="250" runat="server" CssClass="form-control" TextMode="MultiLine"></asp:TextBox>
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
                        <a href="depo_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
