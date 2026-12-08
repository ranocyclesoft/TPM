Imports clsTPM
Imports System.IO
Public Class goodsreceived_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cGoodsReceived As New TrGoodsReceived
    Dim totalPrice As Decimal = 0D
    Dim totalQty As Int64 = 0I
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
                LoadVendor()
                LoadItem()
                btnCancel.Enabled = False
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cGoodsReceived.Pk = CInt(idDecrypted)
                If cGoodsReceived.RetrieveGoodsReceived(strErrorMessage) Then
                    txtGRDate.Text = cGoodsReceived.DateGR.ToString("dd MMM yyyy")
                    ddlVendor.SelectedValue = cGoodsReceived.FkVendor
                    txtQty.Text = cGoodsReceived.Qty
                    txtNotesCode.Text = cGoodsReceived.CodeNote
                    ViewState("totalQty") = cGoodsReceived.TotalQty
                    ViewState("totalPrice") = String.Format("{0, 0:n0}", cGoodsReceived.TotalPrice)
                    Dim dsDataDetail As New DataSet
                    If cGoodsReceived.RetrieveGoodsReceivedDetail(dsDataDetail, strErrorMessage) Then
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        rptData.DataSource = dtDetail
                        rptData.DataBind()
                        dtDetail.Rows.Add()
                        ViewState("Detail_Edit.dtDetail") = dtDetail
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
    Private Sub LoadVendor()
        Try
            Dim dsData As New DataSet
            Dim cMsVendor As New MsVendor
            If cMsVendor.RetrieveVendor(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Type_Vendor = 'Sparepart'"
                ddlVendor.DataSource = dvData
                ddlVendor.DataValueField = "Pk_Vendor"
                ddlVendor.DataTextField = "Name_Vendor"
                ddlVendor.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVendor.Items.Insert(0, li)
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
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtGRDate.Text) Then
                strErrorMessage += "Goods Received Date Must Be Filled In.<br />"
            End If
            If ddlVendor.SelectedValue = "0" Then
                strErrorMessage += "No Vendor Selected.<br />"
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
                'save process here 
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cGoodsReceived.Pk = CInt(idDecrypted)
                cGoodsReceived.DateGR = txtGRDate.Text
                cGoodsReceived.FkVendor = ddlVendor.SelectedValue
                cGoodsReceived.CodeNote = Trim(txtNotesCode.Text)
                cGoodsReceived.TotalQty = CDec(ViewState("totalQty"))
                cGoodsReceived.TotalPrice = CDec(ViewState("totalPrice"))
                cGoodsReceived.dtDetail = dtDetail

                cGoodsReceived.PICBy = Session("Username")
                cGoodsReceived.PICBranch = Session("BranchId")
                cGoodsReceived.PICPosition = Session("PositionId")
                If cGoodsReceived.EditGoodsReceived(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Create New"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Create New " & ddlVendor.SelectedItem.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    ViewState("totalQty") = ""
                    ViewState("totalPrice") = ""
                    Session("SuccessInfo") = "Succesfully update saved " + ddlVendor.SelectedItem.Text + " to database."
                    Response.Redirect("goodsreceived_view")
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
    Protected Sub btnCancel_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnCancel.Click
        Try
            Dim dtDetail As DataTable = ViewState("Detail_Cancel.dtDetail")
            If dtDetail.Rows.Count > 0 Then

                rptData.DataSource = Nothing
                rptData.DataBind()

                rptData.DataSource = dtDetail
                rptData.DataBind()
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                LoadItem()

                txtQty.Text = ""
                txtUnitPrice.Text = ""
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
            If String.IsNullOrWhiteSpace(txtUnitPrice.Text) Then
                strErrorMessage += "Unit Price Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim foundRows() As DataRow = dtDetail.Select("Fk_Item = '" & ddlItem.SelectedValue & "'")
                If foundRows.Length > 0 Then
                    Dim targetRow As DataRow = foundRows(0)
                    If Not String.IsNullOrWhiteSpace(ViewState("isEdit")) Then
                        targetRow("Qty") = CInt(txtQty.Text)
                        targetRow("ItemPrice") = CDec(txtQty.Text) * CDec(txtUnitPrice.Text)
                    Else
                        Dim TotalQty As Int64 = CInt(txtQty.Text) + CInt(IIf(targetRow(3) = "", 0, targetRow(3)))
                        targetRow("Qty") = TotalQty
                        targetRow("ItemPrice") = TotalQty * CDec(txtUnitPrice.Text)
                    End If
                    ViewState("isEdit") = ""
                    targetRow("UnitPrice") = String.Format("{0, 0:n0}", CDec(txtUnitPrice.Text))
                Else
                    If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                    Else
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                    End If
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Item") = ddlItem.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Qty") = txtQty.Text
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("UnitPrice") = String.Format("{0, 0:n0}", CDec(txtUnitPrice.Text))
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("ItemPrice") = CDec(txtQty.Text) * CDec(txtUnitPrice.Text)
                End If
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "hideMsgWarning();$('.select2').select2();", True)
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
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                LoadItem()

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "hideMsgWarning();$('.select2').select2();", True)
                UpdatePanelMessage.Update()
                txtQty.Text = ""
                txtUnitPrice.Text = ""
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        Dim hdnItem As HiddenField
        Dim lblNo As Label
        Dim lblQty As Label
        Dim lblUnitPrice As Label
        Dim lblItemPrice As Label
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        hdnItem = e.Item.FindControl("hdnItem")
        lblQty = e.Item.FindControl("lblQty")
        lblUnitPrice = e.Item.FindControl("lblUnitPrice")
        lblItemPrice = e.Item.FindControl("lblItemPrice")
        lblNo = e.Item.FindControl("lblNo")
        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        Dim dtDetail As New DataTable
        dtDetail = ViewState("Detail_Edit.dtDetail")
        dtDetail.DefaultView.Sort = "No ASC"
        dtDetail = dtDetail.DefaultView.ToTable()

        If e.CommandName = "Edit" Then
            ViewState("isEdit") = True
            isEdit = True
            Dim dtNew As New DataTable
            Dim filteredRows() As DataRow = dtDetail.Select("CONVERT(No, 'System.String') <> ''")
            dtNew = filteredRows.CopyToDataTable
            ViewState("Detail_Cancel.dtDetail") = dtNew
            ddlItem.SelectedValue = hdnItem.Value
            txtQty.Text = lblQty.Text
            txtUnitPrice.Text = lblUnitPrice.Text
            hdnNo.Value = lblNo.Text
            btnCancel.Enabled = False
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            For i As Integer = dtDetail.Rows.Count - 1 To 0 Step -1
                Dim row As DataRow = dtDetail.Rows(i)
                ' Check if every item in the row is Null, Nothing, or whitespace
                Dim isEmpty As Boolean = row.ItemArray.All(Function(field) field Is Nothing OrElse IsDBNull(field) OrElse String.IsNullOrWhiteSpace(field.ToString()))

                If isEmpty Then
                    dtDetail.Rows.RemoveAt(i)
                End If
            Next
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
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
            UpdatePanelDatatable.Update()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
        End If
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim hdnItem As HiddenField
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            Dim lblItemName As Label
            Dim lblUnitPrice As Label
            Dim lblQty As Label
            Dim lblItemPrice As Label

            hdnItem = e.Item.FindControl("hdnItem")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            lblItemName = e.Item.FindControl("lblItemName")
            lblUnitPrice = e.Item.FindControl("lblUnitPrice")
            lblQty = e.Item.FindControl("lblQty")
            lblItemPrice = e.Item.FindControl("lblItemPrice")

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

            If Not String.IsNullOrWhiteSpace(lblQty.Text) And Not String.IsNullOrWhiteSpace(lblUnitPrice.Text) Then
                lblItemPrice.Text = String.Format("{0, 0:n0}", CDec(lblQty.Text) * CDec(lblUnitPrice.Text))
            End If
            totalPrice = totalPrice + CDec(IIf(lblItemPrice.Text = "", 0, lblItemPrice.Text))
            totalQty = totalQty + CInt(IIf(lblQty.Text = "", 0, lblQty.Text))

            ViewState("totalQty") = totalQty
            ViewState("totalPrice") = totalPrice
        Else
            If e.Item.ItemType = ListItemType.Footer Then
                Dim lblTotal As Label = TryCast(e.Item.FindControl("lblTotalPrice"), Label)
                If lblTotal IsNot Nothing Then
                    lblTotal.Text = String.Format("{0, 0:n0}", totalPrice)
                End If
            End If
        End If
    End Sub
End Class