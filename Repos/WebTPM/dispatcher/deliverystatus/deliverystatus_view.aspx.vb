Imports clsTPM
Imports System.IO
Public Class deliverystatus_view
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim EventLabel As String
    Dim EventStatus As String
    Dim EventValue As Int64
    Dim cTrOrderTruckingCoil As New TrOrderTruckingCoil
    Private Sub GetData()
        Try
            Dim dsData As New DataSet
            cTrOrderTruckingCoil.StartDate = txtDateFrom.Text
            cTrOrderTruckingCoil.FinishDate = txtDateTo.Text
            If cTrOrderTruckingCoil.RetrieveOrderTruckingCoil(dsData, strErrorMessage) Then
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
            If Not String.IsNullOrEmpty(Session("WarningInfo")) Then
                pnlWarning.Visible = True
                lblWarning.Text = Session("WarningInfo").ToString()

                Session("WarningInfo") = ""
            End If
            If Not String.IsNullOrEmpty(Session("AlertInfo")) Then
                pnlAlert.Visible = True
                lblAlert.Text = Session("AlertInfo").ToString()

                Session("AlertInfo") = ""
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

                If Not String.IsNullOrWhiteSpace(Session("FromDate")) Then
                    txtDateFrom.Text = CDate(Session("FromDate")).ToString("dd MMM yyyy")
                End If
                If Not String.IsNullOrWhiteSpace(Session("ToDate")) Then
                    txtDateTo.Text = CDate(Session("ToDate")).ToString("dd MMM yyyy")
                End If

                Dim dsData As New DataSet
                cTrOrderTruckingCoil.StartDate = IIf(String.IsNullOrWhiteSpace(Session("FromDate")), Now.AddDays(-7), Session("FromDate"))
                cTrOrderTruckingCoil.FinishDate = IIf(String.IsNullOrWhiteSpace(Session("ToDate")), Now, Session("ToDate"))
                If cTrOrderTruckingCoil.RetrieveOrderTruckingCoil(dsData, strErrorMessage) Then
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
                        EventStatus = Parameter.Split(";")(3)

                        If method = "Delete" Then
                            btnConfirmStatus_Click(sender, e)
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
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnConfirmStatus_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConfirmStatus.Click
        Try
            If EventValue > 0 Then
                cTrOrderTruckingCoil.Pk = EventValue
                cTrOrderTruckingCoil.PICBy = Session("Username")
                cTrOrderTruckingCoil.PICBranch = Session("BranchId")
                cTrOrderTruckingCoil.PICPosition = Session("PositionId")
                If cTrOrderTruckingCoil.RetrieveOrderTruckingCoil(strErrorMessage) Then
                    If cTrOrderTruckingCoil.DeliveryStatus <= CInt(EventStatus) Then
                        ' change status now
                        cTrOrderTruckingCoil.DeliveryStatus = EventStatus
                        If cTrOrderTruckingCoil.EditOrderTruckingCoilDeliveryStatus(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Delivery Status"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Change Delivery Status " & EventLabel
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            Session("SuccessInfo") = "Succesfully change delivery status of " + EventLabel + " from database."
                            Response.Redirect("deliverystatus_view")
                        Else
                            pnlAlert.Visible = True
                            lblAlert.Text = strErrorMessage
                            Throw New Exception(strErrorMessage)
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Status dokumen " + EventLabel + " tidak bisa diturunkan"
                    End If
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class