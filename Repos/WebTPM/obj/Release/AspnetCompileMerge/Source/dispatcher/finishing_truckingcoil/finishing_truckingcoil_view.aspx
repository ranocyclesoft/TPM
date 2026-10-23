<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="finishing_truckingcoil_view.aspx.vb" Inherits="WebTPM.finishing_truckingcoil_view" %>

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
                        <h1 class="m-0">Finishing Trucking Coil List</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Dispatcher</a></li>
                            <li class="breadcrumb-item"><a href="finishing_truckingcoil_view">Finishing Trucking Coil</a></li>
                            <li class="breadcrumb-item active">Finishing Trucking Coil View</li>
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
                                            <label for="txtDateFrom">Date Order From</label>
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
                                            <label for="txtDateTo">Date Order To</label>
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
                                <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                    <HeaderTemplate>
                                        <table id="datatable" class="table table-striped table-bordered">
                                            <thead>
                                                <tr class="text-center">
                                                    <th>Date Order</th>
                                                    <th>Date Execute</th>
                                                    <th>Driver</th>

                                                    <th>Vehicle</th>
                                                    <th>Container No.</th>
                                                    <th>Customer Order</th>
                                                    <th>Customer To</th>

                                                    <th>Size</th>
                                                    <th>AJU No.</th>
                                                    <th>Status</th>
                                                    <th class="text-center">Action</th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <td class="text-center"><%# Eval("Date_Order", "{0:dd MMM yyyy}") %></td>
                                            <td class="text-center"><%# Eval("ExecuteDate_Order", "{0:dd MMM yyyy}") %></td>
                                            <td><%# Eval("Driver_Name") %></td>

                                            <td class="text-center"><%# Eval("Code_Vehicle") %></td>
                                            <td><%# Eval("Container_No") %></td>
                                            <td><%# Eval("CustomerOrder") %></td>
                                            <td><%# Eval("CustomerTo") %></td>

                                            <td class="text-center"><%# Eval("Size") %></td>
                                            <td><%# Eval("AJU_No") %></td>
                                            <td class="text-center"><asp:Label ID="lblStatus" Text='<%# Eval("Status") %>' runat="server" Height="18px"></asp:Label></td>
                                            <td class="text-center">
                                                <asp:LinkButton runat="server" ID="btnUpdate" Text="Add |" CommandArgument='<%# Eval("Pk_OrderTruckingCoil") %>' CommandName="UpdateFinishing" />
                                             
                                                <asp:LinkButton runat="server" ID="btnEdit" Text="Edit |" CommandArgument='<%# Eval("Pk_FinishingTruckingCoil") %>' CommandName="EditFinishing" />
                                                <asp:LinkButton runat="server" ID="btnDelete" Text="Delete" CommandArgument='<%# Eval("Pk_FinishingTruckingCoil") %>' CommandName="DeleteFinishing" />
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
                            <h4 class="modal-title">Confirm Delete Activity</h4>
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
