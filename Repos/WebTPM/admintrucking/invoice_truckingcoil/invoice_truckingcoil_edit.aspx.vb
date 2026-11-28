Imports clsTPM
Imports System.IO
Public Class invoice_truckingcoil_edit
    Inherits System.Web.UI.Page
    Dim idDecrypted As String
    Dim strErrorMessage As String
    Dim cInvoiceTruckingCoil As New TrInvoiceTruckingCoil
    Dim cMsCustomer As New MsCustomer
    Private ttlPrice As Decimal = 0D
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
                LoadDriver()
                LoadCustomer()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                ViewState("Pk") = idDecrypted
                cInvoiceTruckingCoil.Pk = CInt(idDecrypted)
                If cInvoiceTruckingCoil.RetrieveInvoiceTruckingCoil(strErrorMessage) Then
                    lblInvoiceCode.Text = cInvoiceTruckingCoil.Code
                    txtInvoiceDate.Text = cInvoiceTruckingCoil.DateInv.ToString("dd MMMM yyyy")
                    ddlCustomerOrder.SelectedValue = cInvoiceTruckingCoil.FkCustOrder

                    Dim dsDataDetail As New DataSet
                    If cInvoiceTruckingCoil.RetrieveInvoiceTruckingCoilDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail
                        If dtDetail.Rows.Count > 0 Then
                            rptData.DataSource = dtDetail
                            rptData.DataBind()
                        End If
                    End If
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
                li.Value = ""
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
                li.Value = ""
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
            If cMsCustomer.RetrieveCustomer(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlOrder.DataSource = dvData
                ddlOrder.DataValueField = "Pk_Customer"
                ddlOrder.DataTextField = "Name_Customer"
                ddlOrder.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = ""
                ddlOrder.Items.Insert(0, li)


                ddlTo.DataSource = dvData
                ddlTo.DataValueField = "Pk_Customer"
                ddlTo.DataTextField = "Name_Customer"
                ddlTo.DataBind()

                Dim lii As ListItem = New ListItem()
                lii.Text = "Please Select"
                lii.Value = ""
                ddlTo.Items.Insert(0, li)

                ddlCustomerOrder.DataSource = dvData
                ddlCustomerOrder.DataValueField = "Pk_Customer"
                ddlCustomerOrder.DataTextField = "Name_Customer"
                ddlCustomerOrder.DataBind()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            GetdataDetail()
            Session("FromDate") = txtDateFrom.Text
            Session("ToDate") = txtDateTo.Text
            Session("Container") = txtContainer.Text
            Session("Driver") = IIf(ddlDriver.SelectedValue = "", 0, ddlDriver)

            Session("Vehicle") = IIf(ddlVehicle.SelectedValue = "", 0, ddlVehicle)
            Session("Order") = IIf(ddlOrder.SelectedValue = "", 0, ddlOrder)
            Session("To") = IIf(ddlTo.SelectedValue = "", 0, ddlTo)
            Session("TypeBill") = "Invoice"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "getCssCombo();", True)
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlCustomerOrder_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCustomerOrder.SelectedIndexChanged
        Try
            ddlOrder.SelectedValue = ddlCustomerOrder.SelectedValue
            UpdatePanel3.Update()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "getCssCombo();", True)
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub GetdataDetail()

        Try
            ddlOrder.SelectedValue = ddlCustomerOrder.SelectedValue
            Dim dsData As New DataSet
            cInvoiceTruckingCoil.StartDate = IIf(String.IsNullOrWhiteSpace(Session("FromDate")), Now.AddDays(-7), Session("FromDate"))
            cInvoiceTruckingCoil.FinishDate = IIf(String.IsNullOrWhiteSpace(Session("ToDate")), Now, Session("ToDate"))
            cInvoiceTruckingCoil.ContainerSearch = txtContainer.Text
            cInvoiceTruckingCoil.DriverSearch = IIf(ddlDriver.SelectedValue = "", 0, ddlDriver.SelectedValue)
            cInvoiceTruckingCoil.VehicleSearch = IIf(ddlVehicle.SelectedValue = "", 0, ddlVehicle.SelectedValue)
            cInvoiceTruckingCoil.OrderSearch = IIf(ddlOrder.SelectedValue = "", 0, ddlOrder.SelectedValue)
            cInvoiceTruckingCoil.ToSearch = IIf(ddlTo.SelectedValue = "", 0, ddlTo.SelectedValue)
            cInvoiceTruckingCoil.TypeBillSearch = "Invoice"
            cInvoiceTruckingCoil.AJUSearch = txtAJUNo.Text
            If cInvoiceTruckingCoil.RetrieveInvoiceTruckingCoilCreate(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Price > 0"
                rptDetail.DataSource = dvData
                rptDetail.DataBind()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PopModal", $"showModal();getCssCombo();", True)
            UpdatePanel1.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim strCode As String = ""
            Dim dtDetail As New DataTable
            Dim cCounter As New MsCounter
            strErrorMessage = ""
            If String.IsNullOrWhiteSpace(txtInvoiceDate.Text) Then
                strErrorMessage += "Invoice Date Must be Filled In.<br />"
            End If
            If ddlCustomerOrder.SelectedValue = "0" Then
                strErrorMessage += "No Customer Order Selected.<br />"
            End If
            dtDetail = ViewState("Detail_Edit.dtDetail")
            If dtDetail.Rows.Count <= 0 Then
                strErrorMessage += "Item Detail Must be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cInvoiceTruckingCoil.Pk = CInt(idDecrypted)
                cInvoiceTruckingCoil.DateInv = txtInvoiceDate.Text
                cInvoiceTruckingCoil.FkCustOrder = ddlCustomerOrder.SelectedValue
                cInvoiceTruckingCoil.TotalPrice = CDec(TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text)
                cInvoiceTruckingCoil.dtDetail = dtDetail

                cInvoiceTruckingCoil.PICBy = Session("Username")
                cInvoiceTruckingCoil.PICBranch = Session("BranchId")
                cInvoiceTruckingCoil.PICPosition = Session("PositionId")
                If cInvoiceTruckingCoil.EditInvoiceTruckingCoil(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & strCode
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved " + strCode + " to database."
                    Response.Redirect("invoice_truckingcoil_view")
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
    Protected Sub btnConfirmSelect_Click(sender As Object, e As EventArgs)
        Try
            Dim TotalPrice As Decimal
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")
            Dim LastTotalPrice As String = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text
            TotalPrice = CDec(IIf(LastTotalPrice = "", 0, LastTotalPrice))

            For Each item As RepeaterItem In rptDetail.Items
                Dim chbCeklist As CheckBox = item.FindControl("chbCeklist")
                Dim lblNo As Label = item.FindControl("lblNo")
                Dim hdnFkFinishingTruckingCoil As HiddenField = item.FindControl("hdnFkFinishingTruckingCoil")
                Dim lblContainerNo As Label = item.FindControl("lblContainerNo")
                Dim lblPrice As Label = item.FindControl("lblPrice")

                'get total bill invoice only
                If chbCeklist.Checked Then
                    Dim targetRow() As DataRow = dtDetail.Select("Container_No = '" + lblContainerNo.Text + "'")
                    If targetRow.Length > 0 Then
                    Else
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_FinishingTruckingCoil") = hdnFkFinishingTruckingCoil.Value
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_No") = lblContainerNo.Text
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = lblPrice.Text

                        dtDetail.Rows.Add()
                        TotalPrice = TotalPrice + CDec(lblPrice.Text)
                    End If
                End If
            Next

            If dtDetail.Rows.Count > 0 Then
                dtDetail.DefaultView.Sort = "No ASC"
                dtDetail = dtDetail.DefaultView.ToTable()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text = String.Format("{0, 0:n0}", TotalPrice)

            End If

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PopModal", "hideModal();", True)
            UpdatePanel2.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand

        Dim btnDelete As LinkButton
        Dim dtDetail As New DataTable
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        dtDetail = ViewState("Detail_Edit.dtDetail")

        If e.CommandName = "Delete" Then
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            If dtDetail.Rows.Count = 0 Then
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            Else
                If dtDetail.Rows.Count > 1 Then
                    For i As Integer = 0 To dtDetail.Rows.Count - 1
                        dtDetail.Rows(i).Item("No") = i + 1
                    Next
                End If
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
            UpdatePanel2.Update()
        Else
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim ID As String = Secure.Encrypt(commandArgs(0) + ";" + ViewState("Pk").ToString)
            Response.Redirect("invoice_truckingcoil_detail.aspx?id=" + ID)
        End If
    End Sub
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblContainerNo As Label
            Dim lblPrice As Label
            Dim btnDelete As LinkButton
            'Dim btnDetail As LinkButton
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblPrice = e.Item.FindControl("lblPrice")
            btnDelete = e.Item.FindControl("lbDelete")
            'btnDetail = e.Item.FindControl("lbDetail")
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")
            ttlPrice = ttlPrice + CDec(IIf(lblPrice.Text = "", 0, lblPrice.Text))
            If String.IsNullOrWhiteSpace(lblContainerNo.Text) Then
                btnDelete.Visible = False
                'btnDetail.Visible = False
            End If
        End If

        If e.Item.ItemType = ListItemType.Footer Then
            Dim lblTotal As Label = TryCast(e.Item.FindControl("lblTotalPrice"), Label)
            If lblTotal IsNot Nothing Then
                lblTotal.Text = String.Format("{0, 0:n0}", ttlPrice)
            End If
        End If
    End Sub
End Class