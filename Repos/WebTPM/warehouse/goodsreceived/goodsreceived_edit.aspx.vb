Imports clsTPM
Imports System.IO
Public Class goodsreceived_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cGoodsReceived As New TrGoodsReceived
    Dim totalPrice As Decimal
    Dim totalQty As Int64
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
                LoadVendor()
                LoadItem()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cGoodsReceived.Pk = CInt(idDecrypted)
                If cGoodsReceived.RetrieveGoodsReceived(strErrorMessage) Then
                    txtGRDate.Text = cGoodsReceived.DateGR.ToString("dd MMM yyyy")
                    ddlVendor.SelectedValue = cGoodsReceived.FkVendor
                    txtQty.Text = cGoodsReceived.Qty
                    txtNotesCode.Text = cGoodsReceived.CodeNote
                    hdnTotalQty.Value = cGoodsReceived.TotalQty
                    hdnTotalPrice.Value = String.Format("{0, 0:n0}", cGoodsReceived.TotalPrice)
                    Dim dsDataDetail As New DataSet
                    If cGoodsReceived.RetrieveGoodsReceivedDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail

                        dtDetail.Rows.Add()
                        rptData.DataSource = dtDetail
                        rptData.DataBind()
                    End If

                    TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalQty"), Label).Text = hdnTotalQty.Value
                    TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text = hdnTotalPrice.Value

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
                cGoodsReceived.TotalQty = hdnTotalQty.Value
                cGoodsReceived.TotalPrice = hdnTotalPrice.Value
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

                ' cek item id ready, if not ready add new else update
                dtDetail.Select("Fk_Item = " + ddlItem.SelectedValue + "")
                If dtDetail.Rows.Count > 1 Then
                    'delete table by fk item lalu insert kembali
                    ' Define the target ID to delete
                    Dim targetId As Integer = CInt(ddlItem.SelectedValue)
                    ' Find the row using the Primary Key
                    Dim targetRow() As DataRow = dtDetail.Select("Fk_Item = " & targetId)
                    ' Verify a matching row was found before deleting
                    If targetRow.Length > 0 Then
                        For Each row As DataRow In targetRow
                            row.Delete()
                        Next
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Item") = ddlItem.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Qty") = txtQty.Text
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("UnitPrice") = String.Format("{0, 0:n0}", CDec(txtUnitPrice.Text))
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("ItemPrice") = CDec(txtQty.Text) * CDec(txtUnitPrice.Text)
                    Else
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Item") = ddlItem.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Qty") = txtQty.Text
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("UnitPrice") = String.Format("{0, 0:n0}", CDec(txtUnitPrice.Text))
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("ItemPrice") = CDec(txtQty.Text) * CDec(txtUnitPrice.Text)
                    End If
                Else
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Item") = ddlItem.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Qty") = txtQty.Text
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("UnitPrice") = String.Format("{0, 0:n0}", CDec(txtUnitPrice.Text))
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("ItemPrice") = CDec(txtQty.Text) * CDec(txtUnitPrice.Text)
                End If

                dtDetail.DefaultView.Sort = "No ASC"
                dtDetail = dtDetail.DefaultView.ToTable()
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                LoadItem()

                If Not String.IsNullOrWhiteSpace(hdnTotalPrice.Value) Then
                    totalPrice = hdnTotalPrice.Value
                End If
                If Not String.IsNullOrWhiteSpace(hdnTotalQty.Value) Then
                    totalQty = hdnTotalQty.Value
                End If

                totalQty = totalQty + CInt(txtQty.Text)
                totalPrice = totalPrice + CDec(txtQty.Text) * CDec(txtUnitPrice.Text)
                TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalQty"), Label).Text = totalQty
                TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text = String.Format("{0, 0:n0}", totalPrice)

                hdnTotalQty.Value = totalQty
                hdnTotalPrice.Value = totalPrice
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

        If e.CommandName = "Edit" Then
            ddlItem.SelectedValue = hdnItem.Value
            txtQty.Text = lblQty.Text
            txtUnitPrice.Text = lblUnitPrice.Text
            hdnNo.Value = lblNo.Text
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
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If

            If Not String.IsNullOrWhiteSpace(hdnTotalPrice.Value) Then
                totalPrice = CDec(hdnTotalPrice.Value) - CDec(lblItemPrice.Text)
            End If
            If Not String.IsNullOrWhiteSpace(hdnTotalQty.Value) Then
                totalQty = CInt(hdnTotalQty.Value) - CInt(lblQty.Text)
            End If
            TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalQty"), Label).Text = totalQty
            TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text = String.Format("{0, 0:n0}", totalPrice)

            hdnTotalQty.Value = totalQty
            hdnTotalPrice.Value = totalPrice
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

            If Not String.IsNullOrWhiteSpace(lblQty.Text) And Not String.IsNullOrWhiteSpace(lblUnitPrice.Text) Then
                lblItemPrice.Text = String.Format("{0, 0:n0}", CDec(lblQty.Text) * CDec(lblUnitPrice.Text))
            End If
        End If
    End Sub
End Class