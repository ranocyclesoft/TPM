
Imports clsTPM
Public Class _Default
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Private logger As NLog.Logger = NLog.LogManager.GetCurrentClassLogger()
    Private c As New Commonly
    Private Lc As New CLoginController
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not String.IsNullOrEmpty(Session("UserPk")) Then
                Response.Redirect("home/dashboard")
            End If
            If Not IsPostBack Then
                Try
                    c.InitializeDefault()
                Catch ex As Exception
                    logger.Error(ex)
                    Throw ex
                End Try
                HttpContext.Current.Response.Cookies.Add(New HttpCookie("LoginSession", Now.ToString("ddMMMyyyyHHmmss")))
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSignIn_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSignIn.Click
        Try

            If Not String.IsNullOrEmpty(txtUsername.Text) And Not String.IsNullOrEmpty(txtPassword.Text) Then
                Dim TLres = Lc.ITryLogin(False, Nothing, txtUsername.Text, txtPassword.Text)
                Select Case TLres.RRoute
                    Case 0
                        pnlWarning.Visible = True
                        lblWarning.Text = TLres.Message
                    Case 1
                        Session("GroupId") = TLres.Result.FkUserGroup
                        Session("UserPk") = TLres.Result.PkLogin
                        Session("Username") = TLres.Result.Username
                        Session("BranchId") = TLres.Result.FkBranch
                        Session("BranchCode") = TLres.Result.BranchCode
                        Session("BranchName") = TLres.Result.BrancName
                        Session("PositionId") = TLres.Result.FkPosition
                        Session("isSysAdmin") = TLres.Result.isSysAdmin
                        Session("LastLogin") = TLres.Result.LastLogin
                        Session("FullName") = TLres.Result.FullName
                        Session("Menu") = TLres.Result.LoginMenu
                        Response.Redirect("home/dashboard")
                    Case 2
                        Response.Redirect("changeforgotpassword.aspx?ID=" & txtUsername.Text.Trim())
                    Case 3
                        Response.Redirect("changepassword")
                    Case 4
                        Session("UserExpired") = TLres.Result.Username
                        Session("PasswordExpired") = TLres.Result.Password
                        Session("SaltExpired") = TLres.Result.PasswordSalt
                        Response.Redirect("changeexpiredpassword")
                End Select
            Else
                pnlWarning.Visible = True
                lblWarning.Text = "Username or Password is incorrect."
            End If

        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    'Protected Sub lnkForgotPassword_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles lnkForgotPassword.Click
    '    Try
    '        Response.Redirect("changeforgotpassword.aspx?ID=" & txtUsername.Text.Trim())
    '    Catch ex As Exception
    '        pnlAlert.Visible = True
    '        lblAlert.Text = ex.Message
    '    End Try
    'End Sub
End Class