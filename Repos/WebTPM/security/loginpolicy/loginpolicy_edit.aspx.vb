Imports clsTPM
Imports System.IO
Public Class loginpolicy_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/access_denied")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            If Not Page.IsPostBack Then
                Dim cLogin As New SysSystem
                If cLogin.RetrieveLogin(strErrorMessage) Then
                    txtExpired.Text = cLogin.PasswordExpired
                    txtLock.Text = cLogin.LockDays
                    txtFailed.Text = cLogin.LockInvalid
                    txtMinimum.Text = cLogin.MinimumPassword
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
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtExpired.Text) Then
                strErrorMessage += "Password Expired Period Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtExpired.Text) Then
                    strErrorMessage += "Password Expired Period Must Be Numeric Only.<br />"
                Else
                    If CType(txtExpired.Text, Integer) <= 0 Then
                        strErrorMessage += "Password Expired Period Must Be Greater Than 1.<br />"
                    End If
                End If
            End If

            If String.IsNullOrEmpty(txtLock.Text) Then
                strErrorMessage += "User Lock After (x)Days Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtLock.Text) Then
                    strErrorMessage += "User Lock After (x)Days Must Be Numeric Only.<br />"
                Else
                    If CType(txtLock.Text, Integer) <= 0 Then
                        strErrorMessage += "User Lock After (x)Days Must Be Greater Than 1.<br />"
                    End If
                End If
            End If

            If String.IsNullOrEmpty(txtFailed.Text) Then
                strErrorMessage += "User Lock After (x)Attempts Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtFailed.Text) Then
                    strErrorMessage += "User Lock After (x)Attempts Must Be Numeric Only.<br />"
                Else
                    If CType(txtFailed.Text, Integer) <= 0 Then
                        strErrorMessage += "User Lock After (x)Attempts Must Be Greater Than 1.<br />"
                    End If
                End If
            End If

            If String.IsNullOrEmpty(txtMinimum.Text) Then
                strErrorMessage += "Password Minimum Length Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtMinimum.Text) Then
                    strErrorMessage += "Password Minimum Length Must Be Numeric Only.<br />"
                Else
                    If CType(txtMinimum.Text, Integer) <= 0 Then
                        strErrorMessage += "Password Minimum Length Must Be Greater Than 1.<br />"
                    End If
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim cLogin As New SysSystem
                cLogin.PasswordExpired = txtExpired.Text
                cLogin.LockDays = txtLock.Text
                cLogin.LockInvalid = txtFailed.Text
                cLogin.MinimumPassword = txtMinimum.Text
                If cLogin.EditLogin(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Editing Password-Expired:" & txtExpired.Text & " , Lock Days:" & txtLock.Text & " , Lock Attemps:" & txtFailed.Text & " , Minimum Password:" & txtMinimum.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If
                    Session("SuccessInfo") = "Succesfully update saved login policy to database."
                    Response.Redirect("loginpolicy_view")
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
            End If

        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class