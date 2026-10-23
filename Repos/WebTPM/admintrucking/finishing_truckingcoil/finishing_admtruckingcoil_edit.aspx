<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="finishing_admtruckingcoil_edit.aspx.vb" Inherits="WebTPM.finishing_admtruckingcoil_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(function () {
            $("#datatable").DataTable({
                "responsive": true,
                "lengthChange": false,
                "autoWidth": true,
                "searching": false,
                "paging": false
            }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');

            $("#datatableOther").DataTable({
                "responsive": true,
                "lengthChange": false,
                "autoWidth": false,
                "searching": false,
                "paging": false
            }).buttons().container().appendTo('#datatableOther_wrapper .col-md-6:eq(0)');
        });

        function calculateSum() {
            // Fetch the generated Client IDs from ASP.NET
            var txtLiftOnOff = '<%= txtLiftOnOff.ClientID %>';
            var txtTitipanIsi = '<%= txtTitipanIsi.ClientID %>';
            var txtUnloadingPrice = '<%= txtUnloadingPrice.ClientID %>';
            var txtSSLPrice = '<%= txtSSLPrice.ClientID %>';
            var txtLoadingPrice = '<%= txtLoadingPrice.ClientID %>';
            var txtEscorterdPrice = '<%= txtEscorterdPrice.ClientID %>';

            var txtParkingPrice = '<%= txtParkingPrice.ClientID %>';
            var txtEmpityPrice = '<%= txtEmpityPrice.ClientID %>';
            var txtRepairPrice = '<%= txtRepairPrice.ClientID %>';
            var txtDemurragePrice = '<%= txtDemurragePrice.ClientID %>';
            var txtADMPrice = '<%= txtADMPrice.ClientID %>';
            var txtTerpalPrice = '<%= txtTerpalPrice.ClientID %>';

            var TotalPrice = '<%= lblTotalInvoicePrice.ClientID %>';

            // Retrieve raw values from the inputs
            var val1 = document.getElementById(txtLiftOnOff).value;
            var val2 = document.getElementById(txtTitipanIsi).value;
            var val3 = document.getElementById(txtUnloadingPrice).value;
            var val4 = document.getElementById(txtSSLPrice).value;
            var val5 = document.getElementById(txtLoadingPrice).value;
            var val6 = document.getElementById(txtEscorterdPrice).value;

            var val7 = document.getElementById(txtParkingPrice).value;
            var val8 = document.getElementById(txtEmpityPrice).value;
            var val9 = document.getElementById(txtRepairPrice).value;
            var val10 = document.getElementById(txtDemurragePrice).value;
            var val11 = document.getElementById(txtADMPrice).value;
            var val12 = document.getElementById(txtTerpalPrice).value;

            // Convert string inputs to floats (fallback to 0 if blank/invalid)
            var number1 = parseFloat(val1.replace(",", "")) || 0;
            var number2 = parseFloat(val2.replace(",", "")) || 0;
            var number3 = parseFloat(val3.replace(",", "")) || 0;
            var number4 = parseFloat(val4.replace(",", "")) || 0;
            var number5 = parseFloat(val5.replace(",", "")) || 0;
            var number6 = parseFloat(val6.replace(",", "")) || 0;

            var number7 = parseFloat(val7.replace(",", "")) || 0;
            var number8 = parseFloat(val8.replace(",", "")) || 0;
            var number9 = parseFloat(val9.replace(",", "")) || 0;
            var number10 = parseFloat(val10.replace(",", "")) || 0;
            var number11 = parseFloat(val11.replace(",", "")) || 0;
            var number12 = parseFloat(val12.replace(",", "")) || 0;

            // Execute calculation
            var total = number1 + number2 + number3 + number4 + number5 + number6 + number7 + number8 + number9 + number10 + number11 + number12;
            var result = total.toLocaleString('en-US');

            document.getElementById(TotalPrice).textContent = result;
            document.getElementById('<%= hdnTotal.ClientID %>').value = result;
        }

        function showMsgWarning(msg) {
            document.getElementById('pnlWarningDetail').style.display = 'block';
            document.getElementById('lblWarningDetail').innerHTML = msg;
            $('.select2').select2();
        }

        function HideMsgWarning() { 
            document.getElementById('pnlWarningDetail').style.display = 'none';
            document.getElementById('lblWarningDetail').innerHTML = '';
            $('.select2').select2();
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
                        <h1 class="m-0">Finishing Admin Trucking & Coil</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Dispatcher</a></li>
                            <li class="breadcrumb-item"><a href="#">Finishing Admin Trucking & Coil</a></li>
                            <li class="breadcrumb-item active">Finishing Admin Trucking & Coil Edit</li>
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
                        <h3 class="card-title">Finishing Admin Trucking Coil Information</h3>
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
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <asp:HiddenField ID="hdnPkOrderTruckingCoil" runat="server" />
                                    <label for="lblOrderTruckingCoil">Order Trucking Coil Code</label>
                                    <asp:Label ID="lblOrderTruckingCoil" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblContainerNo">Container No.</label>
                                    <asp:Label ID="lblContainerNo" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDateReturn">Return Date</label>
                                    <asp:Label ID="lblDateReturn" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblSize">Size</label><br />
                                    <asp:Label ID="lblSize" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDriver">Driver</label><br />
                                    <asp:Label ID="lblDriver" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblVehicle">Vehicle</label><br />
                                    <asp:Label ID="lblVehicle" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblCustumerOrder">Costumer Order</label><br />
                                    <asp:Label ID="lblCustumerOrder" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDestination">Destination</label><br />
                                    <asp:Label ID="lblDestination" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblCustumerTo">Costumer To</label><br />
                                    <asp:Label ID="lblCustumerTo" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="chkGoodsDeliveryNote">Goods Delivery Note</label><br />
                                    <div class="icheck-primary d-inline">
                                        &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chkGoodsDeliveryNote" runat="server" class="form-check-input" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="chkSP2">SP2</label><br />
                                    <div class="icheck-primary d-inline">
                                        &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chkSP2" runat="server" class="form-check-input" />
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="chkSPPB">SPPB</label><br />
                                    <div class="icheck-primary d-inline">
                                        &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chkSPPB" runat="server" class="form-check-input" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="container-fluid h-100">
                            <table class="table table-striped table-bordered" id="datatable">
                                <thead>
                                    <tr>
                                        <td><b>No</b></td>
                                        <td><b>Name</b></td>
                                        <td><b>Kuitansi</b></td>
                                        <td><b>Price</b></td>
                                        <td><b>Tagihan</b></td>
                                        <td><b>No</b></td>
                                        <td><b>Name</b></td>
                                        <td><b>Kuitansi</b></td>
                                        <td><b>Price</b></td>
                                        <td><b>Tagihan</b></td>
                                    </tr>
                                </thead>
                                <tbody>
                                    <tr>
                                        <td>1.</td>
                                        <td>Lift On/Off</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptLiftOnOff" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtLiftOnOff" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillLiftOnOff" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>7.</td>
                                        <td>Titipan Isi</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptTitipan" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtTitipanIsi" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillTitipan" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>2.</td>
                                        <td>Bongkar Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptUnloading" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtUnloadingPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillUnloading" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>

                                        <td>8.</td>
                                        <td>SSL Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptSSL" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtSSLPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillSSL" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>3.</td>
                                        <td>Muat Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptLoading" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtLoadingPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillLoading" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>9.</td>
                                        <td>Kawalan Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptEscorterd" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtEscorterdPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillEscorterd" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>4.</td>
                                        <td>Parkir Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptParking" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtParkingPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillParking" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>10.</td>
                                        <td>Empity/Kosongan Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptEmpity" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtEmpityPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillEmpty" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>5.</td>
                                        <td>Repair Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptRepair" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtRepairPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillRepair" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>

                                        <td>11.</td>
                                        <td>Demurrage Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptDemurage" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtDemurragePrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillDemurage" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>6.</td>
                                        <td>ADM Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptAdm" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtADMPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillAdm" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                        <td>12.</td>
                                        <td>Terpal Price</td>
                                        <td class="text-center">
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptTerpaulin" runat="server" class="form-check-input" />
                                            </div>
                                        </td>
                                        <td>
                                            <div class="form-group">
                                                <asp:TextBox ID="txtTerpalPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Width="100px" oninput="calculateSum();"></asp:TextBox>
                                            </div>
                                        </td>
                                        <td>
                                            <asp:DropDownList runat="server" ID="ddlBillTerpaulin" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                        <br />
                        <div class="row">
                            <asp:HiddenField runat="server" ID="hdnTotal" />
                            <div class="col-md-4">
                                <div class="form-group text-right">
                                    <label for="lblTotalInvoicePrice">Total Invoice Price :</label>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <asp:Label ID="lblTotalInvoicePrice" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="form-group text-right">
                                    <label for="lblTotalLO">Total LO Price :</label>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <asp:Label ID="lblTotalLO" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="card-header">
                            <h3 class="card-title">Biaya Lain-Lain</h3>
                        </div>
                         <asp:UpdatePanel ID="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
                            <ContentTemplate> 
                                <div class="alert alert-warning alert-dismissible" id="pnlWarningDetail" style="display: none">
                                    <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                                    <h5><i class="icon fas fa-exclamation-triangle"></i>Warning!</h5>
                                    <label id="lblWarningDetail"></label>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:UpdatePanel ID="UpdatePanelDgv" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row" style="margin-top: 30px">
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label for="txtOtherName">Name</label>
                                            <asp:TextBox ID="txtOtherName" runat="server" CssClass="form-control" MaxLength="100"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label for="txtOtherPrice">Harga</label>
                                            <asp:TextBox ID="txtOtherPrice" runat="server" CssClass="form-control text-right" MaxLength="100" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label for="ddlOtherBill">Tagihan</label>
                                            <asp:DropDownList ID="ddlOtherBill" runat="server" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label for="chbOtherReceipt">Kuitansi</label><br />
                                            <div class="icheck-primary d-inline">
                                                &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbOtherReceipt" runat="server" class="form-check-input" />
                                            </div>
                                        </div>
                                    </div>
                                    <asp:HiddenField runat="server" ID="hdnNo" />
                                </div>
                                <asp:Button runat="server" ID="btnAdd" Text="Add" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
                                <br />
                                <br />
                                <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                    <HeaderTemplate>
                                        <table id="datatableOther" class="table table-striped table-bordered">
                                            <thead>
                                                <tr>
                                                    <td><b>No</b></td>
                                                    <td><b>Name</b></td>
                                                    <td><b>Kuitansi</b></td>
                                                    <td><b>Price</b></td>
                                                    <td><b>Tagihan</b></td>
                                                    <th class="text-center">Action</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <asp:HiddenField runat="server" ID="hdnReceiptOther" Value='<%# Eval("Receipt") %>' />
                                            <td class="text-center">
                                                <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblName" Width="200px" Text='<%# Eval("Name") %>' runat="server" Height="18px"></asp:Label>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptOther" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td class="text-right">
                                                <asp:Label ID="lblPrice" Width="100px" Text='<%# String.Format("{0, 0:n0}", Eval("Price")) %>' runat="server" Height="18px"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblBill" Width="100px" Text='<%# Eval("Bill") %>' runat="server" Height="18px"></asp:Label>
                                            </td>
                                            <td class="text-center">
                                                <asp:LinkButton runat="server" ID="lbEdit" CausesValidation="True" Text="Edit" CommandName="Edit" />
                                                <asp:LinkButton runat="server" ID="lbDelete" CausesValidation="True" Text="| Delete" CommandName="Delete" />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody> 
                                 <tr class="text-right">
                                     <td colspan="3"><strong>Total:</strong></td>
                                     <td>
                                         <asp:Label ID="lblTotalPrice" runat="server" />
                                     </td>
                                     <td colspan="2"></td>
                                 </tr>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="finishing_admtruckingcoil_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
