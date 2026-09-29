Imports clsTPM
Imports System.IO
Public Class cashadvance_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cCashAdvance As New TrCashAdvance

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
            pnlWarning.Visible = False
            pnlAlert.Visible = False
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
                LoadEmployee()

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
    Private Sub LoadEmployee()
        Try
            Dim dsData As New DataSet
            Dim cMsEmployee As New MsEmployee
            If cMsEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Installment_Type = 'Mingguan'"
                ddlEmployee.DataSource = dvData
                ddlEmployee.DataValueField = "Pk_Employee"
                ddlEmployee.DataTextField = "Name_Employee"
                ddlEmployee.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = ""
                ddlEmployee.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim cCounter As New MsCounter
            strErrorMessage = ""
            If String.IsNullOrWhiteSpace(txtCashAdvanceDate.Text) Then
                strErrorMessage += "Cash Advance Date Must be Filled In.<br />"
            End If
            If ddlEmployee.SelectedValue = "" Then
                strErrorMessage += "No Employee Selected.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtTotalCashAdvance.Text) Then
                strErrorMessage += "Total CashAdvance Amount Must be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtInstallmentAmount.Text) Then
                strErrorMessage += "Installment Amount Must be Filled In.<br />"
            End If
            cCashAdvance.Code = "EMP" + ddlEmployee.SelectedValue + "/" + ddlGarasi.SelectedValue + "/" + Now.ToString("ddMMyyyyHHmm")
            cCashAdvance.DateCashAdvance = txtCashAdvanceDate.Text
            cCashAdvance.Garasi = ddlGarasi.SelectedValue
            cCashAdvance.FkEmployee = ddlEmployee.SelectedValue
            cCashAdvance.TotalCashAdvance = txtTotalCashAdvance.Text
            cCashAdvance.TypePayment = ddlTypePaymemt.SelectedValue
            cCashAdvance.TypeInstalment = ddlTypeInstallment.SelectedValue
            cCashAdvance.InstallmentAmount = txtInstallmentAmount.Text

            cCashAdvance.PICBy = Session("Username")
            cCashAdvance.PICBranch = Session("BranchId")
            cCashAdvance.PICPosition = Session("PositionId")
            If cCashAdvance.CheckCashAdvance(strErrorMessage) Then
                If cCashAdvance.Result = 0 Then
                    If cCashAdvance.CreateCashAdvance(strErrorMessage) Then
                        Dim cAuditTrail As New SysAuditTrail
                        cAuditTrail.Type = "Create New"
                        cAuditTrail.PICBy = Session("Username")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                        cAuditTrail.Description = "Create New " & ddlEmployee.SelectedItem.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                        Session("SuccessInfo") = "Succesfully saved " + ddlEmployee.SelectedItem.Text + " to database."
                        Response.Redirect("cashadvance_view")
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = "Failed add cash advance!. The Driver " + ddlEmployee.SelectedItem.Text + " has already cash advance."
                    Exit Sub
                End If
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = strErrorMessage
        End Try
    End Sub
End Class