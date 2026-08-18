<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="order_admtruckingcoil_edit.aspx.vb" Inherits="WebTPM.order_admtruckingcoil_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        function ActiveTabExternal() {
            const internal = document.getElementById("internal-tab");
            const external = document.getElementById("external-tab");
            const showExternal = document.getElementById("custom-tabs-one-external");
            const showInternal = document.getElementById("custom-tabs-one-internal");
            if (external) {
                internal.classList.remove('active');
                showInternal.classList.remove('active');
                external.classList.add('active');
                showExternal.classList.add('active');
            }
        }

        function ActiveTabInternal() {
            const internal = document.getElementById("internal-tab");
            const external = document.getElementById("external-tab");
            const showInternal = document.getElementById("custom-tabs-one-internal");
            const showExternal = document.getElementById("custom-tabs-one-external");
            if (internal) {
                internal.classList.add('active')
                showInternal.classList.add('active');
                external.classList.remove('active');
                showExternal.classList.remove('active');
            }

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
                        <h1 class="m-0">Admin Trucking Coil</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Admin Trucking</a></li>
                            <li class="breadcrumb-item"><a href="order_truckingcoil_view">Admin Trucking Coil</a></li>
                            <li class="breadcrumb-item active">Admin Trucking Coil Update</li>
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
                        <h3 class="card-title">Order Trucking Coil Information</h3>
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
                                    <label for="lblOrderDate">Order Date</label><br />
                                    <asp:Label ID="lblOrderDate" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblExecuteDate">Execute Date</label><br />
                                    <asp:Label ID="lblExecuteDate" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblServiceOrderType">Service Order Type</label><br />
                                    <asp:Label ID="lblServiceOrderType" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblEMKLType">EMKL Type</label><br />
                                    <asp:Label ID="lblEMKLType" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblImportOrderNo">Import Order No</label><br />
                                    <asp:Label ID="lblImportOrderNo" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblGarasi">Garasi</label><br />
                                    <asp:Label ID="lblGarasi" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDriver">Driver</label><br />
                                    <asp:Label ID="lblDriver" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblVehicle">Vehicle</label><br />
                                    <asp:Label ID="lblVehicle" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblConductor">is Conductor</label><br />
                                    <asp:Label ID="lblConductor" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblCustomerFrom">Customer Order</label><br />
                                    <asp:Label ID="lblCustomerFrom" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblCustomerTo">Customer To</label><br />
                                    <asp:Label ID="lblCustomerTo" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblNgepokType">Ngepok Type</label><br />
                                    <asp:Label ID="lblNgepokType" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDestination">Destination</label><br />
                                    <asp:Label ID="lblDestination" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblSize">Size</label><br />
                                    <asp:Label ID="lblSize" runat="server" Height="18px"></asp:Label>
                                    <
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblHeavy">Heavy</label><br />
                                    <asp:Label ID="lblHeavy" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblTypeCoil">Type Coil</label><br />
                                    <asp:Label ID="lblTypeCoil" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblAJUNo">AJU No.</label><br />
                                    <asp:Label ID="lblAJUNo" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblOrderNo">Order No. (Coil Only)</label><br />
                                    <asp:Label ID="lblOrderNo" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDepo">Depo</label><br />
                                    <asp:Label ID="lblDepo" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblLoadingPrice">Uang Muat</label><br />
                                    <asp:Label ID="lblLoadingPrice" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblRounduse">Uang Rounduse</label><br />
                                    <asp:Label ID="lblRounduse" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblOverTime">is OverTime</label><br />
                                    <asp:Label ID="lblOverTime" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblOverTimePrice">Uang Lembur</label><br />
                                    <asp:Label ID="lblOverTimePrice" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblChargeStay">Charge Stay</label><br />
                                    <asp:Label ID="lblChargeStay" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblEscorterd">Uang Kawalan</label><br />
                                    <asp:Label ID="lblEscorterd" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblMel">Uang Mel</label><br />
                                    <asp:Label ID="lblMel" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblPocketMoney">Uang Jalan</label><br />
                                    <asp:Label ID="lblPocketMoney" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblUJPrice">UJ yg diberi</label><br />
                                    <asp:Label ID="lblUJPrice" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblUJRefundPrice">UJ yg dikembalikan</label><br />
                                    <asp:Label ID="lblUJRefundPrice" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtVendorPrice">Vendor Price</label>
                                    <asp:TextBox ID="txtVendorPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtPrice">Vendor Price</label>
                                    <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="lblDescription">Description</label><br />
                                    <asp:Label ID="lblDescription" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <br />
                        <div class="row">
                            <div class="col-12">
                                <div class="card card-primary card-tabs">
                                    <div class="card-header p-0 pt-1">
                                        <ul class="nav nav-tabs" id="custom-tabs-one-tab" role="tablist">
                                            <li class="nav-item">
                                                <a class="nav-link active" id="internal-tab" data-toggle="pill" href="#custom-tabs-one-internal" role="tab" aria-controls="custom-tabs-one-home" aria-selected="true">Internal</a>
                                            </li>
                                            <li class="nav-item">
                                                <a class="nav-link" id="external-tab" data-toggle="pill" href="#custom-tabs-one-external" role="tab" aria-controls="custom-tabs-one-profile" aria-selected="false">External</a>
                                            </li>
                                        </ul>
                                    </div>
                                    <div class="card-body">
                                        <div class="tab-content" id="custom-tabs-one-tabContent">
                                            <div class="tab-pane fade show active" id="custom-tabs-one-internal" role="tabpanel" aria-labelledby="custom-tabs-one-home-tab">
                                                <asp:Panel ID="pnlInternal" runat="server" Visible="false">
                                                    <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                                        <HeaderTemplate>
                                                            <table id="datatable" class="table table-striped table-bordered">
                                                                <thead>
                                                                    <tr>
                                                                        <th>No</th>
                                                                        <th>Container No.</th>
                                                                        <th class="text-center">Action</th>
                                                                    </tr>
                                                                </thead>

                                                                <tbody>
                                                        </HeaderTemplate>

                                                        <ItemTemplate>
                                                            <tr>
                                                                <asp:HiddenField ID="hdnContainer" runat="server" Value='<%# Eval("Container_No") %>' />
                                                                <td><%# Eval("No") %></td>
                                                                <td>
                                                                    <asp:DropDownList ID="ddlContainer" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList></td>
                                                                <td class="text-center">
                                                                    <asp:LinkButton runat="server" ID="lbAdd" CausesValidation="True" Text="Add" CommandName="Add" />
                                                                    <asp:LinkButton runat="server" ID="lbEdit" CausesValidation="True" Text="Edit" CommandName="Edit" />
                                                                    <asp:LinkButton runat="server" ID="lbDelete" CausesValidation="True" Text="| Delete" CommandName="Delete" />
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            </tbody> 
                                                    </table>
                                                        </FooterTemplate>
                                                    </asp:Repeater>
                                                </asp:Panel>
                                            </div>
                                            <div class="tab-pane fade show" id="custom-tabs-one-external" role="tabpanel" aria-labelledby="custom-tabs-one-profile-tab">
                                                <asp:Panel ID="pnlExternal" runat="server" Visible="false">
                                                    <div class="row">
                                                        <div class="col-md-2">
                                                            <label for="txtFirst3">
                                                                <br />
                                                                Container No.</label>
                                                        </div>
                                                        <div class="col-md-1">
                                                            <div class="form-group">
                                                                <label for="txtFirst3">&nbsp</label>
                                                                <asp:TextBox ID="txtFirst3" runat="server" CssClass="form-control" MaxLength="3" onkeypress="return isLetterKey(event)" onkeyup="convertToUpper(this)"></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-1">
                                                            <div class="form-group">
                                                                <label for="txtU">&nbsp</label>
                                                                <asp:TextBox ID="txtU" runat="server" CssClass="form-control" disabled="True">U</asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <div class="form-group">
                                                                <label for="txtLast7">&nbsp</label>
                                                                <asp:TextBox ID="txtLast7" runat="server" CssClass="form-control" MaxLength="7" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                                            </div>
                                                        </div>
                                                        <asp:HiddenField runat="server" ID="hdnNo" />
                                                    </div>
                                                    <div class="row">
                                                        <div class="col-md-2">
                                                            <label for="Size">
                                                                <br />
                                                                Size</label>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <div class="form-group">
                                                                <label for="ddlSize">&nbsp</label>
                                                                <asp:DropDownList ID="ddlSize" runat="server" CssClass="form-control select2">
                                                                    <asp:ListItem Selected="True" Value="20">20</asp:ListItem>
                                                                    <asp:ListItem Value="40">40</asp:ListItem>
                                                                    <asp:ListItem Value="45">45</asp:ListItem>
                                                                    <asp:ListItem Value="Tonase">Tonase</asp:ListItem>
                                                                    <asp:ListItem Value="Ritase">Ritase</asp:ListItem>
                                                                </asp:DropDownList>
                                                            </div>

                                                            <asp:HiddenField runat="server" ID="HiddenField1" />
                                                        </div>
                                                    </div>
                                                    <asp:Button runat="server" ID="btnAdd" Text="Add" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
                                                    <br />
                                                    <br />
                                                    <asp:Repeater runat="server" ID="rptData2" OnItemCommand="rptData2_ItemCommand" OnItemDataBound="rptData2_ItemDataBound">
                                                        <HeaderTemplate>
                                                            <table id="datatable2" class="table table-striped table-bordered">
                                                                <thead>
                                                                    <tr>
                                                                        <th>No</th>
                                                                        <th>Container No.</th>
                                                                        <th>Size</th>
                                                                        <th class="text-center">Action</th>
                                                                    </tr>
                                                                </thead>

                                                                <tbody>
                                                        </HeaderTemplate>

                                                        <ItemTemplate>
                                                            <tr>
                                                                <td>
                                                                    <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label></td>
                                                                <td>
                                                                    <asp:Label ID="lblContainerNo" Width="400px" Text='<%# Eval("Container_No") %>' runat="server" Height="18px"></asp:Label>
                                                                </td>
                                                                <td>
                                                                    <asp:Label ID="lblSize" Width="400px" Text='<%# Eval("Size") %>' runat="server" Height="18px"></asp:Label>
                                                                </td>
                                                                <td class="text-center">
                                                                    <asp:LinkButton runat="server" ID="lbEdit" CausesValidation="True" Text="Edit" CommandName="Edit" />
                                                                </td>
                                                            </tr>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            </tbody> 
                                                        </table>
                                                        </FooterTemplate>
                                                    </asp:Repeater>
                                                </asp:Panel>
                                            </div>
                                        </div>
                                    </div>
                                    <!-- /.card -->
                                </div>
                            </div>
                        </div>
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="order_admtruckingcoil_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
