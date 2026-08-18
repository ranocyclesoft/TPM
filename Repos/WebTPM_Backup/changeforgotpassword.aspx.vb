Imports clsTPM
Imports System.Security.Cryptography
Imports System.Data
Imports System.IO
Public Class changeforgotpassword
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

            If Not IsPostBack Then
                Session("UserNameCheck") = Nothing
                If Request.QueryString.Count > 0 Then
                    Session("UserNameCheck") = Request.QueryString("ID")
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = False
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Protected Sub btnChange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnChange.Click
        Try
            Dim oForgot As New MsUserForgotPassword

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtOldPassword.Text) Then
                strErrorMessage += "Old Password Must Be Filled In.<br />"
            End If
            If oForgot.CheckForgotPasswordEquality(txtOldPassword.Text, Session("UserNameCheck").ToString()) = -1 Then
                strErrorMessage += "Old Password doesn't match with Forgot Password Requested.<br />"
            End If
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
                Dim cUser As New SysUser
                Dim cUser2 As New SysUser
                cUser2.Username = Session("UserNameCheck")
                cUser.Username = Session("UserNameCheck")
                If cUser.CheckLogin(strErrorMessage) Then
                    Dim strSalt As String = cUser.PasswordSalt
                    If cUser.Password = clsTPM.Commonly.Encrypt(txtOldPassword.Text, strSalt) Then
                        If cUser2.CheckLoginForgot(strErrorMessage) Then
                            cUser.Password = clsTPM.Commonly.Encrypt(txtNewPassword.Text, strSalt)
                            cUser.PasswordSalt = strSalt
                            cUser.Pk = cUser2.Pk
                            cUser.PICBy = Session("UserNameCheck")
                            cUser.PICDate = Date.Now
                            cUser.PICBranch = cUser2.FkBranch
                            cUser.PICPosition = cUser2.FkPosition

                            If cUser.EditUserLogin(strErrorMessage) Then
                                'sebelum di redirect, maka status di MsUserForgotPassword.IsForgotPassword = 0
                                Dim oForgotUpdate As New MsUserForgotPassword
                                oForgotUpdate.UpdateStatusUser(Session("UserNameCheck").ToString(), False)
                                Dim cUserLogin As New SysUser
                                cUserLogin.Username = Session("UserNameCheck").ToString()
                                cUserLogin.IpAddress = System.Web.HttpContext.Current.Request.UserHostAddress + "|" + HttpContext.Current.Request.Cookies("ASP.NET_SessionId").Value
                                cUserLogin.LastLogin = Date.Now()
                                If cUserLogin.UserLogin(strErrorMessage) Then
                                    Session("GroupId") = cUserLogin.FkUserGroup
                                    Session("UserPk") = cUserLogin.Pk
                                    Session("Username") = Session("UserNameCheck").ToString()
                                    Session("BranchId") = cUserLogin.FkBranch
                                    Session("BranchCode") = cUserLogin.CodeBranch
                                    Session("BranchName") = cUserLogin.NameBranch
                                    Session("PositionId") = cUserLogin.FkPosition
                                    Session("isSysAdmin") = cUserLogin.isSysAdmin
                                    Session("LastLogin") = cUserLogin.LastLogin
                                    Session("FullName") = cUserLogin.Fullname

                                    Dim cUserLoginGroup As New SysUserGroup
                                    cUserLoginGroup.Pk = cUserLogin.FkUserGroup
                                    Dim dsData As New DataSet
                                    If cUserLoginGroup.RetrieveGroupAccess(cUserLogin.FkUserGroup, dsData, strErrorMessage) Then
                                        'MsgBox(DateDiff(DateInterval.Minute, cUserLogin.LastLogin, Date.Now))
                                        Session("Menu") = dsData
                                    Else
                                        pnlWarning.Visible = True
                                        lblWarning.Text = strErrorMessage
                                    End If

                                    Response.Redirect("home/dashboard")
                                Else
                                    pnlWarning.Visible = True
                                    lblWarning.Text = strErrorMessage
                                End If
                            Else
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                            End If
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Wrong Password."
                    End If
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