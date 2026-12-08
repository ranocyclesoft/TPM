Imports clsTPM
Imports System.IO
Public Class order_truckingcoil_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cOrderTruckingCoil As New TrOrderTruckingCoil
    Dim cTrOrderEMKL As New TrOrderEMKL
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

            txtAJUNo.Attributes.Add("readonly", "readonly")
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
                LoadDriver()
                LoadVehicle()
                LoadDepo()
                LoadDestination()
                LoadOrderEMKL()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderTruckingCoil.Pk = CInt(idDecrypted)
                If cOrderTruckingCoil.RetrieveOrderTruckingCoil(strErrorMessage) Then
                    lblOrderCode.Text = cOrderTruckingCoil.Code
                    txtOrderDate.Text = cOrderTruckingCoil.DateOrder.ToString("dd MMMM yyyy")
                    txtExecuteDate.Text = cOrderTruckingCoil.ExecuteDateOrder.ToString("dd MMMM yyyy")
                    ddlImportOrderNo.SelectedValue = cOrderTruckingCoil.ImportOrderNo
                    ddlServiceOrderType.SelectedValue = cOrderTruckingCoil.TypeServiceOrder

                    If ddlServiceOrderType.SelectedValue = "Trucking" Then
                        txtOrderNo.Enabled = False
                        txtAJUNo.Enabled = True
                        ddlTypeCoil.SelectedValue = "0"
                        ddlTypeCoil.Enabled = False
                        txtHeavy.Text = ""
                        txtOrderNo.Text = ""
                        ddlGarasi.Items.Add(New ListItem("TPM", "TPM"))
                        ddlGarasi.Items.Add(New ListItem("TPE", "TPE"))
                        ddlGarasi.Enabled = True
                        txtHeavy.Enabled = False

                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "serviceOrder", "serviceOrderTypeTrucking();", True)
                    Else
                        txtOrderNo.Enabled = True
                        txtAJUNo.Enabled = False
                        txtAJUNo.Text = ""
                        ddlGarasi.Items.Add(New ListItem("COIL", "COIL"))
                        ddlGarasi.Enabled = False
                        txtHeavy.Enabled = True
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "serviceOrder", "serviceOrderTypeCoil();", True)

                    End If

                    ddlEMKLType.SelectedValue = cOrderTruckingCoil.TypeEMKL
                    ddlGarasi.SelectedValue = cOrderTruckingCoil.Garasi
                    ddlDriver.SelectedValue = cOrderTruckingCoil.FkDriver
                    If cOrderTruckingCoil.isConductor Then
                        chbIsConductor.Checked = True
                    Else
                        chbIsConductor.Checked = False
                    End If
                    ddlVehicle.SelectedValue = cOrderTruckingCoil.FkVehicle
                    ddlCustomerFrom.SelectedValue = cOrderTruckingCoil.FkCustomerFrom
                    ddlCustomerTo.SelectedValue = cOrderTruckingCoil.FkCustomerTo
                    ddlNgepokType.SelectedValue = cOrderTruckingCoil.NgepokType
                    ddlDestination.SelectedValue = cOrderTruckingCoil.FkDestination

                    If ddlDestination.SelectedValue <> "0" Then
                        ddlNgepokType.SelectedValue = "Kosongan"
                    Else
                        ddlNgepokType.SelectedValue = "Isi"
                    End If
                    txtHeavy.Text = cOrderTruckingCoil.Heavy
                    ddlTypeCoil.SelectedValue = cOrderTruckingCoil.TypeCoil
                    txtAJUNo.Text = cOrderTruckingCoil.AJUNo
                    txtOrderNo.Text = cOrderTruckingCoil.OrderNo
                    ddlDepo.SelectedValue = cOrderTruckingCoil.FkDepo
                    txtLoadingPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.LoadingPrice)
                    cOrderTruckingCoil.isOvertime = cOrderTruckingCoil.isOvertime
                    chkOverTime.Checked = cOrderTruckingCoil.isOvertime
                    chkRounduse.Checked = cOrderTruckingCoil.isRounduse
                    chkChargeStay.Checked = cOrderTruckingCoil.isChargeStay
                    txtEscorterd.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Escorterd)
                    txtMel.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Mel)
                    txtPocketMoney.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.PocketMoney)
                    txtUJPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.UJPrice)
                    txtUJRefundPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.UJRefundPrice)
                    ddlExim.SelectedValue = cOrderTruckingCoil.Exim
                    txtDescription.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Description)
                    hdnSize.Value = cOrderTruckingCoil.Size
                    Dim dsDataDetail As New DataSet
                    If cOrderTruckingCoil.RetrieveOrderTruckingCoilDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail
                        If cOrderTruckingCoil.TypeEMKL = "External" Then
                            dtDetail.Rows.Add()
                            rptData2.DataSource = dtDetail
                            rptData2.DataBind()
                            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ActiveTab", "ActiveTabExternal();", True)
                        ElseIf cOrderTruckingCoil.TypeEMKL = "Internal" Then
                            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ActiveTab", "ActiveTabInternal();", True)
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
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
                ddlDriver.Items.Insert(0, li)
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
                ddlCustomerFrom.DataSource = dvData
                ddlCustomerFrom.DataValueField = "Pk_Customer"
                ddlCustomerFrom.DataTextField = "Name_Customer"
                ddlCustomerFrom.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlCustomerFrom.Items.Insert(0, li)

                ddlCustomerTo.DataSource = dvData
                ddlCustomerTo.DataValueField = "Pk_Customer"
                ddlCustomerTo.DataTextField = "Name_Customer"
                ddlCustomerTo.DataBind()

                Dim lii As ListItem = New ListItem()
                lii.Text = "Please Select"
                lii.Value = "0"
                ddlCustomerTo.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDepo()
        Try
            Dim dsData As New DataSet
            Dim cMsDepo As New MsDepo
            If cMsDepo.RetrieveDepo(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlDepo.DataSource = dvData
                ddlDepo.DataValueField = "Pk_Depo"
                ddlDepo.DataTextField = "Name_Depo"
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
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadOrderEMKL()
        Try
            Dim dsData As New DataSet
            Dim cTrOrderEMKL As New TrOrderEMKL
            If cTrOrderEMKL.RetrieveOrderEMKLDispatcher(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlImportOrderNo.DataSource = dvData
                ddlImportOrderNo.DataValueField = "Pk_OrderEMKL"
                ddlImportOrderNo.DataTextField = "OrderNo"
                ddlImportOrderNo.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlImportOrderNo.Items.Insert(0, li)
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
            dtDetail = ViewState("Detail_Edit.dtDetail")

            If String.IsNullOrWhiteSpace(txtFirst3.Text) Then
                strErrorMessage += "First Container No. Be Filled In.<br />"
            End If
            If Not String.IsNullOrWhiteSpace(txtFirst3.Text) Then
                If txtFirst3.Text.Length < 3 Then
                    strErrorMessage += "First Container No. Must Be 3 Character.<br />"
                End If
            End If
            If String.IsNullOrWhiteSpace(txtLast7.Text) Then
                strErrorMessage += "Last Container No Be Filled In.<br />"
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
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData2.DataSource = dtDetail
                rptData2.DataBind()
                txtFirst3.Text = ""
                txtLast7.Text = ""
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ActiveTab", "ActiveTabExternal()", True)

            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""

            Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
            idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
            cOrderTruckingCoil.Pk = CInt(idDecrypted)

            If String.IsNullOrEmpty(txtOrderDate.Text) Then
                strErrorMessage += "Order Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtExecuteDate.Text) Then
                strErrorMessage += "Execute Date Must Be Filled In.<br />"
            End If
            If ddlDriver.SelectedValue = "0" Then
                strErrorMessage += "No Driver Selected.<br />"
            End If
            If ddlVehicle.SelectedValue = "0" Then
                strErrorMessage += "No Vehicle Selected.<br />"
            End If
            If ddlCustomerFrom.SelectedValue = "0" Then
                strErrorMessage += "No Customer Order to Selected.<br />"
            End If
            If ddlCustomerTo.SelectedValue = "0" Then
                strErrorMessage += "No Customer to Selected.<br />"
            End If
            If ddlCustomerFrom.SelectedValue = ddlCustomerTo.SelectedValue Then
                strErrorMessage += "Customer order & Customer to must be different.<br />"
            End If
            If ddlDestination.SelectedValue = "0" Then
                strErrorMessage += "No Destination Selected.<br />"
            End If
            If ddlDepo.SelectedValue = "0" Then
                strErrorMessage += "No Depo to Selected.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtMel.Text) Then
                strErrorMessage += "Mel Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtPocketMoney.Text) Then
                strErrorMessage += "Pocket Money Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtUJPrice.Text) Then
                strErrorMessage += "UJ Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtUJRefundPrice.Text) Then
                strErrorMessage += "UJ Refund Price Must Be Filled In.<br />"
            End If
            If ddlExim.SelectedValue = "0" Then
                strErrorMessage += "No Exim to Selected.<br />"
            End If
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")
            If ddlServiceOrderType.SelectedValue = "Trucking" Then
                If ddlEMKLType.SelectedValue = "External" Then
                    If ViewState("Detail_Edit.dtDetail") IsNot Nothing Then
                        dtDetail = ViewState("Detail_Edit.dtDetail")
                        If dtDetail.Rows.Count <= 1 Then
                            strErrorMessage += "Order Detail Must be Filled In.<br />"
                        End If
                    Else
                        strErrorMessage += "Order Detail Must be Filled In.<br />"
                    End If
                End If
            ElseIf ddlServiceOrderType.SelectedValue = "Trucking" Then
                If ddlEMKLType.SelectedValue = "Internal" Then
                    If ddlImportOrderNo.SelectedValue = "0" Then
                        strErrorMessage += "No Order No to Selected.<br />"
                    End If
                    If cOrderTruckingCoil.CheckOrderTruckingCoil(strErrorMessage) Then
                        If cOrderTruckingCoil.Result <> cOrderTruckingCoil.Pk Or cOrderTruckingCoil.Result <> 0 Then
                            strErrorMessage += ddlImportOrderNo.SelectedItem.Text + " already exist. Please insert different Order No"
                        End If
                    End If
                End If

            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                cOrderTruckingCoil.Code = lblOrderCode.Text
                cOrderTruckingCoil.DateOrder = Trim(txtOrderDate.Text)
                cOrderTruckingCoil.ExecuteDateOrder = Trim(txtExecuteDate.Text)
                cOrderTruckingCoil.ImportOrderNo = Trim(ddlImportOrderNo.SelectedValue)
                cOrderTruckingCoil.TypeServiceOrder = Trim(ddlServiceOrderType.SelectedValue)
                cOrderTruckingCoil.TypeEMKL = Trim(ddlEMKLType.SelectedValue)
                cOrderTruckingCoil.Garasi = Trim(ddlGarasi.SelectedValue)
                cOrderTruckingCoil.FkDriver = Trim(ddlDriver.SelectedValue)
                If chbIsConductor.Checked Then
                    cOrderTruckingCoil.isConductor = 1
                Else
                    cOrderTruckingCoil.isConductor = 0
                End If
                cOrderTruckingCoil.FkVehicle = Trim(ddlVehicle.SelectedValue)
                cOrderTruckingCoil.FkCustomerFrom = Trim(ddlCustomerFrom.SelectedValue)
                cOrderTruckingCoil.FkCustomerTo = Trim(ddlCustomerTo.SelectedValue)
                cOrderTruckingCoil.NgepokType = Trim(ddlNgepokType.SelectedValue)
                cOrderTruckingCoil.FkDestination = Trim(ddlDestination.SelectedValue)
                cOrderTruckingCoil.Size = hdnSize.Value
                cOrderTruckingCoil.Heavy = IIf(txtHeavy.Text = "", 0, txtHeavy.Text)
                cOrderTruckingCoil.TypeCoil = Trim(ddlTypeCoil.SelectedValue)
                cOrderTruckingCoil.AJUNo = Trim(txtAJUNo.Text)
                cOrderTruckingCoil.OrderNo = Trim(txtOrderNo.Text)
                cOrderTruckingCoil.FkDepo = Trim(ddlDepo.SelectedValue)
                cOrderTruckingCoil.LoadingPrice = txtLoadingPrice.Text
                cOrderTruckingCoil.isRounduse = chkRounduse.Checked
                cOrderTruckingCoil.Rounduse = 0
                cOrderTruckingCoil.isOvertime = chkOverTime.Checked
                cOrderTruckingCoil.Overtime = 0
                cOrderTruckingCoil.isChargeStay = chkChargeStay.Checked
                cOrderTruckingCoil.ChargeStay = 0
                cOrderTruckingCoil.Escorterd = txtEscorterd.Text
                cOrderTruckingCoil.Mel = txtMel.Text
                cOrderTruckingCoil.PocketMoney = txtPocketMoney.Text
                cOrderTruckingCoil.UJPrice = txtUJPrice.Text
                cOrderTruckingCoil.UJRefundPrice = txtUJRefundPrice.Text
                cOrderTruckingCoil.Status = "On Process"
                cOrderTruckingCoil.Exim = ddlExim.SelectedValue
                cOrderTruckingCoil.Description = Trim(txtDescription.Text)
                cOrderTruckingCoil.Garasi = IIf(ddlGarasi.SelectedValue = "", "COIL", ddlGarasi.SelectedValue)
                cOrderTruckingCoil.dtDetail = dtDetail
                cOrderTruckingCoil.PICBy = Session("Username")
                cOrderTruckingCoil.PICBranch = Session("BranchId")
                cOrderTruckingCoil.PICPosition = Session("PositionId")
                If cOrderTruckingCoil.EditOrderTruckingCoil(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & ddlCustomerFrom.SelectedItem.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved Order Number " + ddlCustomerFrom.SelectedItem.Text + " to database."
                    Response.Redirect("order_truckingcoil_view")
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message

            If ddlEMKLType.SelectedValue = "Internal" Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ActiveTab", "ActiveTabInternal()", True)
            Else
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ActiveTab", "ActiveTabExternal()", True)
            End If

        End Try
    End Sub
    Protected Sub ddlEMKLType_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlEMKLType.SelectedIndexChanged
        Try
            If ddlEMKLType.SelectedValue = "Internal" Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ActiveTab", "ActiveTabInternal()", True)
                LoadOrderEMKL()

                ViewState("Detail_Edit.dtDetail") = ""
                Dim dtDetail As New DataTable
                dtDetail.Columns.Add("No")
                dtDetail.Columns.Add("Container_No")
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail

                rptData.DataSource = dtDetail
                rptData.DataBind()
                rptData2.DataSource = Nothing
                rptData2.DataBind()
            Else
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "ActiveTab", "ActiveTabExternal()", True)
                txtAJUNo.Text = ""
                ddlImportOrderNo.Items.Clear()

                ViewState("Detail_Edit.dtDetail") = ""
                Dim dtDetail As New DataTable
                dtDetail.Columns.Add("No")
                dtDetail.Columns.Add("Container_No")
                dtDetail.Columns.Add("Size")
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail

                rptData2.DataSource = dtDetail
                rptData2.DataBind()
            End If

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "getCssCombo();", True)
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlDestination_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlDestination.SelectedIndexChanged
        Try
            Dim cMsUJCoil As New MsUJCoil
            cMsUJCoil.FkDestination = CInt(ddlDestination.SelectedValue)
            If cMsUJCoil.RetrieveUJCoilByFkDestination(strErrorMessage) Then
                txtPocketMoney.Text = String.Format("{0, 0:n0}", cMsUJCoil.Price)
            End If

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "JavascriptInvok", "$('.select2').select2();", True)
            UpdatePanelDestination.Update()
            UpdatePanelUangJalan.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlImportOrderNo_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlImportOrderNo.SelectedIndexChanged
        Try
            'get AJU No.
            cTrOrderEMKL.Pk = ddlImportOrderNo.SelectedValue
            If cTrOrderEMKL.RetrieveOrderEMKL(strErrorMessage) Then
                txtAJUNo.Text = cTrOrderEMKL.AJUNo
                ddlCustomerFrom.SelectedValue = cTrOrderEMKL.FkCustomerFrom
                ddlCustomerTo.SelectedValue = cTrOrderEMKL.FkCustomerTo
                cTrOrderEMKL.ContainerNo = ddlImportOrderNo.SelectedItem.Text.Substring(ddlImportOrderNo.SelectedItem.Text.Length - 11)
                ' get dastination by Container
                If cTrOrderEMKL.RetrieveOrderDetailByContainer(strErrorMessage) Then
                    ddlDestination.SelectedValue = cTrOrderEMKL.FkDestination
                End If
                hdnSize.Value = cTrOrderEMKL.Size
                'fill combo Uang Jalan Trucking here
                Dim cMsUJTrucking As New MsUJTrucking
                cMsUJTrucking.FkDestination = cTrOrderEMKL.FkDestination
                If cTrOrderEMKL.Size = "20" Then
                    If cMsUJTrucking.RetrieveUJTrucking20ByDestination(strErrorMessage) Then
                        txtPocketMoney.Text = String.Format("{0, 0:n0}", cMsUJTrucking.UJ20)
                    End If
                Else
                    If cMsUJTrucking.RetrieveUJTrucking40ByDestination(strErrorMessage) Then
                        txtPocketMoney.Text = String.Format("{0, 0:n0}", cMsUJTrucking.UJ40)
                    End If
                End If
                ddlCustomerFrom.Enabled = False
                ddlDestination.Enabled = False
            Else
                txtAJUNo.Text = ""
            End If

            ViewState("Detail_New.dtDetail") = ""
            Dim dtDetail As New DataTable
            dtDetail.Columns.Add("No")
            dtDetail.Columns.Add("Container_No")
            dtDetail.Columns.Add("Size")

            Dim dr As DataRow = dtDetail.NewRow
            dr("No") = "1"
            dr("Container_No") = ddlImportOrderNo.SelectedItem.Text.Substring(ddlImportOrderNo.SelectedItem.Text.Length - 11)
            dr("Size") = cTrOrderEMKL.Size
            dtDetail.Rows.Add(dr)
            ViewState("Detail_New.dtDetail") = dtDetail
            rptData.DataSource = dtDetail
            rptData.DataBind()
            'fill aju no
            Dim stript = $"getCssCombo();fillAJUNO('{cTrOrderEMKL.AJUNo}');serviceOrderType();"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Javascriptinvok", stript, True)
            UpdatePanelImportOrderNo.Update()
            pnlUpdatedgvInternal.Update()
            UpdatePanelCustomerOrder.Update()
            UpdatePanelCustomerTo.Update()
            UpdatePanelDestination.Update()
            UpdatePanelUangJalan.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData2_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData2.ItemCommand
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
        dtDetail = ViewState("Detail_Edit.dtDetail")

        If e.CommandName = "Edit" Then
            txtFirst3.Text = lblContainerNo.Text.Substring(0, 3)
            txtLast7.Text = Right(lblContainerNo.Text, 7)
            ddlSize.SelectedValue = lblSize.Text
            hdnNo.Value = lblNo.Text
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            ViewState("Detail_Edit.dtDetail") = dtDetail
            rptData2.DataSource = dtDetail
            rptData2.DataBind()
        Else
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            If dtDetail.Rows.Count = 0 Then
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData2.DataSource = dtDetail
                rptData2.DataBind()
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                If dtDetail.Rows.Count > 1 Then
                    For i As Integer = 0 To dtDetail.Rows.Count - 1
                        dtDetail.Rows(i).Item("No") = i + 1
                    Next
                End If
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData2.DataSource = dtDetail
                rptData2.DataBind()
            End If
        End If

        Page.ClientScript.RegisterStartupScript(Me.GetType(), "ActiveTab", "ActiveTabExternal()", True)
    End Sub
    Protected Sub rptData2_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData2.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblContainerNo As Label
            Dim lblSize As Label
            Dim btnAdd As LinkButton
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblSize = e.Item.FindControl("lblSize")
            btnAdd = e.Item.FindControl("lbAdd")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            Dim itemIndex As Integer = e.Item.ItemIndex
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")

            If String.IsNullOrWhiteSpace(lblContainerNo.Text) Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            End If
        End If
    End Sub
End Class