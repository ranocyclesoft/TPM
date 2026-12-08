Imports clsTPM
Imports System.IO
Public Class documentEMKL_view
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cTrAdminEMKL As New TrAdminEMKL
    Private Sub GetData()
        Try
            Dim dsData As New DataSet
            cTrAdminEMKL.StartDate = txtDateFrom.Text
            cTrAdminEMKL.FinishDate = txtDateTo.Text
            If cTrAdminEMKL.RetrieveDocumentEMKL(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                If Not Session("ID") Is Nothing Then
                    If Not String.IsNullOrWhiteSpace(Session("ID").ToString()) Then
                        dvData.RowFilter = "Pk_OrderEMKL = " + Session("ID").ToString() + ""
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
                cTrAdminEMKL.StartDate = IIf(String.IsNullOrWhiteSpace(Session("FromDate")), Now.AddDays(-7), Session("FromDate"))
                cTrAdminEMKL.FinishDate = IIf(String.IsNullOrWhiteSpace(Session("ToDate")), Now, Session("ToDate"))
                If cTrAdminEMKL.RetrieveDocumentEMKL(dsData, strErrorMessage) Then
                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    If Not Session("ID") Is Nothing Then
                        If Not String.IsNullOrWhiteSpace(Session("ID").ToString()) Then
                            dvData.RowFilter = "Pk_OrderEMKL = " + Session("ID").ToString() + ""
                        End If
                    End If
                    rptData.DataSource = dvData
                    rptData.DataBind()
                    Session("ID") = ""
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
            Session("FromDate") = txtDateFrom.Text
            Session("ToDate") = txtDateTo.Text
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        If e.CommandName = "EditOrderEMKL" Then
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim ID As String = Secure.Encrypt(commandArgs(0))
            Session("ID") = commandArgs(0)
            'navigate to edit page with secure query string.
            Response.Redirect("documentEMKL_edit.aspx?id=" + ID)
        End If
    End Sub
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        If (e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem) Then
            'find the edit button And detect the type.
            Dim btn As LinkButton = e.Item.FindControl("btnEdit")

            If Not String.IsNullOrEmpty(btn.CommandArgument) Then
                Dim lngID As Int32 = 0
                lngID = CInt(btn.CommandArgument)

                If lngID = 0 Then
                    btn.Visible = False
                End If
            End If
        End If
    End Sub
End Class