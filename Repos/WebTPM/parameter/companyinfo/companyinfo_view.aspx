<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="companyinfo_view.aspx.vb" Inherits="WebTPM.companyinfo_view" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Page specific script -->
    <script>  
        $(function () {
            $("#datatable").DataTable({
                "responsive": true,
                "lengthChange": false,
                "autoWidth": false,
                "buttons": [
                    {
                        extend: 'copy',
                        text: 'copy',
                        exportOptions: {
                            modifier: {
                                page: 'all',
                            },
                            columns: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
                        }
                    },
                    {
                        extend: 'excel',
                        text: 'excel',
                        exportOptions: {
                            modifier: {
                                page: 'all'
                            },
                            columns: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
                        }
                    },
                    {
                        extend: 'pdf',
                        text: 'pdf',
                        exportOptions: {
                            modifier: {
                                page: 'all',
                            },
                            columns: [0, 1, 2, 3, 4, 5, 6, 7, 8, 9]
                        }
                    }
                ]
            }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');
        });

        function InitConfirmModal(id, name) {
            document.getElementById('lblName').innerText = name;
            $("#<%=hdnValueID.ClientID %>").val(id);
        }

        function ConfirmDelete() {
            var btnID = '<%=btnConfirmDelete.ClientID %>';
            var label = document.getElementById('lblName').innerText;
            var value = $("#" + '<%= hdnValueID.ClientID %>').val();
            var params = 'Delete;' + value + ';' + label;
            __doPostBack(btnID, params);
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
                        <h1 class="m-0">Company Info List</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="companyinfo_view">Company Info</a></li>
                            <li class="breadcrumb-item active">Company Info View</li>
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
                            <div class="card-header">
                                <a href="companyinfo_new" class="btn btn-primary" id="btnNew" runat="server">Create</a>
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
                                    <h5><i class="icon fas fa-check"></i>success</h5>
                                    <asp:Label runat="server" ID="lblsuccess"></asp:Label>
                                </div>
                                <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand">
                                    <HeaderTemplate>
                                        <table id="datatable" class="table table-striped table-bordered">
                                            <thead>
                                                <tr>
                                                    <th>Code</th>
                                                    <th>Name</th>
                                                    <th>Address</th>
                                                    <th>Code Zip</th>
                                                    <th>Phone</th>
                                                    <th>Email</th>
                                                    <th>Branch</th>
                                                    <th>Bank</th>
                                                    <th>Acc No.</th>
                                                    <th>NPWP No.</th>
                                                    <%--  <th>NPWP Date</th>
                                                    <th>NPWP Signing</th>
                                                    <th>COA Code</th>--%>
                                                    <th class="text-center">Action</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>

                                            <td><%# Eval("Code_Company") %></td>
                                            <td><%# Eval("Name_Company") %></td>
                                            <td><%# Eval("Address") %></td>
                                            <td><%# Eval("Code_Zip") %></td>
                                            <td><%# Eval("Phone") %></td>
                                            <td><%# Eval("Email") %></td>
                                            <td><%# Eval("Name_Branch") %></td>
                                            <td><%# Eval("Name_Bank") %></td>
                                            <td><%# Eval("ACC_No") %></td>
                                            <td><%# Eval("NPWP_No") %></td>
                                           <%-- <td><%# Convert.ToDateTime(Eval("NPWP_Date")).ToString("dd MMM yyyy")  %></td>
                                            <td><%# Eval("NPWP_Signing") %></td>
                                            <td><%# Eval("COA_Code") %></td>--%>
                                            <td class="text-center">
                                                <asp:LinkButton runat="server" ID="btnEdit" Text="Edit" CommandArgument='<%# Eval("Pk_CompanyInfo") %>' CommandName="EdiCompanyInfo" />
                                                |
                                                <a href="#modal-delete" onclick="InitConfirmModal('<%# Eval("Pk_CompanyInfo") %>','<%# Eval("Name_Company") %>')" data-animation="blur" data-plugin="custommodal" data-overlayspeed="100" data-overlaycolor="#36404a" data-toggle="modal">Delete</a>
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
            <div class="modal fade" id="modal-delete">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title">Confirm Delete Company Info</h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <p>Are you sure delete <strong><span id="lblName"></span></strong> from database?</p>
                            <asp:HiddenField runat="server" ID="hdnValueID" />
                        </div>
                        <div class="modal-footer justify-content-between">
                            <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                            <asp:Button runat="server" ID="btnConfirmDelete" Text="Yes" CssClass="btn btn-danger" OnClientClick="ConfirmDelete();" />
                        </div>
                    </div>
                    <!-- /.modal-content -->
                </div>
                <!-- /.modal-dialog -->
            </div>
            <!-- /.modal -->
        </section>
    </div>
</asp:Content>
