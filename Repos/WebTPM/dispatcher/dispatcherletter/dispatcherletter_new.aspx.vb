Imports clsTPM
Imports System.IO
Public Class dispatcherletter_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cDispatcherLetter As New TrDispatcherLetter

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
                LoadDepo()
                LoadVehicle()
                LoadEmployee()
                LoadCustomer()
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
    Private Sub AddRow()

        ViewState("Detail_New.dtDetail") = ""
        Dim dtDetail As New DataTable
        dtDetail.Columns.Add("No")
        dtDetail.Columns.Add("Container_No")
        dtDetail.Columns.Add("Size")
        dtDetail.Rows.Add()
        ViewState("Detail_New.dtDetail") = dtDetail

        rptData.DataSource = dtDetail
        rptData.DataBind()
    End Sub
    Private Sub LoadDepo()
        Try
            Dim dsData As New DataSet
            Dim cMsDepo As New MsDepo
            If cMsDepo.RetrieveDepo(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlDepo.DataSource = dvData
                ddlDepo.DataValueField = "Pk_Depo"
                ddlDepo.DataTextField = "Code_Depo"
                ddlDepo.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDepo.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadVehicle()
        Try
            Dim dsData As New DataSet
            Dim cMsVehicle As New MsVehicle
            If cMsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlVehicle.DataSource = dvData
                ddlVehicle.DataValueField = "Pk_Vehicle"
                ddlVehicle.DataTextField = "Code_Vehicle"
                ddlVehicle.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVehicle.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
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
    Private Sub LoadCustomer()
        Try
            Dim dsData As New DataSet
            Dim cMsCustomer As New MsCustomer
            If cMsCustomer.RetrieveCustomer(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlCustomer.DataSource = dvData
                ddlCustomer.DataValueField = "Pk_Customer"
                ddlCustomer.DataTextField = "Name_Customer"
                ddlCustomer.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlCustomer.Items.Insert(0, li)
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
            Dim cMsBank As New MsBank
            If cMsBank.RetrieveBank(dsData, strErrorMessage) Then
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
    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Try
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_New.dtDetail")

            If String.IsNullOrWhiteSpace(txtFirst3.Text) Then
                strErrorMessage += "First Container No. Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrWhiteSpace(txtFirst3.Text) Then
                If txtFirst3.Text.Length < 3 Then
                    strErrorMessage += "First Container No Must Be 3 Character.<br />"
                End If
            End If
            If String.IsNullOrWhiteSpace(txtLast7.Text) Then
                strErrorMessage += "Last Container No. Be Must Filled In.<br />"
            End If
            If Not String.IsNullOrWhiteSpace(txtLast7.Text) Then
                If txtLast7.Text.Length < 7 Then
                    strErrorMessage += "Last Container No Must Be 7 Character.<br />"
                End If
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim containerNo As String
                containerNo = txtFirst3.Text & "" & txtU.Text & "" & txtLast7.Text
                ' cek item id ready, if not ready add new else update
                dtDetail.Select("Container_No = '" & containerNo & "' ")
                If dtDetail.Rows.Count > 1 Then
                    'delete table by fk item lalu insert kembali
                    ' Define the target ID to delete 
                    ' Find the row using the Primary Key
                    Dim targetRow() As DataRow = dtDetail.Select("Container_No = '" & containerNo & "'")
                    ' Verify a matching row was found before deleting
                    If targetRow.Length > 0 Then
                        For Each row As DataRow In targetRow
                            row.Delete()
                        Next
                        If dtDetail.Rows.Count = 1 Then
                            dtDetail.Rows.Add()
                        End If

                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_no") = containerNo
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Size") = ddlSize.SelectedValue
                    Else
                        If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        Else
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                        End If
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_no") = containerNo
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Size") = ddlSize.SelectedValue
                    End If
                Else
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_no") = containerNo
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Size") = ddlSize.SelectedValue
                End If

                dtDetail.DefaultView.Sort = "No ASC"
                dtDetail = dtDetail.DefaultView.ToTable()
                dtDetail.Rows.Add()
                ViewState("Detail_New.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                txtFirst3.Text = ""
                txtLast7.Text = ""
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try

            'save process here
            Dim strCode As String
            Dim dtDetail As New DataTable
            Dim cCounter As New MsCounter
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtDispatcherLetterDate.Text) Then
                strErrorMessage += "Dispatcher Letter Date Must Be Filled In.<br />"
            End If
            If ddlSubject.SelectedValue = "Refund" Or ddlSubject.SelectedValue = "Reprint" Or ddlSubject.SelectedValue = "Revisi" Then
                If ddlGarage.SelectedValue = "0" Then
                    strErrorMessage += "No Garage Selected.<br />"
                End If
                If ddlDepo.SelectedValue = "0" Then
                    strErrorMessage += "No Depo Selected.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtReason.Text) Then
                    strErrorMessage += "Reason Must be Filled In.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtBLNo.Text) Then
                    strErrorMessage += "BL No. Must be Filled In.<br />"
                End If
                If ddlCustomer.SelectedValue = "0" Then
                    strErrorMessage += "No Customer Selected.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtPrice.Text) Then
                    strErrorMessage += "Price Must be Filled In.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtAccountNo.Text) Then
                    strErrorMessage += "Account No. Must be Filled In.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtAccountName.Text) Then
                    strErrorMessage += "Account Name Must be Filled In.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtEmail.Text) Then
                    strErrorMessage += "Email Must be Filled In.<br />"
                End If
                If ddlEmployee.SelectedValue = "0" Then
                    strErrorMessage += "No Applicant Selected.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtRefundDate.Text) Then
                    strErrorMessage += "Refund Date be Filled In.<br />"
                End If

                dtDetail = ViewState("Detail_New.dtDetail")
                If dtDetail.Rows.Count <= 1 Then
                    strErrorMessage += "Item Detail Must be Filled In.<br />"
                End If

                cCounter.Module_ = "Dispatcher Letter"

                If cCounter.RunningNumberRoman(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            Else

                If String.IsNullOrWhiteSpace(txtAddressPrincipal.Text) Then
                    strErrorMessage += "Address Principal Must be Filled In.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtName.Text) Then
                    strErrorMessage += "Description Must be Filled In.<br />"
                End If
                If String.IsNullOrWhiteSpace(txtAddress.Text) Then
                    strErrorMessage += "Address Must be Filled In.<br />"
                End If
                If ddlVehicle.SelectedValue = "0" Then
                    strErrorMessage += "No Vehicle Selected.<br />"
                End If

                cCounter.Module_ = "Extend Vehicle Letter"

                If cCounter.RunningNumberRoman(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                cDispatcherLetter.Code = strCode
                cDispatcherLetter.DateDispatcherLetter = Trim(txtDispatcherLetterDate.Text)
                cDispatcherLetter.Subject = ddlSubject.Text
                cDispatcherLetter.Garage = ddlGarage.Text
                cDispatcherLetter.FkDepo = IIf(ddlDepo.SelectedValue = "", ddlDepo.SelectedValue = 0, ddlDepo.SelectedValue)
                cDispatcherLetter.Reason = Trim(txtReason.Text)
                cDispatcherLetter.NomorBL = Trim(txtBLNo.Text)
                cDispatcherLetter.FkCustomer = IIf(ddlCustomer.SelectedValue = "", ddlCustomer.SelectedValue = 0, ddlCustomer.SelectedValue)
                cDispatcherLetter.Price = IIf(txtPrice.Text = "", 0, txtPrice.Text)
                cDispatcherLetter.AccountNo = Trim(txtAccountNo.Text)
                cDispatcherLetter.AccountName = Trim(txtAccountName.Text)
                cDispatcherLetter.FkBank = IIf(ddlBank.SelectedValue = "", ddlBank.SelectedValue = 0, ddlBank.SelectedValue)
                cDispatcherLetter.Email = Trim(txtEmail.Text)
                cDispatcherLetter.Applicant = IIf(ddlEmployee.SelectedValue = "", ddlEmployee.SelectedValue = 0, ddlEmployee.SelectedValue)
                cDispatcherLetter.RefundDate = IIf(txtRefundDate.Text = "", Date.MinValue, txtRefundDate.Text)

                cDispatcherLetter.NameofPrincipal = ddlName.SelectedValue
                cDispatcherLetter.CompanyNameofPrincipal = ddlCompanyName.Text
                cDispatcherLetter.AddressofPrincipal = Trim(txtAddressPrincipal.Text)
                cDispatcherLetter.Name = Trim(txtName.Text)
                cDispatcherLetter.Address = Trim(txtAddress.Text)
                cDispatcherLetter.FkVehicle = IIf(ddlVehicle.SelectedValue = "", ddlVehicle.SelectedValue = 0, ddlVehicle.SelectedValue)
                cDispatcherLetter.Description = Trim(txtDescription.Text)
                cDispatcherLetter.dtDetail = dtDetail

                cDispatcherLetter.PICBy = Session("Username")
                cDispatcherLetter.PICBranch = Session("BranchId")
                cDispatcherLetter.PICPosition = Session("PositionId")
                If cDispatcherLetter.CreateDispatcherLetter(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Create New"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Create New " & strCode
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully saved " + strCode + " to database."
                    Response.Redirect("dispatcherletter_view")
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        Dim lblNo As Label
        Dim lblContainerNo As Label
        Dim lblSize As Label
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        lblNo = e.Item.FindControl("lblNo")
        lblContainerNo = e.Item.FindControl("lblContainerNo")
        lblSize = e.Item.FindControl("lblSize")
        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        Dim dtDetail As New DataTable
        dtDetail = ViewState("Detail_New.dtDetail")

        If e.CommandName = "Edit" Then
            txtFirst3.Text = lblContainerNo.Text.Substring(0, 3)
            txtLast7.Text = Right(lblContainerNo.Text, 7)
            ddlSize.SelectedValue = lblSize.Text
            hdnNo.Value = lblNo.Text

            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            ViewState("Detail_New.dtDetail") = dtDetail
            rptData.DataSource = dtDetail
            rptData.DataBind()
        Else
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            If dtDetail.Rows.Count = 0 Then
                dtDetail.Rows.Add()
                ViewState("Detail_New.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                If dtDetail.Rows.Count > 1 Then
                    For i As Integer = 0 To dtDetail.Rows.Count - 1
                        dtDetail.Rows(i).Item("No") = i + 1
                    Next
                Else
                    dtDetail.Rows.Clear()
                    dtDetail.Rows.Add()
                End If
                ViewState("Detail_New.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
        End If
    End Sub
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblContainerNo As Label
            Dim lblSize As Label
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblSize = e.Item.FindControl("lblSize")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_New.dtDetail")

            If String.IsNullOrWhiteSpace(lblContainerNo.Text) Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            End If
        End If
    End Sub
End Class