<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="debitnote_truckingcoil_detail.aspx.vb" Inherits="WebTPM.debitnote_truckingcoil_detail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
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
                                columns: [0, 1, 2, 3, 4]
                            }
                        },
                        {
                            extend: 'excel',
                            text: 'excel',
                            exportOptions: {
                                modifier: {
                                    page: 'all'
                                },
                                columns: [0, 1, 2, 3, 5]
                            }
                        },
                        {
                            extend: 'pdf',
                            text: 'pdf',
                            exportOptions: {
                                modifier: {
                                    page: 'all',
                                },
                                columns: [0, 1, 2, 3, 4]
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
                        <h1 class="m-0">Detail Debit Note</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Admin Trucking Coil</a></li>
                            <li class="breadcrumb-item"><a href="debitnote_truckingcoil_view">Debit Note</a></li>
                            <li class="breadcrumb-item active">Debit Note Detail</li>
                        </ol>
                    </div>
                    <!-- /.col -->
                </div>
                <!-- /.row -->
            </div>
        </div>
        <!-- /.content-header -->
        <!-- Main content -->
        <section class="content">
            <div class="container-fluid">
                <div class="row">
                    <div class="col-12">
                        <div class="card table-responsive">
                            <div class="card-header">
                                <h3 class="card-title">Debit Note Trucking Coil Bill Information</h3>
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
                                <asp:Repeater runat="server" ID="rptBill" OnItemDataBound="rptBill_ItemDataBound">
                                    <HeaderTemplate>
                                        <table id="datatable" class="table table-striped table-bordered" style="margin-top: 10px">
                                            <thead>
                                                <tr class="text-center">
                                                    <th>No</th>
                                                    <th>Transaction Name</th>
                                                    <th>Tagihan</th>
                                                    <th>Kuitansi</th>
                                                    <th>Price</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <td class="text-center"><%# Eval("No") %> </td>
                                            <td><%# Eval("Transaction_Name") %></td>
                                            <td class="text-center"><%# Eval("Bill") %></td>
                                            <td class="text-center"><%# Eval("Kuitansi") %></td>
                                            <td class="text-right">
                                                <asp:Label ID="lblPrice" Text='<%# String.Format("{0, 0:n0}", Eval("Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody> 
                                                 <tr class="text-right">
                                                     <td colspan="4"><strong>Total:</strong></td>
                                                     <td>
                                                         <asp:Label ID="lblTotalPrice" runat="server" />
                                                     </td>
                                                 </tr>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                                <asp:Button runat="server" ID="btnBack" Text="Back" CssClass="btn btn-primary" OnClick="btnBack_Click" style="margin-top:10px"/>
                            </div>
                        </div>

                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
