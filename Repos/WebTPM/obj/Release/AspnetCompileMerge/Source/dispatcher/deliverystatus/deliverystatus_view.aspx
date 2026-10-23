<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="deliverystatus_view.aspx.vb" Inherits="WebTPM.deliverystatus_view" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Page specific script -->
    <script>    
        $(function () {
            $('#datePickerDateFrom').datetimepicker({
                format: 'DD MMM yyyy',
                icons: { time: 'far fa-clock' },
                defaultDate: new Date()
            });

            $('#datePickerDateTo').datetimepicker({
                ignoreReadonly: true,
                format: 'DD MMM yyyy',
                icons: { time: 'far fa-clock' },
                defaultDate: new Date()
            });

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

        function InitConfirmModal(id, name) { 
            document.getElementById('lblName').innerText = name;
            $("#<%=hdnValueID.ClientID %>").val(id);
        }

        function ConfirmStatus() {
            var btnID = '<%=btnConfirmStatus.ClientID %>';
            var label = document.getElementById('lblName').innerText;
            var value = $("#" + '<%= hdnValueID.ClientID %>').val();
            var status = $("#" + '<%= ddlDeliveryStatus.ClientID %>').val();
            var params = 'Delete;' + value + ';' + label + ';' + status;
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
                        <h1 class="m-0">Delivery Status List</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Delivery Status</a></li>
                            <li class="breadcrumb-item"><a href="deliverystatus_view">Delivery Status</a></li>
                            <li class="breadcrumb-item active">Delivery Status View</li>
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
                                <div class="row">
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label for="txtDateFrom">Date From</label>
                                            <div class="input-group date" id="datePickerDateFrom" data-target-input="nearest">
                                                <asp:TextBox runat="server" ID="txtDateFrom" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                                <div class="input-group-append" data-target="#datePickerDateFrom" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label for="txtDateTo">Date To</label>
                                            <div class="input-group date" id="datePickerDateTo" data-target-input="nearest">
                                                <asp:TextBox runat="server" ID="txtDateTo" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                                <div class="input-group-append" data-target="#datePickerDateTo" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-3" style="margin-top: 32px">
                                        <div class="form-group">
                                            <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                        </div>
                                    </div>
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
                                <div class="alert alert-success alert-dismissible" id="pnlSuccess" runat="server" visible="false">
                                    <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                                    <h5><i class="icon fas fa-check"></i>success</h5>
                                    <asp:Label runat="server" ID="lblsuccess"></asp:Label>
                                </div>
                                <asp:Repeater runat="server" ID="rptData">
                                    <HeaderTemplate>
                                        <table id="datatable" class="table table-striped table-bordered">
                                            <thead>
                                                <tr class="text-center">
                                                    <th>Order Code</th>
                                                    <th>Order Date</th>
                                                    <th>Driver</th>
                                                    <th>Vehicle</th>
                                                    <th>Customer Order</th>
                                                    <th>Customer To</th>
                                                    <th>Delivery Status</th>
                                                    <th class="text-center">Action</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <td class="text-center"><%# Eval("Code_Order") %></td>
                                            <td class="text-center"><%# Eval("Date_Order", "{0:dd MMM yyyy}") %></td>
                                            <td><%# Eval("Driver") %></td>
                                            <td><%# Eval("Vehicle") %></td>
                                            <td><%# Eval("CustomerOrder") %></td>
                                            <td><%# Eval("CustomerTo") %></td>
                                            <td class="text-center"><%# Eval("DeliveryStatus") %></td>
                                            <td class="text-center">
                                                <asp:LinkButton runat="server" ID="btnEdit" Text="" CommandArgument='<%# Eval("Pk_OrderTruckingCoil") %>' CommandName="EditOrder" />
                                                
                                                <a href="#modal-update" onclick="InitConfirmModal('<%# Eval("Pk_OrderTruckingCoil") %>','<%# Eval("Code_Order") %>')" data-animation="blur" data-plugin="custommodal" data-overlayspeed="100" data-overlaycolor="#36404a" data-toggle="modal">Update</a>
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
            <div class="modal fade" id="modal-update">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h4 class="modal-title">Choose Status Activity</h4>
                            <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                                <span aria-hidden="true">&times;</span>
                            </button>
                        </div>
                        <div class="modal-body">
                            <p>Please Select delivery status of Order no. <strong><span id="lblName"></span></strong>&nbsp</p>
                            <asp:HiddenField runat="server" ID="hdnValueID" />
                            <asp:DropDownList runat="server" ID="ddlDeliveryStatus" CssClass="form-control select2" Style="width: 100%;">
                                <asp:ListItem Selected="True" Value="1">Data Order Terinput</asp:ListItem>
                                <asp:ListItem Value="2">Sopir menerima Orderan</asp:ListItem>
                                <asp:ListItem Value="3">Sopir sampai ke lokasi Muat</asp:ListItem>
                                <asp:ListItem Value="4">Sopir sampai ke lokasi Tujuan</asp:ListItem>
                                <asp:ListItem Value="5">Sopir sampai ke lokasi Depo</asp:ListItem>
                                <asp:ListItem Value="6">Sopir sampai ke lokasi Garasi</asp:ListItem>
                                <asp:ListItem Value="7">Sopir menyerahkan berkas-berkas</asp:ListItem>
                                <asp:ListItem Value="8">Berkas dan pengeluaran tercatat</asp:ListItem>
                                <asp:ListItem Value="9">Berkas siap dikirim ke kantor</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                        <div class="modal-footer justify-content-between">
                            <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                            <asp:Button runat="server" ID="btnConfirmStatus" Text="Yes" CssClass="btn btn-danger" OnClientClick="ConfirmStatus();" />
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
