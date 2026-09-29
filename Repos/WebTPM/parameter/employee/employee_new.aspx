<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="employee_new.aspx.vb" Inherits="WebTPM.employee_new" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="asp" Namespace="AjaxControlToolkit" Assembly="AjaxControlToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">  
    <script type="text/javascript">
        $(function () {
            $("#datatable").DataTable({
                "lengthChange": false,
                "autoWidth": true,
                "searching": false
            }).buttons().container().appendTo('#datatable_wrapper .col-md-6:eq(0)');
        })

        $(document).ready(function () {
            // Inject the server-side ClientID directly into the selector
            $('#<%= ddlPosition.ClientID %>').change(function () {
                debugger;
                // Get the selected value
                var selectedValue = $(this).val();

                // Get the selected text
                var selectedText = $(this).find("option:selected").text();
                if (selectedText == 'Driver') {
                    $('#ddlStatus option').filter(function () {
                        return $(this).text().trim() === "MITRA";
                    }).prop('selected', true);

                    // Trigger the change event so any attached event listeners update
                    $("#<%=ddlStatus.ClientID%>").val("MITRA");
                    $("#<%=ddlStatus.ClientID %>").trigger("change");
                } else {
                    $('#ddlStatus option').filter(function () {
                        return $(this).text().trim() === "FULL-TIME";
                    }).prop('selected', true);

                    // Trigger the change event so any attached event listeners update
                    $("#<%=ddlStatus.ClientID%>").val("FULL-TIME");
                    $("#<%=ddlStatus.ClientID %>").trigger("change");
                }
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
                        <h1 class="m-0">New Employee</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="employee_view">Employee</a></li>
                            <li class="breadcrumb-item active">Employee New</li>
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
                        <h3 class="card-title">Employee Information</h3> 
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
                        <!-- row -->
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblEmployeeCode">Employee Code</label><br />
                                    <asp:Label ID="lblEmployeeCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtEmployeeName">Employee Name</label>
                                    <asp:TextBox ID="txtEmployeeName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNIK">NIK</label>
                                    <asp:TextBox ID="txtNIK" MaxLength="16" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtNickName">Nick Name</label>
                                    <asp:TextBox ID="txtNickName" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <label for="txtDateofBirth">Date of Birth</label>
                                <div class="input-group date" id="datePicker" data-target-input="nearest">
                                    <asp:TextBox runat="server" ID="txtDateOfbirth" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                    <div class="input-group-append" data-target="#datePicker" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAddress">Address</label>
                                    <asp:TextBox ID="txtAddress" MaxLength="250" runat="server" TextMode="MultiLine" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="ddlCompanyCode">Company Code</label>
                                    <asp:DropDownList ID="ddlCompanyCode" CssClass="form-control select2" runat="server">
                                        <asp:ListItem Value="" Selected="True">No Select</asp:ListItem>
                                        <asp:ListItem Value="TPM">TPM</asp:ListItem>
                                        <asp:ListItem Value="TPE">TPE</asp:ListItem>
                                        <asp:ListItem Value="PMS">PMS</asp:ListItem>
                                        <asp:ListItem Value="Mitra">Mitra</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="ddlGarasi">Garasi</label>
                                    <asp:DropDownList ID="ddlGarasi" CssClass="form-control select2" runat="server">
                                        <asp:ListItem Value="" Selected="True">No Select</asp:ListItem>
                                        <asp:ListItem Value="COIL">COIL</asp:ListItem>
                                        <asp:ListItem Value="TPE">TPE</asp:ListItem>
                                        <asp:ListItem Value="TPM">TPM</asp:ListItem> 
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtBPJSTKNo">BPJSTK No</label>
                                    <asp:TextBox ID="txtBPJSTKNo" MaxLength="11" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="ddlPosition">Position</label>
                                    <asp:DropDownList ID="ddlPosition" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div> 
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="ddlStatus">Status </label>
                                    <asp:DropDownList ID="ddlStatus" CssClass="form-control select2" runat="server">
                                         <asp:ListItem Value="" Selected="True">Please Select</asp:ListItem>
                                        <asp:ListItem Value="FULL-TIME">FULL-TIME</asp:ListItem>
                                        <asp:ListItem Value="MITRA">MITRA</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBranch">Branch</label>
                                    <asp:DropDownList ID="ddlBranch" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlBank">Bank</label>
                                    <asp:DropDownList ID="ddlBank" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtAccNo">Account No</label>
                                    <asp:TextBox ID="txtAccNo" MaxLength="20" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtPhone">Phone Number</label>
                                    <asp:TextBox ID="txtPhone" runat="server" MaxLength="15" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtLimitCash">Limit Kasbon Pribadi</label>
                                    <asp:TextBox ID="txtLimitCash" runat="server" MaxLength="15" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtVehiclePlate">Vehicle Plate</label>
                                    <asp:TextBox ID="txtVehiclePlate" MaxLength="10" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlVehicleType">Vehicle Type</label>
                                    <asp:DropDownList ID="ddlVehicleType" CssClass="form-control select2" runat="server"> 
                                        <asp:ListItem Selected="True" Value="">No Vehicle</asp:ListItem>
                                        <asp:ListItem Value="MOTOR" >MOTOR</asp:ListItem>
                                        <asp:ListItem Value="MOBIL">MOBIL</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlCashAdvanceType">Cash Advance Type</label>
                                    <asp:DropDownList ID="ddlCashAdvanceType" CssClass="form-control select2" runat="server">
                                        <asp:ListItem Value="0" Selected="True">Please Select</asp:ListItem>
                                        <asp:ListItem Value="Lift Off">Lift Off</asp:ListItem>
                                        <asp:ListItem Value="Uang Jalan">Uang Jalan</asp:ListItem>
                                        <asp:ListItem Value="DO">DO</asp:ListItem>
                                        <asp:ListItem Value="Lapangan EMKL">Lapangan EMKL </asp:ListItem>
                                        <asp:ListItem Value="Surpervisor Uang Jalan">Surpervisor Uang Jalan</asp:ListItem>
                                        <asp:ListItem Value="Surpervisor Lift Off">Surpervisor Lift Off</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                             <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtCashAdvanceLimit">Cash Advance Limit</label>
                                    <asp:TextBox ID="txtCashAdvanceLimit" runat="server" MaxLength="15" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlInstalmentType">Tipe Cicilan </label>
                                    <asp:DropDownList ID="ddlInstalmentType" CssClass="form-control select2" runat="server"> 
                                        <asp:ListItem Value="MINGGUAN" Selected="True">MINGGUAN</asp:ListItem>
                                        <asp:ListItem Value="BULANAN">BULANAN</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="chbIsDummy">Is Dummy </label> <br />
                                    <input type="checkbox" runat="server" id="chbIsDummy" name="my-checkbox" checked data-bootstrap-switch>
                                </div>
                            </div> 
                        </div>
                        <!-- /.row -->
                        <div class="card-header">
                            <h3 class="card-title">Employee Petty Cash</h3>
                        </div>
                        <br />
                        <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                            <HeaderTemplate>
                                <table id="datatable" class="table table-striped table-bordered">
                                    <thead>
                                        <tr>
                                            <th>Petty Cash</th>
                                            <th>Limit Petty Cash</th>
                                            <th class="text-center">Action</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <tr>
                                    <asp:HiddenField ID="hdnFkPettyCash" runat="server" Value='<%# Eval("Fk_PettyCash") %>' />
                                    <asp:HiddenField ID="hdnLimitPettyCash" runat="server" Value='<%# Eval("Limit_PettyCash") %>' />

                                    <td>
                                        <asp:DropDownList ID="ddlPettyCashGv" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList></td>
                                    <td>
                                        <asp:TextBox ID="txtLimitPettyCash" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20" Text='<%# String.Format("{0, 0:n0}", Eval("Limit_PettyCash")) %>'></asp:TextBox></td>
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
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="employee_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
