Imports System.Data.SqlClient
Imports clsTPM
Imports Page = System.Web.UI.Page

Public Class SiteMasterPage
    Inherits System.Web.UI.MasterPage
    Private c As New Commonly
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            'Dim Cont As Page = HttpContext.Current.CurrentHandler
            'Dim DeniedMenu As New List(Of String) From {
            '    "~/default.aspx",
            '    "~/AccesDenied.aspx",
            '    "~/ChangeForgotPassword.aspx",
            '    "~/NotifyForgetPassword.aspx",
            '    "~/No_Authorization.aspx"
            '}
            'If (DeniedMenu.Contains(Cont.AppRelativeVirtualPath, StringComparer.InvariantCultureIgnoreCase)) Then
            '    Menu1.Visible = False
            'End If

            If IsSessionExpired() Then
                Response.Redirect("~/default")
            Else
                lblUser.Text = Session("Username").ToString()
                If Session.Contents.Count > 0 Then
                    'Label1.Text = "Welcome " + Session("Username") + " (" + Session("FullName") + ")"
                    'Label2.Text = "Branch " + Session("BranchName")
                    'Label3.Text = "Last Login " + Session("LastLogin")
                    'ExpErr = False
                End If

            End If
        Catch ex As Exception
        End Try
    End Sub

    Protected Sub btnLogOut_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnLogOut.Click
        HttpContext.Current.Response.Cookies("ASP.NET_SessionId").Expires = Now

        Dim cUser As New SysUser
        cUser.Pk = Session("UserPk")
        cUser.EditUserLogout(String.Empty)
        Session.RemoveAll()
        Session.Abandon()
        Response.Redirect("~/default")
    End Sub
    Protected Function IsSessionExpired() As Boolean

        Dim CookieHeaders As String = String.Empty
        Dim cUser As New SysUser
        Dim LoginSession As String
        Dim Nextloginsessiontime As Decimal = -1

        If Not String.IsNullOrEmpty(Session("UserPk")) Then
            cUser.Pk = Session("UserPk")
        End If

        Try

            If HttpContext.Current.Session.Count > 0 Then
                If Not HttpContext.Current.Request.Cookies("LoginTry") Is Nothing Then
                    CookieHeaders = HttpContext.Current.Request.Cookies("LoginTry").Value
                End If

                LoginSession = System.Web.HttpContext.Current.Request.UserHostAddress + "|" + HttpContext.Current.Request.Cookies("LoginSession").Value
                Nextloginsessiontime = CDec(Commonly.CountDownToNextLoginSessionMinute)

                If Not String.IsNullOrEmpty(CookieHeaders) Then
                    Dim UserTryFromDb = c.CekLastLoginUser(Secure.Decrypt(CookieHeaders))
                    If HttpContext.Current.Session.Count > 0 Then
                        Dim Cont As Page = HttpContext.Current.CurrentHandler
                        If HttpContext.Current.Session.IsNewSession Then
                            Dim Def As New List(Of String) From {"~/default.aspx"}
                            If Def.Contains(Cont.AppRelativeVirtualPath, StringComparer.InvariantCultureIgnoreCase) Then
                                If UserTryFromDb.FirstOrDefault().Value.FirstOrDefault().Key <> LoginSession Then
                                    If UserTryFromDb.FirstOrDefault().Value.FirstOrDefault().Value.AddMinutes(Nextloginsessiontime) <= Now Then
                                        Dim Errmsg As String = String.Empty
                                        If EditUserLogout(UserTryFromDb.FirstOrDefault().Key, Errmsg) Then
                                            Throw New Exception("Edit Logout Success : " & Errmsg)
                                        Else
                                            Throw New Exception("Edit Logout Error : " & Errmsg)
                                        End If
                                    End If
                                End If
                            End If
                        Else
                            If UserTryFromDb.FirstOrDefault().Value.FirstOrDefault().Key <> LoginSession Then
                                HttpContext.Current.Response.Cookies("LoginTry").Expires = Now
                                HttpContext.Current.Response.Cookies("ASP.NET_SessionId").Expires = Now

                                Session.RemoveAll()
                                Session.Abandon()
                                Response.Redirect("~/default.aspx")
                            End If
                        End If
                    Else
                        Dim Errmsg_ As String = String.Empty
                        If EditUserLogout(UserTryFromDb.FirstOrDefault().Key, Errmsg_) Then
                            Throw New Exception("Edit Logout Success : " & Errmsg_)
                        Else
                            Throw New Exception("Edit Logout Error : " & Errmsg_)
                        End If
                    End If
                Else
                    If cUser.Pk > 0 Then
                        Dim Errmsg__ As String = String.Empty
                        If EditUserLogout(cUser.Pk, Errmsg__) Then
                            Throw New Exception("Edit Logout Success : " & Errmsg__)
                        Else
                            Throw New Exception("Edit Logout Error : " & Errmsg__)
                        End If

                    End If
                End If
            Else
                Response.Redirect("~/default")
            End If
            Return False
        Catch ex As Exception
            Throw New Exception("Session Error : " & ex.Message)
        End Try
    End Function


    Protected Function EditUserLogout(ByVal User As Integer, ByRef strErrorMessage As String) As Boolean
        Dim SqlConn As New SqlConnection(OverrideVariable._TPMConnectionString)
        Dim SqlCmd As New SqlCommand
        Try
            If SqlConn.State <> ConnectionState.Open Then
                SqlConn.Open()
            End If
            Dim sqlwr As String = "UPDATE Sys_User SET IsInUsed = 0 WHERE Pk_User = @Pk"
            SqlCmd.Parameters.Add("@Pk", SqlDbType.BigInt).Value = User 'HttpContext.Current.Session("UserPk")
            SqlCmd.CommandType = CommandType.Text
            SqlCmd.CommandText = sqlwr
            SqlCmd.Connection = SqlConn
            SqlCmd.ExecuteNonQuery()
            Return True
        Catch ex As Exception
            strErrorMessage = ex.Message
            Return False
        Finally
            SqlConn.Close()
        End Try
    End Function


End Class