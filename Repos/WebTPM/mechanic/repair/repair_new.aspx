<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="repair_new.aspx.vb" Inherits="WebTPM.repair_new" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

        $(function () {
            $('#RepairDate').datetimepicker({
                minDate: 0,
                minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
            var ddlSparepartRequest = document.getElementById('<%= ddlSparepartRequest.ClientID %>');
            var ddlVehicleChecker = document.getElementById('<%= ddlVehicleChecker.ClientID %>');
            if (ddlSparepartRequest.disabled == false) {
                $("#chbSparepart").prop("checked", true);
            } else {
                $("#chbSparepart").prop("checked", false);
            }
        })

        function isSparepart() {
            var ddlSparepartRequest = document.getElementById('<%= ddlSparepartRequest.ClientID %>');
            var ddlVehicleChecker = document.getElementById('<%= ddlVehicleChecker.ClientID %>');
            var chk = $("#chbSparepart");
            var IsChecked = chk[0].checked;
            if (IsChecked) {
                ddlSparepartRequest.disabled = false;
                ddlVehicleChecker.disabled = true;
                $("#chbSparepart").prop("checked", true);
            }
            else {
                ddlSparepartRequest.disabled = true;
                ddlVehicleChecker.disabled = false;
                $("#chbSparepart").prop("checked", false);
            }
        }

        function fillLabel(garage) {
            document.getElementById('lblGarage').innerText = garage;
            $('.select2').select2();
        }

        function unFillLabel() { 
            document.getElementById('lblGarage').innerText = '';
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
                        <h1 class="m-0">New Repair</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Mechanic</a></li>
                            <li class="breadcrumb-item"><a href="#">Repair</a></li>
                            <li class="breadcrumb-item active">Repair New</li>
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
                        <h3 class="card-title">Repair Information</h3>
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
                                    <label for="lblRepairCode">Repair Code</label><br />
                                    <asp:Label ID="lblRepairCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtRepairDate">Repair Date</label>
                                    <div class="input-group date" id="RepairDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtRepairDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#RepairDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-2">
                                <div class="form-group">
                                    <label for="chbSparepart">Is Sparepart </label>
                                    <br />
                                    <div class="icheck-primary d-inline" onclick="isSparepart()">
                                        <input type="checkbox" id="chbSparepart" name="chkOverTime">
                                        <label for="chbSparepart">
                                        </label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="SpartpartRequest">Sparepart Request</label>
                                            <asp:DropDownList ID="ddlSparepartRequest" CssClass="form-control select2" runat="server" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlSparepartRequest_OnSelectedIndexChanged"></asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanel2" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlVehicleChecker">Vehicle Checker</label>
                                            <asp:DropDownList runat="server" ID="ddlVehicleChecker" CssClass="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlVehicleChecker_OnSelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlVehicle">Vehicle</label><br />
                                            <asp:DropDownList runat="server" ID="ddlVehicle" CssClass="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlVehicle_OnSelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblGarage">Garage</label><br />
                                    <asp:Label ID="lblGarage" Width="400px" runat="server" Height="18px" ClientIDMode="Static"></asp:Label>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblDriver">Driver</label><br />
                                    <asp:DropDownList runat="server" ID="ddlDriver" CssClass="form-control select2" Style="width: 100%;">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlEmployee">Mechanic</label>
                                    <asp:DropDownList runat="server" ID="ddlEmployee" CssClass="form-control select2" Style="width: 100%;">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlLocation">Location</label>
                                    <asp:DropDownList runat="server" ID="ddlLocation" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <br />
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="repair_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
