Imports clsTPM
Imports System.IO

Public Class orderemkl_view
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim EventLabel As String
    Dim EventValue As Int64
    Dim cTrOrderEMKL As New TrOrderEMKL
    Private Sub GetData()
        Try
            Dim dsData As New DataSet
            cTrOrderEMKL.StartDate = txtDateFrom.Text
            cTrOrderEMKL.FinishDate = txtDateTo.Text
            If cTrOrderEMKL.RetrieveOrderEMKL(dsData, strErrorMessage) Then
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
                cTrOrderEMKL.StartDate = Now.AddDays(-7)
                cTrOrderEMKL.FinishDate = Now
                If cTrOrderEMKL.RetrieveOrderEMKL(dsData, strErrorMessage) Then
                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    rptData.DataSource = dvData
                    rptData.DataBind()
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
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
                        Else
                            GetProgressBar_OnLoad(sender, e)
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
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnConfirmDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConfirmDelete.Click
        Try
            If EventValue > 0 Then
                cTrOrderEMKL.Pk = EventValue
                cTrOrderEMKL.PICBy = Session("Username")
                cTrOrderEMKL.PICBranch = Session("BranchId")
                cTrOrderEMKL.PICPosition = Session("PositionId")
                If cTrOrderEMKL.RemoveOrderEMKL(strErrorMessage) Then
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
                    Response.Redirect(Page.Request.RawUrl, False)
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnProcess_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnProcess.Click
        Try
            If CInt(hdnOrderId.Value) > 0 Then
                cTrOrderEMKL.Pk = hdnOrderId.Value
                If cTrOrderEMKL.RetrieveOrderEMKLProgress(strErrorMessage) Then

                    If cTrOrderEMKL.CodeStatus = 1 Then
                        chkBL.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 AndAlso cTrOrderEMKL.CodeStatus = 3 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                        chkPIB.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 AndAlso cTrOrderEMKL.CodeStatus = 3 AndAlso cTrOrderEMKL.CodeStatus = 4 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                        chkPIB.Visible = True
                        chkETAShip.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 AndAlso cTrOrderEMKL.CodeStatus = 3 AndAlso cTrOrderEMKL.CodeStatus = 4 AndAlso cTrOrderEMKL.CodeStatus = 5 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                        chkPIB.Visible = True
                        chkETAShip.Visible = True
                        chkDO.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 AndAlso cTrOrderEMKL.CodeStatus = 3 AndAlso cTrOrderEMKL.CodeStatus = 4 AndAlso cTrOrderEMKL.CodeStatus = 5 AndAlso cTrOrderEMKL.CodeStatus = 6 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                        chkPIB.Visible = True
                        chkETAShip.Visible = True
                        chkDO.Visible = True
                        chkKwDO.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 AndAlso cTrOrderEMKL.CodeStatus = 3 AndAlso cTrOrderEMKL.CodeStatus = 4 AndAlso cTrOrderEMKL.CodeStatus = 5 AndAlso cTrOrderEMKL.CodeStatus = 6 AndAlso cTrOrderEMKL.CodeStatus = 7 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                        chkPIB.Visible = True
                        chkETAShip.Visible = True
                        chkDO.Visible = True
                        chkKwDO.Visible = True
                        chkBillingPIB.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 AndAlso cTrOrderEMKL.CodeStatus = 3 AndAlso cTrOrderEMKL.CodeStatus = 4 AndAlso cTrOrderEMKL.CodeStatus = 5 AndAlso cTrOrderEMKL.CodeStatus = 6 AndAlso cTrOrderEMKL.CodeStatus = 7 AndAlso cTrOrderEMKL.CodeStatus = 8 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                        chkPIB.Visible = True
                        chkETAShip.Visible = True
                        chkDO.Visible = True
                        chkKwDO.Visible = True
                        chkBillingPIB.Visible = True
                        chkSPPB.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 AndAlso cTrOrderEMKL.CodeStatus = 3 AndAlso cTrOrderEMKL.CodeStatus = 4 AndAlso cTrOrderEMKL.CodeStatus = 5 AndAlso cTrOrderEMKL.CodeStatus = 6 AndAlso cTrOrderEMKL.CodeStatus = 7 AndAlso cTrOrderEMKL.CodeStatus = 8 AndAlso cTrOrderEMKL.CodeStatus = 9 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                        chkPIB.Visible = True
                        chkETAShip.Visible = True
                        chkDO.Visible = True
                        chkKwDO.Visible = True
                        chkBillingPIB.Visible = True
                        chkSPPB.Visible = True
                        chkUploadCO.Visible = True
                    ElseIf cTrOrderEMKL.CodeStatus = 1 AndAlso cTrOrderEMKL.CodeStatus = 2 AndAlso cTrOrderEMKL.CodeStatus = 3 AndAlso cTrOrderEMKL.CodeStatus = 4 AndAlso cTrOrderEMKL.CodeStatus = 5 AndAlso cTrOrderEMKL.CodeStatus = 6 AndAlso cTrOrderEMKL.CodeStatus = 7 AndAlso cTrOrderEMKL.CodeStatus = 8 AndAlso cTrOrderEMKL.CodeStatus = 9 AndAlso cTrOrderEMKL.CodeStatus = 10 Then
                        chkBL.Visible = True
                        chkCO.Visible = True
                        chkPIB.Visible = True
                        chkETAShip.Visible = True
                        chkDO.Visible = True
                        chkKwDO.Visible = True
                        chkBillingPIB.Visible = True
                        chkSPPB.Visible = True
                        chkUploadCO.Visible = True
                        chkSJ.Visible = True
                    Else
                        chkBL.Visible = False
                        chkCO.Visible = False
                        chkPIB.Visible = False
                        chkETAShip.Visible = False
                        chkDO.Visible = False
                        chkKwDO.Visible = False
                        chkBillingPIB.Visible = False
                        chkSPPB.Visible = False
                        chkUploadCO.Visible = False
                        chkSJ.Visible = False
                    End If
                    Dim script As String = $"showModal('{hdnCode.Value}','{hdnName.Value}');"
                    UpdatePanel1.Update()
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PopModal", Script, True)
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub GetProgressBar_OnLoad(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            If EventValue > 0 Then
                cTrOrderEMKL.Pk = EventValue
                If cTrOrderEMKL.RetrieveOrderEMKLProgress(strErrorMessage) Then
                    Dim test As String = cTrOrderEMKL.CodeStatus
                    Dim test2 As String = cTrOrderEMKL.NameStatus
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
        If e.CommandName = "EditOrderEMKL" Then
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim ID As String = Secure.Encrypt(commandArgs(0))

            'navigate to edit page with secure query string.
            Response.Redirect("orderemkl_edit.aspx?id=" + ID)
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