Imports clsTPM
Imports System.IO
Public Class loginpolicy_view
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
                pnlSuccess.Visible = False
                pnlWarning.Visible = False
                pnlAlert.Visible = False
                If Not String.IsNullOrEmpty(Session("SuccessInfo")) Then
                    pnlSuccess.Visible = True
                    lblsuccess.Text = Session("SuccessInfo").ToString()

                    Session("SuccessInfo") = ""
                End If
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
    Protected Sub btnChange_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnChange.Click
        Response.Redirect("loginpolicy_edit")
    End Sub
End Class