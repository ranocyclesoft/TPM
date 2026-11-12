Imports clsTPM
Imports System.IO
Public Class sparepartrequest_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cSparepartRequest As New TrSparepartRequest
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
                LoadVehicleChecker()
                LoadEmployee()
                LoadItem()
                LoadDriver()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cSparepartRequest.Pk = CInt(idDecrypted)
                If cSparepartRequest.RetrieveSparepartRequest(strErrorMessage) Then
                    lblSparepartRequestCode.Text = cSparepartRequest.Code
                    txtSparepartRequestDate.Text = cSparepartRequest.DateSparepartRequest.ToString("dd MMMM yyyy")
                    ddlVehicleChecker.SelectedValue = cSparepartRequest.FkVehicleChecker
                    ddlEmployee.SelectedValue = cSparepartRequest.FkEmployee
                    ddlDriver.SelectedValue = cSparepartRequest.FkDriver
                    txtDescription.Text = cSparepartRequest.Description

                    Dim cMsVehicle As New MsVehicle
                    cMsVehicle.Pk = CInt(ddlVehicleChecker.SelectedValue)
                    If cMsVehicle.RetrieveVehicle(strErrorMessage) Then
                        lblGarage.Text = cMsVehicle.Garage
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                    End If

                    If cSparepartRequest.Location = "Workshop" Then
                        rbWorkshop.Checked = True
                    ElseIf cSparepartRequest.Location = "Storing" Then
                        rbStoring.Checked = True
                    End If

                    Dim dsDataDetail As New DataSet
                    If cSparepartRequest.RetrieveSparepartRequestDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        If dtDetail.Rows.Count > 0 Then
                            rptData.DataSource = dtDetail
                            rptData.DataBind()
                            'dtDetail.Rows.Add()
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
    Protected Sub ddlVehicleChecker_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlVehicleChecker.SelectedIndexChanged
        Try
            Dim dsData As New DataSet
            Dim cMsVehicle As New MsVehicle
            Dim cTrVehicleChecker As New TrVehicleChecker
            cTrVehicleChecker.Pk = CInt(ddlVehicleChecker.SelectedValue)
            If cTrVehicleChecker.RetrieveVehicleChecker(strErrorMessage) Then
                cMsVehicle.Pk = cTrVehicleChecker.FkVehicle
                If cMsVehicle.RetrieveVehicle(strErrorMessage) Then
                    lblGarage.Text = cMsVehicle.Garage
                End If
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelDriver.Update()
            UpdatePanelVehicleChecker.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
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
            If String.IsNullOrWhiteSpace(txtDescription.Text) Then
                strErrorMessage += "Description Must be Filled In.<br />"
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
                    selectedLocation = rbWorkshop.Text
                ElseIf rbStoring.Checked Then
                    selectedLocation = rbStoring.Text
                End If

                'save process here
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cSparepartRequest.Pk = CInt(idDecrypted)
                cSparepartRequest.Code = lblSparepartRequestCode.Text
                cSparepartRequest.DateSparepartRequest = txtSparepartRequestDate.Text
                cSparepartRequest.FkVehicleChecker = ddlVehicleChecker.SelectedValue
                cSparepartRequest.FkEmployee = ddlEmployee.SelectedValue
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
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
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

                dtDetail.Rows.Add()
                If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                Else
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                End If
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Item") = ddlItem.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Qty") = txtQty.Text
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Remarks") = txtRemarks.Text
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "hideMsgWarning();", True)
                UpdatePanelMessage.Update()

                hdnNo.Value = ""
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
            ddlItem.SelectedValue = hdnItem.Value
            txtQty.Text = lblQty.Text
            hdnNo.Value = lblNo.Text
            txtRemarks.Text = lblRemarks.Text
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            ViewState("Detail_Edit.dtDetail") = dtDetail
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
            Dim lblNo As Label

            hdnItem = e.Item.FindControl("hdnItem")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            lblItemName = e.Item.FindControl("lblItemName")
            lblNo = e.Item.FindControl("lblNo")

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
    End Sub
End Class