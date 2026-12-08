Imports clsTPM
Imports System.IO
Public Class cashadvance_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cCashAdvance As New TrCashAdvance
    Dim idDecrypted As String
    Private ttlInstallment As Decimal = 0D
    Dim cMsEmployee As New MsEmployee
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
            txtInstallmentAmount.Enabled = False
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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cCashAdvance.Pk = CInt(idDecrypted)
                If cCashAdvance.RetrieveCashAdvance(strErrorMessage) Then
                    txtCashAdvanceDate.Text = cCashAdvance.DateCashAdvance.ToString("dd MMMM yyyy")
                    ddlGarasi.SelectedValue = cCashAdvance.Garasi
                    ddlEmployee.SelectedValue = cCashAdvance.FkEmployee
                    txtTotalCashAdvance.Text = String.Format("{0, 0:n0}", cCashAdvance.TotalCashAdvance)
                    ddlTypePayment.SelectedValue = cCashAdvance.TypePayment
                    ddlTypeInstallment.SelectedValue = cCashAdvance.TypeInstalment
                    txtInstallmentAmount.Text = String.Format("{0, 0:n0}", cCashAdvance.InstallmentAmount)
                    Session("isSysAdmin") = cCashAdvance.FkEmployee

                    If cCashAdvance.TypePayment = "Installment" Then
                        ddlTypeInstallment.Enabled = True
                    Else
                        ddlTypeInstallment.Enabled = False
                    End If

                    If ddlTypePayment.SelectedValue = "Cash" Then
                        txtInstallmentAmount.Text = txtTotalCashAdvance.Text
                        txtInstallmentAmount.Enabled = False
                    Else
                        ddlTypeInstallment.SelectedValue = "0"
                        txtInstallmentAmount.Text = 0
                    End If

                    If cCashAdvance.TypeInstalment = "Automatic" Then
                        txtInstallmentAmount.Text = String.Format("{0, 0:n0}", 100000)
                        txtInstallmentAmount.Enabled = False
                    Else
                        txtInstallmentAmount.Text = 0
                        txtInstallmentAmount.Enabled = True
                    End If

                    If cCashAdvance.Status = "APPROVED" Then
                        txtCashAdvanceDate.Enabled = False
                        ddlGarasi.Enabled = False
                        ddlEmployee.Enabled = False
                        txtTotalCashAdvance.Enabled = False
                        ddlTypePayment.Enabled = False
                        ddlTypeInstallment.Enabled = False
                        txtInstallmentAmount.Enabled = False
                        btnSave.Enabled = False
                    End If

                    Dim dsDataDetail As New DataSet
                    If cCashAdvance.RetrieveCashAdvanceInstallment(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail
                        If dtDetail.Rows.Count > 0 Then
                            rptData.DataSource = dtDetail
                            rptData.DataBind()
                        End If
                    End If

                    If cCashAdvance.TotalCashAdvance = ttlInstallment Then
                        chbPaidOff.Checked = True
                    Else
                        chbPaidOff.Checked = False
                    End If

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
                    UpdatePanelTypePayment.Update()
                    UpdatePanelTypeInstallment.Update()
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
                li.Value = "0"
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
            Dim OldEmployee As Int64
            OldEmployee = CInt(Session("isSysAdmin").ToString)
            Dim isSave As Boolean = False

            strErrorMessage = ""
            If String.IsNullOrWhiteSpace(txtCashAdvanceDate.Text) Then
                strErrorMessage += "Cash Advance Date Must be Filled In.<br />"
            End If
            If ddlEmployee.SelectedValue = "" Then
                strErrorMessage += "No Employee Selected.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtTotalCashAdvance.Text) Or txtTotalCashAdvance.Text = "0" Then
                strErrorMessage += "Total CashAdvance Amount Must be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtInstallmentAmount.Text) Or txtInstallmentAmount.Text = "0" Then
                strErrorMessage += "Installment Amount Must be Filled In.<br />"
            End If

            Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
            idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
            cCashAdvance.Pk = CInt(idDecrypted)
            cCashAdvance.DateCashAdvance = txtCashAdvanceDate.Text
            cCashAdvance.Garasi = ddlGarasi.SelectedValue
            cCashAdvance.FkEmployee = ddlEmployee.SelectedValue
            cCashAdvance.TotalCashAdvance = txtTotalCashAdvance.Text
            cCashAdvance.TypePayment = ddlTypePayment.SelectedValue
            cCashAdvance.TypeInstalment = ddlTypeInstallment.SelectedValue
            cCashAdvance.InstallmentAmount = txtInstallmentAmount.Text
            cCashAdvance.isPaidOff = chbPaidOff.Checked

            cCashAdvance.PICBy = Session("Username")
            cCashAdvance.PICBranch = Session("BranchId")
            cCashAdvance.PICPosition = Session("PositionId")

            If OldEmployee = CInt(ddlEmployee.SelectedValue) Then
                If cCashAdvance.CheckCashAdvance(strErrorMessage) Then
                    If cCashAdvance.Result = 0 Or OldEmployee = CInt(ddlEmployee.SelectedValue) Then
                        isSave = True
                    End If
                End If
            Else
                If cCashAdvance.CheckCashAdvance(strErrorMessage) Then
                    If cCashAdvance.Result = 0 Then
                        isSave = True
                    End If
                End If
            End If

            If isSave Then
                If cCashAdvance.EditCashAdvance(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Create New " & ddlEmployee.SelectedItem.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved " + ddlEmployee.SelectedItem.Text + " to database."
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
        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = strErrorMessage
        End Try
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblInstallmentAmount As Label
            lblInstallmentAmount = e.Item.FindControl("lblInstallmentAmount")

            ttlInstallment = ttlInstallment + CDec(IIf(lblInstallmentAmount.Text = "", 0, lblInstallmentAmount.Text))
        End If
        If e.Item.ItemType = ListItemType.Footer Then
            Dim lblTotalInstallmentAmount As Label = TryCast(e.Item.FindControl("lblTotalInstallmentAmount"), Label)
            If lblTotalInstallmentAmount IsNot Nothing Then
                lblTotalInstallmentAmount.Text = String.Format("{0, 0:n0}", ttlInstallment)
                txtOutStanding.Text = String.Format("{0, 0:n0}", CDec(txtTotalCashAdvance.Text) - ttlInstallment)
            End If
        End If
    End Sub

    Protected Sub ddlTypePayment_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTypePayment.SelectedIndexChanged
        Try
            If ddlTypePayment.SelectedValue = "Installment" Then
                ddlTypeInstallment.Enabled = True
            Else
                ddlTypeInstallment.Enabled = False
            End If
            If ddlTypePayment.SelectedValue = "Cash" Then
                txtInstallmentAmount.Text = txtTotalCashAdvance.Text
                txtInstallmentAmount.Enabled = False
            Else
                ddlTypeInstallment.SelectedValue = "0"
                txtInstallmentAmount.Text = 0
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelTypePayment.Update()
            UpdatePanelTypeInstallment.Update()
            UpdatePanelInstallmentAmount.Update()
        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = strErrorMessage
        End Try
    End Sub
    Protected Sub ddlTypeInstallment_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlTypeInstallment.SelectedIndexChanged
        Try
            If ddlTypeInstallment.SelectedValue = "Automatic" Then
                txtInstallmentAmount.Text = String.Format("{0, 0:n0}", 100000)
                txtInstallmentAmount.Enabled = False
            Else
                txtInstallmentAmount.Text = 0
                txtInstallmentAmount.Enabled = True
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelTypeInstallment.Update()
            UpdatePanelInstallmentAmount.Update()
        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = strErrorMessage
        End Try
    End Sub
    Protected Sub ddlGarasi_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlGarasi.SelectedIndexChanged
        Try
            Dim dsData As New DataSet
            If cMsEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Installment_Type = 'MINGGUAN' AND Garasi = '" + ddlGarasi.SelectedValue + "'"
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

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelEmployee.Update()
            UpdatePanelEmployee.Update()
        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = strErrorMessage
        End Try
    End Sub
End Class