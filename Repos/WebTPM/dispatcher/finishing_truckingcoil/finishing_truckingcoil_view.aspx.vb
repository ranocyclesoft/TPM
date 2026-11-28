
Imports clsTPM
Imports System.IO
Public Class finishing_truckingcoil_view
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
            If cTrFinishingTruckingCoil.RetrieveFinishingTruckingCoil(dsData, strErrorMessage) Then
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
                If cTrFinishingTruckingCoil.RetrieveFinishingTruckingCoil(dsData, strErrorMessage) Then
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
            Else
                'handle manual post back from javascript.
                Dim Parameter As String = Request("__EVENTARGUMENT")
                If Not String.IsNullOrEmpty(Parameter) Then
                    If Parameter.Contains(";") Then
                        'there Is method And parameters in argument. format Is method;value.
                        Dim method As String = Parameter.Split(";")(0)
                        EventValue = CInt(Parameter.Split(";")(1))
                        EventLabel = Parameter.Split(";")(2)

                        If method = "Delete" Then
                            btnConfirmDelete_Click(sender, e)
                        End If

                    End If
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
            Session("ID") = ""
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnConfirmDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConfirmDelete.Click
        Try
            If EventValue > 0 Then
                cTrFinishingTruckingCoil.Pk = EventValue
                cTrFinishingTruckingCoil.PICBy = Session("Username")
                cTrFinishingTruckingCoil.PICBranch = Session("BranchId")
                cTrFinishingTruckingCoil.PICPosition = Session("PositionId")
                If cTrFinishingTruckingCoil.RemoveFinishingTruckingCoil(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Delete"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Deleting " & EventLabel
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully deleted record of " + EventLabel + " from database."
                    Response.Redirect("finishing_truckingcoil_view")
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If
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
            'navigate to edit page with secure query string.
            Response.Redirect("finishing_truckingcoil_update.aspx?id=" + ID)
        ElseIf e.CommandName = "DeleteFinishing" Then
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            EventValue = commandArgs(0)

            btnConfirmDelete_Click(sender, e)
        Else
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim ID As String = Secure.Encrypt(commandArgs(0))
            Session("ID") = commandArgs(0)
            Response.Redirect("finishing_truckingcoil_edit.aspx?id=" + ID)
        End If
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        If (e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem) Then
            'find the edit button And detect the type.
            Dim btnDelete As LinkButton = e.Item.FindControl("btnDelete")
            Dim btnEdit As LinkButton = e.Item.FindControl("btnEdit")
            Dim btnUpdate As LinkButton = e.Item.FindControl("btnUpdate")
            Dim lngID As Int32 = 0
            Dim lblStatus As Label = e.Item.FindControl("lblStatus")

            'If Not String.IsNullOrEmpty(btnDelete.CommandArgument) Then
            '    lngID = CInt(btnDelete.CommandArgument)
            '    cTrFinishingTruckingCoil.Fk = lngID
            '    If cTrFinishingTruckingCoil.RetrieveFinishingTruckingCoilByFk(strErrorMessage) Then
            '        If cTrFinishingTruckingCoil.Pk > 0 Then
            '            btnDelete.Visible = True
            '            btnUpdate.Visible = False
            '        Else
            '            btnDelete.Visible = False
            '            btnUpdate.Visible = True
            '        End If
            '    End If
            'End If

            If Not String.IsNullOrEmpty(btnEdit.CommandArgument) Then
                lngID = CInt(btnEdit.CommandArgument)
                If lngID = 0 Then
                    btnEdit.Visible = False
                End If
            End If

            If Not String.IsNullOrWhiteSpace(lblStatus.Text) Then
                btnUpdate.Visible = False
            End If
        End If
    End Sub
End Class