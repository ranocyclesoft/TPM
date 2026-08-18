<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="finishing_truckingcoil_edit.aspx.vb" Inherits="WebTPM.finishing_truckingcoil_edit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
     <script type="text/javascript">
        $(function () {
            $('#ReturnDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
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
                        <h1 class="m-0">Edit Finishing Trucking & Coil</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Dispatcher</a></li>
                            <li class="breadcrumb-item"><a href="#">Finishing Trucking & Coil</a></li>
                            <li class="breadcrumb-item active">Finishing Trucking & Coil Edit</li>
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
                        <h3 class="card-title">Finishing Trucking Coil Information</h3>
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
                                    <asp:HiddenField ID="hdnPkOrderTruckingCoil" runat="server"/>
                                    <label for="lblOrderTruckingCoil">Order Trucking Coil Code</label>
                                    <asp:Label ID="lblOrderTruckingCoil" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="ddlContainerNo">Container No.</label>
                                    <asp:DropDownList runat="server" ID="ddlContainerNo" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtOrderDate">Return Date</label>
                                    <div class="input-group date" id="ReturnDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtReturnDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#ReturnDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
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
                        <table class="table table-bordered">
                            <tbody>
                                <tr>
                                    <td>1.</td>
                                    <td>Lift On/Off</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtLiftOnOff" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>9.</td>
                                    <td>Escorterd Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtEscorterdPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.</td>
                                    <td>Unloading Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtUnloadingPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>10.</td>
                                    <td>Empity/Kosongan Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtEmpityPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>3.</td>
                                    <td>Loading Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtLoadingPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>11.</td>
                                    <td>Demurrage Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtDemurragePrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.</td>
                                    <td>Parking Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtParkingPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>12.</td>
                                    <td>Terpaulin Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtTerpaulinPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>5.</td>
                                    <td>Repair Price</td>
                                    <td>
                                        <div class="form-group"> 
                                            <asp:TextBox ID="txtRepairPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>13.</td>
                                    <td>Other Price 1</td>
                                    <td>
                                        <div class="form-group"> 
                                            <asp:TextBox ID="txtOtherPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>6.</td>
                                    <td>ADM Price</td>
                                    <td>
                                        <div class="form-group"> 
                                            <asp:TextBox ID="txtADMPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>14.</td>
                                    <td>Other Price 2</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtOtherPrice2" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>7.</td>
                                    <td>Titipan Isi</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtTitipanIsi" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>15.</td>
                                    <td>Other Price 3</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtOtherPrice3" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td>8.</td>
                                    <td>SSL Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtSSLPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                    <td>16.</td>
                                    <td>Total Price</td>
                                    <td>
                                        <div class="form-group">
                                            <asp:TextBox ID="txtTotalPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="finishing_truckingcoil_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
