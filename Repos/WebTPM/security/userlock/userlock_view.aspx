<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="userlock_view.aspx.vb" Inherits="WebTPM.userlock_view" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <script>  
        $(function () {
            $("#datatable").DataTable({
                "lengthChange": false,
                "autoWidth": true,
                "buttons": [
                    {
                        extend: 'copy',
                        text: 'copy',
                        exportOptions: {
                            modifier: {
                                page: 'all',
                            },
                            columns: [0, 1, 2, 3, 4, 5, 6]
                        }
                    },
                    {
                        extend: 'excel',
                        text: 'excel',
                        exportOptions: {
                            modifier: {
                                page: 'all'
                            },
                            columns: [0, 1, 2, 3, 4, 5, 6]
                        }
                    },
                    {
                        extend: 'pdf',
                        text: 'pdf',
                        exportOptions: {
                            modifier: {
                                page: 'all',
                            },
                            columns: [0, 1, 2, 3, 4, 5, 6]
                        }
                    }
                ]
            }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');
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
                        <h1 class="m-0">View User Lock</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Security</a></li>
                            <li class="breadcrumb-item"><a href="userlock_view">User Lock</a></li>
                            <li class="breadcrumb-item active">User Lock View</li>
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
                <div class="row">
                    <div class="col-12">
                        <div class="card table-responsive"> 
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
                                    <h5><i class="icon fas fa-check"></i>success</h5>
                                    <asp:Label runat="server" ID="lblsuccess"></asp:Label>
                                </div>
                                <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                    <HeaderTemplate>
                                        <table id="datatable" class="table table-striped table-bordered">
                                            <thead>
                                                <tr>
                                                    <th>User Name</th>
                                                    <th>Ip Address</th>
                                                    <th>Email</th>
                                                    <th>User Group</th>

                                                    <th>Last Login</th>
                                                    <th>Is In Used</th>
                                                    <th>Is sys Admin</th>
                                                    <th>Is Disable</th>

                                                    <th class="text-center">Action</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("Username_User") %></td>
                                            <td><%# Eval("IpAddress_User") %></td>
                                            <td><%# Eval("Email_User") %></td>
                                            <td><%# Eval("Name_UserGroup") %></td>

                                            <td><%# Eval("LastLogin_User") %></td>
                                            <td><%# Eval("IsInUsed") %></td>
                                            <td><%# Eval("SysAdmin") %></td>
                                            <td><%# Eval("IsDisabled") %></td>                                            
                                            <asp:HiddenField ID="hdnIsDisabled" runat="server" Value='<%# Eval("IsDisabled") %>' />

                                            <td class="text-center">
                                                <asp:LinkButton runat="server" ID="Redirect1" Text="Enabled" CommandArgument='<%# Eval("Pk_User") %>' CommandName="LockUnlock" />
                                                | <asp:LinkButton runat="server" ID="Redirect2" Text="Set Not In Use" CommandArgument='<%# Eval("Pk_User") %>' CommandName="IsNotUse" />

                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                                    </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
