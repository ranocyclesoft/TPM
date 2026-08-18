Imports clsTPM
Imports System.IO
Public Class vehiclechecker_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cVehicleChecker As New TrVehicleChecker
    Dim idDecrypted As String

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

                    Dim dsDataDetail As New DataSet
                    If cVehicleChecker.RetrieveVehicleCheckerDetail(dsDataDetail, strErrorMessage) Then
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)

                        If dtDetail.Rows.Count > 0 Then
                            For Each rows As DataRow In dtDetail.Rows
                                If rows(3).ToString = "1.1" Then
                                    lblAPD1.Text = rows(4).ToString
                                    lblAPDQualification1.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAPD1.Checked = True
                                    End If
                                    txtAPDRemark1.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD1.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.2" Then
                                    lblAPD2.Text = rows(4).ToString
                                    lblAPDQualification2.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAPD2.Checked = True
                                    End If
                                    txtAPDRemark2.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD2.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.3" Then
                                    lblAPD3.Text = rows(4).ToString
                                    lblAPDQualification3.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAPD3.Checked = True
                                    End If
                                    txtAPDRemark3.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD3.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.4" Then
                                    lblAPD4.Text = rows(4).ToString
                                    lblAPDQualification4.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAPD4.Checked = True
                                    End If
                                    txtAPDRemark4.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD4.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.5" Then
                                    lblAPD5.Text = rows(4).ToString
                                    lblAPDQualification5.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAPD5.Checked = True
                                    End If
                                    txtAPDRemark5.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD5.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "1.6" Then
                                    lblAPD6.Text = rows(4).ToString
                                    lblAPDQualification6.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAPD6.Checked = True
                                    End If
                                    txtAPDRemark6.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedAPD6.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.1" Then
                                    lblAdmKendaraan1.Text = rows(4).ToString
                                    lblAdmQualification1.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan1.Checked = True
                                    End If
                                    txtAdmKendaraan1.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM1.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.2" Then
                                    lblAdmKendaraan2.Text = rows(4).ToString
                                    lblAdmQualification2.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan2.Checked = True
                                    End If
                                    txtAdmKendaraan2.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM2.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.3" Then
                                    lblAdmKendaraan3.Text = rows(4).ToString
                                    lblAdmQualification3.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan3.Checked = True
                                    End If
                                    txtAdmKendaraan3.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM3.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.4" Then
                                    lblAdmKendaraan4.Text = rows(4).ToString
                                    lblAdmQualification4.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan4.Checked = True
                                    End If
                                    txtAdmKendaraan4.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM4.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.5" Then
                                    lblAdmKendaraan5.Text = rows(4).ToString
                                    lblAdmQualification5.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan5.Checked = True
                                    End If
                                    txtAdmKendaraan5.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM5.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.6" Then
                                    lblAdmKendaraan6.Text = rows(4).ToString
                                    lblAdmQualification6.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan6.Checked = True
                                    End If
                                    txtAdmKendaraan6.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM6.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.7" Then
                                    lblAdmKendaraan7.Text = rows(4).ToString
                                    lblAdmQualification7.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan7.Checked = True
                                    End If
                                    txtAdmKendaraan7.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM7.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.8" Then
                                    lblAdmKendaraan8.Text = rows(4).ToString
                                    lblAdmQualification8.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan8.Checked = True
                                    End If
                                    txtAdmKendaraan8.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM8.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.9" Then
                                    lblAdmKendaraan9.Text = rows(4).ToString
                                    lblAdmQualification9.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan9.Checked = True
                                    End If
                                    txtAdmKendaraan9.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM9.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "2.10" Then
                                    lblAdmKendaraan10.Text = rows(4).ToString
                                    lblAdmQualification10.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAdmKendaraan10.Checked = True
                                    End If
                                    txtAdmKendaraan10.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedADM10.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "3.1" Then
                                    lblAlatKeamanan1.Text = rows(4).ToString
                                    lblKeamananQualification1.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAlatKeamanan1.Checked = True
                                    End If
                                    txtAlatKeamanan1.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan1.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "3.2" Then
                                    lblAlatKeamanan2.Text = rows(4).ToString
                                    lblKeamananQualification2.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAlatKeamanan2.Checked = True
                                    End If
                                    txtAlatKeamanan2.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan2.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "3.3" Then
                                    lblAlatKeamanan3.Text = rows(4).ToString
                                    lblKeamananQualification3.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAlatKeamanan3.Checked = True
                                    End If
                                    txtAlatKeamanan3.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan3.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "3.4" Then
                                    lblAlatKeamanan4.Text = rows(4).ToString
                                    lblKeamananQualification4.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAlatKeamanan4.Checked = True
                                    End If
                                    txtAlatKeamanan4.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan4.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "3.5" Then
                                    lblAlatKeamanan5.Text = rows(4).ToString
                                    lblKeamananQualification5.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAlatKeamanan5.Checked = True
                                    End If
                                    txtAlatKeamanan5.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan5.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "3.6" Then
                                    lblAlatKeamanan6.Text = rows(4).ToString
                                    lblKeamananQualification6.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbAlatKeamanan6.Checked = True
                                    End If
                                    txtAlatKeamanan6.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKeamanan6.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.1" Then
                                    lblKondisiTruk1.Text = rows(4).ToString
                                    lblKondisiQualification1.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk1.Checked = True
                                    End If
                                    txtKondisiTruk1.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk1.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.2" Then
                                    lblKondisiTruk2.Text = rows(4).ToString
                                    lblKondisiQualification2.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk2.Checked = True
                                    End If
                                    txtKondisiTruk2.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk2.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.3" Then
                                    lblKondisiTruk3.Text = rows(4).ToString
                                    lblKondisiQualification3.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk3.Checked = True
                                    End If
                                    txtKondisiTruk3.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk3.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.4" Then
                                    lblKondisiTruk4.Text = rows(4).ToString
                                    lblKondisiQualification4.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk4.Checked = True
                                    End If
                                    txtKondisiTruk4.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk4.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.5" Then
                                    lblKondisiTruk5.Text = rows(4).ToString
                                    lblKondisiQualification5.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk5.Checked = True
                                    End If
                                    txtKondisiTruk5.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk5.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.6" Then
                                    lblKondisiTruk6.Text = rows(4).ToString
                                    lblKondisiQualification6.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk6.Checked = True
                                    End If
                                    txtKondisiTruk6.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk6.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.7" Then
                                    lblKondisiTruk7.Text = rows(4).ToString
                                    lblKondisiQualification7.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk7.Checked = True
                                    End If
                                    txtKondisiTruk7.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk7.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.8" Then
                                    lblKondisiTruk8.Text = rows(4).ToString
                                    lblKondisiQualification8.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk8.Checked = True
                                    End If
                                    txtKondisiTruk8.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk8.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.9" Then
                                    lblKondisiTruk9.Text = rows(4).ToString
                                    lblKondisiQualification9.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk9.Checked = True
                                    End If
                                    txtKondisiTruk9.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk9.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.10" Then
                                    lblKondisiTruk10.Text = rows(4).ToString
                                    lblKondisiQualification10.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk10.Checked = True
                                    End If
                                    txtKondisiTruk10.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk10.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.11" Then
                                    lblKondisiTruk11.Text = rows(4).ToString
                                    lblKondisiQualification11.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk11.Checked = True
                                    End If
                                    txtKondisiTruk11.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk11.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.12" Then
                                    lblKondisiTruk12.Text = rows(4).ToString
                                    lblKondisiQualification12.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk12.Checked = True
                                    End If
                                    txtKondisiTruk12.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk12.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.13" Then
                                    lblKondisiTruk13.Text = rows(4).ToString
                                    lblKondisiQualification13.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk13.Checked = True
                                    End If
                                    txtKondisiTruk13.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk13.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.14" Then
                                    lblKondisiTruk14.Text = rows(4).ToString
                                    lblKondisiQualification14.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk14.Checked = True
                                    End If
                                    txtKondisiTruk14.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk14.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.15" Then
                                    lblKondisiTruk15.Text = rows(4).ToString
                                    lblKondisiQualification15.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk15.Checked = True
                                    End If
                                    txtKondisiTruk15.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk15.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.16" Then
                                    lblKondisiTruk16.Text = rows(4).ToString
                                    lblKondisiQualification16.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk16.Checked = True
                                    End If
                                    txtKondisiTruk16.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk16.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.17" Then
                                    lblKondisiTruk17.Text = rows(4).ToString
                                    lblKondisiQualification17.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk17.Checked = True
                                    End If
                                    txtKondisiTruk17.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk17.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.18" Then
                                    lblKondisiTruk18.Text = rows(4).ToString
                                    lblKondisiQualification18.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk18.Checked = True
                                    End If
                                    txtKondisiTruk18.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk18.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.19" Then
                                    lblKondisiTruk19.Text = rows(4).ToString
                                    lblKondisiQualification19.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk19.Checked = True
                                    End If
                                    txtKondisiTruk19.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk19.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.20" Then
                                    lblKondisiTruk20.Text = rows(4).ToString
                                    lblKondisiQualification20.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk20.Checked = True
                                    End If
                                    txtKondisiTruk20.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk20.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.21" Then
                                    lblKondisiTruk21.Text = rows(4).ToString
                                    lblKondisiQualification21.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk21.Checked = True
                                    End If
                                    txtKondisiTruk21.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk21.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.22" Then
                                    lblKondisiTruk22.Text = rows(4).ToString
                                    lblKondisiQualification22.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk22.Checked = True
                                    End If
                                    txtKondisiTruk22.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk22.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.23" Then
                                    lblKondisiTruk23.Text = rows(4).ToString
                                    lblKondisiQualification23.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk23.Checked = True
                                    End If
                                    txtKondisiTruk23.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk23.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.24" Then
                                    lblKondisiTruk24.Text = rows(4).ToString
                                    lblKondisiQualification24.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk24.Checked = True
                                    End If
                                    txtKondisiTruk24.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk24.Checked = True
                                    End If
                                End If
                                If rows(3).ToString = "4.25" Then
                                    lblKondisiTruk25.Text = rows(4).ToString
                                    lblKondisiQualification25.Text = rows(5).ToString
                                    If CBool(rows(6).ToString) Then
                                        chbKondisiTruk25.Checked = True
                                    End If
                                    txtKondisiTruk25.Text = rows(7).ToString
                                    If CBool(rows(8).ToString) Then
                                        chbCheckedKondisiTruk25.Checked = True
                                    End If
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
            If chbAPD1.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAPDRemark1.Text
            If chbCheckedAPD1.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.2"
            row(1) = lblAPD2.Text
            row(2) = lblAPDQualification2.Text
            If chbAPD2.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAPDRemark2.Text
            If chbCheckedAPD2.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.3"
            row(1) = lblAPD3.Text
            row(2) = lblAPDQualification3.Text
            If chbAPD3.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAPDRemark3.Text
            If chbCheckedAPD3.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.4"
            row(1) = lblAPD4.Text
            row(2) = lblAPDQualification4.Text
            If chbAPD4.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAPDRemark4.Text
            If chbCheckedAPD4.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.5"
            row(1) = lblAPD5.Text
            row(2) = lblAPDQualification5.Text
            If chbAPD5.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAPDRemark5.Text
            If chbCheckedAPD5.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '---
            row = dt.NewRow
            row(0) = "1.6"
            row(1) = lblAPD6.Text
            row(2) = lblAPDQualification6.Text
            If chbAPD6.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAPDRemark6.Text
            If chbCheckedAPD6.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)

            '2. Administrasi Kendaraan
            row = dt.NewRow
            row(0) = "2.1"
            row(1) = lblAdmKendaraan1.Text
            row(2) = lblAdmQualification1.Text
            If chbAdmKendaraan1.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan1.Text
            If chbCheckedADM1.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.2"
            row(1) = lblAdmKendaraan2.Text
            row(2) = lblAdmQualification2.Text
            If chbAdmKendaraan2.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan2.Text
            If chbCheckedADM2.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.3"
            row(1) = lblAdmKendaraan3.Text
            row(2) = lblAdmQualification3.Text
            If chbAdmKendaraan3.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan3.Text
            If chbCheckedADM3.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.4"
            row(1) = lblAdmKendaraan4.Text
            row(2) = lblAdmQualification4.Text
            If chbAdmKendaraan4.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan4.Text
            If chbCheckedADM4.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.5"
            row(1) = lblAdmKendaraan5.Text
            row(2) = lblAdmQualification5.Text
            If chbAdmKendaraan5.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan5.Text
            If chbCheckedADM5.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.6"
            row(1) = lblAdmKendaraan6.Text
            row(2) = lblAdmQualification6.Text
            If chbAdmKendaraan6.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan6.Text
            If chbCheckedADM6.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.7"
            row(1) = lblAdmKendaraan7.Text
            row(2) = lblAdmQualification7.Text
            If chbAdmKendaraan7.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan7.Text
            If chbCheckedADM7.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.8"
            row(1) = lblAdmKendaraan8.Text
            row(2) = lblAdmQualification8.Text
            If chbAdmKendaraan8.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan8.Text
            If chbCheckedADM8.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "2.9"
            row(1) = lblAdmKendaraan9.Text
            row(2) = lblAdmQualification9.Text
            If chbAdmKendaraan9.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan9.Text
            If chbCheckedADM9.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '-- 
            row = dt.NewRow
            row(0) = "2.10"
            row(1) = lblAdmKendaraan10.Text
            row(2) = lblAdmQualification10.Text
            If chbAdmKendaraan10.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAdmKendaraan10.Text
            If chbCheckedADM10.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)

            '3. Perlengkapan Alat Keamanan
            row = dt.NewRow
            row(0) = "3.1"
            row(1) = lblAlatKeamanan1.Text
            row(2) = lblKeamananQualification1.Text
            If chbAlatKeamanan1.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAlatKeamanan1.Text
            If chbCheckedKeamanan1.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.2"
            row(1) = lblAlatKeamanan2.Text
            row(2) = lblKeamananQualification2.Text
            If chbAlatKeamanan2.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAlatKeamanan2.Text
            If chbCheckedKeamanan2.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.3"
            row(1) = lblAlatKeamanan3.Text
            row(2) = lblKeamananQualification3.Text
            If chbAlatKeamanan3.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAlatKeamanan3.Text
            If chbCheckedKeamanan3.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.4"
            row(1) = lblAlatKeamanan4.Text
            row(2) = lblKeamananQualification4.Text
            If chbAlatKeamanan4.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAlatKeamanan4.Text
            If chbCheckedKeamanan4.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.5"
            row(1) = lblAlatKeamanan5.Text
            row(2) = lblKeamananQualification5.Text
            If chbAlatKeamanan5.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAlatKeamanan5.Text
            If chbCheckedKeamanan5.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "3.6"
            row(1) = lblAlatKeamanan6.Text
            row(2) = lblKeamananQualification6.Text
            If chbAlatKeamanan6.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtAlatKeamanan6.Text
            If chbCheckedKeamanan6.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)

            '4. Kondisi Truck
            row = dt.NewRow
            row(0) = "4.1"
            row(1) = lblKondisiTruk1.Text
            row(2) = lblKondisiQualification1.Text
            If chbKondisiTruk1.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk1.Text
            If chbCheckedKondisiTruk1.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.2"
            row(1) = lblKondisiTruk2.Text
            row(2) = lblKondisiQualification2.Text
            If chbKondisiTruk2.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk2.Text
            If chbCheckedKondisiTruk2.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.3"
            row(1) = lblKondisiTruk3.Text
            row(2) = lblKondisiQualification3.Text
            If chbKondisiTruk3.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk3.Text
            If chbCheckedKondisiTruk3.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.4"
            row(1) = lblKondisiTruk4.Text
            row(2) = lblKondisiQualification4.Text
            If chbKondisiTruk4.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk4.Text
            If chbCheckedKondisiTruk4.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.5"
            row(1) = lblKondisiTruk5.Text
            row(2) = lblKondisiQualification5.Text
            If chbKondisiTruk5.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk5.Text
            If chbCheckedKondisiTruk5.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.6"
            row(1) = lblKondisiTruk6.Text
            row(2) = lblKondisiQualification6.Text
            If chbKondisiTruk6.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk6.Text
            If chbCheckedKondisiTruk6.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.7"
            row(1) = lblKondisiTruk7.Text
            row(2) = lblKondisiQualification7.Text
            If chbKondisiTruk7.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk7.Text
            If chbCheckedKondisiTruk7.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.8"
            row(1) = lblKondisiTruk8.Text
            row(2) = lblKondisiQualification8.Text
            If chbKondisiTruk8.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk8.Text
            If chbCheckedKondisiTruk8.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.9"
            row(1) = lblKondisiTruk9.Text
            row(2) = lblKondisiQualification9.Text
            If chbKondisiTruk9.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk9.Text
            If chbCheckedKondisiTruk9.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.10"
            row(1) = lblKondisiTruk10.Text
            row(2) = lblKondisiQualification10.Text
            If chbKondisiTruk10.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk10.Text
            If chbCheckedKondisiTruk10.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.11"
            row(1) = lblKondisiTruk11.Text
            row(2) = lblKondisiQualification11.Text
            If chbKondisiTruk11.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk11.Text
            If chbCheckedKondisiTruk11.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.12"
            row(1) = lblKondisiTruk12.Text
            row(2) = lblKondisiQualification12.Text
            If chbKondisiTruk12.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk12.Text
            If chbCheckedKondisiTruk12.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.13"
            row(1) = lblKondisiTruk13.Text
            row(2) = lblKondisiQualification13.Text
            If chbKondisiTruk13.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk13.Text
            If chbCheckedKondisiTruk13.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.14"
            row(1) = lblKondisiTruk14.Text
            row(2) = lblKondisiQualification14.Text
            If chbKondisiTruk14.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk14.Text
            If chbCheckedKondisiTruk14.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.15"
            row(1) = lblKondisiTruk15.Text
            row(2) = lblKondisiQualification15.Text
            If chbKondisiTruk15.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk15.Text
            If chbCheckedKondisiTruk15.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.16"
            row(1) = lblKondisiTruk16.Text
            row(2) = lblKondisiQualification16.Text
            If chbKondisiTruk16.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk16.Text
            If chbCheckedKondisiTruk16.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.17"
            row(1) = lblKondisiTruk17.Text
            row(2) = lblKondisiQualification17.Text
            If chbKondisiTruk17.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk17.Text
            If chbCheckedKondisiTruk17.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.18"
            row(1) = lblKondisiTruk18.Text
            row(2) = lblKondisiQualification18.Text
            If chbKondisiTruk18.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk18.Text
            If chbCheckedKondisiTruk18.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.19"
            row(1) = lblKondisiTruk19.Text
            row(2) = lblKondisiQualification19.Text
            If chbKondisiTruk19.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk19.Text
            If chbCheckedKondisiTruk19.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.20"
            row(1) = lblKondisiTruk20.Text
            row(2) = lblKondisiQualification20.Text
            If chbKondisiTruk20.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk20.Text
            If chbCheckedKondisiTruk20.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.21"
            row(1) = lblKondisiTruk21.Text
            row(2) = lblKondisiQualification21.Text
            If chbKondisiTruk21.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk21.Text
            If chbCheckedKondisiTruk21.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.22"
            row(1) = lblKondisiTruk22.Text
            row(2) = lblKondisiQualification22.Text
            If chbKondisiTruk22.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk22.Text
            If chbCheckedKondisiTruk22.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.23"
            row(1) = lblKondisiTruk23.Text
            row(2) = lblKondisiQualification23.Text
            If chbKondisiTruk23.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk23.Text
            If chbCheckedKondisiTruk23.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.24"
            row(1) = lblKondisiTruk24.Text
            row(2) = lblKondisiQualification24.Text
            If chbKondisiTruk24.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk24.Text
            If chbCheckedKondisiTruk24.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
            dt.Rows.Add(row)
            '--
            row = dt.NewRow
            row(0) = "4.25"
            row(1) = lblKondisiTruk25.Text
            row(2) = lblKondisiQualification25.Text
            If chbKondisiTruk25.Checked Then
                row(3) = 1
            Else
                row(3) = 0
            End If
            row(4) = txtKondisiTruk25.Text
            If chbCheckedKondisiTruk25.Checked Then
                row(5) = 1
            Else
                row(5) = 0
            End If
            row(6) = Session("Username")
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
            dtDetail.Columns.Add("isOK")
            dtDetail.Columns.Add("Remarks")
            dtDetail.Columns.Add("isChecked")
            dtDetail.Columns.Add("Checker")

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
    'Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand

    '    Dim ddlItem As DropDownList
    '    Dim hdnItem As HiddenField
    '    Dim hdnisOk As HiddenField
    '    Dim txtCondition As TextBox
    '    Dim chkisOK As CheckBox
    '    Dim txtRemarks As TextBox
    '    Dim btnAdd As LinkButton
    '    Dim btnEdit As LinkButton
    '    Dim btnDelete As LinkButton

    '    ddlItem = e.Item.FindControl("ddlItem")
    '    hdnItem = e.Item.FindControl("hdnItem")
    '    hdnisOk = e.Item.FindControl("hdnisOk")
    '    txtCondition = e.Item.FindControl("txtCondition")
    '    chkisOK = e.Item.FindControl("chkisOK")
    '    txtRemarks = e.Item.FindControl("txtRemarks")
    '    btnAdd = e.Item.FindControl("lbAdd")
    '    btnEdit = e.Item.FindControl("lbEdit")
    '    btnDelete = e.Item.FindControl("lbDelete")
    '    Dim itemIndex As Integer = e.Item.ItemIndex
    '    Dim dtDetail As New DataTable
    '    dtDetail = ViewState("Detail_Edit.dtDetail")

    '    If ddlItem.SelectedValue = 0 Then
    '        strErrorMessage += "Item Must Be Filled In.<br />"
    '    End If
    '    If String.IsNullOrWhiteSpace(txtCondition.Text) Then
    '        strErrorMessage += "Condition Must Be Filled In.<br />"
    '    End If

    '    If e.CommandName = "Add" Then
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            pnlWarning.Visible = True
    '            lblWarning.Text = strErrorMessage
    '        Else
    '            If String.IsNullOrEmpty(dtDetail.Rows(0).Item(0).ToString) Then
    '                btnDelete.Visible = True
    '                btnEdit.Visible = True
    '                btnAdd.Visible = False
    '            End If
    '            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
    '            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Item") = ddlItem.SelectedValue
    '            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Condition") = txtCondition.Text
    '            If chkisOK.Checked Then
    '                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOK") = 1
    '            Else
    '                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOK") = 0
    '            End If
    '            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Remarks") = txtRemarks.Text
    '            dtDetail.Rows.Add()
    '            ViewState("Detail_Edit.dtDetail") = dtDetail
    '            rptData.DataSource = dtDetail
    '            rptData.DataBind()
    '        End If
    '    ElseIf e.CommandName = "Edit" Then
    '        If Not String.IsNullOrEmpty(strErrorMessage) Then
    '            pnlWarning.Visible = True
    '            lblWarning.Text = strErrorMessage
    '        Else

    '            If String.IsNullOrEmpty(dtDetail.Rows(0).Item(0).ToString) Then
    '                btnDelete.Visible = True
    '                btnEdit.Visible = True
    '                btnAdd.Visible = False
    '            End If
    '            For i As Integer = 0 To dtDetail.Rows.Count - 1
    '                dtDetail.Rows(i).Item("No") = i + 1
    '            Next
    '            dtDetail.Rows(itemIndex).Item("Fk_Item") = ddlItem.SelectedValue
    '            dtDetail.Rows(itemIndex).Item("Condition") = txtCondition.Text
    '            If chkisOK.Checked Then
    '                dtDetail.Rows(itemIndex).Item("isOK") = 1
    '            Else
    '                dtDetail.Rows(itemIndex).Item("isOK") = 0
    '            End If
    '            dtDetail.Rows(itemIndex).Item("Remarks") = txtRemarks.Text
    '            ViewState("Detail_Edit.dtDetail") = dtDetail
    '            rptData.DataSource = dtDetail
    '            rptData.DataBind()
    '        End If
    '    Else
    '        dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
    '        If dtDetail.Rows.Count = 0 Then
    '            dtDetail.Rows.Add()
    '            ViewState("Detail_Edit.dtDetail") = dtDetail
    '            rptData.DataSource = dtDetail
    '            rptData.DataBind()
    '            btnDelete.Visible = False
    '            btnEdit.Visible = False
    '        Else
    '            For i As Integer = 0 To dtDetail.Rows.Count - 1
    '                dtDetail.Rows(i).Item("No") = i + 1
    '            Next
    '            ViewState("Detail_Edit.dtDetail") = dtDetail
    '            rptData.DataSource = dtDetail
    '            rptData.DataBind()
    '        End If
    '    End If
    'End Sub
    'Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
    '    'object source, RepeaterCommandEventArgs e
    '    If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
    '        Dim ddlItem As DropDownList
    '        Dim hdnItem As HiddenField
    '        Dim hdnisOk As HiddenField
    '        Dim btnAdd As LinkButton
    '        Dim btnEdit As LinkButton
    '        Dim btnDelete As LinkButton
    '        Dim chkisOK As CheckBox
    '        ddlItem = e.Item.FindControl("ddlItem")
    '        hdnItem = e.Item.FindControl("hdnItem")
    '        hdnisOk = e.Item.FindControl("hdnisOk")
    '        btnAdd = e.Item.FindControl("lbAdd")
    '        btnEdit = e.Item.FindControl("lbEdit")
    '        btnDelete = e.Item.FindControl("lbDelete")
    '        chkisOK = e.Item.FindControl("chkisOK")
    '        Dim itemIndex As Integer = e.Item.ItemIndex
    '        Dim dtDetail As New DataTable
    '        dtDetail = ViewState("Detail_Edit.dtDetail")

    '        Dim dsData As New DataSet
    '        Dim cItem As New MsItem
    '        If cItem.RetrieveItem(dsData, strErrorMessage) Then
    '            Dim dvData As DataView = dsData.Tables(0).DefaultView
    '            ddlItem.DataSource = dvData
    '            ddlItem.DataValueField = "Pk_Item"
    '            ddlItem.DataTextField = "Name_Item"
    '            ddlItem.DataBind()

    '            Dim li As ListItem = New ListItem()
    '            li.Text = "Please Select"
    '            li.Value = "0"
    '            ddlItem.Items.Insert(0, li)
    '        End If
    '        ddlItem.SelectedValue = IIf(hdnItem.Value = "", 0, hdnItem.Value)

    '        If ddlItem.SelectedValue = 0 Then
    '            btnDelete.Visible = False
    '            btnEdit.Visible = False
    '        Else
    '            btnAdd.Visible = False
    '        End If

    '        If Not String.IsNullOrWhiteSpace(hdnisOk.Value) Then
    '            If hdnisOk.Value Then
    '                chkisOK.Checked = True
    '            Else
    '                chkisOK.Checked = False
    '            End If
    '        End If
    '    End If
    'End Sub

End Class