Imports clsTPM
Imports System.IO
Public Class transactionaudittrail_view
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Private Sub GetData()
        Try
            Dim cAuditTrail As New SysAuditTrail
            cAuditTrail.DateFrom = txtDateFrom.Text
            cAuditTrail.DateTo = txtDateTo.Text
            Dim dsData As New DataSet
            If cAuditTrail.RetrieveActionTrail(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                rptData.DataSource = dvData
                rptData.DataBind()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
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

            If Not Page.IsPostBack Then
                pnlSuccess.Visible = False
                pnlWarning.Visible = False
                pnlAlert.Visible = False
                If Not String.IsNullOrEmpty(Session("SuccessInfo")) Then
                    pnlSuccess.Visible = True
                    lblsuccess.Text = Session("SuccessInfo").ToString()
                    Session("SuccessInfo") = ""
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

                cAuditTrail.DateFrom = Now '.AddDays(-1)
                cAuditTrail.DateTo = Now
                Dim dsData As New DataSet
                If cAuditTrail.RetrieveActionTrail(dsData, strErrorMessage) Then
                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    rptData.DataSource = dvData
                    rptData.DataBind()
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
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            GetData()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class