Imports clsTPM
Imports System.IO
Public Class debitnote_truckingcoil_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cdebitnoteTruckingCoil As New TrDebitNoteTruckingCoil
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
                AddRow()
                AddRowDetail()
                LoadVehicle()
                LoadDriver()
                LoadCustomer()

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
        dtDetail.Columns.Add("Fk_FinishingTruckingCoil")
        dtDetail.Columns.Add("Container_No")
        dtDetail.Columns.Add("Price")
        dtDetail.Rows.Add()
        ViewState("Detail_New.dtDetail") = dtDetail

        rptData.DataSource = dtDetail
        rptData.DataBind()
    End Sub

    Private Sub AddRowDetail()

        Dim dtDetail As New DataTable
        dtDetail.Columns.Add("No")
        dtDetail.Columns.Add("Pk_FinishingTruckingCoil")
        dtDetail.Columns.Add("Date_Order")
        dtDetail.Columns.Add("Container_No")
        dtDetail.Columns.Add("Code_Vehicle")
        dtDetail.Columns.Add("Driver_Name")
        dtDetail.Columns.Add("OrderFrom")
        dtDetail.Columns.Add("OrderTo")
        dtDetail.Columns.Add("Price")
        dtDetail.Columns.Add("AJU_No")
        dtDetail.Rows.Add()

        rptDetail.DataSource = dtDetail
        rptDetail.DataBind()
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
            Session("TypeBill") = "LO"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "getCssCombo();", True)
            UpdatePanel3.Update()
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
            cdebitnoteTruckingCoil.StartDate = IIf(String.IsNullOrWhiteSpace(Session("FromDate")), Now.AddDays(-7), Session("FromDate"))
            cdebitnoteTruckingCoil.FinishDate = IIf(String.IsNullOrWhiteSpace(Session("ToDate")), Now, Session("ToDate"))
            cdebitnoteTruckingCoil.ContainerSearch = txtContainer.Text
            cdebitnoteTruckingCoil.DriverSearch = IIf(ddlDriver.SelectedValue = "0", "", ddlDriver.SelectedValue)
            cdebitnoteTruckingCoil.VehicleSearch = IIf(ddlVehicle.SelectedValue = "0", "", ddlVehicle.SelectedValue)
            cdebitnoteTruckingCoil.OrderSearch = IIf(ddlOrder.SelectedValue = "0", "", ddlOrder.SelectedValue)
            cdebitnoteTruckingCoil.ToSearch = IIf(ddlTo.SelectedValue = "0", "", ddlTo.SelectedValue)
            cdebitnoteTruckingCoil.TypeBillSearch = "LO"
            cdebitnoteTruckingCoil.AjuSearch = txtAJUNo.Text
            If cdebitnoteTruckingCoil.RetrieveDebitNoteTruckingCoilCreate(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Price > 0"
                rptDetail.DataSource = dvData
                rptDetail.DataBind()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
            UpdatePanel1.Update()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PopModal", "showModal();", True)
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
            If String.IsNullOrWhiteSpace(txtDebitNoteDate.Text) Then
                strErrorMessage += "Debit Note Date Must be Filled In.<br />"
            End If
            If ddlCustomerOrder.SelectedValue = "0" Then
                strErrorMessage += "No Customer Order Selected.<br />"
            End If
            dtDetail = ViewState("Detail_New.dtDetail")
            If dtDetail.Rows.Count <= 0 Then
                strErrorMessage += "Item Detail Must be Filled In.<br />"
            End If

            cCounter.Module_ = "Debit Note Trucking & Coil"
            'get cust code
            cMsCustomer.Pk = CInt(IIf(ddlCustomerOrder.SelectedValue = "", 0, ddlCustomerOrder.SelectedValue))
            If cMsCustomer.RetrieveCustomerByPk(strErrorMessage) Then
                cCounter.CustCode = cMsCustomer.Code
            End If
            If Not String.IsNullOrWhiteSpace(cCounter.CustCode) Then
                If cCounter.RunningNumberRoman(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                End If
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                cdebitnoteTruckingCoil.Code = strCode
                cdebitnoteTruckingCoil.DateInv = txtdebitnoteDate.Text
                cdebitnoteTruckingCoil.FkCustOrder = ddlCustomerOrder.SelectedValue
                cdebitnoteTruckingCoil.TotalPrice = CDec(TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text)
                cdebitnoteTruckingCoil.dtDetail = dtDetail

                cdebitnoteTruckingCoil.PICBy = Session("Username")
                cdebitnoteTruckingCoil.PICBranch = Session("BranchId")
                cdebitnoteTruckingCoil.PICPosition = Session("PositionId")
                If cdebitnoteTruckingCoil.CreateDebitNoteTruckingCoil(strErrorMessage) Then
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
                    Response.Redirect("debitnote_truckingcoil_view")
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
            dtDetail = ViewState("Detail_New.dtDetail")
            Dim LastTotalPrice As String = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text
            TotalPrice = CDec(IIf(LastTotalPrice = "", 0, LastTotalPrice))

            For Each item As RepeaterItem In rptDetail.Items
                Dim chbCeklist As CheckBox = item.FindControl("chbCeklist")
                Dim lblNo As Label = item.FindControl("lblNo")
                Dim hdnFkFinishingTruckingCoil As HiddenField = item.FindControl("hdnFkFinishingTruckingCoil")
                Dim lblContainerNo As Label = item.FindControl("lblContainerNo")
                Dim lblPrice As Label = item.FindControl("lblPrice")

                'get total bill debitnote only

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
                ViewState("Detail_New.dtDetail") = dtDetail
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
        dtDetail = ViewState("Detail_New.dtDetail")

        If e.CommandName = "Delete" Then
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            If dtDetail.Rows.Count = 0 Then
                dtDetail.Rows.Add()
                ViewState("Detail_New.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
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
            UpdatePanel2.Update()
        Else
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim ID As String = Secure.Encrypt(commandArgs(0))
            Response.Redirect("debitnote_truckingcoil_detail.aspx?id=" + ID)
        End If
    End Sub
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblContainerNo As Label
            Dim lblPrice As Label
            Dim btnDelete As LinkButton
            Dim btnDetail As LinkButton
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblPrice = e.Item.FindControl("lblPrice")
            btnDelete = e.Item.FindControl("lbDelete")
            'btnDetail = e.Item.FindControl("lbDetail")
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_New.dtDetail")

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