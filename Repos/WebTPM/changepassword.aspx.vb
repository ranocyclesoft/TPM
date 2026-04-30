Imports clsTPM
Imports System.Security.Cryptography
Public Class changepassword
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim cSystem As New SysSystem
            If cSystem.RetrieveLogin(strErrorMessage) Then
                ViewState("MinimumLength") = cSystem.MinimumPassword
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            pnlAlert.Visible = False
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnChange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnChange.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtOldPassword.Text) Then
                strErrorMessage += "Old Password Must Be Filled In.<br />"
            End If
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
                    If cUser.Password = clsTPM.Commonly.Encrypt(txtOldPassword.Text, strSalt) Then
                        cUser.Password = clsTPM.Commonly.Encrypt(txtNewPassword.Text, strSalt)
                        cUser.PasswordSalt = strSalt
                        cUser.Pk = Session("UserPk")
                        cUser.PICBy = Session("Username")
                        cUser.PICDate = Date.Now
                        cUser.PICBranch = Session("BranchId")
                        cUser.PICPosition = Session("PositionId")

                        If cUser.EditUserLogin(strErrorMessage) Then
                            Response.Redirect("Home/dashboard")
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