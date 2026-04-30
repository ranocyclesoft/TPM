Imports clsTPM
Imports System.Security.Cryptography
Public Class changeexpiredpassword
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cSystem As New SysSystem
            If cSystem.RetrieveLogin(strErrorMessage) Then
                ViewState("MinimumLength") = cSystem.MinimumPassword
            Else
                pnlAlert.Visible = False
                lblAlert.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = False
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnChange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnChange.Click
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
                strErrorMessage += "Re-Enter Password Must Be Filled In.<br />"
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
                If Session("UserExpired") = clsTPM.Commonly.Encrypt(txtNewPassword.Text, Session("SaltExpired")) Then
                    pnlWarning.Visible = True
                    lblWarning.Text = "Password Must Be Different From Previous One."
                Else
                    Dim cUser As New SysUser
                    cUser.Username = Session("UserExpired") 'Session("Username")
                    cUser.Password = clsTPM.Commonly.Encrypt(txtNewPassword.Text, Session("SaltExpired"))
                    cUser.PasswordSalt = Session("SaltExpired")
                    If cUser.EditExpiredLogin(strErrorMessage) Then
                        Response.Redirect("Default")
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Wrong Password."
                    End If
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class