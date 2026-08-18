Imports clsTPM
Imports System.IO
Public Class order_admtruckingcoil_edit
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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderTruckingCoil.Pk = CInt(idDecrypted)
                If cOrderTruckingCoil.RetrieveOrderTruckingCoil(strErrorMessage) Then
                    lblOrderCode.Text = cOrderTruckingCoil.Code
                    lblOrderDate.Text = cOrderTruckingCoil.DateOrder.ToString("dd MMMM yyyy")
                    lblExecuteDate.Text = cOrderTruckingCoil.ExecuteDateOrder.ToString("dd MMMM yyyy")
                    lblImportOrderNo.Text = IIf(cOrderTruckingCoil.ImportOrderNo > 0, cOrderTruckingCoil.ImportOrderNo, "-")
                    lblServiceOrderType.Text = cOrderTruckingCoil.TypeServiceOrder
                    lblEMKLType.Text = cOrderTruckingCoil.TypeEMKL
                    lblGarasi.Text = cOrderTruckingCoil.Garasi
                    lblDriver.Text = cOrderTruckingCoil.Driver
                    If cOrderTruckingCoil.isConductor Then
                        lblConductor.Text = "YES"
                    Else
                        lblConductor.Text = "NO"
                    End If
                    lblVehicle.Text = cOrderTruckingCoil.Vehicle
                    lblCustomerFrom.Text = cOrderTruckingCoil.CustomerOrder
                    lblCustomerTo.Text = cOrderTruckingCoil.CustomerTo
                    lblNgepokType.Text = cOrderTruckingCoil.NgepokType
                    lblDestination.Text = cOrderTruckingCoil.Destination
                    lblSize.Text = cOrderTruckingCoil.Size
                    lblHeavy.Text = cOrderTruckingCoil.Heavy
                    lblTypeCoil.Text = cOrderTruckingCoil.TypeCoil
                    lblAJUNo.Text = cOrderTruckingCoil.AJUNo
                    lblOrderNo.Text = cOrderTruckingCoil.OrderNo
                    lblDepo.Text = cOrderTruckingCoil.FkDepo
                    lblLoadingPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.LoadingPrice)
                    lblRounduse.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Rounduse)
                    lblOverTimePrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Overtime)
                    If CDec(lblOverTimePrice.Text) > 0 Then
                        lblOverTime.Text = "YES"
                    Else
                        lblOverTime.Text = "NO"
                    End If
                    lblChargeStay.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.ChargeStay)
                    lblEscorterd.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Escorterd)
                    lblMel.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.Mel)
                    lblPocketMoney.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.PocketMoney)
                    lblUJPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.UJPrice)
                    lblUJRefundPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.UJRefundPrice)
                    txtVendorPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.VendorPrice)
                    txtPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Price)
                    lblDescription.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Description)

                    Dim dsDataDetail As New DataSet
                    If cOrderTruckingCoil.RetrieveOrderTruckingCoilDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail

                        If cOrderTruckingCoil.TypeEMKL = "External" Then
                            Page.ClientScript.RegisterStartupScript(Me.GetType(), "ActiveTab", "ActiveTabExternal()", True)
                            If dtDetail.Rows.Count > 0 Then
                                dtDetail.Rows.Add()
                                rptData2.DataSource = dtDetail
                                rptData2.DataBind()
                            Else
                                dtDetail.Rows.Add()
                                rptData2.DataSource = dtDetail
                                rptData2.DataBind()
                            End If
                            pnlExternal.Visible = True
                            pnlInternal.Visible = False
                        Else
                            Page.ClientScript.RegisterStartupScript(Me.GetType(), "ActiveTab", "ActiveTabInternal()", True)
                            If dtDetail.Rows.Count > 0 Then
                                dtDetail.Rows.Add()
                                rptData.DataSource = dtDetail
                                rptData.DataBind()
                            Else
                                dtDetail.Rows.Add()
                                rptData.DataSource = dtDetail
                                rptData.DataBind()
                            End If
                            pnlExternal.Visible = False
                            pnlInternal.Visible = True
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
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If String.IsNullOrWhiteSpace(txtVendorPrice.Text) Then
                strErrorMessage += "Vendor Price Must Be Filled In.<br />"
            End If

            If String.IsNullOrWhiteSpace(txtPrice.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            End If

            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")
            If dtDetail.Rows.Count <= 1 Then
                strErrorMessage += "Order Detail Must be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderTruckingCoil.Pk = CInt(idDecrypted)
                cOrderTruckingCoil.VendorPrice = txtVendorPrice.Text
                cOrderTruckingCoil.Price = txtPrice.Text
                cOrderTruckingCoil.dtDetail = dtDetail
                cOrderTruckingCoil.PICBy = Session("Username")
                cOrderTruckingCoil.PICBranch = Session("BranchId")
                cOrderTruckingCoil.PICPosition = Session("PositionId")
                If cOrderTruckingCoil.EditOrderAdminTruckingCoil(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & lblOrderCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved Order Number " + lblOrderCode.Text + " to database."
                    Response.Redirect("order_admtruckingcoil_view")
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
                Page.ClientScript.RegisterStartupScript(Me.GetType(), "ActiveTab", "ActiveTabExternal()", True)

            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand

        Dim ddlContainer As DropDownList
        Dim hdnContainer As HiddenField
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton
        ddlContainer = e.Item.FindControl("ddlContainer")
        hdnContainer = e.Item.FindControl("hdnContainer")
        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        Dim dtDetail As New DataTable
        dtDetail = ViewState("Detail_Edit.dtDetail")

        If ddlContainer.SelectedValue = 0 Then
            strErrorMessage += "Container No Must Be Filled In.<br />"
        End If

        If e.CommandName = "Add" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                If String.IsNullOrEmpty(dtDetail.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_No") = ddlContainer.SelectedItem.Text
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
        ElseIf e.CommandName = "Edit" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                If String.IsNullOrEmpty(dtDetail.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If
                For i As Integer = 0 To dtDetail.Rows.Count - 1
                    dtDetail.Rows(i).Item("No") = i + 1
                Next
                dtDetail.Rows(itemIndex).Item("Container_No") = ddlContainer.SelectedItem.Text
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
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
                For i As Integer = 0 To dtDetail.Rows.Count - 1
                    dtDetail.Rows(i).Item("No") = i + 1
                Next
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
        End If
        Page.ClientScript.RegisterStartupScript(Me.GetType(), "ActiveTab", "ActiveTabInternal()", True)
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim ddlContainer As DropDownList
            Dim hdnContainer As HiddenField
            Dim btnAdd As LinkButton
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            ddlContainer = e.Item.FindControl("ddlContainer")
            hdnContainer = e.Item.FindControl("hdnContainer")
            btnAdd = e.Item.FindControl("lbAdd")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            Dim itemIndex As Integer = e.Item.ItemIndex
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")

            Dim dsData As New DataSet
            cTrOrderEMKL.Code = lblImportOrderNo.Text
            If cTrOrderEMKL.RetrieveOrderDetailByOrderEMKL(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlContainer.DataSource = dvData
                ddlContainer.DataValueField = "Container_No"
                ddlContainer.DataTextField = "Container_No"
                ddlContainer.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlContainer.Items.Insert(0, li)
            End If
            ddlContainer.SelectedValue = IIf(hdnContainer.Value = "", 0, hdnContainer.Value)

            If ddlContainer.SelectedValue = 0 Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                btnAdd.Visible = False
            End If
        End If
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
                Else
                    dtDetail.Rows.Clear()
                    dtDetail.Rows.Add()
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
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblSize = e.Item.FindControl("lblSize")
            btnAdd = e.Item.FindControl("lbAdd")
            btnEdit = e.Item.FindControl("lbEdit")
            Dim itemIndex As Integer = e.Item.ItemIndex
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")

            If String.IsNullOrWhiteSpace(lblContainerNo.Text) Then
                btnEdit.Visible = False
            End If
        End If
    End Sub
End Class