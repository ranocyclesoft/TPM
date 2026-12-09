<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="finishing_admtruckingcoil_edit.aspx.vb" Inherits="WebTPM.finishing_admtruckingcoil_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(function () {
            $("#datatable").DataTable({
                "lengthChange": false,
                "autoWidth": true,
                "searching": false,
                "paging": false
            }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');

            $("#datatableOther").DataTable({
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


            var val13 = document.getElementById(txtPrice13).value;
            var val14 = document.getElementById(txtPrice14).value;
            var val15 = document.getElementById(txtPrice15).value;
            var val16 = document.getElementById(txtPrice16).value;
            var val17 = document.getElementById(txtPrice17).value;
            var val18 = document.getElementById(txtPrice18).value;
            var val19 = document.getElementById(txtPrice19).value;
            var val20 = document.getElementById(txtPrice20).value;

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

            var number13 = parseFloat(val13.replace(",", "")) || 0;
            var number14 = parseFloat(val14.replace(",", "")) || 0;
            var number15 = parseFloat(val15.replace(",", "")) || 0;
            var number16 = parseFloat(val16.replace(",", "")) || 0;
            var number17 = parseFloat(val17.replace(",", "")) || 0;
            var number18 = parseFloat(val18.replace(",", "")) || 0;
            var number19 = parseFloat(val19.replace(",", "")) || 0;
            var number20 = parseFloat(val20.replace(",", "")) || 0;

            // Execute calculation
            var total = number1 + number2 + number3 + number4 + number5 + number6 + number7 + number8 + number9 + number10 + number11 + number12 + number13 + number14 + number15 + number16 + number17 + number18 + number19 + number20;
            var result = total.toLocaleString('en-US');

            document.getElementById(TotalPrice).textContent = result;
            document.getElementById('<%= hdnTotal.ClientID %>').value = result;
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
                </div>
            </div>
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
                                    <label for="chkGoodsDeliveryNote">Surat Jalan</label><br />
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
                        <div class="container-fluid h-100" style="margin-top: 20px">
                            <div class="card-body table-responsive p-0" style="width: auto;">
                                <table class="table table-striped table-bordered" id="datatable">
                                    <thead>
                                        <tr>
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
                                                    <asp:TextBox ID="txtLiftOnOff" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBillLiftOnOff" CssClass="form-control select2" Style="width: 100%;">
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
                                                    <asp:TextBox ID="txtUnloadingPrice" Enabled="false" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBillUnloading" CssClass="form-control select2" Style="width: 100%;">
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
                                                    <asp:TextBox ID="txtLoadingPrice" Enabled="false" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBillLoading" CssClass="form-control select2" Style="width: 100%;">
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
                                                    <asp:TextBox ID="txtParkingPrice" Enabled="false" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBillParking" CssClass="form-control select2" Style="width: 100%;">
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
                                                    <asp:TextBox ID="txtRepairPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBillRepair" CssClass="form-control select2" Style="width: 100%;">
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
                                                    <asp:TextBox ID="txtADMPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBillAdm" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>7.</td>
                                            <td>Titipan Isi</td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptTitipan" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtTitipanIsi" Enabled="false" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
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
                                            <td>8.</td>
                                            <td>SSL Price</td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptSSL" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtSSLPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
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
                                            <td>9.</td>
                                            <td>Kawalan Price</td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptEscorterd" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtEscorterdPrice" Enabled="false" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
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
                                            <td>10.</td>
                                            <td>Empity/Kosongan Price</td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptEmpity" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtEmpityPrice" Enabled="false" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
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
                                            <td>11.</td>
                                            <td>Demurrage Price</td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptDemurage" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtDemurragePrice" Enabled="false" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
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
                                            <td>12.</td>
                                            <td>Terpal Price</td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceiptTerpaulin" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtTerpalPrice" Enabled="false" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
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
                                        <tr>
                                            <td>13.</td>
                                            <td>
                                                <asp:TextBox ID="txtName13" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceipt13" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtPrice13" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBill13" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>14.</td>
                                            <td>
                                                <asp:TextBox ID="txtName14" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceipt14" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtPrice14" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBill14" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>15.</td>
                                            <td>
                                                <asp:TextBox ID="txtName15" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceipt15" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtPrice15" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBill15" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>16.</td>
                                            <td>
                                                <asp:TextBox ID="txtName16" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceipt16" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtPrice16" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBill16" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>17.</td>
                                            <td>
                                                <asp:TextBox ID="txtName17" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceipt17" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtPrice17" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBill17" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>18.</td>
                                            <td>
                                                <asp:TextBox ID="txtName18" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceipt18" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtPrice18" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBill18" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>19.</td>
                                            <td>
                                                <asp:TextBox ID="txtName19" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceipt19" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtPrice19" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBill19" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>20.</td>
                                            <td>
                                                <asp:TextBox ID="txtName20" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </td>
                                            <td class="text-center">
                                                <div class="icheck-primary d-inline">
                                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbReceipt20" runat="server" class="form-check-input" />
                                                </div>
                                            </td>
                                            <td>
                                                <div class="form-group">
                                                    <asp:TextBox ID="txtPrice20" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"  oninput="calculateSum();"></asp:TextBox>
                                                </div>
                                            </td>
                                            <td>
                                                <asp:DropDownList runat="server" ID="ddlBill20" CssClass="form-control select2" Style="width: 100%;">
                                                    <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                                                    <asp:ListItem Value="Invoice">Invoice</asp:ListItem>
                                                    <asp:ListItem Value="LO">LO (Debit Note)</asp:ListItem>
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        </div>

                        <div class="row" style="margin-top: 20px">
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
                                    <label for="lblTotalLO">Total Debit Note Price :</label>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <asp:Label ID="lblTotalLO" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>  
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" Style="margin-top: 20px" />
                        <a href="finishing_admtruckingcoil_view" class="btn btn-secondary" style="margin-top: 20px">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
