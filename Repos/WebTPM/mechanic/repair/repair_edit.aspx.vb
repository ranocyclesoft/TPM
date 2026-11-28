Imports clsTPM
Imports System.IO
Public Class repair_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cTrRepair As New TrRepair
    Dim idDecrypted As String
    Dim isEdit As Boolean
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
                SparepartRequest()
                LoadEmployee()
                LoadVehicle()
                LoadItem()
                LoadDriver()
                rbWorkshop.Enabled = False
                rbStoring.Enabled = False
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTrRepair.Pk = CInt(idDecrypted)
                If cTrRepair.RetrieveRepair(strErrorMessage) Then
                    lblRepairCode.Text = cTrRepair.Code
                    txtRepairDate.Text = cTrRepair.DateRepair.ToString("dd MMMM yyyy")
                    ddlSparepartRequest.SelectedValue = cTrRepair.FkSparepartRequest
                    txtDescription.Text = cTrRepair.Description
                    ddlEmployee.SelectedValue = cTrRepair.FkEmployee
                    ddlVehicle.SelectedValue = cTrRepair.FkVehicle
                    ddlDriver.SelectedValue = cTrRepair.FkDriver

                    If cTrRepair.FkSparepartRequest > 0 Then
                        ddlVehicle.Enabled = False
                    Else
                        ddlVehicle.Enabled = True
                    End If

                    If cTrRepair.Location = "Workshop" Then
                        rbWorkshop.Checked = True
                    ElseIf cTrRepair.Location = "Storing" Then
                        rbStoring.Checked = True
                    End If

                    Dim cMsVehicle As New MsVehicle
                    cMsVehicle.Pk = CInt(IIf(cTrRepair.FkVehicleChecker = 0, cTrRepair.FkVehicle, cTrRepair.FkVehicleChecker))
                    If cMsVehicle.RetrieveVehicle(strErrorMessage) Then
                        ddlGarasi.SelectedValue = cMsVehicle.Garage
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                    End If
                    If cTrRepair.FkVehicleChecker = 0 Then
                        ddlSparepartRequest.Attributes.Add("disabled", "disabled")
                    End If

                    If cTrRepair.Location = "Storing" Then
                        'get detail item form Sparepart request
                        Dim dsDataDetail As New DataSet
                        Dim cSparepartRequest As New TrSparepartRequest
                        cSparepartRequest.Pk = cTrRepair.FkSparepartRequest
                        If cSparepartRequest.RetrieveSparepartRequestDetail(dsDataDetail, strErrorMessage) Then
                            Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                            If dtDetail.Rows.Count > 0 Then
                                rptData.DataSource = dtDetail
                                rptData.DataBind()
                                ViewState("Detail_Edit.dtDetail") = dtDetail

                                pnlDataTable.Visible = True
                                UpdatePanelLocation.Update()
                                UpdatePanelDatatable.Update()
                                UpdatePanelMechanic.Update()
                                UpdatePanelLocation.Update()
                            Else
                                pnlDataTable.Visible = False
                                UpdatePanelLocation.Update()
                                UpdatePanelDatatable.Update()
                                UpdatePanelMechanic.Update()
                                UpdatePanelLocation.Update()
                            End If
                        End If
                    Else
                        pnlDataTable.Visible = False
                        UpdatePanelLocation.Update()
                        UpdatePanelDatatable.Update()
                        UpdatePanelMechanic.Update()
                        UpdatePanelLocation.Update()
                    End If
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "isSparepart", "retrieveSparepart();", True)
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

                UpdatePanel3.Update()
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub SparepartRequest()
        Try
            Dim dsData As New DataSet
            Dim cTrSparepartRequest As New TrSparepartRequest
            If cTrSparepartRequest.RetrieveSparepartRequestRepair(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlSparepartRequest.DataSource = dvData
                ddlSparepartRequest.DataValueField = "Pk_SparepartRequest"
                ddlSparepartRequest.DataTextField = "Code_SparepartRequest"
                ddlSparepartRequest.DataBind()
                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlSparepartRequest.Items.Insert(0, li)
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
                dvData.RowFilter = "Name_Position = 'Mekanik'"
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
    Private Sub LoadDriver()
        Try
            Dim dsData As New DataSet
            Dim MsDriver As New MsDriver
            If MsDriver.RetrieveDriver(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlDriver.DataSource = dvData
                ddlDriver.DataValueField = "Pk_Driver"
                ddlDriver.DataTextField = "Name_Employee"
                ddlDriver.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDriver.Items.Insert(0, li)
                UpdatePanel3.Update()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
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
    Private Sub LoadVehicle()
        Try
            Dim dsData As New DataSet
            Dim MsVehicle As New MsVehicle
            If MsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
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
    Protected Sub ddlSparepartRequest_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlSparepartRequest.SelectedIndexChanged
        Try
            Dim CtrSparepartRequest As New TrSparepartRequest
            Dim cTrVehicleChecker As New TrVehicleChecker
            Dim cMsDriver As New MsDriver
            Dim cMsEmployee As New MsEmployee

            CtrSparepartRequest.Pk = CInt(ddlSparepartRequest.SelectedValue)
            If CtrSparepartRequest.RetrieveSparepartRequest(strErrorMessage) Then
                hdnFkVehicle.Value = CtrSparepartRequest.FkVehicle
                ddlVehicle.SelectedValue = CtrSparepartRequest.FkVehicle
                ddlGarasi.SelectedValue = CtrSparepartRequest.Garasi
                ddlDriver.SelectedValue = CtrSparepartRequest.FkDriver
                ddlEmployee.SelectedValue = CtrSparepartRequest.FkEmployee

                If CInt(ddlSparepartRequest.SelectedValue) > 0 Then
                    ddlVehicle.Enabled = False
                Else
                    ddlVehicle.Enabled = True
                End If

                If CtrSparepartRequest.Location = "Workshop" Then
                    rbWorkshop.Checked = True
                ElseIf CtrSparepartRequest.Location = "Storing" Then
                    rbStoring.Checked = True
                End If
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PopModal", " $('.select2').select2();retrieveSparepart();", True)
            UpdatePanelGarasi.Update()
            UpdatePanel1.Update()
            UpdatePanel3.Update()
            UpdatePanelDriver.Update()
            UpdatePanelMechanic.Update()
            UpdatePanelLocation.Update()
            UpdatePanelDatatable.Update()
            pnlDataTable.Visible = True
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRepairDate.Text) Then
                strErrorMessage += "Repair Date Must Be Filled In.<br />"
            End If
            If ddlSparepartRequest.SelectedValue <> "0" Or String.IsNullOrWhiteSpace(ddlSparepartRequest.SelectedValue) Then
                'set Vechilce checker null
                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlSparepartRequest.Items.Insert(0, li)
            End If
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "No Employee Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                'save process here 
                Dim selectedLocation As String = ""
                If rbWorkshop.Checked Then
                    selectedLocation = "Workshop"
                ElseIf rbStoring.Checked Then
                    selectedLocation = "Storing"
                End If

                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTrRepair.Pk = CInt(idDecrypted)
                cTrRepair.Code = lblRepairCode.Text
                cTrRepair.DateRepair = txtRepairDate.Text
                cTrRepair.FkSparepartRequest = ddlSparepartRequest.SelectedValue
                cTrRepair.FkVehicleChecker = 0
                cTrRepair.FkEmployee = ddlEmployee.SelectedValue
                cTrRepair.Description = Trim(txtDescription.Text)
                cTrRepair.Location = selectedLocation
                cTrRepair.FkVehicle = ddlVehicle.SelectedValue
                cTrRepair.FkDriver = ddlDriver.SelectedValue

                cTrRepair.PICBy = Session("Username")
                cTrRepair.PICBranch = Session("BranchId")
                cTrRepair.PICPosition = Session("PositionId")

                Dim dtDetail As New DataTable
                If selectedLocation = "Storing" Then
                    dtDetail.Columns.Add("Pk_SparepartRequestDetail")
                    dtDetail.Columns.Add("Fk_SparepartRequest")
                    dtDetail.Columns.Add("Fk_Item")
                    dtDetail.Columns.Add("Qty")
                    dtDetail.Columns.Add("Remarks")
                    dtDetail.Columns.Add("isStoring")

                    For Each item As RepeaterItem In rptData.Items
                        ' Ensure we are only reading data rows (ignoring Header/Footer)
                        If item.ItemType = ListItemType.Item OrElse item.ItemType = ListItemType.AlternatingItem Then

                            Dim rows As DataRow = dtDetail.NewRow()
                            Dim hdnSparepartRequestDetail As HiddenField = TryCast(item.FindControl("hdnSparepartRequestDetail"), HiddenField)
                            Dim hdnItem As HiddenField = TryCast(item.FindControl("hdnItem"), HiddenField)
                            Dim lblQty As Label = TryCast(item.FindControl("lblQty"), Label)
                            Dim lblRemarks As Label = TryCast(item.FindControl("lblRemarks"), Label)
                            'Dim chkAllow As HtmlInputCheckBox = TryCast(item.FindControl("chkAllow"), HtmlInputCheckBox)
                            'Dim blnAllow As Boolean = chkAllow.Checked

                            rows("Pk_SparepartRequestDetail") = hdnSparepartRequestDetail.Value
                            rows("Fk_SparepartRequest") = ddlSparepartRequest.SelectedValue
                            rows("Fk_Item") = hdnItem.Value
                            rows("Qty") = lblQty.Text
                            rows("Remarks") = lblRemarks.Text
                            rows("isStoring") = True
                            dtDetail.Rows.Add(rows)
                        End If
                    Next
                End If
                cTrRepair.dtDetail = dtDetail

                If cTrRepair.CheckRepair(strErrorMessage) Then
                    If cTrRepair.Result = cTrRepair.Pk Or cTrRepair.Result = 0 Then
                        If cTrRepair.EditRepair(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & lblRepairCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + ddlVehicle.SelectedItem.Text + " to database."
                            Response.Redirect("repair_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlSparepartRequest.SelectedItem.Text + " already exist. Please insert different sparepart code " + ddlSparepartRequest.SelectedItem.Text + "."
                        Exit Sub
                    End If
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlGarasi_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlGarasi.SelectedIndexChanged
        Try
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
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
                ddlSparepartRequest.SelectedValue = "0"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combocss", "$('.select2').select2();retrieveSparepart();", True)
                UpdatePanel1.Update()
                UpdatePanelGarasi.Update()
                UpdatePanel3.Update()
            Catch ex As Exception
                pnlAlert.Visible = True
                lblAlert.Text = ex.Message
            End Try
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    'Protected Sub ddlLocation_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlLocation.SelectedIndexChanged
    '    Try
    '        If ddlLocation.SelectedValue = "Storing" Then
    '            'get detail item form Sparepart request
    '            Dim dsDataDetail As New DataSet
    '            Dim cSparepartRequest As New TrSparepartRequest
    '            cSparepartRequest.Pk = CInt(ddlSparepartRequest.SelectedValue)
    '            If cSparepartRequest.RetrieveSparepartRequestDetail(dsDataDetail, strErrorMessage) Then
    '                Dim dtDetail As DataTable = dsDataDetail.Tables(0)
    '                If dtDetail.Rows.Count > 0 Then
    '                    rptData.DataSource = dtDetail
    '                    rptData.DataBind()
    '                End If
    '            End If

    '            pnlDataTable.Visible = True
    '        Else
    '            rptData.DataSource = Nothing
    '            rptData.DataBind()
    '        End If
    '        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combocss", "$('.select2').select2();", True)
    '        UpdatePanelLocation.Update()
    '        UpdatePanelDatatable.Update()
    '    Catch ex As Exception
    '        pnlAlert.Visible = True
    '        lblAlert.Text = ex.Message
    '    End Try
    'End Sub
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
                    targetRow("Qty") = txtQty.Text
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
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        hdnItem = e.Item.FindControl("hdnItem")
        lblQty = e.Item.FindControl("lblQty")
        lblNo = e.Item.FindControl("lblNo")
        lblRemarks = e.Item.FindControl("lblRemarks")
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
            Dim dtNew As New DataTable
            Dim filteredRows() As DataRow = dtDetail.Select("CONVERT(No, 'System.String') <> ''")
            dtNew = filteredRows.CopyToDataTable
            ViewState("Detail_Cancel.dtDetail") = dtNew
            ddlItem.SelectedValue = hdnItem.Value
            txtQty.Text = lblQty.Text
            hdnNo.Value = lblNo.Text
            txtRemarks.Text = lblRemarks.Text
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            rptData.DataSource = dtDetail
            rptData.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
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
            Dim hdnItem As HiddenField
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            Dim lblItemName As Label

            hdnItem = e.Item.FindControl("hdnItem")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            lblItemName = e.Item.FindControl("lblItemName")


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

            If isEdit Then
                btnDelete.Visible = False
                btnEdit.Visible = False
                btnCancel.Enabled = True
            End If
        End If
    End Sub
End Class