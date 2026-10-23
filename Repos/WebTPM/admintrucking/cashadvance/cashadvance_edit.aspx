<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="cashadvance_edit.aspx.vb" Inherits="WebTPM.cashadvance_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript"> 
        $(function () {
            $('#CashAdvanceDate').datetimepicker({
                minDate: 0,
                //minDate: Edit Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy',
                defaultDate: Edit Date()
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
                        <h1 class="m-0">Kasbon</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Admin Trucking</a></li>
                            <li class="breadcrumb-item"><a href="cashadvance_view">Kasbon</a></li>
                            <li class="breadcrumb-item active">Kasbon Edit</li>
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
                                <h3 class="card-title">Kasbon Information</h3>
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
                                            <label for="txtCashAdvanceDate">Kasbon Date</label>
                                            <div class="input-group date" id="CashAdvanceDate" data-target-input="nearest">
                                                <asp:TextBox runat="server" ID="txtCashAdvanceDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                                <div class="input-group-append" data-target="#CashAdvanceDate" data-toggle="datetimepicker">
                                                    <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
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
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="ddlEmployee">Employee</label>
                                            <asp:DropDownList runat="server" ID="ddlEmployee" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtTotalCashAdvance">Total Kasbon</label>
                                            <asp:TextBox ID="txtTotalCashAdvance" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="ddlTypePaymemt">Type Payment</label>
                                            <asp:DropDownList runat="server" ID="ddlTypePaymemt" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="Cash">Cash</asp:ListItem>
                                                <asp:ListItem Value="Installment">Installment/Cicil</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="ddlTypeInstallment">Type Installment</label>
                                            <asp:DropDownList runat="server" ID="ddlTypeInstallment" CssClass="form-control select2" Style="width: 100%;">
                                                <asp:ListItem Value="Manual">Manual</asp:ListItem>
                                                <asp:ListItem Value="Automatic">Automatic</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtInstallmentAmount">Installment Amount</label>
                                            <asp:TextBox ID="txtInstallmentAmount" runat="server" CssClass="form-control text-right" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);" MaxLength="20"></asp:TextBox>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtOutStanding">Outstanding</label>
                                            <asp:TextBox ID="txtOutStanding" runat="server" CssClass="form-control text-right"></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="chbPaidOff">Paid Off / Lunas</label><br />
                                            <input type="checkbox" runat="server" id="chbPaidOff">
                                        </div>
                                    </div>
                                </div>
                                <div class="card-header">
                                    <div class="row">
                                        <div class="col-md-3">
                                            <h3 class="card-title">Installment Details</h3>
                                        </div>
                                    </div>
                                </div>

                                <asp:Repeater runat="server" ID="rptData" OnItemDataBound="rptData_ItemDataBound">
                                    <HeaderTemplate>
                                        <table id="datatable" class="table table-striped table-bordered" style="margin-top: 10px">
                                            <thead>
                                                <tr class="text-center">
                                                    <th>No</th>
                                                    <th>Pay Date</th>
                                                    <th>Amount</th>
                                                </tr>
                                            </thead>

                                            <tbody>
                                    </HeaderTemplate>

                                    <ItemTemplate>
                                        <tr>
                                            <td class="text-center">
                                                <%# Eval("No") %>
                                            </td>
                                            <td class="text-center"><%# Eval("Installment_Date", "{0:dd MMM yyyy}") %></td>
                                            <td class="text-right">
                                                <asp:Label ID="lblInstallmentAmount" Text='<%# String.Format("{0, 0:n0}", Eval("Installment_Amount")) %>' runat="server" Height="18px"></asp:Label>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </tbody> 
                                            <tr class="text-right">
                                                <td colspan="2"><strong>Total:</strong></td>
                                                <td>
                                                    <asp:Label ID="lblTotalInstallmentAmount" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </FooterTemplate>
                                </asp:Repeater>
                                <br />
                                <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                                <a href="cashadvance_view" class="btn btn-secondary">Back</a>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
