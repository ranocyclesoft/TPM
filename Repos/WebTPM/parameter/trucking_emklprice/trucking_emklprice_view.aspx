<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="trucking_emklprice_view.aspx.vb" Inherits="WebTPM.trucking_emklprice_view" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Page specific script -->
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
                            columns: [0, 1, 2, 3, 4, 5, 6, 7]
                        }
                    },
                    {
                        extend: 'excel',
                        text: 'excel',
                        exportOptions: {
                            modifier: {
                                page: 'all'
                            },
                            columns: [0, 1, 2, 3, 4, 5, 6, 7]
                        }
                    },
                    {
                        extend: 'pdf',
                        text: 'pdf',
                        exportOptions: {
                            modifier: {
                                page: 'all',
                            },
                            columns: [0, 1, 2, 3, 4, 5, 6, 7]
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
                        <h1 class="m-0">Trucking EMKL Price List</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="trucking_emklprice_view">Trucking EMKL Price</a></li>
                            <li class="breadcrumb-item active">Trucking EMKL Price View</li>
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
                                <a href="trucking_emklprice_new" class="btn btn-primary" id="btnNew" runat="server">Create</a>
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
                                                    <th>Customer Name</th>
                                                    <th>Destination Name</th>
                                                    <th>Size</th>
                                                    <th>Type</th>
                                                    <th>First Price</th>
                                                    <th>Next Price</th> 
                                                    <th>Group Price</th>
                                                    <th class="text-center">Action</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <td><%# Eval("Code_TruckingEMKLPrice") %></td>
                                            <td><%# Eval("Name_Customer") %></td>
                                            <td><%# Eval("Name_Destination") %></td>
                                            <td class="text-center"><%# Eval("Size") %></td>
                                            <td class="text-center"><%# Eval("Type") %></td>
                                            <td class="text-right"><%# String.Format("{0, 0:n2}", Eval("First_Price")) %></td>
                                            <td class="text-right"><%# String.Format("{0, 0:n2}", Eval("Next_Price")) %></td>                                             
                                            <td class="text-right"><%# String.Format("{0, 0:n2}", Eval("Group_Price")) %></td>
                                            <td class="text-center">
                                                <asp:LinkButton runat="server" ID="btnEdit" Text="Edit" CommandArgument='<%# Eval("Pk_TruckingEMKLPrice") %>' CommandName="EditTruckingEMKLPrice" />
                                                |
                                                <a href="#modal-delete" onclick="InitConfirmModal('<%# Eval("Pk_TruckingEMKLPrice") %>','<%# Eval("Code_TruckingEMKLPrice") %>')" data-animation="blur" data-plugin="custommodal" data-overlayspeed="100" data-overlaycolor="#36404a" data-toggle="modal">Delete</a>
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
                            <h4 class="modal-title">Confirm Delete Trucking EMKL Price</h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <p>Are you sure delete <strong><span id="lblName"></span></strong>&nbsp from database?</p>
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
