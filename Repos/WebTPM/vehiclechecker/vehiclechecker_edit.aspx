<%@ Page Title="" Language="vb" AutoEventWireup="false" MasterPageFile="~/SiteMasterPage.Master" CodeBehind="vehiclechecker_edit.aspx.vb" Inherits="WebTPM.vehiclechecker_edit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        $(function () {
            $('#CheckerDate').datetimepicker({
                minDate: 0,
                //minDate: Edit Date(),
                ignoreReadonly: true,
                format: 'DD MMM yyyy'
            });
        })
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
                        <h1 class="m-0">Edit Vehicle Checker</h1>
                    </div>
                    <!-- /.col -->
                    <div class="col-sm-6">
                        <ol class="breadcrumb float-sm-right">
                            <li class="breadcrumb-item"><a href="#">Transaction</a></li>
                            <li class="breadcrumb-item"><a href="#">Vehicle Checker</a></li>
                            <li class="breadcrumb-item active">Vehicle Checker Edit</li>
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
                        <h3 class="card-title">Vehicle Checker Information</h3>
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
                                    <label for="lblCheckerCode">Checker Code</label><br />
                                    <asp:Label ID="lblCheckerCode" Width="400px" runat="server" Height="18px"></asp:Label>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="txtOCheckerDate">Checker Date</label>
                                    <div class="input-group date" id="CheckerDate" data-target-input="nearest">
                                        <asp:TextBox runat="server" ID="txtCheckerDate" CssClass="form-control" data-target="#datePicker"></asp:TextBox>
                                        <div class="input-group-append" data-target="#CheckerDate" data-toggle="datetimepicker">
                                            <div class="input-group-text"><i class="fa fa-calendar"></i></div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlVehicle">Vehicle</label>
                                    <asp:DropDownList runat="server" ID="ddlVehicle" CssClass="form-control select2" Style="width: 100%;">
                                    </asp:DropDownList>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label for="ddlDriver">Driver</label>
                                    <asp:DropDownList runat="server" ID="ddlDriver" CssClass="form-control select2" Style="width: 100%;"></asp:DropDownList>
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
                            <h3 class="card-title">Item Details</h3>
                        </div>
                        <br />
                        <table class="table table-bordered table-hover" id="tblDetail" runat="server">
                            <tbody>
                                <tr>
                                    <td>No.</td>
                                    <td>Item Must Be Certified</td>
                                    <td>Qualification Requirement</td>
                                    <td>Judgment</td>
                                    <td>Remark</td>
                                    <td>Checked</td>
                                </tr>
                                <tr>
                                    <td style="background-color: yellow"><b>1.</b></td>
                                    <td colspan="5" style="background-color: yellow"><b>APD</b></td>
                                </tr>
                                <tr>
                                    <td>1.1.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPD1">Pakaian seragam Driver & Co-driver</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPDQualification1">Seragam atas nama perusahaan</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAPD1" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAPDRemark1" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedAPD1" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>1.2.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPD2">Sepatu Safety Driver & Co-driver</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPDQualification2">Kondisi layak, digunakan dengan baik & benar</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAPD2" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAPDRemark2" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedAPD2" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>1.3.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPD3">Rompi Safety Driver & Co-driver</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPDQualification3">Kondisi layak, digunakan dengan baik & benar</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAPD3" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAPDRemark3" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedAPD3" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>1.4.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPD4">Helmet Safety Driver & Co-driver</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPDQualification4">Kondisi layak (tidak pecah), bertali, digunakan dengan baik & benar</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAPD4" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAPDRemark4" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedAPD4" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>1.5.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPD5">Sarung Tangan</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPDQualification5">Memakai / membawa sarung tangan dengan kondisi layak (tidak sobek)</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAPD5" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAPDRemark5" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedAPD5" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>1.6.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPD6">Badge Forklift</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAPDQualification6">Memakai badge forklift sesuai assessment Dojo VPLD</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAPD6" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAPDRemark6" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedAPD6" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td style="background-color: yellow"><b>2.</b></td>
                                    <td colspan="5" style="background-color: yellow"><b>Administrasi Kendaraan</b></td>
                                </tr>
                                <tr>
                                    <td>2.1.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan1">STNK Kendaraan</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification1">Masih berlaku, usia ( maksimal 10th TC, 8th LP ) & dokumen asli</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan1" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan1" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM1" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.2.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan2">Keur kendaraan dan Tanda Lulus Uji Emisi</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification2">Masih berlaku & dokumen asli (TC head & Chasis)</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAdmKendaraan2" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan2" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM2" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.3.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan3">SIM Driver (TC SIM B2 Umum, LP SIM B1)</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification3">Masih berlaku & dokumen asli</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan3" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan3" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM3" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.4.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan4">KTP Driver & Co-Driver</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification4">Dokumen asli</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan4" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan4" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM4" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.5.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan5">ID Card Driver & Co-driver</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification5">Dokumen asli & sesuai perusahaan</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan5" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan5" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM5" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.6.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan6">Handphone</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification6">Membawa & aktif datanya</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan6" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan6" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM6" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.7.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan7">Status Kendaraan</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification7">Kendaraan terdaftar di TMMIN</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan7" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan7" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM7" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.8.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan8">SIO Forklift</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification8">Masih berlaku & dokumen asli</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan8" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan8" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM8" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.9.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan9">Basket Dokumen</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification9">Membawa & memfungsikan basket dengan baik</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan9" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan9" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM9" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>2.10.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmKendaraan10">Handy Talkie</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAdmQualification10">Membawa, berfungsi dengan baik (Pastikan Tidak Lowbat)</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlADMKendaraan10" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAdmKendaraan10" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedADM10" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td style="background-color: yellow"><b>3.</b></td>
                                    <td colspan="5" style="background-color: yellow"><b>Perlengkapan Alat Keamanan</b></td>
                                </tr>
                                <tr>
                                    <td>3.1.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAlatKeamanan1">Pengganjal Roda min 2 pcs</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKeamananQualification1">Ada pegangan, tali pengait, tidak rapuh & digunakan dengan benar</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAlatKeamanan1" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAlatKeamanan1" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKeamanan1" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>3.2.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAlatKeamanan2">Lampu Senter</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKeamananQualification2">Ada & Berfungsi dengan baik ( menyala )</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAlatKeamanan2" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAlatKeamanan2" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKeamanan2" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>3.3.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAlatKeamanan3">Alat Pemadam Kebakaran ( min 1 kg )</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKeamananQualification3">Indikator jarum diwarna hijau & tidak expired</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAlatKeamanan3" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAlatKeamanan3" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKeamanan3" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>3.4.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAlatKeamanan4">Kotak P3K</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKeamananQualification4">Ada & tidak expired</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAlatKeamanan4" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAlatKeamanan4" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKeamanan4" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>3.5.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAlatKeamanan5">Segitiga Pengaman min 40 cm</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKeamananQualification5">Ada & berfungsi dengan baik</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAlatKeamanan5" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAlatKeamanan5" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKeamanan5" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>3.6.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblAlatKeamanan6">Tool Set Kendaraan</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKeamananQualification6">Dongkrak,konci roda,tuas pengungkit dan berfungsi dengan baik</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlAlatKeamanan6" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAlatKeamanan6" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKeamanan6" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td style="background-color: yellow"><b>4.</b></td>
                                    <td colspan="5" style="background-color: yellow"><b>Kondisi Truck</b></td>
                                </tr>
                                <tr>
                                    <td>4.1.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk1">Terpasang GPS</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification1">GPS aktif cek by web</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk1" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk1" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk1" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.2.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk2">Body truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification2"></asp:Label>Head truck tidak keropos ( Pintu, base, pijakan & atap )</td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk2" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk2" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk2" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.3.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk3">Ban depan head truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification3">Ban original dan layak pakai ketebalan min 3mm</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk3" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk3" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk3" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.4.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk4">Ban belakang head truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification4">Ban original / vulkanisir dan layak pakai ketebalan min 3 mm</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk4" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk4" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk4" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.5.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk5">Ban chasis</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification5">Ban original / vulkanisir dan layak pakai ketebalan min 3 mm</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk5" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk5" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk5" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.6.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk6">Ban serep ( LP 1 unit & TC 2 unit )</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification6">Ban original / vulkanisir dan layak pakai ketebalan min 3 mm</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk6" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk6" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk6" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.7.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk7">Lampu Luar Truck ( Cabin & Chasis )</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification7">Semua lampu menyala dan cover lampu tidak retak atau pecah</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk7" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk7" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk7" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.8.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk8">Kaca Spion Truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification8">Kondisi baik tidak ada retak atau pecah</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk8" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk8" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk8" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.9.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk9">Botol Penampung Oli</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification9">Terpasang dengan baik dan tidak bocor</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk9" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk9" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk9" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.10.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk10">Wiper Truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification10">Bergerak, karet wiper dalam kondisi baik dan kaluar air</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk10" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk10" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk10" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.11.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk11">Klacson Truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification11">Berbunyi dan tidak ada modifikasi suara</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk11" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk11" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk11" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.12.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk12">Safety belt</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification12">Pengunci safety belt berfungsi dengan baik</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk12" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk12" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk12" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.13.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk13">5R Cabin</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification13">Kondisi bersih dan barang sesuai dengan tempatnya</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisitruk13" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk13" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk13" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.14.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk14">Rem kaki & tangan</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification14">Rem berfungsi dengan baik ( indikator tekanan angin normal )</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk14" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk14" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk14" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.15.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk15">Penutup trailer / Perisai ( Head dan Chasis )</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification15">Kondisi tidak keropos dan berkarat</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk15" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk15" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk15" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.16.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk16">Kabel kelistrikan ( penghubung chasis & head )</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification16">Terpasang dengan baik dan tidak ada kabel yang terkelupas</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk16" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk16" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk16" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.17.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk17">Selang rem terhubung dengan baik</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification17">Terpasang dengan baik dan tidak ada bocor</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk17" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk17" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk17" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.18.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk18">Chasis</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification18">Chasis tidak keropos dan berkarat</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk18" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk18" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk18" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.19.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk19">Pengunci Kontainer</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification19">Berfungsi dengan baik dan tidak patah</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk19" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk19" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk19" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.20.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk20">Marking Ban Head truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification20">Ada marking speed warna putih di bagian kanan dan kiri</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk20" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk20" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk20" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.21.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk21">Wing Box Truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification21">Tidak bocor,  wing tidak patah, tali / hidrolik berfungsi dengan baik</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk21" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk21" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk21" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.22.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk22">Sensor Wing Box Truck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification22">Alarm berbunyi atau E/G Off</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk22" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk22" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk22" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.23.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk23">Lampu Wing BoxTruck</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification23">Menyala dan menerangi area wing box</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk23" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk23" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk23" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.24.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk24">Tali Pengikat / Tracker Belt</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification24">Membawa atau memasang dan kondisi berfungsi dengan baik</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk24" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk24" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk24" name="my-checkbox">
                                    </td>
                                </tr>
                                <tr>
                                    <td>4.25.</td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiTruk25">Penunjuk Waktu</asp:Label></td>
                                    <td>
                                        <asp:Label runat="server" ID="lblKondisiQualification25">Tersedia dan berfungsi dengan baik</asp:Label></td>
                                    <td class="text-center">
                                        <asp:DropDownList runat="server" ID="ddlKondisiTruk25" CssClass="form-control select2" Style="width: 100%;">
                                            <asp:ListItem Selected="True" Value="Layak">Layak</asp:ListItem>
                                            <asp:ListItem Value="Siaga">Siaga</asp:ListItem>
                                            <asp:ListItem Value="Tidak Layak">Tidak Layak</asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtKondisiTruk25" runat="server" CssClass="form-control"></asp:TextBox>
                                    </td>
                                    <td class="text-center">
                                        <input type="checkbox" runat="server" id="chbCheckedKondisiTruk25" name="my-checkbox">
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                        <br />
                        <%-- <br />
                        <asp:Repeater runat="server" ID="rptData" OnItemCommand="rptData_ItemCommand" OnItemDataBound="rptData_ItemDataBound">
                            <HeaderTemplate>
                                <table id="datatable" class="table table-striped table-bordered">
                                    <thead>
                                        <tr>
                                            <th>No</th>
                                            <th>Item</th>
                                            <th>Condition</th>
                                            <th>is OK</th>
                                            <th>Remarks</th>
                                            <th class="text-center">Action</th>
                                        </tr>
                                    </thead>

                                    <tbody>
                            </HeaderTemplate>

                            <ItemTemplate>
                                <tr>
                                    <asp:HiddenField ID="hdnItem" runat="server" Value='<%# Eval("Fk_Item") %>' />
                                    <asp:HiddenField ID="hdnisOk" runat="server" Value='<%# Eval("isOK") %>' />
                                    <td><%# Eval("No") %></td>
                                    <td>
                                        <asp:DropDownList ID="ddlItem" CssClass="form-control select2" runat="server" Style="width: 100%;"></asp:DropDownList></td>
                                    <td>
                                        <asp:TextBox ID="txtCondition" runat="server" CssClass="form-control" MaxLength="100" Text='<%# Eval("Condition") %>'></asp:TextBox></td>
                                    <td>&nbsp&nbsp&nbsp &nbsp&nbsp&nbsp&nbsp
                                            <asp:CheckBox ID="chkisOK" runat="server" class="form-check-input" /></td>
                                    <td>
                                        <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" MaxLength="100" Text='<%# Eval("Remarks") %>'></asp:TextBox></td>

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
                        <br />--%>
                        <asp:Button runat="server" ID="btnSave" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
                        <a href="vehiclechecker_view" class="btn btn-secondary">Back</a>
                    </div>
                </div>
            </div>
        </section>
    </div>
</asp:Content>
