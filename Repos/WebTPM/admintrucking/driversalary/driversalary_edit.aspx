<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="driversalary_edit.aspx.vb" Inherits="WebTPM.driversalary_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript"> 
        $(function () {
            $('#DriverSalaryDate').datetimepicker({
                minDate: 0,
                //minDate: Edit Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy',
                defaultDate: Edit Date()
            });
        });
        function getCssCombo(value1, value2) {
            $('.select2').select2();
            var txtLUJ = document.getElementById('<%= txtLUJ.ClientID %>');
            var txtBasicSalary = document.getElementById('<%= txtBasicSalary.ClientID %>');
            txtLUJ.value = value1;
            txtBasicSalary.value = value2;

            calculateSum();
        }

        function calculateSum() {
            var BasicSalary = '<%= txtBasicSalary.ClientID %>';
            var LUJ = '<%= hdnLUJ.ClientID %>';
            var SJA = '<%= hdnSJA.ClientID %>';
            var PU = '<%= hdnPU.ClientID %>';
            var PGB = '<%= hdnPGB.ClientID %>';
            var BPJSKes = '<%= txtBPJSKesehatan.ClientID %>';
            var BPJSKet = '<%= txtBPJSKetenagakerjaan.ClientID %>';

            // Retrieve raw values from the inputs
            var valBasicSalary = parseFloat(document.getElementById(BasicSalary.replace(",", "")).value);
            var valLUJ = parseFloat(document.getElementById(LUJ.replace(",", "")).value);
            var valPU = parseFloat(document.getElementById(PU.replace(",", "")).value);
            var valPGB = parseFloat(document.getElementById(PGB.replace(",", "")).value);
            var valBPJSKes = parseFloat(document.getElementById(BPJSKes.replace(",", "")).value);
            var valBPJSKet = parseFloat(document.getElementById(BPJSKet.replace(",", "")).value);

            var calcTotalSalary = valBasicSalary - valLUJ - valPU - valPGB - valBPJSKes - valBPJSKet;
            var result = calcTotalSalary.toLocaleString('en-US');

            document.getElementById('<%= txtTotalSalary.ClientID %>').value = result;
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
                        <h1 class="m-0">Gajian Supir</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Admin Trucking</a></li>
                            <li class="breadcrumb-item"><a href="driversalary_view">Gajian Supir</a></li>
                            <li class="breadcrumb-item active">Gajian Supir Edit</li>
                        </ol>
                    </div>
                    <!-- /.col -->
                </div>
                <!-- /.row -->
            </div>
        </div>
        <!-- /.content-header -->
        <!-- Main content -->
        <section class="content">
            <div class="container-fluid">
                <div class="row">
                    <div class="col-12">
                        <div class="card card-default">
                            <div class="card-header">
                                <h3 class="card-title">Gajian Supir Information</h3>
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
                                            <label for="lblDriverSalaryCode">Gajian Supir Code</label><br />
                                            <asp:Label ID="lblDriverSalaryCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtDriverSalaryDate">Gajian Supir Date</label>
                                            <div class="input-group date" id="DriverSalaryDate" data-target-input="nearest">
                                                <asp:TextBox runat="server" ID="txtDriverSalaryDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                                <div class="input-group-append" data-target="#DriverSalaryDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="ddlGarasi">Garasi</label>
                                            <asp:DropDownList runat="server" ID="ddlGarasi" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="TPM">TPM</asp:ListItem>
                                                <asp:ListItem Value="TPE">TPE</asp:ListItem>
                                                <asp:ListItem Value="COIL">COIL</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                            <ContentTemplate>
                                                <div class="form-group">
                                                    <label for="ddlDriver">Driver</label>
                                                    <asp:DropDownList runat="server" ID="ddlDriver" CssClass="form-control select2" Style="width: 100%;" OnSelectedIndexChanged="ddlDriver_OnSelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                                </div>
                                            </ContentTemplate>
                                        </asp:UpdatePanel>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtBasicSalary">Basic Salary</label>
                                            <asp:TextBox ID="txtBasicSalary" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" oninput="calculateSum();"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtLUJ">LUJ</label>
                                            <asp:TextBox ID="txtLUJ" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0"></asp:TextBox>
                                            <asp:HiddenField ID="hdnLUJ" runat="server" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtSJA">SJA</label>
                                            <asp:TextBox ID="txtSJA" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                            <asp:HiddenField ID="hdnSJA" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtPU">PU</label>
                                            <asp:TextBox ID="txtPU" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                            <asp:HiddenField ID="hdnPU" runat="server" />
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtPGB">PGB</label>
                                            <asp:TextBox ID="txtPGB" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                            <asp:HiddenField ID="hdnPGB" runat="server" />
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtBPJSKesehatan">BPJS Kesehatan</label>
                                            <asp:TextBox ID="txtBPJSKesehatan" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0" oninput="calculateSum();"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtBPJSKetenagakerjaan">BPJS Ketenagakerjaan</label>
                                            <asp:TextBox ID="txtBPJSKetenagakerjaan" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text="0" oninput="calculateSum();"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtTotalSalary">Total Salary</label>
                                            <asp:TextBox ID="txtTotalSalary" runat="server" CssClass="form-control text-right"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                                <a href="driversalary_view" class="btn btn-secondary">Back</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
