Imports clsTPM
Imports System.IO
Public Class sparepartrequest_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cSparepartRequest As New TrSparepartRequest
    Dim isEdit As Boolean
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
                LoadVehicle()
                LoadVehicleChecker()
                LoadEmployee()
                LoadItem()
                LoadDriver()
                btnCancel.Enabled = False
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cSparepartRequest.Pk = CInt(idDecrypted)
                If cSparepartRequest.RetrieveSparepartRequest(strErrorMessage) Then
                    lblSparepartRequestCode.Text = cSparepartRequest.Code
                    txtSparepartRequestDate.Text = cSparepartRequest.DateSparepartRequest.ToString("dd MMMM yyyy")
                    ddlEmployee.SelectedValue = cSparepartRequest.FkEmployee
                    ddlDriver.SelectedValue = cSparepartRequest.FkDriver
                    txtDescription.Text = cSparepartRequest.Description
                    ddlVehicle.SelectedValue = cSparepartRequest.FkVehicle

                    If cSparepartRequest.FkVehicleChecker > 0 Then
                        ddlVehicleChecker.SelectedValue = cSparepartRequest.FkVehicleChecker
                    End If
                    If CInt(ddlVehicleChecker.SelectedValue) > 0 Then
                        ddlVehicle.Enabled = False
                    Else
                        ddlVehicle.Enabled = True
                    End If

                    Dim cMsVehicle As New MsVehicle
                    cMsVehicle.Pk = CInt(ddlVehicleChecker.SelectedValue)
                    If cMsVehicle.RetrieveVehicle(strErrorMessage) Then
                        ddlGarasi.SelectedValue = cMsVehicle.Garage
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                    End If

                    If cSparepartRequest.Location = "Workshop" Then
                        rbWorkshop.Checked = True
                    ElseIf cSparepartRequest.Location = "Storing" Then
                        rbStoring.Checked = True
                    End If

                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "retrieveChecker();", True)
                    Dim dsDataDetail As New DataSet
                    If cSparepartRequest.RetrieveSparepartRequestDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        If dtDetail.Rows.Count > 0 Then
                            rptData.DataSource = dtDetail
                            rptData.DataBind()
                            ViewState("Detail_Edit.dtDetail") = dtDetail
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
    Private Sub LoadVehicleChecker()
        Try
            Dim dsData As New DataSet
            Dim cTrVehicleChecker As New TrVehicleChecker
            If cTrVehicleChecker.RetrieveVehicleCheckerApproved(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlVehicleChecker.DataSource = dvData
                ddlVehicleChecker.DataValueField = "Pk_VehicleChecker"
                ddlVehicleChecker.DataTextField = "Code_Vehicle"
                ddlVehicleChecker.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVehicleChecker.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDriver()
        Try
            Dim dsData As New DataSet
            Dim cMsDriver As New MsDriver
            If cMsDriver.RetrieveDriver(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlDriver.DataSource = dvData
                ddlDriver.DataValueField = "Pk_Driver"
                ddlDriver.DataTextField = "Name_Employee"
                ddlDriver.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDriver.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
            UpdatePanelDriver.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadItem()
        Try
            Dim dsData As New DataSet
            Dim cMsItem As New MsItem
            If cMsItem.RetrieveItem(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlItem.DataSource = dvData
                ddlItem.DataValueField = "Pk_Item"
                ddlItem.DataTextField = "Name_Item"
                ddlItem.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlItem.Items.Insert(0, li)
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
                dvData.RowFilter = "Name_Position = 'Montir' Or Name_Position = 'Kenek Montir' Or Name_Position = 'Kepala Bengkel'"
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

    Protected Sub ddlGarasi_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlGarasi.SelectedIndexChanged
        Try
            Dim dsData As New DataSet
            Dim MsVehicle As New MsVehicle
            If MsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                Dim strFilter As String = ""
                strFilter = "Garage = '" + ddlGarasi.SelectedValue + "'"

                dvData.RowFilter = strFilter
                ddlVehicle.DataSource = dvData
                ddlVehicle.DataValueField = "Pk_Vehicle"
                ddlVehicle.DataTextField = "Code_Vehicle"
                ddlVehicle.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVehicle.Items.Insert(0, li)
                UpdatePanelVehicle.Update()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combocss", "$('.select2').select2();retrieveChecker();", True)
            UpdatePanelGarage.Update()
            UpdatePanelVehicleChecker.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub AddRow()

        ViewState("Detail_Edit.dtDetail") = ""
        Dim dtDetail As New DataTable
        dtDetail.Columns.Add("No")
        dtDetail.Columns.Add("Fk_Item")
        dtDetail.Columns.Add("Name_Item")
        dtDetail.Columns.Add("Qty")
        dtDetail.Columns.Add("Remarks")
        dtDetail.Columns.Add("isChecker")
        dtDetail.Columns.Add("Status")
        dtDetail.Rows.Add()
        ViewState("Detail_Edit.dtDetail") = dtDetail

        rptData.DataSource = dtDetail
        rptData.DataBind()
    End Sub
    Protected Sub ddlVehicleChecker_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlVehicleChecker.SelectedIndexChanged
        Try
            Dim dsData As New DataSet
            Dim cMsVehicle As New MsVehicle
            Dim cTrVehicleChecker As New TrVehicleChecker
            cTrVehicleChecker.Pk = CInt(ddlVehicleChecker.SelectedValue)
            If cTrVehicleChecker.RetrieveVehicleChecker(strErrorMessage) Then
                cMsVehicle.Pk = cTrVehicleChecker.FkVehicle
                ddlDriver.SelectedValue = cTrVehicleChecker.FkDriver
                ddlVehicle.SelectedValue = cTrVehicleChecker.FkVehicle
                ddlGarasi.SelectedValue = cTrVehicleChecker.Garasi

                ' get load Item sparepart detail here
                Dim dsDataDetail As New DataSet
                If cTrVehicleChecker.RetrieveVehicleCheckerDetailSparepart(dsDataDetail, strErrorMessage) Then
                    ViewState("Detail_Edit.dtDetail") = ""
                    Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                    If dtDetail.Rows.Count > 0 Then
                        rptData.DataSource = dtDetail
                        rptData.DataBind()
                        ViewState("Detail_Edit.dtDetail") = dtDetail
                        ViewState("Detail_Cancel.dtDetail") = dtDetail
                        UpdatePanelDatatable.Update()
                    Else
                        AddRow()
                        rptData.DataSource = Nothing
                        rptData.DataBind()
                        UpdatePanelDatatable.Update()
                    End If
                End If

            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try

        If CInt(ddlVehicleChecker.SelectedValue) > 0 Then
            ddlVehicle.Enabled = False
        Else
            ddlVehicle.Enabled = True
        End If
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();retrieveChecker();", True)
        UpdatePanelDriver.Update()
        UpdatePanelVehicleChecker.Update()
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtSparepartRequestDate.Text) Then
                strErrorMessage += "Sparepart Request Date Must Be Filled In.<br />"
            End If
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "No Employee Selected.<br />"
            End If

            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")
            If dtDetail.Rows.Count <= 1 Then
                strErrorMessage += "Item Detail Must be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim selectedLocation As String = ""
                If rbWorkshop.Checked Then
                    selectedLocation = "Workshop"
                ElseIf rbStoring.Checked Then
                    selectedLocation = "Storing"
                End If

                'save process here
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cSparepartRequest.Pk = CInt(idDecrypted)
                cSparepartRequest.Code = lblSparepartRequestCode.Text
                cSparepartRequest.DateSparepartRequest = txtSparepartRequestDate.Text
                cSparepartRequest.FkVehicleChecker = ddlVehicleChecker.SelectedValue
                cSparepartRequest.FkVehicle = ddlVehicle.SelectedValue
                cSparepartRequest.FkEmployee = ddlEmployee.SelectedValue
                cSparepartRequest.FkDriver = ddlDriver.SelectedValue
                cSparepartRequest.Location = selectedLocation
                cSparepartRequest.Description = Trim(txtDescription.Text)
                cSparepartRequest.dtDetail = dtDetail

                cSparepartRequest.PICBy = Session("Username")
                cSparepartRequest.PICBranch = Session("BranchId")
                cSparepartRequest.PICPosition = Session("PositionId")
                If cSparepartRequest.CheckSparepartRequest(strErrorMessage) Then
                    If cSparepartRequest.Result = cSparepartRequest.Pk Or cSparepartRequest.Result = 0 Then
                        If cSparepartRequest.EditSparepartRequest(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & lblSparepartRequestCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + lblSparepartRequestCode.Text + " to database."
                            Response.Redirect("sparepartrequest_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlVehicleChecker.SelectedItem.Text + " already exist. Please insert different VehicleChecker"
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combocss", "retrieveChecker();", True)
            UpdatePanelGarage.Update()
            UpdatePanelVehicleChecker.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Try
            Dim dtDetail As DataTable = ViewState("Detail_Cancel.dtDetail")
            If dtDetail.Rows.Count > 0 Then

                rptData.DataSource = Nothing
                rptData.DataBind()

                rptData.DataSource = dtDetail
                rptData.DataBind()
                dtDetail.Rows.Add()
                ViewState("Detail_New.dtDetail") = dtDetail
                LoadItem()
                txtQty.Text = ""
                txtRemarks.Text = ""
                btnCancel.Enabled = False
                UpdatePanelDatatable.Update()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            End If
            isEdit = False
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            UpdatePanelMessage.Update()
        End Try
    End Sub
    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Try
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")
            If ddlItem.SelectedValue = "0" Or ddlItem.SelectedValue = "" Then
                strErrorMessage += "Item Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtQty.Text) Then
                strErrorMessage += "Qty Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Dim stript = $"showMsgWarning('{strErrorMessage}');"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
                UpdatePanelMessage.Update()
            Else

                Dim foundRows() As DataRow = dtDetail.Select("Fk_Item = '" & ddlItem.SelectedValue & "'")
                ' Verify a matching row was found before deleting
                If foundRows.Length > 0 Then
                    'update row
                    Dim targetRow As DataRow = foundRows(0)
                    If Not String.IsNullOrWhiteSpace(ViewState("isEdit")) Then
                        targetRow("Qty") = CInt(txtQty.Text)
                    Else
                        Dim qty As Int16 = CInt(targetRow("Qty"))
                        targetRow("Qty") = CInt(txtQty.Text) + qty
                    End If
                    ViewState("isEdit") = ""
                    targetRow("Remarks") = txtRemarks.Text
                    targetRow("Remarks") = txtRemarks.Text
                Else
                    dtDetail.Rows.Add()
                    If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                    Else
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                    End If
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Item") = ddlItem.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Qty") = txtQty.Text
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Remarks") = txtRemarks.Text
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Status") = hdnStatus.Value
                End If
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "hideMsgWarning();", True)
                UpdatePanelMessage.Update()

                For i As Integer = dtDetail.Rows.Count - 1 To 0 Step -1
                    Dim row As DataRow = dtDetail.Rows(i)
                    ' Check if every item in the row is Null, Nothing, or whitespace
                    Dim isEmpty As Boolean = row.ItemArray.All(Function(field) field Is Nothing OrElse IsDBNull(field) OrElse String.IsNullOrWhiteSpace(field.ToString()))

                    If isEmpty Then
                        dtDetail.Rows.RemoveAt(i)
                    End If
                Next

                hdnNo.Value = ""
                btnCancel.Enabled = False
                dtDetail.DefaultView.Sort = "No ASC"
                dtDetail = dtDetail.DefaultView.ToTable()
                rptData.DataSource = dtDetail
                rptData.DataBind()
                ViewState("Detail_New.dtDetail") = dtDetail
                LoadItem()
                txtQty.Text = ""
                txtRemarks.Text = ""
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
                UpdatePanelDatatable.Update()
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        Dim hdnItem As HiddenField
        Dim lblQty As Label
        Dim lblNo As Label
        Dim lblRemarks As Label
        Dim lblStatus As Label
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        hdnItem = e.Item.FindControl("hdnItem")
        lblQty = e.Item.FindControl("lblQty")
        lblNo = e.Item.FindControl("lblNo")
        lblRemarks = e.Item.FindControl("lblRemarks")
        lblStatus = e.Item.FindControl("lblStatus")
        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        Dim dtDetail As New DataTable
        dtDetail = ViewState("Detail_Edit.dtDetail")
        dtDetail.DefaultView.Sort = "No ASC"
        dtDetail = dtDetail.DefaultView.ToTable()

        If e.CommandName = "Edit" Then
            isEdit = True
            ViewState("isEdit") = True
            Dim dtNew As New DataTable
            Dim filteredRows() As DataRow = dtDetail.Select("CONVERT(No, 'System.String') <> ''")
            dtNew = filteredRows.CopyToDataTable
            ViewState("Detail_Cancel.dtDetail") = dtNew
            ddlItem.SelectedValue = hdnItem.Value
            txtQty.Text = lblQty.Text
            hdnNo.Value = lblNo.Text
            txtRemarks.Text = lblRemarks.Text
            hdnStatus.Value = lblStatus.Text
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            For i As Integer = dtDetail.Rows.Count - 1 To 0 Step -1
                Dim row As DataRow = dtDetail.Rows(i)
                ' Check if every item in the row is Null, Nothing, or whitespace
                Dim isEmpty As Boolean = row.ItemArray.All(Function(field) field Is Nothing OrElse IsDBNull(field) OrElse String.IsNullOrWhiteSpace(field.ToString()))

                If isEmpty Then
                    dtDetail.Rows.RemoveAt(i)
                End If
            Next
        Else
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            If dtDetail.Rows.Count = 0 Then
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                For i As Integer = dtDetail.Rows.Count - 1 To 0 Step -1
                    Dim row As DataRow = dtDetail.Rows(i)
                    ' Check if every item in the row is Null, Nothing, or whitespace
                    Dim isEmpty As Boolean = row.ItemArray.All(Function(field) field Is Nothing OrElse IsDBNull(field) OrElse String.IsNullOrWhiteSpace(field.ToString()))

                    If isEmpty Then
                        dtDetail.Rows.RemoveAt(i)
                    End If
                Next

                If dtDetail.Rows.Count > 0 Then
                    For i As Integer = 0 To dtDetail.Rows.Count - 1
                        dtDetail.Rows(i).Item("No") = i + 1
                    Next
                End If
                ViewState("Detail_New.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If

            rptData.DataSource = dtDetail
            rptData.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
        End If
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim hdnItem As HiddenField
            Dim hdnisChecker As HiddenField
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            Dim lblItemName As Label

            hdnisChecker = e.Item.FindControl("hdnisChecker")
            hdnItem = e.Item.FindControl("hdnItem")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            lblItemName = e.Item.FindControl("lblItemName")

            If CBool(IIf(hdnisChecker.Value = "", 0, hdnisChecker.Value)) Then
                lblItemName.Text = lblItemName.Text
            Else
                If Not String.IsNullOrWhiteSpace(hdnItem.Value) Then
                    Dim cItem As New MsItem
                    cItem.Pk = CInt(hdnItem.Value)
                    If cItem.RetrieveItem(strErrorMessage) Then
                        lblItemName.Text = cItem.Name
                        btnDelete.Visible = True
                        btnEdit.Visible = True
                    End If
                Else
                    lblItemName.Text = ""
                    btnDelete.Visible = False
                    btnEdit.Visible = False
                End If
            End If

            If isEdit Then
                btnDelete.Visible = False
                btnEdit.Visible = False
                btnCancel.Enabled = True
            End If
        End If
    End Sub
End Class