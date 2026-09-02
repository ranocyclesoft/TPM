Imports clsTPM
Imports System.IO
Public Class driversalary_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cDriverSalary As New TrDriverSalary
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
                hdnLUJ.Value = 0
                If cDriverSalary.RetrieveDriverSalaryLUJ_SJA_PU_PGB(strErrorMessage) Then

                    txtSJA.Text = String.Format("{0, 0:n0}", cDriverSalary.SJA)
                    txtPU.Text = String.Format("{0, 0:n0}", cDriverSalary.PU)
                    txtPGB.Text = String.Format("{0, 0:n0}", cDriverSalary.PGB)

                    hdnSJA.Value = cDriverSalary.SJA
                    hdnPU.Value = cDriverSalary.PU
                    hdnPGB.Value =cDriverSalary.PGB
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

                txtLUJ.Attributes.Add("readonly", "readonly")
                txtSJA.Attributes.Add("readonly", "readonly")
                txtPU.Attributes.Add("readonly", "readonly")
                txtPGB.Attributes.Add("readonly", "readonly")
                txtBasicSalary.Attributes.Add("readonly", "readonly")
                txtTotalSalary.Attributes.Add("readonly", "readonly")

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
    Protected Sub ddlDriver_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDriver.SelectedIndexChanged
        Try
            'disini Ambil jumlah uang jalan supir yg tidak dikembalkan dari Order Trucking
            Dim cOrderTruckingCoil As New TrOrderTruckingCoil
            cOrderTruckingCoil.FkDriver = ddlDriver.SelectedValue
            If cOrderTruckingCoil.RetrieveOrderTruckingCoilLUJ(strErrorMessage) Then
                hdnLUJ.Value = cOrderTruckingCoil.TotalLUJ
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            'ambil salary driver
            cDriverSalary.FkDriver = ddlDriver.SelectedValue
            If cDriverSalary.RetrieveSalaryOrderDriver(strErrorMessage) Then
                txtBasicSalary.Text = String.Format("{0, 0:n0}", cDriverSalary.BasicSalary)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            ' Format the JavaScript code with the VB.NET variable
            Dim script As String = String.Format("getCssCombo('{0}','{1}');", String.Format("{0, 0:n0}", cOrderTruckingCoil.TotalLUJ), String.Format("{0, 0:n0}", cDriverSalary.BasicSalary))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", script, True)
            UpdatePanel1.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim strCode As String = ""
            Dim dtDetail As New DataTable
            Dim cCounter As New MsCounter

            Dim originalText As String
            Dim middleIndex As Integer
            strErrorMessage = ""
            If String.IsNullOrWhiteSpace(txtDriverSalaryDate.Text) Then
                strErrorMessage += "Driver Salary Date Must be Filled In.<br />"
            End If
            If ddlDriver.SelectedValue = "0" Then
                strErrorMessage += "No Driver Selected.<br />"
            End If

            cCounter.Module_ = "Driver Salary"
            If cCounter.RunningNumberRoman(strErrorMessage) Then
                originalText = cCounter.AutoNumber
                middleIndex = originalText.Length \ 2
                strCode = originalText.Insert(middleIndex + 1, "/" + ddlGarasi.SelectedValue)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                cDriverSalary.Code = strCode
                cDriverSalary.DateSalary = txtDriverSalaryDate.Text
                cDriverSalary.FkDriver = ddlDriver.SelectedValue
                cDriverSalary.Garasi = ddlGarasi.SelectedValue
                cDriverSalary.BasicSalary = txtBasicSalary.Text
                cDriverSalary.LUJ = txtLUJ.Text
                cDriverSalary.SJA = txtSJA.Text
                cDriverSalary.PU = txtPU.Text
                cDriverSalary.PGB = txtPGB.Text
                cDriverSalary.BPJSKesehatan = txtBPJSKesehatan.Text
                cDriverSalary.BPJSKetenagakerjaan = txtBPJSKetenagakerjaan.Text
                cDriverSalary.TotalSalary = txtTotalSalary.Text

                cDriverSalary.PICBy = Session("Username")
                cDriverSalary.PICBranch = Session("BranchId")
                cDriverSalary.PICPosition = Session("PositionId")
                If cDriverSalary.CreateDriverSalary(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Create New"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Create New " & ddlDriver.SelectedItem.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully saved " + ddlDriver.SelectedItem.Text + " to database."
                    Response.Redirect("driversalary_view")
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
End Class