Imports clsTPM
Imports System.IO
Public Class myaccount
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                pnlSuccess.Visible = False
                pnlWarning.Visible = False
                pnlAlert.Visible = False
                If Not String.IsNullOrEmpty(Session("SuccessInfo")) Then
                    pnlSuccess.Visible = True
                    lblsuccess.Text = Session("SuccessInfo").ToString()
                    Session("SuccessInfo") = ""
                End If

                Dim id As String = Session("UserPk")
                Dim cUser As New SysUser
                cUser.Pk = CInt(id)
                If cUser.RetrieveUser(strErrorMessage) Then
                    lblUsername.Text = cUser.Username
                    lblEmail.Text = cUser.Email

                    Dim cUserGroup As New SysUserGroup
                    cUserGroup.Pk = cUser.FkUserGroup
                    If cUserGroup.RetrieveUserGroup(strErrorMessage) Then
                        lblUserGroup.Text = cUserGroup.Name
                    End If

                    Dim cEmployee As New MsEmployee
                    cEmployee.Pk = cUser.FkEmployee
                    If cEmployee.RetrieveEmployeePK(strErrorMessage) Then
                        lblEmployee.Text = cEmployee.NameEmployee
                    End If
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
            If String.IsNullOrEmpty(txtNewPassword.Text) Then
                strErrorMessage += "New Password Must Be Filled In.<br />"
            Else
                If txtNewPassword.Text.Length < ViewState("MinimumLength") Then
                    strErrorMessage += "Minimum Password Length Is " & ViewState("MinimumLength") & ".<br />"
                End If
            End If
            If String.IsNullOrEmpty(txtReEnterPassword.Text) Then
                strErrorMessage += "Re-Enter New Password Must Be Filled In.<br />"
            End If
            If Not (String.IsNullOrEmpty(txtNewPassword.Text) And String.IsNullOrEmpty(txtReEnterPassword.Text)) Then
                If String.Compare(txtNewPassword.Text, txtReEnterPassword.Text) = 1 Then
                    strErrorMessage += "New Password Not Matched.<br />"
                End If
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim cUser As New SysUser
                cUser.Username = Session("Username")
                If cUser.CheckLogin(strErrorMessage) Then
                    Dim strSalt As String = cUser.PasswordSalt
                    If cUser.Password = Commonly.Encrypt(txtOldPassword.Text, strSalt) Then
                        cUser.Password = Commonly.Encrypt(txtNewPassword.Text, strSalt)
                        cUser.PasswordSalt = strSalt
                        cUser.Pk = Session("UserPk")
                        cUser.PICBy = Session("Username")
                        cUser.PICDate = Date.Now
                        cUser.PICBranch = Session("BranchId")
                        cUser.PICPosition = Session("PositionId")

                        If cUser.EditUserLogin(strErrorMessage) Then
                            Session("SuccessInfo") = "Succesfully update saved New Password user of " + lblUsername.Text + " to database."
                            Response.Redirect("myaccount")
                        Else
                            pnlAlert.Visible = True
                            lblAlert.Text = strErrorMessage
                        End If
                    Else
                        pnlAlert.Visible = True
                        lblAlert.Text = "Wrong Password."
                    End If
                Else
                    pnlAlert.Visible = True
                    lblAlert.Text = strErrorMessage
                End If

            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

End Class