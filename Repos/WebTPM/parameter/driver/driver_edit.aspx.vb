Imports clsTPM
Imports System.IO
Public Class driver_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/home/dashboard")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            If Not IsPostBack Then
                LoadEmployee()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cDriver As New MsDriver
                cDriver.Pk = CInt(idDecrypted)
                If cDriver.RetrieveDriver(strErrorMessage) Then
                    lblDriverCode.Text = cDriver.Code
                    ddlEmployee.SelectedValue = cDriver.FkEmployee
                    txtLicenseNo.Text = cDriver.DrivingLicenseNo
                    txtLicenseExpDate.Text = cDriver.DrivingLicenseExpDate.ToString("dd MMMM yyyy")
                    txtDescription.Text = cDriver.Description
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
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
    Private Sub LoadEmployee()
        Try
            Dim dsData As New DataSet
            Dim cEmployee As New MsEmployee
            If cEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Name_Position = 'Driver' Or Name_Position = 'Supir' Or Status = 'MITRA'"
                ddlEmployee.DataSource = dvData
                ddlEmployee.DataValueField = "Pk_Employee"
                ddlEmployee.DataTextField = "Name_Employee"
                ddlEmployee.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlEmployee.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            pnlAlert.Visible = False
            lblAlert.Text = ""
            pnlWarning.Visible = False
            lblWarning.Text = ""

            strErrorMessage = ""
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "Employee Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtLicenseNo.Text) Then
                strErrorMessage += "License No. Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtLicenseExpDate.Text) Then
                strErrorMessage += "License Exp. Date Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cDriver As New MsDriver
                cDriver.Pk = CInt(idDecrypted)
                cDriver.Code = Trim(lblDriverCode.Text)
                cDriver.FkEmployee = Trim(ddlEmployee.SelectedValue)
                cDriver.DrivingLicenseNo = Trim(txtLicenseNo.Text)
                cDriver.DrivingLicenseExpDate = Trim(txtLicenseExpDate.Text)
                cDriver.Description = Trim(txtDescription.Text)
                cDriver.PICBy = Session("Username")
                cDriver.PICBranch = Session("BranchId")
                cDriver.PICPosition = Session("PositionId")

                If cDriver.CheckDriver(strErrorMessage) Then
                    If cDriver.Result = cDriver.Pk Or cDriver.Result = 0 Then
                        If cDriver.EditDriver(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & ddlEmployee.SelectedItem.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + ddlEmployee.SelectedItem.Text + " to database."
                            Response.Redirect("driver_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Driver License No. " + txtLicenseNo.Text + " or Driver Name " + ddlEmployee.SelectedItem.Text + " already exist. Please insert different Driver license No. " + txtLicenseNo.Text + " or Driver Name " + ddlEmployee.SelectedItem.Text + "."
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = ex.Message
        End Try
    End Sub
End Class