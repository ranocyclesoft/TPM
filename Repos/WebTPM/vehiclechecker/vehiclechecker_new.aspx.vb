Imports clsTPM
Imports System.IO
Public Class vehiclechecker_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cVehicleChecker As New TrVehicleChecker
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
                dvData.RowFilter = "Garage = '" + ddlGarage.SelectedValue + "'"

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
                dvData.RowFilter = "Garasi = '" + ddlGarage.SelectedValue + "'"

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
                cVehicleChecker.Code = ""
                cVehicleChecker.DateVehicleChecker = txtCheckerDate.Text
                cVehicleChecker.FkVehicle = ddlVehicle.SelectedValue
                cVehicleChecker.FkDriver = ddlDriver.SelectedValue
                cVehicleChecker.Description = Trim(txtDescription.Text)
                cVehicleChecker.dtDetail = dtDetail

                cVehicleChecker.PICBy = Session("Username")
                cVehicleChecker.PICBranch = Session("BranchId")
                cVehicleChecker.PICPosition = Session("PositionId")
                If cVehicleChecker.CreateVehicleChecker(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Create New"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Create New Vehicle " & ddlVehicle.SelectedItem.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully saved " + ddlVehicle.SelectedItem.Text + " to database."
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