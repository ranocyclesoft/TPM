Imports clsTPM
Imports System.IO
Public Class orderemkl_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Private ttlTrucking_Price As Decimal = 0D
    Private ttlTruckingEMKL_Price As Decimal = 0D
    Private ttlCustomEMKL_Price As Decimal = 0D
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
            txtBehandleEMKLPrice.Attributes.Add("readonly", "readonly")
            txtCustomEMKLPrice.Attributes.Add("readonly", "readonly")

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
                LoadCustomer()
                LoadShip()
                LoadEmployee()
                LoadItemGoods()
                LoadDestination()
                LoadVendor()
                LoadUOM()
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
        Dim dtContainer As New DataTable
        dtContainer.Columns.Add("No")
        dtContainer.Columns.Add("Fk_Destination")
        dtContainer.Columns.Add("Type")
        dtContainer.Columns.Add("Container_No")
        dtContainer.Columns.Add("Size")
        dtContainer.Columns.Add("Volume")
        dtContainer.Columns.Add("Uom")
        dtContainer.Columns.Add("Fk_Vendor")
        dtContainer.Columns.Add("Trucking_Price")
        dtContainer.Columns.Add("TruckingEMKL_Price")
        dtContainer.Columns.Add("CustomEMKL_Price")
        dtContainer.Columns.Add("BehandleEMKL_Price")
        dtContainer.Rows.Add()
        ViewState("Detail_New.dtDetail") = dtContainer

        rptData.DataSource = dtContainer
        rptData.DataBind()
    End Sub

    Private Sub LoadCustomer()
        Try
            Dim dsData As New DataSet
            Dim cMsCustomer As New MsCustomer
            If cMsCustomer.RetrieveCustomer(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlCustomerFrom.DataSource = dvData
                ddlCustomerFrom.DataValueField = "Pk_Customer"
                ddlCustomerFrom.DataTextField = "Name_Customer"
                ddlCustomerFrom.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlCustomerFrom.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadShip()
        Try
            Dim dsData As New DataSet
            Dim cMsShip As New MsShip
            If cMsShip.RetrieveShip(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlShip.DataSource = dvData
                ddlShip.DataValueField = "Pk_Ship"
                ddlShip.DataTextField = "Name_Ship"
                ddlShip.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlShip.Items.Insert(0, li)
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
            Dim cEmployee As New MsEmployee
            If cEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ' Apply the filter
                dvData.RowFilter = "Name_Position = 'Messenger' OR Name_Position = 'Admin Messenger'"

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
    Private Sub LoadItemGoods()
        Try
            Dim dsData As New DataSet
            Dim cMsGoods As New MsGoods
            If cMsGoods.RetrieveGoods(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlItemGoods.DataSource = dvData
                ddlItemGoods.DataValueField = "Pk_Goods"
                ddlItemGoods.DataTextField = "Name_Goods"
                ddlItemGoods.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlItemGoods.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDestination()
        Try
            Dim dsData As New DataSet
            Dim cMsDestination As New MsDestination
            If cMsDestination.RetrieveDestination(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlDestination.DataSource = dvData
                ddlDestination.DataValueField = "Pk_Destination"
                ddlDestination.DataTextField = "Name_Destination"
                ddlDestination.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDestination.Items.Insert(0, li)
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadVendor()
        Try
            Dim dsData As New DataSet
            Dim cMsVendor As New MsVendor
            If cMsVendor.RetrieveVendor(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Type_Vendor = 'Trucking'"
                ddlVendor.DataSource = dvData
                ddlVendor.DataValueField = "Pk_Vendor"
                ddlVendor.DataTextField = "Name_Vendor"
                ddlVendor.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVendor.Items.Insert(0, li)
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Private Sub LoadUOM()
        ddlUOM.Items.Add(New ListItem("Please Select", ""))
        ddlUOM.Items.Add(New ListItem("M3", "M3"))
        ddlUOM.Items.Add(New ListItem("Kg", "Kg"))
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            'get file
            Dim sFileDir As String = Server.MapPath("~/dist/uploadfile/")

            'Dim lMaxFileSize As Long = 409600
            Dim sFileNameSPPB As String = ""
            Dim sFileNameSPJM As String = ""
            Dim sFileNameSPBL As String = ""

            If String.IsNullOrEmpty(txtOrderDate.Text) Then
                strErrorMessage += "Order Date Must Be Filled In.<br />"
            End If
            If ddlCustomerFrom.SelectedValue = "0" Then
                strErrorMessage += "No Customer Order Selected.<br />"
            End If
            If ddlShip.SelectedValue = "0" Then
                strErrorMessage += "No Ship Name Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtReceivedDocumentDate.Text) Then
                strErrorMessage += "Received Document Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateMessagerReport.Text) Then
                strErrorMessage += "Date Messager Report Must Be Filled In.<br />"
            End If
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "No Mesenger to Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtAJUNo.Text) Then
                strErrorMessage += "AJU Number Must Be Filled In.<br />"
            End If
            If ddlItemGoods.SelectedValue = "0" Then
                strErrorMessage += "No Item Goods to Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtBLNo.Text) Then
                strErrorMessage += "B/L Number Must Be Filled In.<br />"
            End If
            Dim dtContainer As New DataTable
            dtContainer = ViewState("Detail_New.dtDetail")
            If dtContainer.Rows.Count <= 1 Then
                strErrorMessage += "Container Detail Must be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim cOrderEMKL As New TrOrderEMKL
                cOrderEMKL.Code = "-"
                cOrderEMKL.DateOrderDocument = txtOrderDate.Text
                cOrderEMKL.FkCustomerFrom = ddlCustomerFrom.SelectedValue
                cOrderEMKL.NameCustomerPartners = txtNameCustomerPartners.Text
                cOrderEMKL.FkShip = ddlShip.SelectedValue
                cOrderEMKL.Track = ddlTrack.SelectedValue
                cOrderEMKL.DateReceivedDocument = txtReceivedDocumentDate.Text
                cOrderEMKL.DateMessangerReport = txtDateMessagerReport.Text
                cOrderEMKL.FkEmployee = ddlEmployee.SelectedValue
                cOrderEMKL.TypeContainer = ddlContainerType.SelectedValue
                cOrderEMKL.AJUNo = Trim(txtAJUNo.Text)
                cOrderEMKL.FkItemGoods = ddlItemGoods.SelectedValue
                cOrderEMKL.BLNo = Trim(txtBLNo.Text)
                cOrderEMKL.InvoiceNo = Trim(txtInvoiceNo.Text)
                cOrderEMKL.SPPB = ""
                cOrderEMKL.SPJM = ""
                cOrderEMKL.SPBL = ""
                cOrderEMKL.Status = "On Process"
                cOrderEMKL.Description = Trim(txtDescription.Text)
                cOrderEMKL.TotalTruckingPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingPrice"), Label).Text
                cOrderEMKL.TotalTruckingEMKLPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingEMKLPrice"), Label).Text
                cOrderEMKL.TotalCustomEMKLPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalCustomEMKLPrice"), Label).Text
                cOrderEMKL.TotalBehandleEMKLPrice = 0
                cOrderEMKL.dtDetail = ViewState("Detail_New.dtDetail")
                cOrderEMKL.PICBy = Session("Username")
                cOrderEMKL.PICBranch = Session("BranchId")
                cOrderEMKL.PICPosition = Session("PositionId")
                If cOrderEMKL.CreateOrderEMKL(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Create New"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Create New " & ddlCustomerFrom.SelectedItem.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully saved " + ddlCustomerFrom.SelectedItem.Text + " to database."
                    Response.Redirect("orderemkl_view")
                Else
                    ContainerTypeCondition()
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
            dtDetail = ViewState("Detail_New.dtDetail")

            If ddlDestination.SelectedValue = "0" Then
                strErrorMessage += "No Destination to Selected.<br />"
            End If
            If ddlSize.SelectedValue = "0" Then
                strErrorMessage += "No Size to Selected.<br />"
            End If

            If ddlSize.SelectedValue = "LCL" Then
                If String.IsNullOrWhiteSpace(txtVolume.Text) Then
                    strErrorMessage += "Volume Must Be Filled In.<br />"
                End If
                If ddlVendor.SelectedValue = "0" Then
                    strErrorMessage += "No Vendor to Selected.<br />"
                End If
            Else
                If ddlType.SelectedValue = "Container" Then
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
                End If
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                ContainerTypeCondition()
                Dim stript = $"showMsgWarning('{strErrorMessage}');"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
                UpdatePanelMessage.Update()
            Else
                Dim containerNo As String = ""
                Dim customNextPrice As Decimal
                Dim truckingEMKLNextPrice As Decimal
                Dim strfilter As String = ""
                Dim newTotal As New DataTable

                If ddlContainerType.SelectedValue = "Full Container Load" And ddlType.SelectedValue = "Container" Then
                    containerNo = txtFirst3.Text & "" & txtU.Text & "" & txtLast7.Text
                    strfilter = "Container_No = '" & containerNo & "' AND Size = '" & ddlSize.SelectedValue & "'"
                    Dim foundRows() As DataRow = dtDetail.Select(strfilter)
                    'change next price
                    If foundRows.Length > 0 Then
                        customNextPrice = CDec(ViewState("CustomNextPrice"))
                        truckingEMKLNextPrice = CDec(ViewState("TruckingEMKLNextPrice"))
                        txtTruckingEMKLPrice.Text = CDec(ViewState("TruckingEMKLNextPrice"))
                        txtCustomEMKLPrice.Text = CDec(ViewState("CustomNextPrice"))
                    Else
                        truckingEMKLNextPrice = CDec(txtTruckingEMKLPrice.Text)
                        customNextPrice = CDec(txtCustomEMKLPrice.Text)
                    End If
                Else
                    strfilter = "Fk_Destination = '" & ddlDestination.SelectedValue & "'"
                End If

                ' cek item id ready, if not ready add new else update
                If dtDetail.Rows.Count > 1 Then
                    'delete table by fk item lalu insert kembali
                    ' Define the target ID to delete 
                    ' Find the row using the Primary Key
                    Dim targetRow() As DataRow = dtDetail.Select(strfilter)
                    ' Verify a matching row was found before deleting
                    If targetRow.Length > 0 Then
                        strErrorMessage = "There are already container no"
                        Dim stript = $"vendorChange('{ddlType.SelectedValue}');showMsgWarning('{strErrorMessage}');"
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
                        UpdatePanelMessage.Update()
                        Exit Sub
                        'For Each row As DataRow In targetRow
                        '    row.Delete()
                        'Next
                        'If dtDetail.Rows.Count = 1 Then
                        '    dtDetail.Rows.Add()
                        'End If

                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_no") = containerNo
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Size") = ddlSize.SelectedValue
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Volume") = IIf(Trim(txtVolume.Text) = "", 0, txtVolume.Text)
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Uom") = ddlUOM.SelectedValue
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Vendor") = ddlVendor.SelectedValue
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Trucking_Price") = String.Format("{0, 0:n0}", Trim(txtTruckingPrice.Text))
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("TruckingEMKL_Price") = IIf(ddlSize.SelectedValue = "LCL", String.Format("{0, 0:n0}", txtTruckingEMKLPrice.Text), String.Format("{0, 0:n0}", truckingEMKLNextPrice))
                        'dtDetail.Rows(dtDetail.Rows.Count - 1).Item("CustomEMKL_Price") = String.Format("{0, 0:n0}", customNextPrice)
                    Else
                        If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        Else
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                        End If
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_no") = containerNo
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Size") = ddlSize.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Volume") = IIf(Trim(txtVolume.Text) = "", 0, txtVolume.Text)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Uom") = ddlUOM.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Vendor") = ddlVendor.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Trucking_Price") = String.Format("{0, 0:n0}", Trim(txtTruckingPrice.Text))
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("TruckingEMKL_Price") = IIf(ddlSize.SelectedValue = "LCL", String.Format("{0, 0:n0}", txtTruckingEMKLPrice.Text), String.Format("{0, 0:n0}", truckingEMKLNextPrice))
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("CustomEMKL_Price") = String.Format("{0, 0:n0}", customNextPrice)

                    End If
                Else
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_no") = containerNo
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Size") = ddlSize.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Volume") = IIf(Trim(txtVolume.Text) = "", 0, txtVolume.Text)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Uom") = ddlUOM.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Vendor") = ddlVendor.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Trucking_Price") = String.Format("{0, 0:n0}", Trim(txtTruckingPrice.Text))
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("TruckingEMKL_Price") = IIf(ddlSize.SelectedValue = "LCL", String.Format("{0, 0:n0}", txtTruckingEMKLPrice.Text), String.Format("{0, 0:n0}", truckingEMKLNextPrice))
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("CustomEMKL_Price") = String.Format("{0, 0:n0}", customNextPrice)
                End If

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "vendorChange", "enableSaveButton()", True)
                hdnNo.Value = ""
                txtFirst3.Text = ""
                txtLast7.Text = ""
                ddlUOM.SelectedValue = ""
                ddlVendor.SelectedValue = "0"
                ddlDestination.SelectedValue = "0"
                dtDetail.DefaultView.Sort = "No ASC"
                dtDetail = dtDetail.DefaultView.ToTable()
                rptData.DataSource = dtDetail
                rptData.DataBind()
                dtDetail.Rows.Add()
                ViewState("Detail_New.dtDetail") = dtDetail
                ContainerTypeCondition()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();changedTrack();iniDatatable();clearPrice();", True)
                UpdatePanel2.Update()
            End If
        Catch ex As Exception
            ContainerTypeCondition()
            Dim stript = $"showMsgWarning('{strErrorMessage}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            UpdatePanelMessage.Update()
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        Dim lblNo As Label
        Dim hdnDestination As HiddenField
        Dim hdnVendor As HiddenField
        Dim lblType As Label
        Dim lblContainerNo As Label
        Dim lblSize As Label
        Dim lblVolume As Label
        Dim lblUom As Label
        Dim lblTruckingPrice As Label
        Dim lblTruckingEMKLPrice As Label
        Dim lblCustomEMKLPrice As Label
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        lblNo = e.Item.FindControl("lblNo")
        lblType = e.Item.FindControl("lblType")
        hdnDestination = e.Item.FindControl("hdnDestination")
        hdnVendor = e.Item.FindControl("hdnVendor")
        lblContainerNo = e.Item.FindControl("lblContainerNo")
        lblSize = e.Item.FindControl("lblSize")
        lblVolume = e.Item.FindControl("lblVolume")
        lblUom = e.Item.FindControl("lblUom")
        lblTruckingPrice = e.Item.FindControl("lblTruckingPrice")
        lblTruckingEMKLPrice = e.Item.FindControl("lblTruckingEMKLPrice")
        lblCustomEMKLPrice = e.Item.FindControl("lblCustomEMKLPrice")

        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        Dim dtDetail As New DataTable
        dtDetail = ViewState("Detail_New.dtDetail")

        If e.CommandName = "Edit" Then
            ContainerTypeCondition()
            hdnNo.Value = lblNo.Text
            If Not String.IsNullOrEmpty(lblType.Text) Then
                If lblType.Text = "Container" Then
                    If Not String.IsNullOrEmpty(lblContainerNo.Text) Then
                        txtFirst3.Text = lblContainerNo.Text.Substring(0, 3)
                        txtLast7.Text = Right(lblContainerNo.Text, 7)
                    Else
                        txtFirst3.Text = ""
                        txtLast7.Text = ""
                    End If
                Else
                    Dim stript = $"vendorChange('{ddlType.SelectedValue}');"
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "vendorChange", stript, True)
                    UpdatePanel4.Update()
                End If
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "vendorChange", "disableSaveButton()", True)
            ddlSize.SelectedValue = lblSize.Text
            ddlType.SelectedValue = lblType.Text
            ddlDestination.SelectedValue = hdnDestination.Value
            txtTruckingPrice.Text = String.Format("{0, 0:n0}", lblTruckingPrice.Text)
            txtTruckingEMKLPrice.Text = String.Format("{0, 0:n0}", lblTruckingEMKLPrice.Text)
            txtCustomEMKLPrice.Text = String.Format("{0, 0:n0}", lblCustomEMKLPrice.Text)
            txtVolume.Text = lblVolume.Text
            ddlUOM.SelectedValue = lblUom.Text
            ddlVendor.SelectedValue = hdnVendor.Value
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            ViewState("Detail_New.dtDetail") = dtDetail
            rptData.DataSource = dtDetail
            rptData.DataBind()
        Else
            ContainerTypeCondition()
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
        Dim lblTruckingPrice As Label
        Dim lblTruckingEMKLPrice As Label
        Dim lblCustomEMKLPrice As Label
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblContainerNo As Label
            Dim lblDestination As Label
            Dim lblVendor As Label
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblDestination = e.Item.FindControl("lblDestination")
            lblVendor = e.Item.FindControl("lblVendor")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            lblTruckingPrice = e.Item.FindControl("lblTruckingPrice")
            lblTruckingEMKLPrice = e.Item.FindControl("lblTruckingEMKLPrice")
            lblCustomEMKLPrice = e.Item.FindControl("lblCustomEMKLPrice")

            Dim hdnDestination As HiddenField
            Dim hdnVendor As HiddenField

            hdnDestination = e.Item.FindControl("hdnDestination")
            hdnVendor = e.Item.FindControl("hdnVendor")

            ttlTrucking_Price = ttlTrucking_Price + CDec(IIf(lblTruckingPrice.Text = "", 0, lblTruckingPrice.Text))
            ttlTruckingEMKL_Price = ttlTruckingEMKL_Price + CDec(IIf(lblTruckingEMKLPrice.Text = "", 0, lblTruckingEMKLPrice.Text))
            ttlCustomEMKL_Price = ttlCustomEMKL_Price + CDec(IIf(lblCustomEMKLPrice.Text = "", 0, lblCustomEMKLPrice.Text))

            Dim dsData As New DataSet
            Dim cMsDestination As New MsDestination
            cMsDestination.Pk = IIf(hdnDestination.Value = "", 0, hdnDestination.Value)
            If cMsDestination.RetrieveDestination(strErrorMessage) Then
                lblDestination.Text = cMsDestination.Name
            End If

            Dim cMsVendor As New MsVendor
            cMsVendor.Pk = IIf(hdnVendor.Value = "", 0, hdnVendor.Value)
            If cMsVendor.RetrieveVendor(strErrorMessage) Then
                lblVendor.Text = cMsVendor.Name
            End If

            If String.IsNullOrEmpty(hdnDestination.Value) Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            End If

            If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                btnEdit.Visible = False
            End If
        End If
        If e.Item.ItemType = ListItemType.Footer Then
            Dim lblTotalTruckingPrice As Label = TryCast(e.Item.FindControl("lblTotalTruckingPrice"), Label)
            Dim lblTotalTruckingEMKLPrice As Label = TryCast(e.Item.FindControl("lblTotalTruckingEMKLPrice"), Label)
            Dim lblTotalCustomEMKLPrice As Label = TryCast(e.Item.FindControl("lblTotalCustomEMKLPrice"), Label)
            Dim lblTotalBehandleEMKLPrice As Label = TryCast(e.Item.FindControl("lblTotalBehandleEMKLPrice"), Label)
            If lblTotalTruckingPrice.Text IsNot Nothing Then
                lblTotalTruckingPrice.Text = String.Format("{0, 0:n0}", ttlTrucking_Price)
            End If
            If lblTotalTruckingEMKLPrice.Text IsNot Nothing Then
                lblTotalTruckingEMKLPrice.Text = String.Format("{0, 0:n0}", ttlTruckingEMKL_Price)
            End If
            If lblTotalCustomEMKLPrice.Text IsNot Nothing Then
                lblTotalCustomEMKLPrice.Text = String.Format("{0, 0:n0}", ttlCustomEMKL_Price)
            End If
        End If
    End Sub

    Private Sub callPrice()
        Dim cMsTruckingPrice As New MsTruckingPrice
        Dim cMsTruckingEMKLPrice As New MsTruckingEMKLPrice
        If ddlDestination.SelectedValue = "0" Then
            Dim stript_ = $"showMsgWarning('No Destination to Selected');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript_, True)
            UpdatePanelMessage.Update()
        Else
            'get price
            cMsTruckingPrice.FkCustomerFrom = ddlCustomerFrom.SelectedValue
            cMsTruckingPrice.Size = ddlSize.SelectedValue
            cMsTruckingPrice.FkDestination = ddlDestination.SelectedValue
            If cMsTruckingPrice.RetrieveTruckingPriceByFkCustomer(strErrorMessage) = False Then
                'call error to js
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            cMsTruckingEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
            cMsTruckingEMKLPrice.Size = ddlSize.SelectedValue
            cMsTruckingEMKLPrice.FkDestination = ddlDestination.SelectedValue
            cMsTruckingEMKLPrice.Type = ddlType.SelectedValue
            cMsTruckingEMKLPrice.Uom = ddlUOM.SelectedValue
            If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceByFkCustomer(strErrorMessage) = False Then
                'call error to js
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If
        End If

        Dim cMsCustomEMKLPrice As New MsCustomEMKLPrice
        cMsCustomEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
        cMsCustomEMKLPrice.Size = ddlSize.SelectedValue
        If cMsCustomEMKLPrice.RetrieveCustomEMKLByFkCustomer(strErrorMessage) = False Then
            'call error to js
            pnlWarning.Visible = True
            lblWarning.Text = strErrorMessage
            Exit Sub
        End If

        Dim cMsBehandle As New MsBehandleEMKLPrice
        cMsBehandle.FkCustomer = ddlCustomerFrom.SelectedValue
        cMsBehandle.Size = ddlSize.SelectedValue
        If ddlContainerType.SelectedValue = "LCL" Then
            If ddlTrack.SelectedValue = "Red" Then
                'If cMsBehandle.RetrieveBehandleEMKLPriceByFkCustomer(strErrorMessage) = False Then
                '    pnlWarning.Visible = True
                '    lblWarning.Text = strErrorMessage
                '    Exit Sub
                'End If
            End If
        End If

        ' cek datatable harga selanjutnya
        Dim dtContainer As New DataTable
        Dim Size As String = ""
        Dim TruckingEMKLPrice As Decimal
        Dim CustomEMKLPrice As Decimal
        dtContainer = ViewState("Detail_New.dtDetail")

        'get size
        For Each row As DataRow In dtContainer.Rows
            If ddlDestination.SelectedValue = row("Fk_Destination").ToString() Then
                Size = row("Size").ToString()
            End If
        Next

        TruckingEMKLPrice = cMsTruckingEMKLPrice.Price
        CustomEMKLPrice = cMsCustomEMKLPrice.CustomFirst
        'jika size sama maka harga selanjutnya
        If cMsTruckingEMKLPrice.Size = Size And cMsTruckingEMKLPrice.FkDestination = CInt(ddlDestination.SelectedValue) Then
            TruckingEMKLPrice = cMsTruckingEMKLPrice.NextPrice
            CustomEMKLPrice = cMsCustomEMKLPrice.CustomNext
        End If

        ViewState("TruckingEMKLPrice") = cMsTruckingEMKLPrice.Price
        ViewState("TruckingEMKLNextPrice") = cMsTruckingEMKLPrice.NextPrice
        ViewState("CustomNextPrice") = cMsCustomEMKLPrice.CustomNext
        ViewState("MinVolume") = cMsTruckingEMKLPrice.MinVolume
        ViewState("Range") = cMsTruckingEMKLPrice.Range
        Dim stript = $"callPrice({cMsTruckingPrice.Price},{TruckingEMKLPrice},{CustomEMKLPrice},{cMsBehandle.Price});"
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", stript, True)
        UpdatePanel1.Update()
    End Sub

    Protected Sub ddlDestination_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlDestination.SelectedIndexChanged
        Try
            callPrice()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelMessage.Update()
        End Try
    End Sub
    Protected Sub ddlSize_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSize.SelectedIndexChanged
        Try
            callPrice()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelMessage.Update()
        End Try
    End Sub

    Protected Sub ddlContainerType_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlContainerType.SelectedIndexChanged
        Try
            ContainerTypeCondition()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();changedTrack();", True)
            UpdatePanelMessage.Update()
        End Try
    End Sub
    Protected Sub ddlType_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlType.SelectedIndexChanged
        Try
            Dim stript = $"vendorChange('{ddlType.SelectedValue}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "vendorChange", stript, True)
            UpdatePanelMessage.Update()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelMessage.Update()
        End Try
    End Sub
    Private Sub ContainerTypeCondition()
        ddlSize.Items.Clear()
        ddlType.Items.Clear()
        If ddlContainerType.SelectedValue = "Full Container Load" Then
            ddlSize.Items.Add(New ListItem("Please Select", "0"))
            ddlSize.Items.Add(New ListItem("20", "20"))
            ddlSize.Items.Add(New ListItem("40", "40"))

            ddlType.Items.Add(New ListItem("Please Select", ""))
            ddlType.Items.Add(New ListItem("Container", "Container"))
            ddlType.Items.Add(New ListItem("Lowbed", "Lowbed"))

            ddlUOM.Items.Add(New ListItem("Please Select", ""))
            ddlUOM.Attributes.Add("readonly", "readonly")
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "hideCondition", "hideCondition();changedTrack();", True)
        ElseIf ddlContainerType.SelectedValue = "Less Container Load" Then
            ddlSize.Items.Add(New ListItem("LCL", "LCL"))
            ddlType.Items.Add(New ListItem("Please Select", ""))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "showCondition", "showCondition();changedTrack();", True)
        Else
            ddlSize.Items.Add(New ListItem("", ""))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "hideCondition", "hideCondition();changedTrack();", True)
        End If

        UpdatePanel1.Update()
        UpdatePanel3.Update()
        UpdatePanel4.Update()
        UpdatePanel5.Update()
        UpdatePanel6.Update()
    End Sub

    Protected Sub txtVolume_OnTextChanged(sender As Object, e As EventArgs)
        Try
            callPrice()

            'example :
            ' 1. Tentukan jenis Uom -> Kg
            ' 2. Ambil Min. Volume, harga awal, harga selanjutnya dari database dan Volume dari input 
            ' dari db min. 100 Kg, dari input user 120 Kg, harga awal = 1.000.000, harga Selanjutnya = 500.000
            '3. x = Min. volume, y = volume input, hgA = Harga Awal, hgSel = Harga Selanjutnya ||  x = 100, y = 120, hgA = 100.000, hgSel = 50.000
            '4. Ambil Nilai Range, r = 5
            'sisa qty dari harga awal adalah dibagi range, maka 20/5 = 4 * hgSel = 4 * 500.000 = 2.000.000
            ' Total Harga = 1.000.000 + 2.000.000 = 3.000.000

            'Tentukan Harga Pertama
            Dim MinVolume As Int64
            Dim NextVolume As Int64
            Dim EmklNextPrice As Decimal
            Dim TruckingEmklPrice As Decimal
            MinVolume = CInt(ViewState("MinVolume"))
            NextVolume = CInt(txtVolume.Text) - MinVolume
            'hitung harga awal

            If NextVolume > 0 And MinVolume > 0 Then
                'maka ada hitung next volume 
                EmklNextPrice = (NextVolume / CInt(ViewState("Range"))) * CDec(ViewState("TruckingEMKLNextPrice"))
            End If
            TruckingEmklPrice = String.Format("{0, 0:n0}", CDec(ViewState("TruckingEMKLPrice")) + EmklNextPrice)

            Dim stript = $"changeTruckingEmklPrice('{TruckingEmklPrice}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "EmklPrice", stript, True)
            ContainerTypeCondition()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();changedTrack();", True)
            UpdatePanelMessage.Update()
        End Try
    End Sub
    Protected Sub ddlUOM_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlUOM.SelectedIndexChanged
        Try
            callPrice()
            'example :
            ' 1. Tentukan jenis Uom -> Kg
            ' 2. Ambil Min. Volume, harga awal, harga selanjutnya dari database dan Volume dari input 
            ' dari db min. 100 Kg, dari input user 120 Kg, harga awal = 1.000.000, harga Selanjutnya = 500.000
            '3. x = Min. volume, y = volume input, hgA = Harga Awal, hgSel = Harga Selanjutnya ||  x = 100, y = 120, hgA = 100.000, hgSel = 50.000
            '4. Ambil Nilai Range, r = 5
            'sisa qty dari harga awal adalah dibagi range, maka 20/5 = 4 * hgSel = 4 * 500.000 = 2.000.000
            ' Total Harga = 1.000.000 + 2.000.000 = 3.000.000

            'Tentukan Harga Pertama
            'Dim MinVolume As Int64
            'Dim NextVolume As Int64
            'Dim EmklNextPrice As Decimal
            'MinVolume = CInt(ViewState("MinVolume"))
            'NextVolume = CInt(txtVolume.Text) - MinVolume
            ''hitung harga awal

            'If NextVolume > 0 And MinVolume > 0 Then
            '    'maka ada hitung next volume 
            '    EmklNextPrice = (NextVolume / CInt(ViewState("Range"))) * CDec(ViewState("TruckingEMKLNextPrice"))
            'End If
            'txtTruckingEMKLPrice.Text = String.Format("{0, 0:n0}", CDec(ViewState("TruckingEMKLPrice")) + EmklNextPrice)
            'UpdatePanel6.Update()
            ContainerTypeCondition()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelMessage.Update()
        End Try
    End Sub

End Class