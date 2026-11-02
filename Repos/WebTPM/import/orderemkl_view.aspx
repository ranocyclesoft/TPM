<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="orderemkl_view.aspx.vb" Inherits="WebTPM.orderemkl_view" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <!-- Page specific script -->
    <script type="text/javascript">    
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
                            columns: [0, 1, 2, 3, 4]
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

        function InitProgressModal(id, code, name) {
            var labelcode = '<%= lblCode.ClientID %>';
            document.getElementById(labelcode).innerText = code;
            var lblNameOrder = '<%= lblNameOrder.ClientID %>';
            document.getElementById(lblNameOrder).innerText = name;

            $("#<%=hdnOrderId.ClientID %>").val(id);
            $("#<%=hdnCode.ClientID %>").val(code);
            $("#<%=hdnName.ClientID %>").val(name);

            document.getElementById("<%=chkBL.ClientID%>").style.visibility = "hidden";
            document.getElementById("<%=chkCO.ClientID%>").style.visibility = "hidden";
            document.getElementById("<%=chkPIB.ClientID%>").style.visibility = "hidden";
            document.getElementById("<%=chkETAShip.ClientID%>").style.visibility = "hidden";
            document.getElementById("<%=chkDO.ClientID%>").style.visibility = "hidden";

            document.getElementById("<%=chkKwDO.ClientID%>").style.visibility = "hidden";
            document.getElementById("<%=chkBillingPIB.ClientID%>").style.visibility = "hidden";
            document.getElementById("<%=chkSPPB.ClientID%>").style.visibility = "hidden";
            document.getElementById("<%=chkUploadCO.ClientID%>").style.visibility = "hidden";
            document.getElementById("<%=chkUploadTILA.ClientID%>").style.visibility = "hidden";
        }
        function showModal(code, name) {
            var labelcode = '<%= lblCode.ClientID %>';
            document.getElementById(labelcode).innerText = code;
            var lblNameOrder = '<%= lblNameOrder.ClientID %>';
            document.getElementById(lblNameOrder).innerText = name;

            document.getElementById('modal-progress').style.display = 'block';
            document.getElementById('modal-progress').classList.add('show');
        }

        function hideModal() {
            document.getElementById('modal-progress').style.display = 'none';
            document.querySelectorAll('.modal-backdrop').forEach(el => el.remove());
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
                        <h1 class="m-0">Order EMKL List</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Import</a></li>
                            <li class="breadcrumb-item"><a href="orderemkl_view">Order EMKL</a></li>
                            <li class="breadcrumb-item active">Order EMKL View</li>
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
                                            &nbsp
                                            <a href="orderemkl_new" class="btn btn-primary" id="btnNew" runat="server">Create</a>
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
                                <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand">
                                    <HeaderTemplate>
                                        <table id="datatable" class="table table-striped table-bordered">
                                            <thead>
                                                <tr class="text-center">
                                                    <th>Order Code</th>
                                                    <th>Date Order</th>
                                                    <th>Customer Order</th>
                                                    <th>B/L No</th>
                                                    <th>Status</th>
                                                    <th class="text-center">Action</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <td class="text-center"><%# Eval("Code_OrderEMKL") %></td>
                                            <td class="text-center"><%# Eval("Date_OrderDocument", "{0:dd MMM yyyy}") %></td>
                                            <td><%# Eval("CustomerOrder") %></td>
                                            <td><%# Eval("[B/L_No]") %></td>
                                            <td><%# Eval("Status") %></td>
                                            <td class="text-center">
                                                <a href="#modal-progress" onclick="InitProgressModal('<%# Eval("Pk_OrderEMKL") %>','<%# Eval("Code_OrderEMKL") %>','<%# Eval("CustomerOrder") %>')" data-animation="blur" data-plugin="custommodal" data-overlayspeed="100" data-overlaycolor="#36404a" data-toggle="modal">Progress Bar</a>
                                                |
                                                <asp:LinkButton runat="server" ID="btnEdit" Text="Edit" CommandArgument='<%# Eval("Pk_OrderEMKL") %>' CommandName="EditOrderEMKL" />
                                                | 
                                               
                                                <a href="#modal-delete" onclick="InitConfirmModal('<%# Eval("Pk_OrderEMKL") %>','<%# Eval("CustomerOrder") %>')" data-animation="blur" data-plugin="custommodal" data-overlayspeed="100" data-overlaycolor="#36404a" data-toggle="modal">Delete</a>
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
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal fade" id="modal-progress">
                        <div class="modal-dialog modal-xl">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h4 class="modal-title">Progress Bar Status</h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="hideModal()">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div class="card">
                                        <p>
                                            <strong>
                                                <asp:Label runat="server" ID="lblCode"></asp:Label>
                                                -
                                        <asp:Label runat="server" ID="lblNameOrder"></asp:Label></strong>
                                        </p>
                                        <asp:HiddenField runat="server" ID="hdnOrderId" />
                                        <asp:HiddenField runat="server" ID="hdnCode" />
                                        <asp:HiddenField runat="server" ID="hdnName" />
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="card-body p-0">
                                                    <div class="bs-stepper">
                                                        <div class="bs-stepper-header" role="tablist">
                                                            <!-- your steps here -->
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-bl">
                                                                    <span class="bs-stepper-circle">1</span>
                                                                    <span class="bs-stepper-label">B/L <i class="nav-icon fas fa-check" id="chkBL" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-CO">
                                                                    <span class="bs-stepper-circle">2</span>
                                                                    <span class="bs-stepper-label">COO <i class="nav-icon fas fa-check" id="chkCO" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-PIB">
                                                                    <span class="bs-stepper-circle">3</span>
                                                                    <span class="bs-stepper-label">PIB <i class="nav-icon fas fa-check" id="chkPIB" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-ETAShip">
                                                                    <span class="bs-stepper-circle">4</span>
                                                                    <span class="bs-stepper-label">ETA SHIP <i class="nav-icon fas fa-check" id="chkETAShip" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-VA-DO">
                                                                    <span class="bs-stepper-circle">5</span>
                                                                    <span class="bs-stepper-label">VA DO <i class="nav-icon fas fa-check" id="chkDO" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>

                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="card-body p-0">
                                                    <div class="bs-stepper">
                                                        <div class="bs-stepper-header" role="tablist">
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-kwDO">
                                                                    <span class="bs-stepper-circle">6</span>
                                                                    <span class="bs-stepper-label">Kwitansi DO <i class="nav-icon fas fa-check" id="chkKwDO" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-billingPIB">
                                                                    <span class="bs-stepper-circle">7</span>
                                                                    <span class="bs-stepper-label">Billing PIB <i class="nav-icon fas fa-check" id="chkBillingPIB" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-SPPB">
                                                                    <span class="bs-stepper-circle">8</span>
                                                                    <span class="bs-stepper-label">SPPB, SPJM, SPBL <i class="nav-icon fas fa-check" id="chkSPPB" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-UploadCO">
                                                                    <span class="bs-stepper-circle">9</span>
                                                                    <span class="bs-stepper-label">Upload CO <i class="nav-icon fas fa-check" id="chkUploadCO" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                            <div class="line"></div>
                                                            <div class="step">
                                                                <button type="button" class="step-trigger" id="btn-SJ">
                                                                    <span class="bs-stepper-circle">10</span>
                                                                    <span class="bs-stepper-label">Upload TILA <i class="nav-icon fas fa-check" id="chkUploadTILA" runat="server" visible="false" style="color: #007bff"></i></span>
                                                                </button>
                                                            </div>
                                                        </div>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="row">
                                            <div class="col-md-12">
                                                <div class="card-body p-0">
                                                    <div class="alert alert-success alert-dismissible" id="pnlSuccessSJ" runat="server" visible="false">
                                                        <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                                                        <h5><i class="icon fas fa-check"></i>success</h5>
                                                        <asp:Label runat="server" ID="lblSuccessSJ"></asp:Label>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="modal-footer justify-content-between">
                                    <button type="button" class="btn btn-default" data-dismiss="modal" onclick="hideModal()">Close</button>
                                    <asp:Button runat="server" ID="btnProcess" Text="Process" CssClass="btn btn-primary" OnClick="btnProcess_Click" />
                                </div>
                            </div>
                            <!-- /.modal-content -->
                        </div>
                        <!-- /.modal-dialog -->
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>
            <!-- /.modal -->
        </section>
    </div>
</asp:Content>
