<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="repair_edit.aspx.vb" Inherits="WebTPM.repair_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#RepairDate').datetimepicker({
                minDate: 0,
                //minDate: new Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
            isSparepart()
        })

        function retrieveSparepart() {
            var ddlSparepartRequest = document.getElementById('<%= ddlSparepartRequest.ClientID %>');
            var ddlGarasi = document.getElementById('<%= ddlGarasi.ClientID %>');
            if (ddlSparepartRequest.value !== '0') {
                $("#chbSparepart").prop("checked", true);
                ddlSparepartRequest.disabled = false;
                ddlGarasi.disabled = true;
            } else {
                $("#chbSparepart").prop("checked", false);
                ddlSparepartRequest.disabled = true;
                ddlGarasi.disabled = false;
            }
        }

        function isSparepart() {
            var ddlSparepartRequest = document.getElementById('<%= ddlSparepartRequest.ClientID %>');
            var ddlVehicle = document.getElementById('<%= ddlVehicle.ClientID %>');
            var ddlGarasi = document.getElementById('<%= ddlGarasi.ClientID %>');
            var rbWorkshop = document.getElementById('<%= rbWorkshop.ClientID %>');
            var rbStoring = document.getElementById('<%= rbStoring.ClientID %>');
            var chk = $("#chbSparepart");
            var IsChecked = chk[0].checked;
            if (IsChecked) {
                ddlSparepartRequest.disabled = false;
                ddlVehicle.disabled = true;
                ddlGarasi.disabled = true;
                rbWorkshop.disabled = true;
                rbStoring.disabled = true;
                $("#chbSparepart").prop("checked", true);
            }
            else {
                $('#<%= ddlSparepartRequest.ClientID %>').val('0').change();
                ddlSparepartRequest.disabled = true;
                ddlVehicle.disabled = false;
                ddlGarasi.disabled = false;
                rbWorkshop.disabled = false;
                rbStoring.disabled = false;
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

        function SetSwitcheryState() {

            var changeCheckbox = document.querySelector('.js-switch');
            // attach the change event.
            changeCheckbox.onchange = function () {
                if (changeCheckbox.checked) {
                    var elems = Array.prototype.slice.call(document.querySelectorAll('.js-switch-child'));

                    elems.forEach(function (checkboxelement) {
                        var special = checkboxelement;
                        // $(special).attr("checked", true);
                        special.checked = true;
                        if (typeof Event === 'function' || !document.fireEvent) {
                            var event = document.createEvent('HTMLEvents');
                            event.initEvent('change', true, true);
                            special.dispatchEvent(event);
                        } else {
                            special.fireEvent('onchange');
                        }
                    });
                }
                else {
                    var elems = Array.prototype.slice.call(document.querySelectorAll('.js-switch-child'));

                    elems.forEach(function (checkboxelement) {
                        var special = checkboxelement;
                        //$(special).attr("checked", false);
                        special.checked = false;
                        if (typeof Event === 'function' || !document.fireEvent) {
                            var event = document.createEvent('HTMLEvents');
                            event.initEvent('change', true, true);
                            special.dispatchEvent(event);
                        } else {
                            special.fireEvent('onchange');
                        }
                    });
                }
            };
        };

        function showMsgWarningHeader(msg) {
            document.getElementById('pnlWarning').style.display = 'block';
            document.getElementById('lblWarning').innerHTML = msg;
            $('.select2').select2();
        }
        function hideMsgWarningHeader() {
            document.getElementById('pnlWarning').style.display = 'none';
            document.getElementById('lblWarning').innerHTML = '';
            $('.select2').select2();
        }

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
                        <h1 class="m-0">Repair</h1>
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
                        <h3 class="card-title">Repair Information</h3>
                    </div>
                    <!-- /.card-header -->
                    <div class="card-body">
                        <asp:UpdatePanel ID="UpdatePanelMessageHeader" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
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
                            </ContentTemplate>
                        </asp:UpdatePanel>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="lblRepairCode">Repair Code</label><br />
                                    <asp:Label ID="lblRepairCode" Width="400px" runat="server" Height="18px"></asp:Label>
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
                            <div class="col-md-6">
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
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="SpartpartRequest">Sparepart Request</label>
                                            <asp:DropDownList ID="ddlSparepartRequest" CssClass="form-control select2" runat="server" Style="width: 100%;" AutoPostBack="true" OnSelectedIndexChanged="ddlSparepartRequest_OnSelectedIndexChanged"></asp:DropDownList>
                                            <asp:HiddenField runat="server" ID="hdnFkVehicle" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelGarasi" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlGarasi">Garasi</label><br />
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
                                <asp:UpdatePanel ID="UpdatePanel3" runat="server" UpdateMode="Conditional">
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
                                            <label for="lblDriver">Driver</label><br />
                                            <asp:DropDownList runat="server" ID="ddlDriver" CssClass="form-control select2" Style="width: 100%;">
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelMechanic" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="ddlEmployee">Mechanic</label>
                                            <asp:DropDownList runat="server" ID="ddlEmployee" CssClass="form-control select2" Style="width: 100%;">
                                            </asp:DropDownList>
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <asp:UpdatePanel ID="UpdatePanelLocation" runat="server" UpdateMode="Conditional">
                                    <ContentTemplate>
                                        <div class="form-group">
                                            <label for="Location">Location</label><br />
                                            <asp:RadioButton ID="rbWorkshop" runat="server" Text="&nbsp Workshop" value="Workshop" GroupName="Gender" />&nbsp&nbsp&nbsp&nbsp
                                            <asp:RadioButton ID="rbStoring" runat="server" Text="&nbsp Storing" value="Storing" GroupName="Gender" />
                                        </div>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtDescription">Description</label>
                                    <asp:TextBox ID="txtDescription" TextMode="MultiLine" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <!-- /.row -->

                        <asp:Panel ID="pnlDataTable" runat="server" Visible="false" Style="margin-top: 20px; margin-bottom: 20px">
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
                                                <asp:DropDownList runat="server" ID="ddlItem" CssClass="form-control select2" Style="width: 100%;" Enabled="false"></asp:DropDownList>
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
                                    <asp:Button runat="server" ID="btnAdd" Text="Update" CssClass="btn btn-primary" OnClick="btnAdd_Click" Style="margin-bottom: 20px; margin-top: 20px" />
                                    <asp:Button runat="server" ID="btnCancel" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" Style="margin-bottom: 20px; margin-top: 20px" />

                                    <div class="card-body table-responsive p-0" style="width: auto;">
                                        <asp:Repeater runat="server" ID="rptData">
                                            <HeaderTemplate>
                                                <table id="datatable" class="table table-striped table-bordered" onitemcommand="rptData_ItemCommand" onitemdatabound="rptData_ItemDataBound">
                                                    <thead>
                                                        <tr class="text-center">
                                                            <th>No</th>
                                                            <th>Item</th>
                                                            <th>Qty</th>
                                                            <th>Remarks</th>
                                                            <th class="text-center">Action
                                                               <%-- <input type="checkbox" runat="server" class="js-switch" id="chkAllowAll" data-color="#439b23" onclick="SetSwitcheryState()" />--%>
                                                            </th>
                                                        </tr>
                                                    </thead>

                                                    <tbody>
                                            </HeaderTemplate>

                                            <ItemTemplate>
                                                <tr>
                                                    <asp:HiddenField ID="hdnSparepartRequestDetail" runat="server" Value='<%# Eval("Pk_SparepartRequestDetail") %>' />
                                                    <asp:HiddenField ID="hdnItem" runat="server" Value='<%# Eval("Fk_Item") %>' />
                                                    <td class="text-center">
                                                        <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label></td>
                                                    <td>
                                                        <asp:Label ID="lblItemName" Width="200px" Text='<%# Eval("Name_Item") %>' runat="server" Height="18px"></asp:Label></td>
                                                    <td class="text-center">
                                                        <asp:Label ID="lblQty" Width="100px" Text='<%# Eval("Qty") %>' runat="server" Height="18px"></asp:Label></td>
                                                    <td class="text-center">
                                                        <asp:Label ID="lblRemarks" Width="300px" Text='<%# Eval("Remarks") %>' runat="server" Height="18px"></asp:Label></td>
                                                    <td class="text-center">
                                                        <%-- <input type="checkbox" runat="server" class="js-switch-child" id="chkAllow" />--%>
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
                        </asp:Panel>
                        <!-- /.row -->
                        <asp:UpdatePanel ID="UpdatePanelSave" runat="server" UpdateMode="Conditional">
                            <ContentTemplate>
                                <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                                <a href="repair_view" class="btn btn-secondary">Back</a>
                            </ContentTemplate>
                        </asp:UpdatePanel>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
