<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="document_import_edit.aspx.vb" Inherits="WebTPM.document_import_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        $(function () {
            $("#datatable").DataTable({
                "lengthChange": false,
                "autoWidth": true
            }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');

            $('#DateReceivedDoc').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
            $('#DateCompleted').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
            $('#DateReportDO').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            }); 
        })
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
                        <h1 class="m-0">Document EMKL</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Admin EMKL</a></li>
                            <li class="breadcrumb-item"><a href="#">Doc. Import</a></li>
                            <li class="breadcrumb-item active">Document EMKL</li>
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
                <!-- SELECT2 EXAMPLE -->
                <div class="card card-default">
                    <div class="card-header">
                        <h3 class="card-title">Order EMKL Information</h3>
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
                                    <label for="lblOrderCode">Order Code</label><br />
                                    <asp:Label ID="lblOrderCode" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblOrderDate">Order Date</label>
                                    <asp:Label ID="lblOrderDate" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblCustomerFrom">Customer Order</label>
                                    <asp:Label ID="lblCustomerFrom" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblNameCustomerPartners">Name Customer Partners</label>
                                    <asp:Label ID="lblNameCustomerPartners" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblShip">Ship</label>
                                    <asp:Label ID="lblShip" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblCustomerTo">Customer To</label>
                                    <asp:Label ID="lblCustomerTo" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblTrack">Track</label>
                                    <asp:Label ID="lblTrack" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblReceivedDocumentDate">Received Document Date</label>
                                    <asp:Label ID="lblReceivedDocumentDate" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblETAShip">ETA Ship</label>
                                    <asp:Label ID="lblETAShip" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDateMessagerReport">Date Messager Report</label>
                                    <asp:Label ID="lblDateMessagerReport" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblEmployee">Mesenger</label>
                                    <asp:Label ID="lblEmployee" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblContainerType">Container Type</label>
                                    <asp:Label ID="lblContainerType" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblAJUNo">AJU No.</label>
                                    <asp:Label ID="lblAJUNo" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblItem">Item</label>
                                    <asp:Label ID="lblItem" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblBLNo">B/L No.</label>
                                    <asp:Label ID="lblBLNo" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblInvoiceNo">Invoice No.</label>
                                    <asp:Label ID="lblInvoiceNo" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblSPPB">SPPB</label>
                                    <asp:Label ID="lblSPPB" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblSPJM">SPJM</label>
                                    <asp:Label ID="lblSPJM" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblSPBL">SPBL</label>
                                    <asp:Label ID="lblSPBL" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDescription">Description</label>
                                    <asp:Label ID="lblDescription" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtInvoiceNo">Faktur Pajak No</label>
                                    <asp:TextBox ID="txtInvoiceNo" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtDateReceivedDoc">Tanggal Terima</label>
                                    <div class="input-group date" id="DateReceivedDoc" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtDateReceivedDoc" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#DateReceivedDoc" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtDateCompleted">Tanggal Selesai</label>
                                    <div class="input-group date" id="DateCompleted" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtDateCompleted" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#DateCompleted" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtDateReportDO">Tanggal Laporan DO</label>
                                    <div class="input-group date" id="DateReportDO" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtDateReportDO" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#DateReportDO" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtLocation">Location</label>
                                    <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="ddlStaffBeaCukai">Staff Pelaksana Beacukai</label>
                                    <asp:DropDownList ID="ddlStaffBeaCukai" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="chbIsDASI">DASI</label><br />
                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox runat="server" ID="chbIsDASI" CssClass="form-check-input" />
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="chbIsTaxInvoice">Faktur Pajak</label><br />
                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox runat="server" ID="chbIsTaxInvoice" CssClass="form-check-input" />
                                </div>
                            </div>
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="chbIsInvoicePaidDO">Invoice Paid DO</label><br />
                                    &nbsp&nbsp&nbsp&nbsp&nbsp<asp:CheckBox runat="server" ID="chbIsInvoicePaidDO" CssClass="form-check-input" />
                                </div>
                            </div>
                        </div>
                        <div class="row">
                        </div>
                        <!-- /.row -->
                        <div class="card-header">
                            <h3 class="card-title">Order Container</h3>
                        </div>
                        <br />
                        <asp:Repeater runat="server" ID="rptData">
                            <HeaderTemplate>
                                <table id="datatable" class="table table-striped table-bordered" onitemdatabound="rptData_ItemDataBound">
                                    <thead>
                                        <tr>
                                            <th>No</th>
                                            <th>Destination</th>
                                            <th>Type</th>
                                            <th>Container No.</th>
                                            <th>Trucking Price</th>
                                            <th>Trucking EMKL Price</th>
                                            <th>Custom EMKL Price</th>
                                            <th>Behandle EMKL Price</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <tr>
                                    <asp:HiddenField ID="hdnDestination" runat="server" Value='<%# Eval("Fk_Destination") %>' />
                                    <td>
                                        <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label></td>
                                    <td>
                                        <asp:Label ID="lblDestination" runat="server" Height="18px"></asp:Label></td>
                                    <td>
                                        <asp:Label ID="lblType" Text='<%# Eval("Type") %>' runat="server" Height="18px"></asp:Label></td>
                                    <td>
                                        <asp:Label ID="lblContainerNo" Text='<%# Eval("Container_No") %>' runat="server" Height="18px"></asp:Label></td>
                                    <td class="text-right">
                                        <asp:Label ID="lblTruckingPrice" Text='<%# String.Format("{0, 0:n0}", Eval("Trucking_Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                    <td class="text-right">
                                        <asp:Label ID="lblTruckingEMKLPrice" Text='<%# String.Format("{0, 0:n0}", Eval("TruckingEMKL_Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                    <td class="text-right">
                                        <asp:Label ID="lblCustomEMKLPrice" Text='<%# String.Format("{0, 0:n0}", Eval("CustomEMKL_Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                    <td class="text-right">
                                        <asp:Label ID="lblBehandleEMKLPrice" Text='<%# String.Format("{0, 0:n0}", Eval("BehandleEMKL_Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                </tr>
                            </ItemTemplate>
                            <FooterTemplate>
                                </tbody>
                                 <tr class="text-right">
                                     <td colspan="4"><strong>Total:</strong></td>
                                     <td>
                                         <asp:Label ID="lblTotalTruckingPrice" runat="server" />
                                     </td>
                                     <td>
                                         <asp:Label ID="lblTotalTruckingEMKLPrice" runat="server" />
                                     </td>
                                     <td>
                                         <asp:Label ID="lblTotalCustomEMKLPrice" runat="server" />
                                     </td>
                                     <td>
                                         <asp:Label ID="lblTotalBehandleEMKLPrice" runat="server" />
                                     </td>
                                 </tr>
                                </table>
                            </FooterTemplate>
                        </asp:Repeater>
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="document_import_edit" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
