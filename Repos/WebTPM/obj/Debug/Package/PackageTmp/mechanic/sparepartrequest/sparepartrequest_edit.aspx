<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="sparepartrequest_edit.aspx.vb" Inherits="WebTPM.sparepartrequest_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#SparepartRequestDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
        })
        function showMsgWarning(msg) {
            document.getElementById('pnlWarningDetail').style.display = 'block';
            document.getElementById('lblWarningDetail').innerHTML = msg;
            $('.select2').select2();
        }
        function hideMsgWarning() {
            document.getElementById('pnlWarningDetail').style.display = 'none';
            document.getElementById('lblWarningDetail').innerHTML = '';
            $('.select2').select2();
        }

        function retrieveChecker() {
            var ddlVehicleChecker = document.getElementById('<%= ddlVehicleChecker.ClientID %>');
            var ddlVehicle = document.getElementById('<%= ddlVehicle.ClientID %>');
            var ddlGarasi = document.getElementById('<%= ddlGarasi.ClientID %>');
            if (ddlVehicleChecker.value !== '0') {
                $("#chbChecker").prop("checked", true);
                ddlVehicle.disabled = true;
                ddlVehicleChecker.disabled = false;
                ddlGarasi.disabled = true;
            } else {
                $("#chbChecker").prop("checked", false);
                ddlVehicle.disabled = false;
                ddlVehicleChecker.disabled = true;
                ddlGarasi.disabled = false;
            }
        }

        function isChecker() {
            var ddlVehicleChecker = document.getElementById('<%= ddlVehicleChecker.ClientID %>');
            var ddlVehicle = document.getElementById('<%= ddlVehicle.ClientID %>');
            var ddlGarasi = document.getElementById('<%= ddlGarasi.ClientID %>');
            var chk = $("#chbChecker");
            var IsChecked = chk[0].checked;
            if (IsChecked) {
                ddlVehicleChecker.disabled = false;
                ddlGarasi.disabled = true;
                ddlVehicle.disabled = true;
                $("#chbChecker").prop("checked", true);
            }
            else {
                ddlVehicleChecker.disabled = true;
                ddlGarasi.disabled = false;
                ddlVehicle.disabled = false
                $("#chbChecker").prop("checked", false);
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
                        <h1 class="m-0">Sparepart Request</h1>
                    </div>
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
                        <h3 class="card-title">Sparepart Request Information</h3>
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
                                    <label for="lblSparepartRequestCode">Sparepart Request Code</label><br />
                                    <asp:Label ID="lblSparepartRequestCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtSparepartRequestDate">Sparepart Request Date</label>
                                    <div class="input-group date" id="SparepartRequestDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtSparepartRequestDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#SparepartRequestDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanelVehicleChecker" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="chbChecker">is Checker </label>
                                            <br />
                                            <div class="icheck-primary d-inline" onclick="isChecker()">
                                                <input type="checkbox" id="chbChecker" name="chkOverTime">
                                                <label for="chbChecker">
                                                </label>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="ddlVehicleChecker">Vehicle Checker</label>
                                            <asp:DropDownList runat="server" ID="ddlVehicleChecker" CssClass="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlVehicleChecker_OnSelectedIndexChanged">
                                            </asp:DropDownList>
                                        </div>
                                    </div>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="row">
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelGarage" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlGarasi">Garage</label><br />
                                            <asp:DropDownList runat="server" ID="ddlGarasi" CssClass="form-control select2" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlGarasi_OnSelectedIndexChanged">
                                                <asp:ListItem Value="0" Selected="True">Please Select</asp:ListItem>
                                                <asp:ListItem Value="TPM">TPM</asp:ListItem>
                                                <asp:ListItem Value="TPE">TPE</asp:ListItem>
                                                <asp:ListItem Value="PMS">PMS</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelVehicle" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlVehicle">Vehicle</label><br />
                                            <asp:DropDownList runat="server" ID="ddlVehicle" CssClass="form-control select2" Style="width: 100%;">
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelDriver" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlDriver">Driver</label>
                                            <asp:DropDownList runat="server" ID="ddlDriver" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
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
                                    <label for="Location">Location</label><br />
                                    <asp:RadioButton ID="rbWorkshop" runat="server" Text="&nbsp Workshop" value="Workshop" GroupName="Gender" Checked="true" />&nbsp&nbsp&nbsp&nbsp
                                    <asp:RadioButton ID="rbStoring" runat="server" Text="&nbsp Storing" value="Storing" GroupName="Gender"/>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description Pengerjaan</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->
                        <div class="card-header">
                            <h3 class="card-title">Details</h3>
                        </div>
                        <asp:UpdatePanel ID="UpdatePanelMessage" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="alert alert-warning alert-dismissible" id="pnlWarningDetail" style="display: none">
                                    <button type="button" class="close" data-dismiss="alert" aria-hidden="true">&times;</button>
                                    <h5><i class="icon fas fa-exclamation-triangle"></i>Warning!</h5>
                                    <label id="lblWarningDetail"></label>
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:UpdatePanel ID="UpdatePanelDatatable" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <div class="row" style="margin-top: 30px">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="ddlItem">Item Sparepart</label>
                                            <asp:DropDownList runat="server" ID="ddlItem" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
                                        </div>
                                    </div>
                                    <div class="col-md-2">
                                        <div class="form-group">
                                            <label for="txtQty">Qty</label>
                                            <asp:TextBox ID="txtQty" runat="server" CssClass="form-control" MaxLength="3" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                        </div>
                                    </div>
                                </div>
                                <div class="row">
                                    <div class="col-md-6">
                                        <div class="form-group">
                                            <label for="txtRemarks">Remarks</label>
                                            <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                        </div>
                                    </div>
                                    <asp:HiddenField runat="server" ID="hdnNo" />
                                    <asp:HiddenField runat="server" ID="hdnStatus" />
                                </div>
                                <asp:Button runat="server" ID="btnAdd" Text="Add" CssClass="btn btn-primary" OnClick="btnAdd_Click" Style="margin-bottom: 20px; margin-top: 20px" />
                                <asp:Button runat="server" ID="btnCancel" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" Style="margin-bottom: 20px; margin-top: 20px" />
                                <div class="card-body table-responsive p-0" style="width: auto;">
                                    <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                        <HeaderTemplate>
                                            <table id="datatable" class="table table-striped table-bordered">
                                                <thead>
                                                    <tr class="text-center">
                                                        <th>No</th>
                                                        <th>Item</th>
                                                        <th>Qty</th>
                                                        <th>Remarks</th>
                                                        <th>Status</th>
                                                        <th class="text-center">Action</th>
                                                    </tr>
                                                </thead>

                                                <tbody>
                                        </HeaderTemplate>

                                        <ItemTemplate>
                                            <tr>
                                                <asp:HiddenField ID="hdnItem" runat="server" Value='<%# Eval("Fk_Item") %>' />
                                                <asp:HiddenField ID="hdnisChecker" runat="server" Value='<%# Eval("isChecker") %>' />
                                                <td class="text-center">
                                                    <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblItemName" Width="200px" Text='<%# Eval("Name_Item") %>' runat="server" Height="18px"></asp:Label></td>
                                                <td class="text-center">
                                                    <asp:Label ID="lblQty" Width="80px" Text='<%# Eval("Qty") %>' runat="server" Height="18px"></asp:Label></td>
                                                <td>
                                                    <asp:Label ID="lblRemarks" Width="250px" Text='<%# Eval("Remarks") %>' runat="server" Height="18px"></asp:Label></td>
                                                <td class="text-center">
                                                    <asp:Label ID="lblStatus" Width="100px" Text='<%# Eval("Status") %>' runat="server" Height="18px"></asp:Label></td>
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
                                </div>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" Style="margin-top: 20px" />
                        <a href="sparepartrequest_view" class="btn btn-secondary" style="margin-top: 20px">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
