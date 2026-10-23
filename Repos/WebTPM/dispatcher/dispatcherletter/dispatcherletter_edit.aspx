<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="dispatcherletter_edit.aspx.vb" Inherits="WebTPM.dispatcherletter_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#DispatcherLetterDate').datetimepicker({
                minDate: 0,
                //minDate: Edit Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
            $('#RefundDate').datetimepicker({
                minDate: 0,
                //minDate: Edit Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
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

        function toggleVisibility() {
            // Fetch the ASP.NET DropDownList by its ClientID
            var ddl = document.getElementById('<%= ddlSubject.ClientID %>');
            var selectedValue = ddl.options[ddl.selectedIndex].value;

            // Fetch the target container element
            var dvRefund = document.getElementById('dvRefund');
            var dvPerpanjangSTNK = document.getElementById('dvPerpanjangSTNK');

            // Conditional Check
            if (selectedValue === "Refund" || selectedValue === "Reprint" || selectedValue === "Revisi") {
                dvPerpanjangSTNK.style.display = "none"; // Alternately use target.style.visibility = "visible"
                dvRefund.style.display = "block";
            } else {
                dvPerpanjangSTNK.style.display = "block";
                dvRefund.style.display = "none";  // Alternately use target.style.visibility = "hidden"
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
                        <h1 class="m-0">Edit Surat Pengajuan Dispatcher</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Dispatcher</a></li>
                            <li class="breadcrumb-item"><a href="#">Surat Pengajuan Dispatcher</a></li>
                            <li class="breadcrumb-item active">Surat Pengajuan Dispatcher Edit</li>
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
                        <h3 class="card-title">Surat Pengajuan Dispatcher Information</h3>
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
                                    <label for="lblDispatcherLetterCode">Dispatcher Code</label><br />
                                    <asp:Label ID="lblDispatcherLetterCode" Width="400px" runat="server" Height="18px">[Auto Generate By System]</asp:Label>
                                </div>
                            </div>
                            <div class="col-md-3">
                                <div class="form-group">
                                    <label for="txtOCheckerDate">Dispatcher Date</label>
                                    <div class="input-group date" id="DispatcherLetterDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtDispatcherLetterDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#DispatcherLetterDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlSubject">Subject</label>
                                    <asp:DropDownList runat="server" ID="ddlSubject" CssClass="form-control select2" Style="width: 100%;" onchange="toggleVisibility();">
                                        <asp:ListItem Value="Refund" Selected="True">Refund</asp:ListItem>
                                        <asp:ListItem Value="Reprint">Reprint</asp:ListItem>
                                        <asp:ListItem Value="Revisi">Revisi</asp:ListItem>
                                        <asp:ListItem Value="Perpanjang STNK">Perpanjang STNK</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div id="dvRefund">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="ddlGarage">Garage</label>
                                        <asp:DropDownList runat="server" ID="ddlGarage" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem>TPM</asp:ListItem>
                                            <asp:ListItem>TPE</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="ddlDepo">Depo</label>
                                        <asp:DropDownList runat="server" ID="ddlDepo" CssClass="form-control select2" Style="width: 100%;">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtReason">Reason</label>
                                        <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtBLNo">BL No.</label>
                                        <asp:TextBox ID="txtBLNo" runat="server" CssClass="form-control" MaxLength="250"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="ddlCustomer">Customer</label>
                                        <asp:DropDownList runat="server" ID="ddlCustomer" CssClass="form-control select2" Style="width: 100%;">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtPrice">Price</label>
                                        <asp:TextBox ID="txtPrice" runat="server" CssClass="form-control text-right" MaxLength="20" onkeypress='return $.common.isNumberKey(event)' onblur="return $.common.formatCurrency(this);"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtAccountNo">Account No.</label>
                                        <asp:TextBox ID="txtAccountNo" runat="server" CssClass="form-control" MaxLength="20" onkeypress='return $.common.isNumberKey(event)'></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtAccountName">Account Name</label>
                                        <asp:TextBox ID="txtAccountName" runat="server" CssClass="form-control" MaxLength="20"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="ddlBank">Bank</label>
                                        <asp:DropDownList runat="server" ID="ddlBank" CssClass="form-control select2" Style="width: 100%;">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtEmail">Email</label>
                                        <asp:TextBox ID="txtEmail" runat="server" TextMode="Email" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="ddlEmployee">Applicant</label>
                                        <asp:DropDownList runat="server" ID="ddlEmployee" CssClass="form-control select2" Style="width: 100%;">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtRefundDate">Refund Date</label>
                                        <div class="input-group date" id="RefundDate" data-target-input="nearest">
                                            <asp:TextBox runat="server" ID="txtRefundDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                            <div class="input-group-append" data-target="#RefundDate" data-toggle="datetimepicker">
                                                <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="card-header">
                                <h3 class="card-title">Item Details</h3>
                            </div>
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

                                    <asp:HiddenField runat="server" ID="hdnNo" />
                                </div>
                            </div>
                            <asp:Button runat="server" ID="btnAdd" Text="Add" CssClass="btn btn-primary" OnClick="btnAdd_Click" />
                            <br />
                            <br />
                            <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                                <HeaderTemplate>
                                    <table id="datatable" class="table table-striped table-bordered">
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
                                        <td class="text-center">
                                            <asp:Label ID="lblNo" Text='<%# Eval("No") %>' runat="server"></asp:Label></td>
                                        <td>
                                            <asp:Label ID="lblContainerNo" Width="400px" Text='<%# Eval("Container_No") %>' runat="server" Height="18px"></asp:Label></td>
                                        <td>
                                            <asp:Label ID="lblSize" Width="400px" Text='<%# Eval("Size") %>' runat="server" Height="18px"></asp:Label>
                                        </td>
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
                            <br />
                        </div>
                        <div id="dvPerpanjangSTNK" style="display: none">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="ddlName">Name Of Principal</label>
                                        <asp:DropDownList runat="server" ID="ddlName" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem>Anita Liauw Theresia</asp:ListItem>
                                            <asp:ListItem>Ardy Supriatna</asp:ListItem>
                                            <asp:ListItem>Yoeliadi Supriatna</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="ddlCompanyName">Company Name of Principal</label>
                                        <asp:DropDownList runat="server" ID="ddlCompanyName" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem>TPM</asp:ListItem>
                                            <asp:ListItem>TPE</asp:ListItem>
                                            <asp:ListItem>PMS</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtAddressPrincipal">Company Address of Principal</label>
                                        <asp:TextBox ID="txtAddressPrincipal" TextMode="MultiLine" runat="server" CssClass="form-control" MaxLength="250" Text="Ruko Gading Bukit Indah Blok SC-7 Jl. Bukit Gading Raya, Kel. Kelapa Gading Barat, Kec. Kelapa Gading - Jakarta Utara 14250"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtName">Name</label>
                                        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" MaxLength="50"></asp:TextBox>
                                    </div>
                                </div>
                            </div>
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="txtAddress">Address</label>
                                        <asp:TextBox ID="txtAddress" runat="server" TextMode="MultiLine" CssClass="form-control" MaxLength="250" Text="Ruko Gading Bukit Indah Blok SC-7 Jl. Bukit Gading Raya, Kel. Kelapa Gading Barat, Kec. Kelapa Gading - Jakarta Utara 14250"></asp:TextBox>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="form-group">
                                        <label for="ddlVehicle">Vehicle</label>
                                        <asp:DropDownList runat="server" ID="ddlVehicle" CssClass="form-control select2" Style="width: 100%;">
                                        </asp:DropDownList>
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
                        </div>
                        <!-- /.row -->

                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="dispatcherletter_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
