<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="orderemkl_new.aspx.vb" Inherits="WebTPM.orderemkl_new" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        $(function () {
            $("#datatable").DataTable({
                "lengthChange": false,
                "autoWidth": true
            }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');

            $('#OrderDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy',
                defaultDate: new Date()
            });
            $('#ReceivedDocumentDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy',
                defaultDate: new Date()
            });
            $('#ETAShip').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy',
                defaultDate: new Date()
            });
            $('#DateMessagerReport').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy',
                defaultDate: new Date()
            });
            $('[data-mask]').inputmask();
        })

        function changedTrack() {
            var ddl = document.getElementById('<%= ddlTrack.ClientID %>');
            if (ddl.value == 'Red') {
                $('#<%= pnlBehandle.ClientID %>').show();
            } else {
                $('#<%= pnlBehandle.ClientID %>').hide();
            }
        }

        function callPrice(truckingPrice, truckingEMKLPrice, customEMKLPrice, customEMKLNextPrice, behandlePrice) {
            document.getElementById('<%= txtTruckingPrice.ClientID %>').value = truckingPrice.toLocaleString('en-US');
            document.getElementById('<%= txtTruckingEMKLPrice.ClientID %>').value = truckingEMKLPrice.toLocaleString('en-US');
            document.getElementById('<%= txtCustomEMKLPrice.ClientID %>').value = customEMKLPrice.toLocaleString('en-US');
            document.getElementById('<%= txtCustomEMKLNextPrice.ClientID %>').value = customEMKLNextPrice.toLocaleString('en-US');
            document.getElementById('<%= txtBehandleEMKLPrice.ClientID %>').value = behandlePrice.toLocaleString('en-US');
            $('.select2').select2();
        }

        function clearPrice() {
            document.getElementById('<%= txtTruckingPrice.ClientID %>').value = 0;
            document.getElementById('<%= txtTruckingEMKLPrice.ClientID %>').value = 0;
            document.getElementById('<%= txtCustomEMKLPrice.ClientID %>').value = 0;
            document.getElementById('<%= txtCustomEMKLNextPrice.ClientID %>').value = 0;
            document.getElementById('<%= txtBehandleEMKLPrice.ClientID %>').value = 0;
            $('.select2').select2();
        }

        function showMsgWarning(msg) {
            document.getElementById('pnlWarningDetail').style.display = 'block';
            document.getElementById('lblWarningDetail').innerHTML = msg;
            document.getElementById('<%= ddlDestination.ClientID %>').value = '0';
            document.getElementById('<%= txtFirst3.ClientID %>').value == '';
            document.getElementById('<%= txtLast7.ClientID %>').value == '';
            $('.select2').select2();
        }

        function hideCondition() {
            $('#<%= pnlVolume.ClientID %>').hide();
            $('#<%= pnlVendor.ClientID %>').hide();

            // Fetch the generated client-side ID
            var txtFirst3 = document.getElementById("<%= txtFirst3.ClientID %>");
            var txtLast7 = document.getElementById("<%= txtLast7.ClientID %>");
            var ddlType = document.getElementById("<%= ddlType.ClientID %>");

            // Disable the textbox
            txtFirst3.disabled = false;
            txtLast7.disabled = false;
            ddlType.disabled = false;

            $('.select2').select2();
        }
        function showCondition() {
            $('#<%= pnlVolume.ClientID %>').show();
            $('#<%= pnlVendor.ClientID %>').show();

            // Fetch the generated client-side ID
            var txtFirst3 = document.getElementById("<%= txtFirst3.ClientID %>");
            var txtLast7 = document.getElementById("<%= txtLast7.ClientID %>");
            var ddlType = document.getElementById("<%= ddlType.ClientID %>");

            // Disable the textbox
            txtFirst3.disabled = true;
            txtLast7.disabled = true;
            ddlType.disabled = true;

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
                        <h1 class="m-0">New Order EMKL</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Import</a></li>
                            <li class="breadcrumb-item"><a href="#">Order EMKL</a></li>
                            <li class="breadcrumb-item active">Order EMKL New</li>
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
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblOrderCode">Order Code</label><br />
                                    <asp:Label ID="lblOrderCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtOrderDate">Order Date</label>
                                    <div class="input-group date" id="OrderDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtOrderDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#OrderDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlCustomerFrom">Customer Order</label>
                                    <asp:DropDownList runat="server" ID="ddlCustomerFrom" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNameCustomerPartners">Name Customer Partners</label>
                                    <asp:TextBox ID="txtNameCustomerPartners" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlShip">Ship</label>
                                    <asp:DropDownList ID="ddlShip" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlTrack">Track</label>
                                    <asp:DropDownList ID="ddlTrack" CssClass="form-control select2" runat="server" Style="width: 100%;">
                                        <asp:ListItem Value="Green" Selected="True">Green</asp:ListItem>
                                        <asp:ListItem Value="Red">Red</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtReceivedDocumentDate">Received Document Date</label>
                                    <div class="input-group date" id="ReceivedDocumentDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtReceivedDocumentDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#ReceivedDocumentDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDateMessagerReport">Date Messager Report</label>
                                    <div class="input-group date" id="DateMessagerReport" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtDateMessagerReport" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#DateMessagerReport" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlEmployee">Mesenger</label>
                                    <asp:DropDownList runat="server" ID="ddlEmployee" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlContainerType">Container Type</label>
                                            <asp:DropDownList runat="server" ID="ddlContainerType" CssClass="form-control select2" Style="width: 100%;" OnSelectedIndexChanged="ddlContainerType_OnSelectedIndexChanged" AutoPostBack="true">
                                                <asp:ListItem Selected="True" Value="">Please Select</asp:ListItem>
                                                <asp:ListItem Value="Full Container Load">Full Container Load</asp:ListItem>
                                                <asp:ListItem Value="Less Container Load">Less Container Load</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAJUNo">AJU No.</label>
                                    <asp:TextBox ID="txtAJUNo" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlItemGoods">Item Goods</label>
                                    <asp:DropDownList runat="server" ID="ddlItemGoods" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtBLNo">B/L No.</label>
                                    <asp:TextBox ID="txtBLNo" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtInvoiceNo">Invoice No.</label>
                                    <asp:TextBox ID="txtInvoiceNo" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <div class="card-header">
                            <h3 class="card-title">Order Container</h3>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="alert alert-warning alert-dismissible" id="pnlWarningDetail" style="display: none">
                                    <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                                    <h5><i class="icon fas fa-exclamation-triangle"></i>Warning!</h5>
                                    <label id="lblWarningDetail"></label>
                                </div>
                                <div class="row" style="margin-top: 30px">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="ddlDestination">Destination</label>
                                            <asp:DropDownList ID="ddlDestination" CssClass="form-control select2" runat="server" Style="width: 100%;" onchange="clearPrice()">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <asp:UpdatePanel ID="UpdatePanel4" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="form-group">
                                                    <label for="ddlType">Type</label>
                                                    <asp:DropDownList ID="ddlType" CssClass="form-control select2" runat="server" Style="width: 100%;">
                                                    </asp:DropDownList>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="form-group">
                                                    <label for="ddlSize">Size</label>
                                                    <asp:DropDownList runat="server" ID="ddlSize" CssClass="form-control select2" Style="width: 100%;" OnSelectedIndexChanged="ddlSize_OnSelectedIndexChanged" AutoPostBack="true">
                                                    </asp:DropDownList>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                    <div class="col-md-1">
                                        <div class="form-group">
                                            <label for="txtFirst3">Container</label>
                                            <asp:TextBox ID="txtFirst3" runat="server" CssClass="form-control" MaxLength="3" oninput="this.value = this.value.replace(/[^a-zA-Z]/g, '')" onkeypress="return isLetterKey(event)"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-1">
                                        <div class="form-group">
                                            <label for="txtU">&nbsp</label>
                                            <asp:TextBox ID="txtU" runat="server" CssClass="form-control" disabled="True">U</asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-4">
                                        <div class="form-group">
                                            <label for="txtLast7">&nbsp</label>
                                            <asp:TextBox ID="txtLast7" runat="server" CssClass="form-control" MaxLength="7" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtTruckingPrice">Trucking Price</label>
                                            <asp:TextBox ID="txtTruckingPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtTruckingEMKLPrice">Trucking EMKL Price</label>
                                            <asp:TextBox ID="txtTruckingEMKLPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtCustomEMKLPrice">Custom EMKL Price</label>
                                            <asp:TextBox ID="txtCustomEMKLPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtCustomEMKLNextPrice">Custom EMKL Next Price</label>
                                            <asp:TextBox ID="txtCustomEMKLNextPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <asp:Panel ID="pnlVolume" runat="server" Style="display: none">
                                        <div class="col-md-6">
                                            <label for="txtVolume">Volume</label>
                                            <asp:TextBox ID="txtVolume" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Style="width: 200%;"></asp:TextBox>
                                        </div>
                                    </asp:Panel>
                                    <asp:Panel ID="pnlVendor" runat="server" Style="display: none">
                                        <div class="col-md-6">
                                            <div class="form-group">
                                                <label for="ddlVendor">Vendor</label>
                                                <asp:DropDownList ID="ddlVendor" CssClass="form-control select2" runat="server" Style="width: 580%;">
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </asp:Panel>
                                </div>
                                <div class="col-md-6">
                                    <asp:Panel ID="pnlBehandle" runat="server" Style="display: none">
                                        <div class="form-group">
                                            <label for="txtBehandleEMKLPrice">Behandle EMKL Price</label>
                                            <asp:TextBox ID="txtBehandleEMKLPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </asp:Panel>
                                </div>
                                <asp:HiddenField runat="server" ID="hdnNo" />
                                <asp:Button runat="server" ID="btnAdd" Text="Add" CssClass="btn btn-primary" OnClick="btnAdd_Click" Style="margin-bottom: 20px; margin-top: 20px" />
                                <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                    <HeaderTemplate>
                                        <table id="datatable" class="table table-striped table-bordered">
                                            <thead>
                                                <tr>
                                                    <th>No</th>
                                                    <th>Destination</th>
                                                    <th>Type</th>
                                                    <th>Container No.</th>
                                                    <th>Size</th>
                                                    <th>Volume</th>
                                                    <th>Vendor</th>
                                                    <th>Trucking Price</th>
                                                    <th>Trucking EMKL Price</th>
                                                    <th>Custom EMKL Price</th>
                                                    <th>Behandle EMKL Price</th>
                                                    <th class="text-center">Action</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <asp:HiddenField ID="hdnDestination" runat="server" Value='<%# Eval("Fk_Destination") %>' />
                                            <asp:HiddenField ID="hdnVendor" runat="server" Value='<%# Eval("Fk_Vendor") %>' />
                                            <td>
                                                <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblDestination" runat="server" Height="18px"></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblType" Text='<%# Eval("Type") %>' runat="server" Height="18px"></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblContainerNo" Text='<%# Eval("Container_No") %>' runat="server" Height="18px"></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblSize" Text='<%# Eval("Size") %>' runat="server" Height="18px"></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblVolume" Text='<%# Eval("Volume") %>' runat="server" Height="18px"></asp:Label></td>
                                            <td>
                                                <asp:Label ID="lblVendor" runat="server" Height="18px"></asp:Label></td>
                                            <td class="text-right">
                                                <asp:Label ID="lblTruckingPrice" Text='<%# String.Format("{0, 0:n0}", Eval("Trucking_Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                            <td class="text-right">
                                                <asp:Label ID="lblTruckingEMKLPrice" Text='<%# String.Format("{0, 0:n0}", Eval("TruckingEMKL_Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                            <td class="text-right">
                                                <asp:Label ID="lblCustomEMKLPrice" Text='<%# String.Format("{0, 0:n0}", Eval("CustomEMKL_Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                            <td class="text-right">
                                                <asp:Label ID="lblBehandleEMKLPrice" Text='<%# String.Format("{0, 0:n0}", Eval("BehandleEMKL_Price")) %>' runat="server" Height="18px"></asp:Label></td>
                                            <td class="text-center">
                                                <asp:LinkButton runat="server" ID="lbEdit" CausesValidation="True" Text="Edit" CommandName="Edit" />
                                                <asp:LinkButton runat="server" ID="lbDelete" CausesValidation="True" Text="| Delete" CommandName="DeleteContainer" />
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody>
                                 <tr class="text-right">
                                     <td colspan="7"><strong>Total:</strong></td>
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
                                     <td></td>
                                 </tr>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="orderemkl_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
