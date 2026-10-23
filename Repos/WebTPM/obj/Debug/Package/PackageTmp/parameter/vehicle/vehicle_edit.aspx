<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="vehicle_edit.aspx.vb" Inherits="WebTPM.vehicle_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script>
        $(function () {
            //Date picker
            $('#datePicker').datetimepicker({
                format: 'DD MMM yyyy'
            });
            $('#KIRDatePicker').datetimepicker({
                format: 'DD MMM yyyy'
            });
            $('#STIDDatePicker').datetimepicker({
                format: 'DD MMM yyyy'
            });
        })

        function enableKIR(type) {
            debugger;

            var txtKIRNo = document.getElementById("<%= txtKIRNo.ClientID %>");
            var txtKIRExpDate = document.getElementById("<%= txtKIRExpDate.ClientID %>");

            var txtSID = document.getElementById("<%= txtSTID.ClientID %>");
            var txtSTIDExpDate = document.getElementById("<%= txtSTIDExpDate.ClientID %>");
            var ddlTrailer = document.getElementById("<%= ddlTrailer.ClientID %>");

            if (type == 'Truck') {
                // Disable the element 
                txtKIRNo.disabled = false;
                txtKIRExpDate.disabled = false;
                txtSID.disabled = false;
                txtSTIDExpDate.disabled = false;
                ddlTrailer.disabled = false;
            } else {
                txtKIRNo.disabled = true;
                txtKIRExpDate.disabled = true;
                txtSTIDExpDate.disabled = true;
                ddlTrailer.disabled = true;
            }
        }

        $(document).ready(function () {
            $("#<%= ddlType.ClientID %>").change(function () {
                var selectedValue = $(this).val();
                var selectedText = $(this).find("option:selected").text();
                debugger;

                var txtKIRNo = document.getElementById("<%= txtKIRNo.ClientID %>");
                var txtKIRExpDate = document.getElementById("<%= txtKIRExpDate.ClientID %>");

                var txtSID = document.getElementById("<%= txtSTID.ClientID %>");
                var txtSTIDExpDate = document.getElementById("<%= txtSTIDExpDate.ClientID %>");
                var ddlTrailer = document.getElementById("<%= ddlTrailer.ClientID %>");

                if (selectedText == 'Truck') {
                    // Disable the element 
                    txtKIRNo.disabled = false;
                    txtKIRExpDate.disabled = false;
                    txtSID.disabled = false;
                    ddlTrailer.disabled = false;
                } else {
                    txtKIRNo.disabled = true;
                    txtKIRExpDate.disabled = true;
                    txtSTIDExpDate.disabled = true;
                    ddlTrailer.disabled = true;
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
                        <h1 class="m-0">Edit Vehicle</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Parameter</a></li>
                            <li class="breadcrumb-item"><a href="#">Vehicle</a></li>
                            <li class="breadcrumb-item active">Vehicle Edit</li>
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
                        <h3 class="card-title">Vehicle Information</h3>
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

                        <div class="alert alert-success alert-dismissible" id="Div1" runat="server" visible="false">
                            <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                            <h5><i class="icon fas fa-exclamation-triangle"></i>success</h5>
                            <asp:Label runat="server" ID="lblsuccess"></asp:Label>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtVehicleCode">Vehicle Code</label>
                                    <asp:TextBox ID="txtVehicleCode" MaxLength="10" runat="server" CssClass="form-control" placeholder="B 1234 CDE"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlRegisteredName">Registered Name</label>
                                    <asp:DropDownList ID="ddlRegisteredName" CssClass="form-control select2" runat="server">
                                        <asp:ListItem Selected="True" Value="OWN VEHICLE">OWN VEHICLE</asp:ListItem>
                                        <asp:ListItem Value="OWN OTHER">OWN OTHER</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtSTNKNo">STNK No</label>
                                    <asp:TextBox ID="txtSTNKNo" MaxLength="8" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label for="txtSTNKExpDate">STNK Expired Date</label>
                                <div class="input-group date" id="datePicker" data-target-input="nearest">
                                    <asp:TextBox runat="server" ID="txtSTNKExpDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                    <div class="input-group-append" data-target="#datePicker" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlType">Type</label>
                                    <asp:DropDownList ID="ddlType" CssClass="form-control select2" runat="server">
                                        <asp:ListItem>City Car & LCGC</asp:ListItem>
                                        <asp:ListItem>Crossover</asp:ListItem>
                                        <asp:ListItem>Hatchback</asp:ListItem>
                                        <asp:ListItem>Mobil Sport (Sports Car & Coupe)</asp:ListItem>
                                        <asp:ListItem>Mobil Listrik (EV) & Hybrid</asp:ListItem>
                                        <asp:ListItem>Mobil Komersial (Pickup & Blind Van)</asp:ListItem>
                                        <asp:ListItem>MPV (Multi Purpose Vehicle)</asp:ListItem>
                                        <asp:ListItem>SUV (Sport Utility Vehicle)</asp:ListItem>
                                        <asp:ListItem>Sedan</asp:ListItem>
                                        <asp:ListItem>Truck</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtKIRNo">KIR No</label>
                                    <asp:TextBox ID="txtKIRNo" MaxLength="50" runat="server" CssClass="form-control" disabled="true"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <label for="txtKIRExpDate">KIR Expired Date</label>
                                <div class="input-group date" id="KIRDatePicker" data-target-input="nearest">
                                    <asp:TextBox runat="server" ID="txtKIRExpDate" CssClass="form-control" data-target="#KIRDatePicker" disabled="true"></asp:TextBox>
                                    <div class="input-group-append" data-target="#KIRDatePicker" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlTrailer">Trailer</label>
                                    <asp:DropDownList ID="ddlTrailer" CssClass="form-control select2" runat="server" disabled="true">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtSTID">STID</label>
                                    <asp:TextBox ID="txtSTID" MaxLength="20" runat="server" CssClass="form-control" disabled="true"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <label for="txtSTIDExpDate">STID Expired Date</label>
                                <div class="input-group date" id="STIDDatePicker" data-target-input="nearest">
                                    <asp:TextBox runat="server" ID="txtSTIDExpDate" CssClass="form-control" data-target="#STIDDatePicker" disabled="true"></asp:TextBox>
                                    <div class="input-group-append" data-target="#STIDDatePicker" data-toggle="datetimepicker">
                                        <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="ddlBrand">Brand</label>
                                    <asp:DropDownList ID="ddlBrand" CssClass="form-control select2" runat="server">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtYear">Year</label>
                                    <asp:TextBox ID="txtYear" MaxLength="4" runat="server" CssClass="form-control" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlGarage">Garage</label>
                                    <asp:DropDownList ID="ddlGarage" CssClass="form-control select2" runat="server">
                                        <asp:ListItem Selected="True" Value="TPM">TPM</asp:ListItem>
                                        <asp:ListItem Value="TPE">TPE</asp:ListItem>
                                        <asp:ListItem Value="COIL">COIL</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtMachineNo">Machine No</label>
                                    <asp:TextBox ID="txtMachineNo" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtFrameNo">Frame No</label>
                                    <asp:TextBox ID="txtFrameNo" MaxLength="50" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" MaxLength="250" runat="server" CssClass="form-control"></asp:TextBox>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="chbStatus">Available Status </label>
                                    <br />
                                    <input type="checkbox" runat="server" id="chbStatus" name="my-checkbox" checked data-bootstrap-switch>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="vehicle_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
                <!-- /.card -->
            </div>
        </section>
    </div>
</asp:Content>
