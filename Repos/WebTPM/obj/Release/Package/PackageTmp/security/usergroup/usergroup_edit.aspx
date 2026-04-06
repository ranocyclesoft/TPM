<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="usergroup_edit.aspx.vb" Inherits="WebTPM.usergroup_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server"> 
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <asp:ScriptManager ID="ScriptManager1" runat="server" />
    <!-- Content Wrapper. Contains page content -->
    <div class="content-wrapper">
        <!-- Content Header (Page header) -->
        <div class="content-header">
            <div class="container-fluid">
                <div class="row mb-2">
                    <div class="col-sm-6">
                        <h1 class="m-0">Edit User Group</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Security</a></li>
                            <li class="breadcrumb-item"><a href="#">User group</a></li>
                            <li class="breadcrumb-item active">User Group Edit</li>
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
                        <h3 class="card-title">User Group Information</h3> 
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
                                    <label for="InputUserGroupCode">User Group Code</label>
                                    <asp:TextBox ID="txtUserGroupCode" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div> 
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="InputUserGroupName">User Group Name</label>
                                    <asp:TextBox ID="txtUserGroupName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div> 
                        </div> 
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="Desc">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div> 
                        </div>
                        <!-- /.row -->
                        <asp:Button ID="btnSelectAll" runat="server" Text="Select All" CssClass="btn btn-primary btn-xs" />
                        &nbsp;&nbsp;   
                        <asp:Button ID="btnDeselectAll" runat="server" Text="Deselect All" CssClass="btn btn-primary btn-xs" />
                        <div class="card-header">
                            <h3 class="card-title">Menu</h3> 
                        </div>
                        <br />
                        <asp:UpdatePanel ID="UpdatePanel3" runat="server">
                            <ContentTemplate>
                                <asp:GridView ID="gvData" runat="server" Width="100%" ShowFooter="true" DataKeyNames="Pk_Menu"
                                    AutoGenerateColumns="false" HorizontalAlign="Center" EmptyDataText="No Data Seleted">
                                    <RowStyle CssClass="table table-striped table-bordered" VerticalAlign="Middle" />
                                    <HeaderStyle CssClass="table table-striped table-bordered" VerticalAlign="Middle" />
                                    <AlternatingRowStyle CssClass="table table-striped table-bordered" />
                                    <FooterStyle CssClass="table table-striped table-bordered" VerticalAlign="Middle" />
                                    <Columns>
                                        <asp:TemplateField Visible="false">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMenuID" runat="server" Text='<%# Bind("Pk_Menu") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Menu Name" ItemStyle-CssClass="GvItem">
                                            <ItemTemplate>
                                                <asp:Label ID="lblMenuName" runat="server" Text='<%# Bind("Name_Menu") %>' Font-Bold='<%# IIf(Eval("Level_Menu").ToString().Equals("0"), True, False) %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Visible" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkVisible" Visible='<%# Bind("HasView_Menu") %>' Checked='<%# Bind("isView_GroupAccess") %>' runat="server" class="form-check-input" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Create New" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkAdd" Visible='<%# Bind("HasAdd_Menu") %>'  Checked='<%# Bind("isAdd_GroupAccess") %>' runat="server" class="form-check-input" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkEdit" Visible='<%# Bind("HasEdit_Menu") %>' Checked='<%# Bind("isEdit_GroupAccess") %>' runat="server" class="form-check-input" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Delete" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkDelete" Visible='<%# Bind("HasDelete_Menu") %>' Checked='<%# Bind("isDelete_GroupAccess") %>' runat="server" class="form-check-input" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Approve" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkApprove" Visible='<%# Bind("HasApprove_Menu") %>' Checked='<%# Bind("isApprove_GroupAccess") %>' runat="server" class="form-check-input" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="UnApprove" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkUnApprove" Visible='<%# Bind("HasUnApprove_Menu") %>' Checked='<%# Bind("isUnApprove_GroupAccess") %>' runat="server" class="form-check-input" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </ContentTemplate>
                        </asp:UpdatePanel> 
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="usergroup_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
