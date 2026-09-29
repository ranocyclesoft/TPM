<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="stocksparepart_detail.aspx.vb" Inherits="WebTPM.stocksparepart_detail" %>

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
                            columns: [0, 1, 2, 3]
                        }
                    },
                    {
                        extend: 'excel',
                        text: 'excel',
                        exportOptions: {
                            modifier: {
                                page: 'all'
                            },
                            columns: [0, 1, 2, 3]
                        }
                    },
                    {
                        extend: 'pdf',
                        text: 'pdf',
                        exportOptions: {
                            modifier: {
                                page: 'all',
                            },
                            columns: [0, 1, 2, 3]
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
                        <h1 class="m-0">Detail Stock Sparepart
                        <br />
                            <asp:Label runat="server" ID="lblNameItem"></asp:Label></h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Warehouse</a></li>
                            <li class="breadcrumb-item"><a href="#">Stock Sparepart</a></li>
                            <li class="breadcrumb-item active">Stock Sparepart Detail</li>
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
                        <h3 class="card-title">Stock Sparepart Information</h3>
                        <br />
                        <br />
                        <label for="lblTotalStock">Total Qty Stock : </label>
                        <asp:Label runat="server" ID="lblTotalStock" Width="400px" Height="18px"></asp:Label>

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
                        <asp:Repeater runat="server" ID="rptData" OnItemDataBound="rptData_ItemDataBound">
                            <HeaderTemplate>
                                <table id="datatable" class="table table-striped table-bordered">
                                    <thead>
                                        <tr class="text-center">
                                            <th>Date</th>
                                            <th>Type</th>
                                            <th>Price</th>
                                            <th>Qty</th>
                                            <th>Reference No.</th>
                                        </tr>
                                    </thead>
                                    <tbody>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <tr>
                                    <asp:HiddenField ID="hdnQty" runat="server" Value='<%# Eval("Qty") %>' />
                                    <asp:HiddenField ID="hdnType" runat="server" Value='<%# Eval("Type") %>' />
                                    <td class="text-center"><%# Eval("TransactionDate", "{0:dd MMM yyyy HH:mm}") %></td>
                                    <td class="text-center"><%# Eval("Type") %></td>
                                    <td class="text-right"><%# String.Format("{0, 0:n0}", Eval("Price")) %></td>
                                    <td class="text-center"><%# Eval("Qty") %></td>
                                    <td><%# Eval("RefrenceNo") %></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                    </table>
                            </FooterTemplate>
                        </asp:Repeater>
                        <br />
                        <a href="stocksparepart_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
