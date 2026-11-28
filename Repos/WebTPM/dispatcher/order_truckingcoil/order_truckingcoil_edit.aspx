<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="order_truckingcoil_edit.aspx.vb" Inherits="WebTPM.order_truckingcoil_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        $(function () {
            $('#OrderDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
            $('#ExecuteDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            }); 

            $('.select2').select2();
        })

        function isLetterKey(evt) {
            var charCode = (evt.which) ? evt.which : evt.keyCode;
            // Allow uppercase (65-90), lowercase (97-122), and space (32)
            if ((charCode > 64 && charCode < 91) || (charCode > 96 && charCode < 123) || charCode == 32) {
                return true;
            }
            return false;
        }

        function convertToUpper(textbox) {
            // Stores current cursor position to prevent cursor jumping
            const start = textbox.selectionStart;
            const end = textbox.selectionEnd;

            // Convert text to uppercase
            textbox.value = textbox.value.toUpperCase();

            // Restore cursor position
            textbox.setSelectionRange(start, end);
        } 

        function ActiveTabExternal() {
            const internal = document.getElementById("internal-tab");
            const external = document.getElementById("external-tab");
            const showExternal = document.getElementById("custom-tabs-one-external");
            const showInternal = document.getElementById("custom-tabs-one-internal");
            document.getElementById("<%=pnlInternal.ClientID%>").style.display = "none";
            document.getElementById("<%=pnlExternal.ClientID%>").style.display = "inline";
            var ddlTypeCoil = document.getElementById('<%= ddlTypeCoil.ClientID %>');
            var ddlImportOrderNo = document.getElementById('<%= ddlImportOrderNo.ClientID %>'); 
            if (external) {
                internal.classList.remove('active');
                showInternal.classList.remove('active');
                external.classList.add('active');
                showExternal.classList.add('active');
                showExternal.classList.add('show');
            }
            document.getElementById('pnlWarningDetail').style.display = 'none';
            document.getElementById('lblWarningDetail').innerHTML = '';
        }

        function ActiveTabInternal() {
            const internal = document.getElementById("internal-tab");
            const external = document.getElementById("external-tab");
            const showInternal = document.getElementById("custom-tabs-one-internal");
            const showExternal = document.getElementById("custom-tabs-one-external");
            document.getElementById("<%=pnlExternal.ClientID%>").style.display = "none";
            document.getElementById("<%=pnlInternal.ClientID%>").style.display = "inline";

            var ddlImportOrderNo = document.getElementById('<%= ddlImportOrderNo.ClientID %>');
            ddlImportOrderNo.disabled = false;
            if (internal) {
                internal.classList.add('active')
                showInternal.classList.add('active'); 
                external.classList.remove('active'); 
            }
            document.getElementById('pnlWarningDetail1').style.display = 'none';
            document.getElementById('lblWarningDetail1').innerHTML = ''; 
        }

        function serviceEMKLType() {
            var ddlEMKLType = document.getElementById('<%= ddlEMKLType.ClientID %>');
            var ddlImportOrderNo = document.getElementById('<%= ddlImportOrderNo.ClientID %>');
            var selectedValue = ddlEMKLType.options[ddlEMKLType.selectedIndex].value;
            $('#<%= ddlImportOrderNo.ClientID %>').val('0').change();
            if (selectedValue === 'Internal') {
                document.getElementById("pnlOrderNo").style.display = "block";
                $("#<%= txtAJUNo.ClientID %>").prop("readonly", true);
                ddlImportOrderNo.disabled = false;
                ActiveTabInternal();
            } else {
                document.getElementById("pnlOrderNo").style.display = "none";
                $("#<%= txtAJUNo.ClientID %>").prop("readonly", false);
                ddlImportOrderNo.disabled = true;
                ActiveTabExternal();
            }
            $('.select2').select2();
        }

        function serviceOrderTypeTrucking() {
            document.getElementById("pnlCoil").style.display = "none";
            document.getElementById("pnlCoil2").style.display = "none";
            document.getElementById("pnlCoil3").style.display = "none";
            document.getElementById("pnlAJU").style.display = "block";
            document.getElementById("pnlEMKLType").style.display = "block";
            document.getElementById("pnlOrderNo").style.display = "block";

            document.getElementById('myTab').style.display = 'block';
        }

        function serviceOrderTypeCoil() { 
            document.getElementById("pnlCoil").style.display = "block";
            document.getElementById("pnlCoil2").style.display = "block";
            document.getElementById("pnlCoil3").style.display = "block";
            document.getElementById("pnlAJU").style.display = "none";
            document.getElementById("pnlEMKLType").style.display = "none";
            document.getElementById("pnlOrderNo").style.display = "none";

            document.getElementById('myTab').style.display = 'none';
        }

        function serviceOrderType() { 
            // Fetch the DOM elements using ASP.NET generated ClientIDs
            var ddlServiceOrderType = document.getElementById('<%= ddlServiceOrderType.ClientID %>');
            var ddlTypeCoil = document.getElementById('<%= ddlTypeCoil.ClientID %>');
            var txtAJU = document.getElementById('<%= txtAJUNo.ClientID %>');
            var txtOrderNo = document.getElementById('<%= txtOrderNo.ClientID %>');
            var txtHeavy = document.getElementById('<%= txtHeavy.ClientID %>');
            var ddlGarasi = document.getElementById('<%= ddlGarasi.ClientID %>');

            // Read the currently selected value
            var selectedValue = ddlServiceOrderType.options[ddlServiceOrderType.selectedIndex].value;
            // Conditionally toggle visibility 
            if (selectedValue === "Trucking") {
                // Remove the readOnly restriction 
                txtOrderNo.disabled = true;
                txtAJU.disabled = false; 
                $('#<%= ddlTypeCoil.ClientID %>').val('0').change();
                ddlTypeCoil.disabled = true
                txtHeavy.value = "";
                txtOrderNo.value = "";
                bindGarasiTrucking();
                ddlGarasi.disabled = false;

                document.getElementById("pnlCoil").style.display = "none";
                document.getElementById("pnlCoil2").style.display = "none";
                document.getElementById("pnlCoil3").style.display = "none";
                document.getElementById("pnlAJU").style.display = "block";
                document.getElementById("pnlEMKLType").style.display = "block";
                document.getElementById("pnlOrderNo").style.display = "block";

                document.getElementById('myTab').style.display = 'block';
            } else {
                txtOrderNo.disabled = false;
                txtAJU.disabled = true; 
                txtAJU.value = "";
                bindGarasiCOIL();
                ddlGarasi.disabled = true; 
                document.getElementById("pnlCoil").style.display = "block";
                document.getElementById("pnlCoil2").style.display = "block";
                document.getElementById("pnlCoil3").style.display = "block";
                document.getElementById("pnlAJU").style.display = "none";
                document.getElementById("pnlEMKLType").style.display = "none";
                document.getElementById("pnlOrderNo").style.display = "none";

                document.getElementById('myTab').style.display = 'none';
            }
            //$('.select2').select2();
        }

        function bindGarasiTrucking() {
            // 1. Get the dropdown element using its ClientID
            var ddlGarasi = document.getElementById('<%= ddlGarasi.ClientID %>');


            // 2. Clear any existing items to prevent duplicates
            ddlGarasi.length = 0; // 

            // 4. Sample JSON array representing your data source
            var myData = [
                { id: "TPM", name: "TPM" },
                { id: "TPE", name: "TPE" }
            ];

            // 5. Loop through data and append options manually
            for (var i = 0; i < myData.length; i++) {
                var option = document.createElement("option"); //

                option.value = myData[i].id;   // Maps to DataValueField
                option.text = myData[i].name;   // Maps to DataTextField

                ddlGarasi.appendChild(option);  // Append to the list
            }
        }

        function bindGarasiCOIL() {
            // 1. Get the dropdown element using its ClientID
            var ddlGarasi = document.getElementById('<%= ddlGarasi.ClientID %>');


            // 2. Clear any existing items to prevent duplicates
            ddlGarasi.length = 0; // 

            // 4. Sample JSON array representing your data source
            var myData = [
                { id: "COIL", name: "COIL" }
            ];

            // 5. Loop through data and append options manually
            for (var i = 0; i < myData.length; i++) {
                var option = document.createElement("option"); //

                option.value = myData[i].id;   // Maps to DataValueField
                option.text = myData[i].name;   // Maps to DataTextField

                ddlGarasi.appendChild(option);  // Append to the list
            }
        }

        function getCssCombo(value) {
            $('.select2').select2();
        }

        function destinationChange() {
            var ddlDestination = document.getElementById('<%= ddlDestination.ClientID %>');
            var ddlNgepokType = document.getElementById('<%= ddlNgepokType.ClientID %>');
            var selectedValue = ddlDestination.options[ddlDestination.selectedIndex].value;
            if (selectedValue != '0') {
                $('#<%= ddlNgepokType.ClientID %>').val('Kosongan').change();
            } else {
                $('#<%= ddlNgepokType.ClientID %>').val('Isi').change();
            }
        }

        function fillAJUNO(no) {
            document.getElementById("<%= txtAJUNo.ClientID %>").value = no;
        }

        function showMsgWarning1(msg) {
            document.getElementById('pnlWarningDetail1').style.display = 'block';
            document.getElementById('lblWarningDetail1').innerHTML = msg;
            $('.select2').select2();
        }

        function showMsgWarning(msg) {
            document.getElementById('pnlWarningDetail').style.display = 'block';
            document.getElementById('lblWarningDetail').innerHTML = msg;
            $('.select2').select2();
        }

        function clearMsgWarning() {
            document.getElementById('pnlWarningDetail').style.display = 'none';
            document.getElementById('lblWarningDetail').innerHTML = '';
            document.getElementById('pnlWarningDetail1').style.display = 'none';
            document.getElementById('lblWarningDetail1').innerHTML = '';

        }
        function UcaseTxt(input) {
            input.value = input.value.toUpperCase();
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
                        <h1 class="m-0">Order Trucking & Coil</h1>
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
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblOrderCode">Order Code</label><br />
                                    <asp:Label ID="lblOrderCode" Width="400px" runat="server" Height="18px"></asp:Label>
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
                                    <label for="txtExecuteDate">Execute Date</label>
                                    <div class="input-group date" id="ExecuteDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtExecuteDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#ExecuteDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlServiceOrderType">Service Order Type <span class="text-danger">*</span></label>
                                    <asp:DropDownList runat="server" ID="ddlServiceOrderType" CssClass="form-control select2" Style="width: 100%;" onchange="serviceOrderType()">
                                        <asp:ListItem Selected="True" Value="0">Please Select</asp:ListItem>
                                        <asp:ListItem Value="Trucking">Trucking</asp:ListItem>
                                        <asp:ListItem Value="Coil">Coil</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6" style="display: none" id="pnlCoil">
                                <label for="txtHeavy">Weight</label>
                                <asp:TextBox ID="txtHeavy" runat="server" CssClass="form-control text-right" MaxLength="3" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                            </div>
                            <div class="col-md-6" style="display: none" id="pnlCoil2">
                                <div class="form-group">
                                    <label for="ddlTypeCoil">Type Coil  <span class="text-danger">*</span></label>
                                    <asp:DropDownList runat="server" ID="ddlTypeCoil" CssClass="form-control select2" Style="width: 100%;">
                                        <asp:ListItem Selected="True" Value="0">Please Select</asp:ListItem>
                                        <asp:ListItem Value="Tonase">Tonase</asp:ListItem>
                                        <asp:ListItem Value="Ritase">Ritase</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6" style="display: none" id="pnlCoil3">
                                <div class="form-group">
                                    <label for="txtOrderNo">Order No. (Coil Only)</label>
                                    <asp:TextBox ID="txtOrderNo" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6" style="display: none" id="pnlEMKLType">
                                <div class="form-group">
                                    <label for="ddlEMKLType">EMKL Type</label>
                                    <asp:DropDownList runat="server" ID="ddlEMKLType" CssClass="form-control select2" Style="width: 100%;" onchange="serviceEMKLType()">
                                        <asp:ListItem Value="0" Selected="True">Please Select</asp:ListItem>
                                        <asp:ListItem Value="Internal">Internal</asp:ListItem>
                                        <asp:ListItem Value="External">External</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6" style="display: none" id="pnlOrderNo">
                                <asp:UpdatePanel ID="UpdatePanelImportOrderNo" runat="server">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlImportOrderNo">Import Order No</label>
                                            <asp:DropDownList runat="server" ID="ddlImportOrderNo" CssClass="form-control select2" Style="width: 100%;" OnSelectedIndexChanged="ddlImportOrderNo_OnSelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                            <asp:HiddenField ID="hdnSize" runat="server" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6" style="display: none" id="pnlAJU">
                                <div class="form-group">
                                    <label for="txtAJUNo">AJU No.</label>
                                    <asp:TextBox ID="txtAJUNo" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                </div>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelCustomerOrder" runat="server">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlCustomerFrom">Customer Order <span class="text-danger">*</span></label>
                                            <asp:DropDownList runat="server" ID="ddlCustomerFrom" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelCustomerTo" runat="server">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlCustomerTo">Customer To <span class="text-danger">*</span></label>
                                            <asp:DropDownList runat="server" ID="ddlCustomerTo" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelDestination" runat="server">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlDestination">Destination <span class="text-danger">*</span></label>
                                            <asp:DropDownList runat="server" ID="ddlDestination" CssClass="form-control select2" Style="width: 100%;" OnSelectedIndexChanged="ddlDestination_OnSelectedIndexChanged" AutoPostBack="true" onchange="destinationChange()"></asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlNgepokType">Ngepok Type</label>
                                    <asp:DropDownList runat="server" ID="ddlNgepokType" CssClass="form-control select2" Style="width: 100%;">
                                        <asp:ListItem Selected="True" Value="Kosongan">Kosongan</asp:ListItem>
                                        <asp:ListItem Value="Isi">Isi</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlGarasi">Garasi</label>
                                    <asp:DropDownList runat="server" ID="ddlGarasi" CssClass="form-control select2" Style="width: 100%;">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlDriver">Driver <span class="text-danger">*</span></label>
                                    <asp:DropDownList runat="server" ID="ddlDriver" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlVehicle">Vehicle <span class="text-danger">*</span></label>
                                    <asp:DropDownList runat="server" ID="ddlVehicle" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlDriver">Kenek</label><br />
                                    <input type="checkbox" runat="server" id="chbIsConductor" name="my-checkbox" data-bootstrap-switch>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlDepo">Depo <span class="text-danger">*</span></label>
                                    <asp:DropDownList runat="server" ID="ddlDepo" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtLoadingPrice">Uang Muat</label>
                                    <asp:TextBox ID="txtLoadingPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="chkRounduse">Uang Rounduse</label>
                                    <br />
                                    <input type="checkbox" runat="server" id="chkRounduse" name="my-checkbox" data-bootstrap-switch>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="chkOverTime">Lembur</label><br />
                                    <input type="checkbox" runat="server" id="chkOverTime" name="my-checkbox" data-bootstrap-switch>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="chkChargeStay">Charge Inap</label><br />
                                    <input type="checkbox" runat="server" id="chkChargeStay" name="my-checkbox" data-bootstrap-switch>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtEscorterd">Uang Kawalan</label>
                                    <asp:TextBox ID="txtEscorterd" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtMel">Uang Mel</label>
                                    <asp:TextBox ID="txtMel" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelUangJalan" runat="server">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="txtPocketMoney">Uang Jalan</label>
                                            <asp:TextBox ID="txtPocketMoney" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0" Enabled="false"></asp:TextBox>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtUJPrice">UJ yg diberi</label>
                                    <asp:TextBox ID="txtUJPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtUJRefundPrice">UJ yg dikembalikan</label>
                                    <asp:TextBox ID="txtUJRefundPrice" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                             <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlExim">Exim <span class="text-danger">*</span></label>
                                    <asp:DropDownList runat="server" ID="ddlExim" CssClass="form-control select2" Style="width: 100%;">
                                        <asp:ListItem Value="Export" Selected="True">Export</asp:ListItem>
                                        <asp:ListItem Value="Import">Import</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row" style="margin-top: 20px">
                            <div class="col-12">
                                <div class="card card-primary card-tabs" id="myTab">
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
                                                <asp:Panel ID="pnlInternal" runat="server">
                                                    <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="alert alert-warning alert-dismissible" id="pnlWarningDetail1" style="display: none">
                                                                <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                                                                <h5><i class="icon fas fa-exclamation-triangle"></i>Warning!</h5>
                                                                <label id="lblWarningDetail1"></label>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <asp:UpdatePanel ID="pnlUpdatedgvInternal" runat="server">
                                                        <ContentTemplate>
                                                            <asp:Repeater runat="server" ID="rptData">
                                                                <HeaderTemplate>
                                                                    <table id="datatable" class="table table-striped table-bordered">
                                                                        <thead>
                                                                            <tr>
                                                                                <th>No</th>
                                                                                <th>Container No.</th> 
                                                                                <th>Size</th>
                                                                            </tr>
                                                                        </thead>

                                                                        <tbody>
                                                                </HeaderTemplate>

                                                                <ItemTemplate>
                                                                    <tr>
                                                                        <td><%# Eval("No") %></td>
                                                                        <td><%# Eval("Container_No") %></td>
                                                                        <td><%# Eval("Size") %></td>
                                                                    </tr>
                                                                </ItemTemplate>
                                                                <FooterTemplate>
                                                                    </tbody> 
                                                    </table>
                                                                </FooterTemplate>
                                                            </asp:Repeater>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                </asp:Panel>
                                            </div>
                                            <div class="tab-pane fade" id="custom-tabs-one-external" role="tabpanel" aria-labelledby="custom-tabs-one-profile-tab">
                                                <asp:Panel ID="pnlExternal" runat="server" Style="display: none;">
                                                    <asp:UpdatePanel ID="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
                                                        <ContentTemplate>
                                                            <div class="alert alert-warning alert-dismissible" id="pnlWarningDetail" style="display: none">
                                                                <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                                                                <h5><i class="icon fas fa-exclamation-triangle"></i>Warning!</h5>
                                                                <label id="lblWarningDetail"></label>
                                                            </div>
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
                                                    <asp:UpdatePanel ID="pnlUpdatedgvExternal" runat="server">
                                                        <ContentTemplate>
                                                            <div class="row">
                                                                <div class="col-md-2">
                                                                    <label for="txtFirst3">
                                                                        <br />
                                                                        Container No.</label>
                                                                </div>
                                                                <div class="col-md-1">
                                                                    <div class="form-group">
                                                                        <label for="txtFirst3">&nbsp</label>
                                                                        <asp:TextBox ID="txtFirst3" runat="server" CssClass="form-control" MaxLength="3" onkeypress="return isLetterKey(event)" onkeyup="UcaseTxt(this)"></asp:TextBox>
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
                                                                            <asp:Label ID="lblContainerNo" Text='<%# Eval("Container_No") %>' runat="server" Height="18px"></asp:Label>
                                                                        </td>
                                                                        <td>
                                                                            <asp:Label ID="lblSize" Text='<%# Eval("Size") %>' runat="server" Height="18px"></asp:Label></td>
                                                                        <td class="text-center">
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
                                                        </ContentTemplate>
                                                    </asp:UpdatePanel>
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
                        <a href="order_truckingcoil_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
