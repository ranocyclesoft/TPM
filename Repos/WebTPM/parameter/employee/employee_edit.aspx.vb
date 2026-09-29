Imports clsTPM
Imports System.IO
Public Class employee_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String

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
                LoadPosition()
                LoadBranch()
                LoadBank()
                AddRow()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cEmployee As New MsEmployee
                cEmployee.Pk = CInt(idDecrypted)
                If cEmployee.RetrieveEmployeePK(strErrorMessage) Then
                    lblEmployeeCode.Text = cEmployee.Code
                    txtEmployeeName.Text = cEmployee.NameEmployee
                    txtNIK.Text = cEmployee.NIK
                    txtNickName.Text = cEmployee.NickName
                    txtDateOfbirth.Text = cEmployee.DateofBirth.ToString("dd MMMM yyyy")
                    txtAddress.Text = cEmployee.Address
                    ddlCompanyCode.SelectedValue = cEmployee.CompanyCode
                    ddlGarasi.SelectedValue = cEmployee.Garasi
                    txtBPJSTKNo.Text = cEmployee.BPJSTKNo
                    ddlPosition.SelectedValue = cEmployee.FkPosition
                    ddlBranch.SelectedValue = cEmployee.FkBranch
                    ddlBank.SelectedValue = cEmployee.FkBank
                    txtAccNo.Text = cEmployee.AccNo
                    txtPhone.Text = cEmployee.MobilePhone
                    txtLimitCash.Text = String.Format("{0, 0:n0}", cEmployee.LimitCashReceipt)
                    txtVehiclePlate.Text = cEmployee.VehiclePlate
                    ddlVehicleType.SelectedValue = cEmployee.VehicleType
                    ddlCashAdvanceType.SelectedValue = cEmployee.CashAdvanceType
                    ddlStatus.SelectedValue = cEmployee.Status
                    ddlInstalmentType.SelectedValue = cEmployee.InstallmentType
                    If cEmployee.isDummy Then
                        chbIsDummy.Checked = True
                    Else
                        chbIsDummy.Checked = False
                    End If
                    txtCashAdvanceLimit.Text = String.Format("{0, 0:n0}", cEmployee.CashAdvanceLimit)

                    Dim dsDataDetail As New DataSet
                    If cEmployee.RetrievePettyCashDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("PettyCash_Edit.dtPettyCash") = ""
                        Dim dtApproval As DataTable = dsDataDetail.Tables(0)
                        ViewState("PettyCash_Edit.dtPettyCash") = dtApproval

                        dtApproval.Rows.Add()
                        Dim dv As DataView = New DataView(dtApproval)
                        dv.Sort = "Pk_EmployeePettyCash ASC"
                        rptData.DataSource = dv
                        rptData.DataBind()

                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                    End If
                End If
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

        ViewState("PettyCash_Edit.dtPettyCash") = ""
        Dim dtPettyCash As New DataTable
        dtPettyCash.Columns.Add("Fk_PettyCash")
        dtPettyCash.Columns.Add("Limit_PettyCash")
        dtPettyCash.Rows.Add()
        ViewState("PettyCash_Edit.dtPettyCash") = dtPettyCash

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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cEmployee As New MsEmployee
                cEmployee.Pk = CInt(idDecrypted)
                cEmployee.Code = Trim(lblEmployeeCode.Text)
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
                If chbIsDummy.Checked Then
                    cEmployee.isDummy = True
                Else
                    cEmployee.isDummy = False
                End If
                cEmployee.CashAdvanceLimit = Trim(txtCashAdvanceLimit.Text)

                cEmployee.dtDetail = ViewState("PettyCash_Edit.dtPettyCash")
                cEmployee.PICBy = Session("Username")
                cEmployee.PICBranch = Session("BranchId")
                cEmployee.PICPosition = Session("PositionId")
                If cEmployee.CheckEmployee(strErrorMessage) Then
                    If cEmployee.Result = 0 Or cEmployee.Result = cEmployee.Pk Then
                        If cEmployee.EditEmployee(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtEmployeeName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtEmployeeName.Text + " to database."
                            Response.Redirect("employee_View")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtEmployeeName.Text + " already exist. Please update different name " + txtEmployeeName.Text + "."
                        Exit Sub
                    End If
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
        dtPettyCash = ViewState("PettyCash_Edit.dtPettyCash")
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
                ViewState("PettyCash_Edit.dtPettyCash") = dtPettyCash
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