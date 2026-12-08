Imports clsTPM
Imports System.IO
Public Class vehiclechecker_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cVehicleChecker As New TrVehicleChecker
    Dim idDecrypted As String

    Function colorTr(ByRef value As String, ByRef result As String) As String
        If value = "Layak" Then
            result = "Green"
        ElseIf value = "Siaga" Then
            result = "Yellow"
        ElseIf value = "Tidak Layak" Then
            result = "Red"
        Else
            result = "White"
        End If
    End Function
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/access_denied")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            pnlWarning.Visible = False
            pnlAlert.Visible = False
            If Not String.IsNullOrEmpty(Session("WarningInfo")) Then
                pnlWarning.Visible = True
                lblWarning.Text = Session("WarningInfo").ToString()

                Session("WarningInfo") = ""
            End If
            If Not String.IsNullOrEmpty(Session("AlertInfo")) Then
                pnlAlert.Visible = True
                lblAlert.Text = Session("AlertInfo").ToString()

                Session("AlertInfo") = ""
            End If
            If Not Page.IsPostBack Then
                LoadDriver()
                LoadVehicle()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cVehicleChecker.Pk = CInt(idDecrypted)
                If cVehicleChecker.RetrieveVehicleChecker(strErrorMessage) Then
                    lblCheckerCode.Text = cVehicleChecker.Code
                    txtCheckerDate.Text = cVehicleChecker.DateVehicleChecker.ToString("dd MMMM yyyy")
                    ddlVehicle.SelectedValue = cVehicleChecker.FkVehicle
                    ddlDriver.SelectedValue = cVehicleChecker.FkDriver
                    txtDescription.Text = cVehicleChecker.Description
                    ddlGarage.SelectedValue = cVehicleChecker.Garasi

                    Dim dsDataDetail As New DataSet
                    If cVehicleChecker.RetrieveVehicleCheckerDetail(dsDataDetail, strErrorMessage) Then
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        Dim result As String = ""
                        If dtDetail.Rows.Count > 0 Then
                            For Each rows As DataRow In dtDetail.Rows
                                If rows(3).ToString = "1.1" Then
                                    lblAPD1.Text = rows(4).ToString
                                    lblAPDQualification1.Text = rows(5).ToString
                                    ddlAPD1.SelectedValue = rows(6).ToString
                                    txtAPDRemark1.Text = rows(7).ToString
                                    colorTr(rows(6).ToString, result)
                                    trColorAPD.BgColor = result
                                    tdAPDRemark.BgColor = result
                                    tdCheckedAPD.BgColor = result
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD1.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.2" Then
                                    lblAPD2.Text = rows(4).ToString
                                    lblAPDQualification2.Text = rows(5).ToString
                                    ddlAPD2.SelectedValue = rows(6).ToString
                                    colorTr(rows(6).ToString, result)
                                    trColorAPD2.BgColor = result
                                    tdAPDRemark2.BgColor = result
                                    tdCheckedAPD2.BgColor = result
                                    tdAPDRemark2.BgColor = result
                                    txtAPDRemark2.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD2.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.3" Then
                                    lblAPD3.Text = rows(4).ToString
                                    lblAPDQualification3.Text = rows(5).ToString
                                    ddlAPD3.SelectedValue = rows(6).ToString
                                    colorTr(rows(6).ToString, result)
                                    trColorAPD3.BgColor = result
                                    tdCheckedAPD3.BgColor = result
                                    tdAPDRemark3.BgColor = result
                                    txtAPDRemark3.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD3.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.4" Then
                                    lblAPD4.Text = rows(4).ToString
                                    lblAPDQualification4.Text = rows(5).ToString
                                    ddlAPD4.SelectedValue = rows(6).ToString
                                    colorTr(rows(6).ToString, result)
                                    trColorAPD4.BgColor = result
                                    tdCheckedAPD4.BgColor = result
                                    tdAPDRemark4.BgColor = result
                                    tdCheckedAPD4.BgColor = result
                                    tdAPDRemark4.BgColor = result
                                    txtAPDRemark4.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD4.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.5" Then
                                    lblAPD5.Text = rows(4).ToString
                                    lblAPDQualification5.Text = rows(5).ToString
                                    ddlAPD5.SelectedValue = rows(6).ToString
                                    txtAPDRemark5.Text = rows(7).ToString
                                    colorTr(rows(6).ToString, result)
                                    trColorAPD5.BgColor = result
                                    tdCheckedAPD5.BgColor = result
                                    tdAPDRemark5.BgColor = result
                                    tdCheckedAPD5.BgColor = result
                                    tdAPDRemark5.BgColor = result
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD5.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.6" Then
                                    lblAPD6.Text = rows(4).ToString
                                    lblAPDQualification6.Text = rows(5).ToString
                                    ddlAPD6.SelectedValue = rows(6).ToString
                                    txtAPDRemark6.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD6.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trColorAPD6.BgColor = result
                                    tdCheckedAPD6.BgColor = result
                                    tdAPDRemark6.BgColor = result
                                    tdCheckedAPD6.BgColor = result
                                    tdAPDRemark6.BgColor = result
                                End If
                                If rows(3).ToString = "2.1" Then
                                    lblAdmKendaraan1.Text = rows(4).ToString
                                    lblAdmQualification1.Text = rows(5).ToString
                                    ddlADMKendaraan1.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan1.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM1.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan.BgColor = result
                                    tdAdmKendaraan1.BgColor = result
                                    tdCheckedADM1.BgColor = result
                                End If
                                If rows(3).ToString = "2.2" Then
                                    lblAdmKendaraan2.Text = rows(4).ToString
                                    lblAdmQualification2.Text = rows(5).ToString
                                    ddlAdmKendaraan2.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan2.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM2.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan2.BgColor = result
                                    tdAdmKendaraan2.BgColor = result
                                    tdCheckedADM2.BgColor = result
                                End If
                                If rows(3).ToString = "2.3" Then
                                    lblAdmKendaraan3.Text = rows(4).ToString
                                    lblAdmQualification3.Text = rows(5).ToString
                                    ddlADMKendaraan3.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan3.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM3.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan3.BgColor = result
                                    tdAdmKendaraan3.BgColor = result
                                    tdCheckedADM3.BgColor = result
                                End If
                                If rows(3).ToString = "2.4" Then
                                    lblAdmKendaraan4.Text = rows(4).ToString
                                    lblAdmQualification4.Text = rows(5).ToString
                                    ddlADMKendaraan4.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan4.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM4.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan4.BgColor = result
                                    tdAdmKendaraan4.BgColor = result
                                    tdCheckedADM4.BgColor = result
                                End If
                                If rows(3).ToString = "2.5" Then
                                    lblAdmKendaraan5.Text = rows(4).ToString
                                    lblAdmQualification5.Text = rows(5).ToString
                                    ddlADMKendaraan5.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan5.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM5.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan5.BgColor = result
                                    tdAdmKendaraan5.BgColor = result
                                    tdCheckedADM5.BgColor = result
                                End If
                                If rows(3).ToString = "2.6" Then
                                    lblAdmKendaraan6.Text = rows(4).ToString
                                    lblAdmQualification6.Text = rows(5).ToString
                                    ddlADMKendaraan6.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan6.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM6.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan6.BgColor = result
                                    tdAdmKendaraan6.BgColor = result
                                    tdCheckedADM6.BgColor = result
                                End If
                                If rows(3).ToString = "2.7" Then
                                    lblAdmKendaraan7.Text = rows(4).ToString
                                    lblAdmQualification7.Text = rows(5).ToString
                                    ddlADMKendaraan7.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan7.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM7.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan7.BgColor = result
                                    tdAdmKendaraan7.BgColor = result
                                    tdCheckedADM7.BgColor = result
                                End If
                                If rows(3).ToString = "2.8" Then
                                    lblAdmKendaraan8.Text = rows(4).ToString
                                    lblAdmQualification8.Text = rows(5).ToString
                                    ddlADMKendaraan8.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan8.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM8.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan8.BgColor = result
                                    tdAdmKendaraan8.BgColor = result
                                    tdCheckedADM8.BgColor = result
                                End If
                                If rows(3).ToString = "2.9" Then
                                    lblAdmKendaraan9.Text = rows(4).ToString
                                    lblAdmQualification9.Text = rows(5).ToString
                                    ddlADMKendaraan9.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan9.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM9.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan9.BgColor = result
                                    tdAdmKendaraan9.BgColor = result
                                    tdCheckedADM9.BgColor = result
                                End If
                                If rows(3).ToString = "2.10" Then
                                    lblAdmKendaraan10.Text = rows(4).ToString
                                    lblAdmQualification10.Text = rows(5).ToString
                                    ddlADMKendaraan10.SelectedValue = rows(6).ToString
                                    txtAdmKendaraan10.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM10.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAdmKendaraan10.BgColor = result
                                    tdAdmKendaraan10.BgColor = result
                                    tdCheckedADM10.BgColor = result
                                End If
                                If rows(3).ToString = "3.1" Then
                                    lblAlatKeamanan1.Text = rows(4).ToString
                                    lblKeamananQualification1.Text = rows(5).ToString
                                    ddlAlatKeamanan1.SelectedValue = rows(6).ToString
                                    txtAlatKeamanan1.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan1.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAlatKeamanan.BgColor = result
                                    tdAlatKeamanan1.BgColor = result
                                    tdCheckedKeamanan1.BgColor = result
                                End If
                                If rows(3).ToString = "3.2" Then
                                    lblAlatKeamanan2.Text = rows(4).ToString
                                    lblKeamananQualification2.Text = rows(5).ToString
                                    ddlAlatKeamanan2.SelectedValue = rows(6).ToString
                                    txtAlatKeamanan2.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan2.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAlatKeamanan2.BgColor = result
                                    tdAlatKeamanan2.BgColor = result
                                    tdCheckedKeamanan2.BgColor = result
                                End If
                                If rows(3).ToString = "3.3" Then
                                    lblAlatKeamanan3.Text = rows(4).ToString
                                    lblKeamananQualification3.Text = rows(5).ToString
                                    ddlAlatKeamanan3.SelectedValue = rows(6).ToString
                                    txtAlatKeamanan3.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan3.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAlatKeamanan3.BgColor = result
                                    tdAlatKeamanan3.BgColor = result
                                    tdCheckedKeamanan3.BgColor = result
                                End If
                                If rows(3).ToString = "3.4" Then
                                    lblAlatKeamanan4.Text = rows(4).ToString
                                    lblKeamananQualification4.Text = rows(5).ToString
                                    ddlAlatKeamanan4.SelectedValue = rows(6).ToString
                                    txtAlatKeamanan4.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan4.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAlatKeamanan4.BgColor = result
                                    tdAlatKeamanan4.BgColor = result
                                    tdCheckedKeamanan4.BgColor = result
                                End If
                                If rows(3).ToString = "3.5" Then
                                    lblAlatKeamanan5.Text = rows(4).ToString
                                    lblKeamananQualification5.Text = rows(5).ToString
                                    ddlAlatKeamanan5.SelectedValue = rows(6).ToString
                                    txtAlatKeamanan5.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan5.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAlatKeamanan5.BgColor = result
                                    tdAlatKeamanan5.BgColor = result
                                    tdCheckedKeamanan5.BgColor = result
                                End If
                                If rows(3).ToString = "3.6" Then
                                    lblAlatKeamanan6.Text = rows(4).ToString
                                    lblKeamananQualification6.Text = rows(5).ToString
                                    ddlAlatKeamanan6.SelectedValue = rows(6).ToString
                                    txtAlatKeamanan6.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan6.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trAlatKeamanan6.BgColor = result
                                    tdAlatKeamanan6.BgColor = result
                                    tdCheckedKeamanan6.BgColor = result
                                End If
                                If rows(3).ToString = "4.1" Then
                                    lblKondisiTruk1.Text = rows(4).ToString
                                    lblKondisiQualification1.Text = rows(5).ToString
                                    ddlKondisiTruk1.SelectedValue = rows(6).ToString
                                    txtKondisiTruk1.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk1.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk.BgColor = result
                                    tdKondisiTruk1.BgColor = result
                                    tdCheckedKondisiTruk1.BgColor = result
                                End If
                                If rows(3).ToString = "4.2" Then
                                    lblKondisiTruk2.Text = rows(4).ToString
                                    lblKondisiQualification2.Text = rows(5).ToString
                                    ddlKondisiTruk2.SelectedValue = rows(6).ToString
                                    txtKondisiTruk2.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk2.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk2.BgColor = result
                                    tdKondisiTruk2.BgColor = result
                                    tdCheckedKondisiTruk2.BgColor = result
                                End If
                                If rows(3).ToString = "4.3" Then
                                    lblKondisiTruk3.Text = rows(4).ToString
                                    lblKondisiQualification3.Text = rows(5).ToString
                                    ddlKondisiTruk3.SelectedValue = rows(6).ToString
                                    txtKondisiTruk3.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk3.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk3.BgColor = result
                                    tdKondisiTruk3.BgColor = result
                                    tdCheckedKondisiTruk3.BgColor = result
                                End If
                                If rows(3).ToString = "4.4" Then
                                    lblKondisiTruk4.Text = rows(4).ToString
                                    lblKondisiQualification4.Text = rows(5).ToString
                                    ddlKondisiTruk4.SelectedValue = rows(6).ToString
                                    txtKondisiTruk4.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk4.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk4.BgColor = result
                                    tdKondisiTruk4.BgColor = result
                                    tdCheckedKondisiTruk4.BgColor = result
                                End If
                                If rows(3).ToString = "4.5" Then
                                    lblKondisiTruk5.Text = rows(4).ToString
                                    lblKondisiQualification5.Text = rows(5).ToString
                                    ddlKondisiTruk5.SelectedValue = rows(6).ToString
                                    txtKondisiTruk5.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk5.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk5.BgColor = result
                                    tdKondisiTruk5.BgColor = result
                                    tdCheckedKondisiTruk5.BgColor = result
                                End If
                                If rows(3).ToString = "4.6" Then
                                    lblKondisiTruk6.Text = rows(4).ToString
                                    lblKondisiQualification6.Text = rows(5).ToString
                                    ddlKondisiTruk6.SelectedValue = rows(6).ToString
                                    txtKondisiTruk6.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk6.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk6.BgColor = result
                                    tdKondisiTruk6.BgColor = result
                                    tdCheckedKondisiTruk6.BgColor = result
                                End If
                                If rows(3).ToString = "4.7" Then
                                    lblKondisiTruk7.Text = rows(4).ToString
                                    lblKondisiQualification7.Text = rows(5).ToString
                                    ddlKondisiTruk7.SelectedValue = rows(6).ToString
                                    txtKondisiTruk7.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk7.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk7.BgColor = result
                                    tdKondisiTruk7.BgColor = result
                                    tdCheckedKondisiTruk7.BgColor = result
                                End If
                                If rows(3).ToString = "4.8" Then
                                    lblKondisiTruk8.Text = rows(4).ToString
                                    lblKondisiQualification8.Text = rows(5).ToString
                                    ddlKondisiTruk8.SelectedValue = rows(6).ToString
                                    txtKondisiTruk8.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk8.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk8.BgColor = result
                                    tdKondisiTruk8.BgColor = result
                                    tdCheckedKondisiTruk8.BgColor = result
                                End If
                                If rows(3).ToString = "4.9" Then
                                    lblKondisiTruk9.Text = rows(4).ToString
                                    lblKondisiQualification9.Text = rows(5).ToString
                                    ddlKondisiTruk9.SelectedValue = rows(6).ToString
                                    txtKondisiTruk9.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk9.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk9.BgColor = result
                                    tdKondisiTruk9.BgColor = result
                                    tdCheckedKondisiTruk9.BgColor = result
                                End If
                                If rows(3).ToString = "4.10" Then
                                    lblKondisiTruk10.Text = rows(4).ToString
                                    lblKondisiQualification10.Text = rows(5).ToString
                                    ddlKondisiTruk10.SelectedValue = rows(6).ToString
                                    txtKondisiTruk10.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk10.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk10.BgColor = result
                                    tdKondisiTruk10.BgColor = result
                                    tdCheckedKondisiTruk10.BgColor = result
                                End If
                                If rows(3).ToString = "4.11" Then
                                    lblKondisiTruk11.Text = rows(4).ToString
                                    lblKondisiQualification11.Text = rows(5).ToString
                                    ddlKondisiTruk11.SelectedValue = rows(6).ToString
                                    txtKondisiTruk11.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk11.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk11.BgColor = result
                                    tdKondisiTruk11.BgColor = result
                                    tdCheckedKondisiTruk11.BgColor = result
                                End If
                                If rows(3).ToString = "4.12" Then
                                    lblKondisiTruk12.Text = rows(4).ToString
                                    lblKondisiQualification12.Text = rows(5).ToString
                                    ddlKondisiTruk12.SelectedValue = rows(6).ToString
                                    txtKondisiTruk12.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk12.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk12.BgColor = result
                                    tdKondisiTruk12.BgColor = result
                                    tdCheckedKondisiTruk12.BgColor = result
                                End If
                                If rows(3).ToString = "4.13" Then
                                    lblKondisiTruk13.Text = rows(4).ToString
                                    lblKondisiQualification13.Text = rows(5).ToString
                                    ddlKondisitruk13.SelectedValue = rows(6).ToString
                                    txtKondisiTruk13.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk13.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk13.BgColor = result
                                    tdKondisiTruk13.BgColor = result
                                    tdCheckedKondisiTruk13.BgColor = result
                                End If
                                If rows(3).ToString = "4.14" Then
                                    lblKondisiTruk14.Text = rows(4).ToString
                                    lblKondisiQualification14.Text = rows(5).ToString
                                    ddlKondisiTruk14.SelectedValue = rows(6).ToString
                                    txtKondisiTruk14.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk14.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk14.BgColor = result
                                    tdKondisiTruk14.BgColor = result
                                    tdCheckedKondisiTruk14.BgColor = result
                                End If
                                If rows(3).ToString = "4.15" Then
                                    lblKondisiTruk15.Text = rows(4).ToString
                                    lblKondisiQualification15.Text = rows(5).ToString
                                    ddlKondisiTruk15.SelectedValue = rows(6).ToString
                                    txtKondisiTruk15.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk15.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk15.BgColor = result
                                    tdKondisiTruk15.BgColor = result
                                    tdCheckedKondisiTruk15.BgColor = result
                                End If
                                If rows(3).ToString = "4.16" Then
                                    lblKondisiTruk16.Text = rows(4).ToString
                                    lblKondisiQualification16.Text = rows(5).ToString
                                    ddlKondisiTruk16.SelectedValue = rows(6).ToString
                                    txtKondisiTruk16.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk16.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk16.BgColor = result
                                    tdKondisiTruk16.BgColor = result
                                    tdCheckedKondisiTruk16.BgColor = result
                                End If
                                If rows(3).ToString = "4.17" Then
                                    lblKondisiTruk17.Text = rows(4).ToString
                                    lblKondisiQualification17.Text = rows(5).ToString
                                    ddlKondisiTruk17.SelectedValue = rows(6).ToString
                                    txtKondisiTruk17.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk17.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk17.BgColor = result
                                    tdKondisiTruk17.BgColor = result
                                    tdCheckedKondisiTruk17.BgColor = result
                                End If
                                If rows(3).ToString = "4.18" Then
                                    lblKondisiTruk18.Text = rows(4).ToString
                                    lblKondisiQualification18.Text = rows(5).ToString
                                    ddlKondisiTruk18.SelectedValue = rows(6).ToString
                                    txtKondisiTruk18.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk18.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk18.BgColor = result
                                    tdKondisiTruk18.BgColor = result
                                    tdCheckedKondisiTruk18.BgColor = result
                                End If
                                If rows(3).ToString = "4.19" Then
                                    lblKondisiTruk19.Text = rows(4).ToString
                                    lblKondisiQualification19.Text = rows(5).ToString
                                    ddlKondisiTruk19.SelectedValue = rows(6).ToString
                                    txtKondisiTruk19.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk19.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk19.BgColor = result
                                    tdKondisiTruk19.BgColor = result
                                    tdCheckedKondisiTruk19.BgColor = result
                                End If
                                If rows(3).ToString = "4.20" Then
                                    lblKondisiTruk20.Text = rows(4).ToString
                                    lblKondisiQualification20.Text = rows(5).ToString
                                    ddlKondisiTruk20.SelectedValue = rows(6).ToString
                                    txtKondisiTruk20.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk20.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk20.BgColor = result
                                    tdKondisiTruk20.BgColor = result
                                    tdCheckedKondisiTruk20.BgColor = result
                                End If
                                If rows(3).ToString = "4.21" Then
                                    lblKondisiTruk21.Text = rows(4).ToString
                                    lblKondisiQualification21.Text = rows(5).ToString
                                    ddlKondisiTruk21.SelectedValue = rows(6).ToString
                                    txtKondisiTruk21.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk21.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk21.BgColor = result
                                    tdKondisiTruk21.BgColor = result
                                    tdCheckedKondisiTruk21.BgColor = result
                                End If
                                If rows(3).ToString = "4.22" Then
                                    lblKondisiTruk22.Text = rows(4).ToString
                                    lblKondisiQualification22.Text = rows(5).ToString
                                    ddlKondisiTruk22.SelectedValue = rows(6).ToString
                                    txtKondisiTruk22.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk22.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk22.BgColor = result
                                    tdKondisiTruk22.BgColor = result
                                    tdCheckedKondisiTruk22.BgColor = result
                                End If
                                If rows(3).ToString = "4.23" Then
                                    lblKondisiTruk23.Text = rows(4).ToString
                                    lblKondisiQualification23.Text = rows(5).ToString
                                    ddlKondisiTruk23.SelectedValue = rows(6).ToString
                                    txtKondisiTruk23.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk23.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk23.BgColor = result
                                    tdKondisiTruk23.BgColor = result
                                    tdCheckedKondisiTruk23.BgColor = result
                                End If
                                If rows(3).ToString = "4.24" Then
                                    lblKondisiTruk24.Text = rows(4).ToString
                                    lblKondisiQualification24.Text = rows(5).ToString
                                    ddlKondisiTruk24.SelectedValue = rows(6).ToString
                                    txtKondisiTruk24.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk24.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk24.BgColor = result
                                    tdKondisiTruk24.BgColor = result
                                    tdCheckedKondisiTruk24.BgColor = result
                                End If
                                If rows(3).ToString = "4.25" Then
                                    lblKondisiTruk25.Text = rows(4).ToString
                                    lblKondisiQualification25.Text = rows(5).ToString
                                    ddlKondisiTruk25.SelectedValue = rows(6).ToString
                                    txtKondisiTruk25.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk25.Checked = True
                                    End If
                                    colorTr(rows(6).ToString, result)
                                    trKondisiTruk25.BgColor = result
                                    tdKondisiTruk25.BgColor = result
                                    tdCheckedKondisiTruk25.BgColor = result
                                End If
                            Next
                        End If

                    End If
                End If

                Dim cAuditTrail As New SysAuditTrail
                cAuditTrail.PICBy = Session("Username")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadVehicle()
        Try
            Dim dsData As New DataSet
            Dim cMsVehicle As New MsVehicle
            If cMsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlVehicle.DataSource = dvData
                ddlVehicle.DataValueField = "Pk_Vehicle"
                ddlVehicle.DataTextField = "Code_Vehicle"
                ddlVehicle.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVehicle.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDriver()
        Try
            Dim dsData As New DataSet
            Dim cMsDriver As New MsDriver
            If cMsDriver.RetrieveDriver(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlDriver.DataSource = dvData
                ddlDriver.DataValueField = "Pk_Driver"
                ddlDriver.DataTextField = "Name_Employee"
                ddlDriver.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDriver.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Private Function GetValueTable(ByVal dt As DataTable, ByRef strErrorMessage As String) As Boolean
        Try
            Dim row As DataRow

            '1. Alat Pelindung Diri ( APD ) 
            row = dt.NewRow
            row(0) = "1.1"
            row(1) = lblAPD1.Text
            row(2) = lblAPDQualification1.Text
            row(3) = ddlAPD1.SelectedValue
            row(4) = txtAPDRemark1.Text
            If chbCheckedAPD1.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.2"
            row(1) = lblAPD2.Text
            row(2) = lblAPDQualification2.Text
            row(3) = ddlAPD2.SelectedValue
            row(4) = txtAPDRemark2.Text
            If chbCheckedAPD2.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.3"
            row(1) = lblAPD3.Text
            row(2) = lblAPDQualification3.Text
            row(3) = ddlAPD2.SelectedValue
            row(4) = txtAPDRemark3.Text
            If chbCheckedAPD3.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.4"
            row(1) = lblAPD4.Text
            row(2) = lblAPDQualification4.Text
            row(3) = ddlAPD4.SelectedValue
            row(4) = txtAPDRemark4.Text
            If chbCheckedAPD4.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.5"
            row(1) = lblAPD5.Text
            row(2) = lblAPDQualification5.Text
            row(3) = ddlAPD5.SelectedValue
            row(4) = txtAPDRemark5.Text
            If chbCheckedAPD5.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.6"
            row(1) = lblAPD6.Text
            row(2) = lblAPDQualification6.Text
            row(3) = ddlAPD6.SelectedValue
            row(4) = txtAPDRemark6.Text
            If chbCheckedAPD6.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)

            '2. Administrasi Kendaraan
            row = dt.NewRow
            row(0) = "2.1"
            row(1) = lblAdmKendaraan1.Text
            row(2) = lblAdmQualification1.Text
            row(3) = ddlADMKendaraan1.SelectedValue
            row(4) = txtAdmKendaraan1.Text
            If chbCheckedADM1.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.2"
            row(1) = lblAdmKendaraan2.Text
            row(2) = lblAdmQualification2.Text
            row(3) = ddlAdmKendaraan2.SelectedValue
            row(4) = txtAdmKendaraan2.Text
            If chbCheckedADM2.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.3"
            row(1) = lblAdmKendaraan3.Text
            row(2) = lblAdmQualification3.Text
            row(3) = ddlADMKendaraan3.SelectedValue
            row(4) = txtAdmKendaraan3.Text
            If chbCheckedADM3.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.4"
            row(1) = lblAdmKendaraan4.Text
            row(2) = lblAdmQualification4.Text
            row(3) = ddlADMKendaraan4.SelectedValue
            row(4) = txtAdmKendaraan4.Text
            If chbCheckedADM4.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.5"
            row(1) = lblAdmKendaraan5.Text
            row(2) = lblAdmQualification5.Text
            row(3) = ddlADMKendaraan5.SelectedValue
            row(4) = txtAdmKendaraan5.Text
            If chbCheckedADM5.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.6"
            row(1) = lblAdmKendaraan6.Text
            row(2) = lblAdmQualification6.Text
            row(3) = ddlADMKendaraan6.SelectedValue
            row(4) = txtAdmKendaraan6.Text
            If chbCheckedADM6.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.7"
            row(1) = lblAdmKendaraan7.Text
            row(2) = lblAdmQualification7.Text
            row(3) = ddlADMKendaraan7.SelectedValue
            row(4) = txtAdmKendaraan7.Text
            If chbCheckedADM7.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.8"
            row(1) = lblAdmKendaraan8.Text
            row(2) = lblAdmQualification8.Text
            row(3) = ddlADMKendaraan8.SelectedValue
            row(4) = txtAdmKendaraan8.Text
            If chbCheckedADM8.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.9"
            row(1) = lblAdmKendaraan9.Text
            row(2) = lblAdmQualification9.Text
            row(3) = ddlADMKendaraan9.SelectedValue
            row(4) = txtAdmKendaraan9.Text
            If chbCheckedADM9.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '-- 
            row = dt.NewRow
            row(0) = "2.10"
            row(1) = lblAdmKendaraan10.Text
            row(2) = lblAdmQualification10.Text
            row(3) = ddlADMKendaraan10.SelectedValue
            row(4) = txtAdmKendaraan10.Text
            If chbCheckedADM10.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)

            '3. Perlengkapan Alat Keamanan
            row = dt.NewRow
            row(0) = "3.1"
            row(1) = lblAlatKeamanan1.Text
            row(2) = lblKeamananQualification1.Text
            row(3) = ddlAlatKeamanan1.SelectedValue
            row(4) = txtAlatKeamanan1.Text
            If chbCheckedKeamanan1.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.2"
            row(1) = lblAlatKeamanan2.Text
            row(2) = lblKeamananQualification2.Text
            row(3) = ddlAlatKeamanan2.SelectedValue
            row(4) = txtAlatKeamanan2.Text
            If chbCheckedKeamanan2.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.3"
            row(1) = lblAlatKeamanan3.Text
            row(2) = lblKeamananQualification3.Text
            row(3) = ddlAlatKeamanan3.SelectedValue
            row(4) = txtAlatKeamanan3.Text
            If chbCheckedKeamanan3.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.4"
            row(1) = lblAlatKeamanan4.Text
            row(2) = lblKeamananQualification4.Text
            row(3) = ddlAlatKeamanan4.SelectedValue
            row(4) = txtAlatKeamanan4.Text
            If chbCheckedKeamanan4.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.5"
            row(1) = lblAlatKeamanan5.Text
            row(2) = lblKeamananQualification5.Text
            row(3) = ddlAlatKeamanan5.SelectedValue
            row(4) = txtAlatKeamanan5.Text
            If chbCheckedKeamanan5.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.6"
            row(1) = lblAlatKeamanan6.Text
            row(2) = lblKeamananQualification6.Text
            row(3) = ddlAlatKeamanan6.SelectedValue
            row(4) = txtAlatKeamanan6.Text
            If chbCheckedKeamanan6.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)

            '4. Kondisi Truck
            row = dt.NewRow
            row(0) = "4.1"
            row(1) = lblKondisiTruk1.Text
            row(2) = lblKondisiQualification1.Text
            row(3) = ddlKondisiTruk1.SelectedValue
            row(4) = txtKondisiTruk1.Text
            If chbCheckedKondisiTruk1.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.2"
            row(1) = lblKondisiTruk2.Text
            row(2) = lblKondisiQualification2.Text
            row(3) = ddlKondisiTruk2.SelectedValue
            row(4) = txtKondisiTruk2.Text
            If chbCheckedKondisiTruk2.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.3"
            row(1) = lblKondisiTruk3.Text
            row(2) = lblKondisiQualification3.Text
            row(3) = ddlKondisiTruk3.SelectedValue
            row(4) = txtKondisiTruk3.Text
            If chbCheckedKondisiTruk3.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 13
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.4"
            row(1) = lblKondisiTruk4.Text
            row(2) = lblKondisiQualification4.Text
            row(3) = ddlKondisiTruk4.SelectedValue
            row(4) = txtKondisiTruk4.Text
            If chbCheckedKondisiTruk4.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 14
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.5"
            row(1) = lblKondisiTruk5.Text
            row(2) = lblKondisiQualification5.Text
            row(3) = ddlKondisiTruk5.SelectedValue
            row(4) = txtKondisiTruk5.Text
            If chbCheckedKondisiTruk5.Checked Then
                row(5) = 1
            Else
                row(5) = 1
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 15
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.6"
            row(1) = lblKondisiTruk6.Text
            row(2) = lblKondisiQualification6.Text
            row(3) = ddlKondisiTruk6.SelectedValue
            row(4) = txtKondisiTruk6.Text
            If chbCheckedKondisiTruk6.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 16
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.7"
            row(1) = lblKondisiTruk7.Text
            row(2) = lblKondisiQualification7.Text
            row(3) = ddlKondisiTruk7.SelectedValue
            row(4) = txtKondisiTruk7.Text
            If chbCheckedKondisiTruk7.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.8"
            row(1) = lblKondisiTruk8.Text
            row(2) = lblKondisiQualification8.Text
            row(3) = ddlKondisiTruk8.SelectedValue
            row(4) = txtKondisiTruk8.Text
            If chbCheckedKondisiTruk8.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.9"
            row(1) = lblKondisiTruk9.Text
            row(2) = lblKondisiQualification9.Text
            row(3) = ddlKondisiTruk9.SelectedValue
            row(4) = txtKondisiTruk9.Text
            If chbCheckedKondisiTruk9.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.10"
            row(1) = lblKondisiTruk10.Text
            row(2) = lblKondisiQualification10.Text
            row(3) = ddlKondisiTruk10.SelectedValue
            row(4) = txtKondisiTruk10.Text
            If chbCheckedKondisiTruk10.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.11"
            row(1) = lblKondisiTruk11.Text
            row(2) = lblKondisiQualification11.Text
            row(3) = ddlKondisiTruk11.SelectedValue
            row(4) = txtKondisiTruk11.Text
            If chbCheckedKondisiTruk11.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.12"
            row(1) = lblKondisiTruk12.Text
            row(2) = lblKondisiQualification12.Text
            row(3) = ddlKondisiTruk12.SelectedValue
            row(4) = txtKondisiTruk12.Text
            If chbCheckedKondisiTruk12.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.13"
            row(1) = lblKondisiTruk13.Text
            row(2) = lblKondisiQualification13.Text
            row(3) = ddlKondisitruk13.SelectedValue
            row(4) = txtKondisiTruk13.Text
            If chbCheckedKondisiTruk13.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.14"
            row(1) = lblKondisiTruk14.Text
            row(2) = lblKondisiQualification14.Text
            row(3) = ddlKondisiTruk14.SelectedValue
            row(4) = txtKondisiTruk14.Text
            If chbCheckedKondisiTruk14.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.15"
            row(1) = lblKondisiTruk15.Text
            row(2) = lblKondisiQualification15.Text
            row(3) = ddlKondisiTruk15.SelectedValue
            row(4) = txtKondisiTruk15.Text
            If chbCheckedKondisiTruk15.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.16"
            row(1) = lblKondisiTruk16.Text
            row(2) = lblKondisiQualification16.Text
            row(3) = ddlKondisiTruk16.SelectedValue
            row(4) = txtKondisiTruk16.Text
            If chbCheckedKondisiTruk16.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.17"
            row(1) = lblKondisiTruk17.Text
            row(2) = lblKondisiQualification17.Text
            row(3) = ddlKondisiTruk17.SelectedValue
            row(4) = txtKondisiTruk17.Text
            If chbCheckedKondisiTruk17.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.18"
            row(1) = lblKondisiTruk18.Text
            row(2) = lblKondisiQualification18.Text
            row(3) = ddlKondisiTruk18.SelectedValue
            row(4) = txtKondisiTruk18.Text
            If chbCheckedKondisiTruk18.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.19"
            row(1) = lblKondisiTruk19.Text
            row(2) = lblKondisiQualification19.Text
            row(3) = ddlKondisiTruk19.SelectedValue
            row(4) = txtKondisiTruk19.Text
            If chbCheckedKondisiTruk19.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.20"
            row(1) = lblKondisiTruk20.Text
            row(2) = lblKondisiQualification20.Text
            row(3) = ddlKondisiTruk20.SelectedValue
            row(4) = txtKondisiTruk20.Text
            If chbCheckedKondisiTruk20.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 12
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.21"
            row(1) = lblKondisiTruk21.Text
            row(2) = lblKondisiQualification21.Text
            row(3) = ddlKondisiTruk21.SelectedValue
            row(4) = txtKondisiTruk21.Text
            If chbCheckedKondisiTruk21.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 0
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.22"
            row(1) = lblKondisiTruk22.Text
            row(2) = lblKondisiQualification22.Text
            row(3) = ddlKondisiTruk22.SelectedValue
            row(4) = txtKondisiTruk22.Text
            If chbCheckedKondisiTruk22.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.23"
            row(1) = lblKondisiTruk23.Text
            row(2) = lblKondisiQualification23.Text
            row(3) = ddlKondisiTruk23.SelectedValue
            row(4) = txtKondisiTruk23.Text
            If chbCheckedKondisiTruk23.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.24"
            row(1) = lblKondisiTruk24.Text
            row(2) = lblKondisiQualification24.Text
            row(3) = ddlKondisiTruk24.SelectedValue
            row(4) = txtKondisiTruk24.Text
            If chbCheckedKondisiTruk24.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.25"
            row(1) = lblKondisiTruk25.Text
            row(2) = lblKondisiQualification25.Text
            row(3) = ddlKondisiTruk25.SelectedValue
            row(4) = txtKondisiTruk25.Text
            If chbCheckedKondisiTruk25.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            row(7) = 1
            row(8) = 0
            dt.Rows.Add(row)

            Return True
        Catch ex As Exception
            strErrorMessage = "Error in GetValueTable :" + ex.Message
            Return False
        End Try
    End Function

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCheckerDate.Text) Then
                strErrorMessage += "Checker Date Must Be Filled In.<br />"
            End If
            If ddlVehicle.SelectedValue = "0" Then
                strErrorMessage += "No Vehicle Selected.<br />"
            End If
            If ddlDriver.SelectedValue = "0" Then
                strErrorMessage += "No Driver Selected.<br />"
            End If
            Dim dtDetail As New DataTable
            dtDetail.Columns.Add("No")
            dtDetail.Columns.Add("ItemCertified")
            dtDetail.Columns.Add("QualificationRequirement")
            dtDetail.Columns.Add("Judgment")
            dtDetail.Columns.Add("Remarks")
            dtDetail.Columns.Add("isChecked")
            dtDetail.Columns.Add("Checker")
            dtDetail.Columns.Add("isSparepart")
            dtDetail.Columns.Add("FkItem")

            If GetValueTable(dtDetail, strErrorMessage) Then
            Else
                strErrorMessage += "Error in GetValueTable.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                'save process here 
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cVehicleChecker.Pk = CInt(idDecrypted)
                cVehicleChecker.Code = lblCheckerCode.Text
                cVehicleChecker.DateVehicleChecker = txtCheckerDate.Text
                cVehicleChecker.FkVehicle = ddlVehicle.SelectedValue
                cVehicleChecker.FkDriver = ddlDriver.SelectedValue
                cVehicleChecker.Description = Trim(txtDescription.Text)
                cVehicleChecker.dtDetail = dtDetail

                cVehicleChecker.PICBy = Session("Username")
                cVehicleChecker.PICBranch = Session("BranchId")
                cVehicleChecker.PICPosition = Session("PositionId")
                If cVehicleChecker.EditVehicleChecker(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & lblCheckerCode.Text & " - Vehicle " & ddlVehicle.SelectedItem.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved checker code " + ddlVehicle.SelectedItem.Text + " to database."
                    Response.Redirect("vehiclechecker_view")
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlGarage_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlGarage.SelectedIndexChanged
        Try
            LoadVehicle()
            LoadDriver()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelGarage.Update()
            UpdatePanelVehicle.Update()
            UpdatePanelDriver.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class