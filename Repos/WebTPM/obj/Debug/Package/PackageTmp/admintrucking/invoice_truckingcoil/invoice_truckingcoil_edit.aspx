<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="invoice_truckingcoil_edit.aspx.vb" Inherits="WebTPM.invoice_truckingcoil_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="https://jquery.com"></script>
     <script type="text/javascript"> 
         $(function () {

             $('#InvoiceDate').datetimepicker({
                 minDate: 0,
                 //minDate: new Date(),
                 ignoreReadonly: true,
                 format: 'DD MMM yyyy',
                 defaultDate: new Date()
             });
             intiDatatableHead();
             intializeDetail();
         });

         function intiDatatableHead() {
             $("#datatable").DataTable({
                 "lengthChange": false,
                 "autoWidth": false
             }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');
         }

         function intializeDetail() {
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

             $('.select2').select2();
         };

         $(document).ready(function () {
             // Listen for changes on the master checkbox
             $('.master-checkbox input').change(function () {
                 // Get the checked status of the master checkbox
                 var isChecked = $(this).prop('checked');

                 // Apply that status to all target checkboxes
                 $('.target-checkbox input').prop('checked', isChecked);
             });
         });

         function showModal() {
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

             $("#datatableDetail").DataTable({
                 "lengthChange": false,
                 "autoWidth": false
             }).buttons().container().appendTo('#datatableDetail_wrapper .col-md-6:eq(0)');

             document.getElementById('modal-list').style.display = 'block';
             document.getElementById('modal-list').classList.add('show');
         }

         function hideModal() {
             $('#datatableDetail').dataTable().fnClearTable();
             document.getElementById('modal-list').style.display = 'none';
             document.querySelectorAll('.modal-backdrop').forEach(el => el.remove());
         }

         function getCssCombo() {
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
                        <h1 class="m-0">Invoice</h1>
                    </div>
                </div>
            </div>
        </div>
        <!-- /.content-header -->
        <!-- Main content -->
        <section class="content">
            <div class="container-fluid">
                <div class="row">
                    <div class="col-12">
                        <div class="card">
                            <div class="card-header">
                                <h3 class="card-title">Invoice Information</h3>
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
                                            <label for="lblInvoiceCode">Invoice Code</label><br />
                                            <asp:Label ID="lblInvoiceCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <div class="form-group">
                                            <label for="txtInvoiceDate">Invoice Date</label>
                                            <div class="input-group date" id="InvoiceDate" data-target-input="nearest">
                                                <asp:TextBox runat="server" ID="txtInvoiceDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                                <div class="input-group-append" data-target="#InvoiceDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-3">
                                        <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="form-group">
                                                    <label for="ddlCustomerOrder">Customer Order</label>
                                                    <asp:DropDownList runat="server" ID="ddlCustomerOrder" CssClass="form-control select2" Style="width: 100%;" OnSelectedIndexChanged="ddlCustomerOrder_OnSelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <div class="card-header">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <h3 class="card-title">Invoice Details</h3>
                                        </div>
                                        <div class="col-md-8">
                                        </div>
                                        <div class="col-md-1">
                                            <a href="#modal-list" data-animation="blur" class="btn-sm btn-primary" data-plugin="custommodal" data-overlayspeed="100" data-overlaycolor="#36404a" data-toggle="modal" onclick="intializeDetail()" style="margin-top: 10px; width: 120px">Add</a>
                                        </div>
                                    </div>
                                </div>

                                <div class="container-fluid h-100" style="margin-top: 20px">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                        <ContentTemplate>
                                            <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                                <HeaderTemplate>
                                                    <table id="datatable" class="table table-striped table-bordered" style="margin-top: 10px">
                                                        <thead>
                                                            <tr class="text-center">
                                                                <th>No</th>
                                                                <th>Container No.</th>
                                                                <th>Price</th>
                                                                <th class="text-center">Action</th>
                                                            </tr>
                                                        </thead>

                                                        <tbody>
                                                </HeaderTemplate>

                                                <ItemTemplate>
                                                    <tr>
                                                        <td class="text-center">
                                                            <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label></td>
                                                        <td>
                                                            <asp:Label ID="lblContainerNo" Text='<%# Eval("Container_No") %>' runat="server" Height="18px"></asp:Label></td>
                                                        <td class="text-right">
                                                            <asp:Label ID="lblPrice" Text='<%# String.Format("{0, 0:n0}", Eval("Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                                        <td class="text-center">
                                                            <asp:LinkButton runat="server" ID="lbDelete" CausesValidation="True" Text="Delete" CommandName="Delete" />
                                                        </td>
                                                    </tr>
                                                </ItemTemplate>
                                                <FooterTemplate>
                                                    </tbody> 
                                                 <tr class="text-right">
                                                     <td colspan="2"><strong>Total Price:</strong></td>
                                                     <td>
                                                         <asp:Label ID="lblTotalPrice" runat="server" />
                                                     </td>
                                                     <td></td>
                                                 </tr>
                                                    </table>
                                                </FooterTemplate>
                                            </asp:Repeater>
                                            <br />
                                            <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                                            <a href="invoice_truckingcoil_view" class="btn btn-secondary">Back</a>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                <ContentTemplate>
                    <div class="modal fade" id="modal-list">
                        <div class="modal-dialog modal-xl">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h4 class="modal-title">Invoice Trucking Coil Detail</h4>
                                    <button type="button" class="close" data-dismiss="modal" aria-label="Close" onclick="hideModal()">
                                        <span aria-hidden="true">&times;</span>
                                    </button>
                                </div>
                                <div class="modal-body">
                                    <div class="row">
                                        <div class="col-md-3">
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
                                        <div class="col-md-3">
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
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label for="txtContainer">Container</label>
                                                <asp:TextBox runat="server" ID="txtContainer" CssClass="form-control" MaxLength="11"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label for="ddlDriver">Driver</label>
                                                <asp:DropDownList runat="server" ID="ddlDriver" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="row">
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label for="ddlVehicle">Vehicle</label>
                                                <asp:DropDownList runat="server" ID="ddlVehicle" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label for="ddlTo">To</label>
                                                <asp:DropDownList runat="server" ID="ddlTo" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                            </div>
                                        </div>
                                        <div class="col-md-3">
                                            <div class="form-group">
                                                <label for="txtAJUNo">AJU No.</label>
                                                <asp:TextBox runat="server" ID="txtAJUNo" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="col-md-3" style="margin-top: 32px">
                                            <div class="form-group">
                                                <asp:Button runat="server" ID="btnSearch" Text="Search" CssClass="btn btn-primary" OnClick="btnSearch_Click" />
                                            </div>
                                        </div>
                                        <div class="col-md-3" style="display: none">
                                            <div class="form-group">
                                                <label for="ddlOrder">Order</label>
                                                <asp:DropDownList runat="server" ID="ddlOrder" CssClass="form-control select2" Style="width: 100%;" Enabled="false"></asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="container-fluid h-100" style="margin-top: 20px">
                                        <asp:Repeater runat="server" ID="rptDetail">
                                            <HeaderTemplate>
                                                <table id="datatableDetail" class="table table-striped table-bordered">
                                                    <thead>
                                                        <tr>
                                                            <th>No</th>
                                                            <th>AJU No.</th>
                                                            <th>Date Order</th>
                                                            <th>Container</th>
                                                            <th>Vehicle</th>
                                                            <th>Driver</th>
                                                            <th>Order</th>
                                                            <th>To</th>
                                                            <th>Price</th>
                                                            <th class="text-center">Select 
                                                            </th>
                                                        </tr>
                                                    </thead>
                                                    <tbody>
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <tr>
                                                    <asp:HiddenField ID="hdnFkFinishingTruckingCoil" runat="server" Value='<%# Eval("Pk_FinishingTruckingCoil") %>' />
                                                    <td class="text-center">
                                                        <asp:Label ID="lblNo" Text='<%# Container.ItemIndex + 1 %>' runat="server"></asp:Label>
                                                    </td>
                                                    <td><%# Eval("AJU_No") %></td>
                                                    <td class="text-center"><%# Eval("Date_Order", "{0:dd MMM yyyy}") %></td>
                                                    <td>
                                                        <asp:Label ID="lblContainerNo" Text='<%# Eval("Container_No") %>' runat="server"></asp:Label></td>
                                                    <td class="text-center"><%# Eval("Code_Vehicle") %></td>
                                                    <td><%# Eval("Driver_Name") %></td>
                                                    <td><%# Eval("OrderFrom") %></td>
                                                    <td><%# Eval("OrderTo") %></td>
                                                    <td class="text-right">
                                                        <asp:Label ID="lblPrice" Text='<%# String.Format("{0, 0:n0}", Eval("Price")) %>' runat="server"></asp:Label>
                                                    </td>
                                                    <td class="text-center">
                                                        <div class="icheck-primary d-inline">
                                                            &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox ID="chbCeklist" runat="server" class="form-check-input" CssClass="target-checkbox" />
                                                        </div>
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
                                <div class="modal-footer justify-content-between">
                                    <button type="button" class="btn btn-default" data-dismiss="modal" onclick="hideModal()">Close</button>
                                    <asp:Button runat="server" ID="btnConfirmSelect" Text="Select" CssClass="btn btn-primary" OnClick="btnConfirmSelect_Click" />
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
