Imports clsTPM
Imports System.IO
Public Class employee_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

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
            txtDateOfbirth.Attributes.Add("readonly", "readonly")
            If Not Page.IsPostBack Then
                LoadPosition()
                LoadBranch()
                LoadBank()
                AddRow()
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
    Private Sub LoadPosition()
        Try
            Dim dsData As New DataSet
            Dim cPosition As New MsPosition
            If cPosition.RetrievePosition(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlPosition.DataSource = dvData
                ddlPosition.DataValueField = "Pk_Position"
                ddlPosition.DataTextField = "Name_Position"
                ddlPosition.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlPosition.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadBranch()
        Try
            Dim dsData As New DataSet
            Dim cBranch As New MsBranch
            If cBranch.RetrieveBranch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBranch.DataSource = dvData
                ddlBranch.DataValueField = "Pk_Branch"
                ddlBranch.DataTextField = "Name_Branch"
                ddlBranch.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBranch.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadBank()
        Try
            Dim dsData As New DataSet
            Dim cBank As New MsBank
            If cBank.RetrieveBank(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBank.DataSource = dvData
                ddlBank.DataValueField = "Pk_Bank"
                ddlBank.DataTextField = "Name_Bank"
                ddlBank.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBank.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Private Sub AddRow()

        ViewState("PettyCash_New.dtPettyCash") = ""
        Dim dtPettyCash As New DataTable
        dtPettyCash.Columns.Add("Fk_PettyCash")
        dtPettyCash.Columns.Add("Limit_PettyCash")
        dtPettyCash.Rows.Add()
        ViewState("PettyCash_New.dtPettyCash") = dtPettyCash

        rptData.DataSource = dtPettyCash
        rptData.DataBind()
    End Sub

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            pnlAlert.Visible = False
            lblAlert.Text = ""
            pnlWarning.Visible = False
            lblWarning.Text = ""

            If String.IsNullOrEmpty(txtEmployeeName.Text) Then
                strErrorMessage += "Employee Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNIK.Text) Then
                strErrorMessage += "NIK Must Be Filled In.<br />"
            Else
                Dim charCount As Integer = txtNIK.Text.Length
                If charCount < 16 Then
                    strErrorMessage += "NIK Must Be 16 digit character.<br />"
                End If
            End If
            If ddlPosition.SelectedValue = "0" Then
                strErrorMessage += "No Position Selected.<br />"
            End If
            If ddlBranch.SelectedValue = "0" Then
                strErrorMessage += "No Branch Selected.<br />"
            End If
            If ddlBank.SelectedValue = "0" Then
                strErrorMessage += "No Bank Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtAccNo.Text) Then
                strErrorMessage += "Bank Account Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Employee"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

                Dim cEmployee As New MsEmployee
                cEmployee.Code = Trim(strCode)
                cEmployee.NIK = Trim(txtNIK.Text)
                cEmployee.NameEmployee = Trim(txtEmployeeName.Text)
                cEmployee.NickName = Trim(txtNickName.Text)
                cEmployee.DateofBirth = Trim(txtDateOfbirth.Text)
                cEmployee.Address = Trim(txtAddress.Text)
                cEmployee.CompanyCode = Trim(ddlCompanyCode.SelectedValue)
                cEmployee.Garasi = Trim(ddlGarasi.SelectedValue)
                cEmployee.BPJSTKNo = Trim(txtBPJSTKNo.Text)
                cEmployee.FkPosition = Trim(ddlPosition.SelectedValue)
                cEmployee.FkBranch = Trim(ddlBranch.SelectedValue)
                cEmployee.FkBank = Trim(ddlBank.SelectedValue)
                cEmployee.AccNo = Trim(txtAccNo.Text)
                cEmployee.MobilePhone = Trim(txtPhone.Text)
                cEmployee.LimitCashReceipt = Trim(txtLimitCash.Text)
                cEmployee.VehiclePlate = Trim(txtVehiclePlate.Text)
                cEmployee.VehicleType = Trim(ddlVehicleType.SelectedValue)
                cEmployee.CashAdvanceType = Trim(ddlCashAdvanceType.SelectedValue)
                cEmployee.Status = Trim(ddlStatus.SelectedValue)
                cEmployee.InstallmentType = Trim(ddlInstalmentType.SelectedValue)
                cEmployee.CashAdvanceLimit = Trim(txtCashAdvanceLimit.Text)
                If chbIsDummy.Checked Then
                    cEmployee.isDummy = True
                Else
                    cEmployee.isDummy = False
                End If

                cEmployee.dtDetail = ViewState("PettyCash_New.dtPettyCash")
                cEmployee.PICBy = Session("Username")
                cEmployee.PICBranch = Session("BranchId")
                cEmployee.PICPosition = Session("PositionId")
                If cEmployee.CheckEmployee(strErrorMessage) Then
                    If cEmployee.Result = 0 Then
                        If cEmployee.CreateEmployee(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & txtEmployeeName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            'set counter 
                            If cCounter.SetCounter(strErrorMessage) Then
                            Else
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + txtEmployeeName.Text + " to database."
                            Response.Redirect("employee_View")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Employee already exist. Please Insert Different Employee."
                    End If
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
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        Dim ddlPettyCashGv As DropDownList
        Dim txtLimitPettyCash As TextBox

        'get hidden value
        Dim hdnFkPettyCash As HiddenField
        Dim hdnLimitPettyCash As HiddenField

        ddlPettyCashGv = e.Item.FindControl("ddlPettyCashGv")
        txtLimitPettyCash = e.Item.FindControl("txtLimitPettyCash")

        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        hdnFkPettyCash = e.Item.FindControl("hdnFkPettyCash")
        hdnLimitPettyCash = e.Item.FindControl("hdnLimitPettyCash")

        Dim dtPettyCash As New DataTable
        dtPettyCash = ViewState("PettyCash_New.dtPettyCash")
        Dim itemIndex As Integer = e.Item.ItemIndex

        strErrorMessage = ""
        pnlWarning.Visible = False
        lblWarning.Text = ""
        pnlAlert.Visible = False
        lblAlert.Text = ""
        If ddlPettyCashGv.SelectedValue = 0 Then
            strErrorMessage += "Petty Cash Must Be Filled In.<br />"
        End If
        If String.IsNullOrWhiteSpace(txtLimitPettyCash.Text) Then
            strErrorMessage += "Limit Petty Cash Must Be Filled In.<br />"
        End If

        If e.CommandName = "Add" Then

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                If String.IsNullOrEmpty(dtPettyCash.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If

                dtPettyCash.Rows(dtPettyCash.Rows.Count - 1).Item("Fk_PettyCash") = ddlPettyCashGv.SelectedValue
                dtPettyCash.Rows(dtPettyCash.Rows.Count - 1).Item("Limit_PettyCash") = txtLimitPettyCash.Text
                dtPettyCash.Rows.Add()
                ViewState("PettyCash_New.dtPettyCash") = dtPettyCash
                rptData.DataSource = dtPettyCash
                rptData.DataBind()
            End If

        ElseIf e.CommandName = "Edit" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                If String.IsNullOrEmpty(dtPettyCash.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If
                dtPettyCash.Rows.RemoveAt(itemIndex)
                dtPettyCash.Rows(itemIndex).Item("Fk_PettyCash") = ddlPettyCashGv.SelectedValue
                dtPettyCash.Rows(itemIndex).Item("Limit_PettyCash") = txtLimitPettyCash.Text
                dtPettyCash.Rows.Add()
                ViewState("PettyCash_New.dtPettyCash") = dtPettyCash
                rptData.DataSource = dtPettyCash
                rptData.DataBind()
            End If
        ElseIf e.CommandName = "Delete" Then
            dtPettyCash.Rows.RemoveAt(e.Item.ItemIndex)

            If dtPettyCash.Rows.Count = 0 Then
                dtPettyCash.Rows.Add()

                ViewState("PettyCash_New.dtPettyCash") = dtPettyCash

                rptData.DataSource = dtPettyCash
                rptData.DataBind()

                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                For i As Integer = 0 To dtPettyCash.Rows.Count - 1
                    dtPettyCash.Rows(i).Item("Limit_PettyCash") = i + 1
                Next
                ViewState("PettyCash_New.dtPettyCash") = dtPettyCash

                rptData.DataSource = dtPettyCash
                rptData.DataBind()
            End If
        End If
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim btnAdd As LinkButton
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            Dim ddlPettyCashGv As DropDownList

            'get hidden value
            Dim hdnFkPettyCash As HiddenField
            Dim hdnLimitPettyCash As HiddenField

            ddlPettyCashGv = e.Item.FindControl("ddlPettyCashGv")

            btnAdd = e.Item.FindControl("lbAdd")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            hdnFkPettyCash = e.Item.FindControl("hdnFkPettyCash")
            hdnLimitPettyCash = e.Item.FindControl("hdnLimitPettyCash")

            Dim dsData As New DataSet
            Dim cPettyCash As New MsPettyCash
            If cPettyCash.RetrievePettyCash(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlPettyCashGv.DataSource = dvData
                ddlPettyCashGv.DataValueField = "Pk_PettyCash"
                ddlPettyCashGv.DataTextField = "Name_PettyCash"
                ddlPettyCashGv.DataBind()
                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlPettyCashGv.Items.Insert(0, li)
            End If

            ddlPettyCashGv.SelectedValue = IIf(hdnFkPettyCash.Value = "", 0, hdnFkPettyCash.Value)

            If ddlPettyCashGv.SelectedValue = 0 Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                btnAdd.Visible = False
            End If

        End If
    End Sub
End Class