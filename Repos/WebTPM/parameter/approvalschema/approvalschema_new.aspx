<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="approvalschema_new.aspx.vb" Inherits="WebTPM.approvalschema_new" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        $(function () {
            $('.select2').select2()

            $("#datatable").DataTable({
                "lengthChange": false,
                "autoWidth": true
            }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');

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
                        <h1 class="m-0">New Approval Schema</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="#">Approval Schema</a></li>
                            <li class="breadcrumb-item active">Approval Schema New</li>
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
                        <h3 class="card-title">Approval Schema Information</h3>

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
                                    <label for="txtApprovalSchemaCode">Approval Schema Code</label>
                                    <asp:TextBox ID="txtApprovalSchemaCode" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtApprovalSchemaName">Approval Schema Name</label>
                                    <asp:TextBox ID="txtApprovalSchemaName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlItemCategory">Item Category</label>
                                    <asp:DropDownList ID="ddlItemCategory" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBranch">Branch</label>
                                    <asp:DropDownList ID="ddlBranch" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlApprovalType">Approval Type</label>
                                    <asp:DropDownList ID="ddlApprovalType" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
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
                        <div class="card-header">
                            <h3 class="card-title">Approval Level</h3>
                        </div>
                        <br />
                        <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                            <HeaderTemplate>
                                <table id="datatable" class="table table-striped table-bordered">
                                    <thead>
                                        <tr>
                                            <th>Level</th>
                                            <th>Branch</th>
                                            <th>Position</th>
                                            <th>Alternate Branch</th>
                                            <th>Alternate Position</th>
                                            <th>Plafon Maximum</th>
                                            <th class="text-center">Action</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <tr>
                                    <asp:HiddenField ID="hdnMaxPlafond" runat="server" Value='<%# Eval("Level_ApprovalSchemaDetail") %>' />
                                    <asp:HiddenField ID="hdnBranchID" runat="server" Value='<%# Eval("ApproverBranch_ApprovalSchemaDetail") %>' />
                                    <asp:HiddenField ID="hdnPositionID" runat="server" Value='<%# Eval("ApproverPosition_ApprovalSchemaDetail") %>' />
                                    <asp:HiddenField ID="hdnAlternateBranchID" runat="server" Value='<%# Eval("AlternateBranch_ApprovalSchemaDetail") %>' />
                                    <asp:HiddenField ID="hdnAlternatePositionID" runat="server" Value='<%# Eval("AlternatePosition_ApprovalSchemaDetail") %>' />

                                    <td><%# Eval("Level_ApprovalSchemaDetail") %>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlBranchGv" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList></td>
                                    <td>
                                        <asp:DropDownList ID="ddlPositionGv" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList></td>
                                    <td>
                                        <asp:DropDownList ID="ddlAlternateBranchGv" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList></td>
                                    <td>
                                        <asp:DropDownList ID="ddlAlternatePositionGv" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList></td>
                                    <td>
                                        <asp:TextBox ID="txtMaxPlafond" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' MaxLength="20" Text='<%# String.Format("{0, 0:n2}", Eval("MaxPlafond_ApprovalSchemaDetail")) %>'></asp:TextBox></td>
                                    <td class="text-center">
                                        <asp:LinkButton runat="server" ID="lbAdd" CausesValidation="True" Text="Add" CommandName="AddLevel" />
                                        <asp:LinkButton runat="server" ID="lbDelete" CausesValidation="True" Text="| Delete" CommandName="DeleteLevel" />
                                    </td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                    </table>
                            </FooterTemplate>
                        </asp:Repeater>
                        <!-- /.row -->

                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="approvalschema_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>

            <%--<div class="modal fade" id="modal-default">
                        <div class="modal-dialog">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h4 class="modal-title">Create Approval Level</h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="txtLevel">Level</label>
                                                <asp:TextBox ID="txtLevel" runat="server" ReadOnly="true" CssClass="form-control"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="ddlBranchLevel">Branch</label>
                                                <asp:DropDownList ID="ddlBranchLevel" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="ddlPositionLevel">Position</label>
                                                <asp:DropDownList ID="ddlPositionLevel" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="ddlAlternateBranch">Altenate Branch</label>
                                                <asp:DropDownList ID="ddlAlternateBranch" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="ddlAlternatePosition">Alternate Position</label>
                                                <asp:DropDownList ID="ddlAlternatePosition" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="txtPlafondMaximum">Plafond maximum</label>
                                                <asp:TextBox ID="txtPlafondMaximum" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)' MaxLength="20"></asp:TextBox>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer justify-content-between">
                                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                                    <asp:Button runat="server" ID="btnCreateApprovalLevel" Text="Save" CssClass="btn btn-primary" AutoPostBack="True" OnClick="btnCreateApprovalLevel_Click" />
                                </div>
                            </div>
                            <!-- /.modal-content -->
                        </div>
                        <!-- /.modal-dialog -->
                    </div>--%>
            <!-- /.modal -->
        </section>
    </div>
</asp:Content>
