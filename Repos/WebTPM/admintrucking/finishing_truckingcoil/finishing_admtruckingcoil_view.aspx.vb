Imports clsTPM
Imports System.IO
Public Class finishing_admtruckingcoil_view
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim EventLabel As String
    Dim EventValue As Int64
    Dim cTrFinishingTruckingCoil As New TrFinishingTruckingCoil
    Private Sub GetData()
        Try
            Dim dsData As New DataSet
            cTrFinishingTruckingCoil.StartDate = txtDateFrom.Text
            cTrFinishingTruckingCoil.FinishDate = txtDateTo.Text
            If cTrFinishingTruckingCoil.RetrieveAdminFinishingTruckingCoil(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                If Not Session("ID") Is Nothing Then
                    If Not String.IsNullOrWhiteSpace(Session("ID").ToString()) Then
                        dvData.RowFilter = "Pk_FinishingTruckingCoil = " + Session("ID").ToString() + ""
                    End If
                End If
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
                        If Not Row.Item("isView_GroupAccess") Then
                            Response.Redirect("~/access_denied")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            pnlSuccess.Visible = False
            pnlWarning.Visible = False
            pnlAlert.Visible = False
            If Not String.IsNullOrEmpty(Session("SuccessInfo")) Then
                pnlSuccess.Visible = True
                lblsuccess.Text = Session("SuccessInfo").ToString()
                Session("SuccessInfo") = ""
            End If
            If Not Page.IsPostBack Then
                Dim cAuditTrail As New SysAuditTrail
                cAuditTrail.PICBy = Session("Username")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If

                Dim dsData As New DataSet
                cTrFinishingTruckingCoil.StartDate = IIf(String.IsNullOrWhiteSpace(Session("FromDate")), Now.AddDays(-7), Session("FromDate"))
                cTrFinishingTruckingCoil.FinishDate = IIf(String.IsNullOrWhiteSpace(Session("ToDate")), Now, Session("ToDate"))
                If cTrFinishingTruckingCoil.RetrieveAdminFinishingTruckingCoil(dsData, strErrorMessage) Then
                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    If Not Session("ID") Is Nothing Then
                        If Not String.IsNullOrWhiteSpace(Session("ID").ToString()) Then
                            dvData.RowFilter = "Pk_FinishingTruckingCoil = " + Session("ID").ToString() + ""
                        End If
                    End If
                    rptData.DataSource = dvData
                    rptData.DataBind()
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
                Session("ID") = ""
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            GetData()
            Session("FromDate") = txtDateFrom.Text
            Session("ToDate") = txtDateTo.Text
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        If e.CommandName = "UpdateFinishing" Then
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim ID As String = Secure.Encrypt(commandArgs(0))
            Session("ID") = commandArgs(0)
            Response.Redirect("finishing_admtruckingcoil_edit.aspx?id=" + ID)
        End If
    End Sub
End Class