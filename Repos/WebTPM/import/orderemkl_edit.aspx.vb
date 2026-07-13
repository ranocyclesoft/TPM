Imports clsTPM
Imports System.IO
Public Class orderemkl_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cOrderEMKL As New TrOrderEMKL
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
                LoadCustomer()
                LoadShip()
                LoadEmployee()
                LoadItem()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderEMKL.Pk = CInt(idDecrypted)
                If cOrderEMKL.RetrieveOrderEMKL(strErrorMessage) Then

                    lblOrderCode.Text = cOrderEMKL.Code
                    txtOrderDate.Text = cOrderEMKL.DateOrderDocument.ToString("dd MMMM yyyy")
                    ddlCustomerFrom.SelectedValue = cOrderEMKL.FkCustomerFrom
                    txtNameCustomerPartners.Text = cOrderEMKL.NameCustomerPartners
                    ddlShip.SelectedValue = cOrderEMKL.FkShip
                    ddlCustomerTo.SelectedValue = cOrderEMKL.FkCustomerTo
                    ddlTrack.SelectedValue = cOrderEMKL.Track
                    txtReceivedDocumentDate.Text = cOrderEMKL.DateReceivedDocument.ToString("dd MMMM yyyy")
                    txtETAShip.Text = cOrderEMKL.ETAShip.ToString("dd MMMM yyyy")
                    txtDateMessagerReport.Text = cOrderEMKL.DateMessangerReport.ToString("dd MMMM yyyy")
                    ddlEmployee.SelectedValue = cOrderEMKL.FkEmployee
                    ddlContainerType.SelectedValue = cOrderEMKL.TypeContainer
                    txtAJUNo.Text = cOrderEMKL.AJUNo
                    ddlItem.SelectedValue = cOrderEMKL.FkItem
                    txtBLNo.Text = cOrderEMKL.BLNo
                    txtInvoiceNo.Text = cOrderEMKL.InvoiceNo
                    txtSPPB.Text = cOrderEMKL.SPPB
                    txtSPJM.Text = cOrderEMKL.SPJM
                    txtSPBL.Text = cOrderEMKL.SPBL
                    txtDescription.Text = cOrderEMKL.Description

                    Dim dsDataDetail As New DataSet
                    If cOrderEMKL.RetrieveOrderDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("ContainerDetail_Edit.dtContainer") = ""
                        Dim dtContainer As DataTable = dsDataDetail.Tables(0)
                        ViewState("ContainerDetail_Edit.dtContainer") = dtContainer
                        If dtContainer.Rows.Count = 0 Then
                            dtContainer.Rows.Add()
                            rptData.DataSource = dtContainer
                            rptData.DataBind()
                        Else
                            dtContainer.Rows.Add()
                            rptData.DataSource = dtContainer
                            rptData.DataBind()
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                    End If

                    TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingPrice"), Label).Text = String.Format("{0, 0:n2}", cOrderEMKL.TotalTruckingPrice)
                    TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingEMKLPrice"), Label).Text = String.Format("{0, 0:n2}", cOrderEMKL.TotalTruckingEMKLPrice)
                    TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalCustomEMKLPrice"), Label).Text = String.Format("{0, 0:n2}", cOrderEMKL.TotalCustomEMKLPrice)
                    TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalBehandleEMKLPrice"), Label).Text = String.Format("{0, 0:n2}", cOrderEMKL.TotalBehandleEMKLPrice)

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
            If String.IsNullOrEmpty(txtOrderDate.Text) Then
                strErrorMessage += "Order Date Must Be Filled In.<br />"
            End If
            If ddlCustomerFrom.SelectedValue = "0" Then
                strErrorMessage += "No Customer Order Selected.<br />"
            End If
            If ddlShip.SelectedValue = "0" Then
                strErrorMessage += "No Ship Name Selected.<br />"
            End If
            If ddlCustomerTo.SelectedValue = "0" Then
                strErrorMessage += "No Customer to Selected.<br />"
            End If
            If ddlCustomerFrom.SelectedValue = ddlCustomerTo.SelectedValue Then
                strErrorMessage += "Customer order & Customer to must be different.<br />"
            End If
            If String.IsNullOrEmpty(txtReceivedDocumentDate.Text) Then
                strErrorMessage += "Received Document Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtETAShip.Text) Then
                strErrorMessage += "ETA Ship Must Be Filled In.<br />"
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
            If ddlItem.SelectedValue = "0" Then
                strErrorMessage += "No Item to Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtBLNo.Text) Then
                strErrorMessage += "B/L Number Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtInvoiceNo.Text) Then
                strErrorMessage += "Invoice Number Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSPPB.Text) Then
                strErrorMessage += "SPPB Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSPJM.Text) Then
                strErrorMessage += "SPJM Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSPBL.Text) Then
                strErrorMessage += "SPBL Must Be Filled In.<br />"
            End If
            Dim dtApproval As New DataTable
            dtApproval = ViewState("ContainerDetail_Edit.dtContainer")
            If dtApproval.Rows.Count <= 1 Then
                strErrorMessage += "Container Detail Must be Filled In.<br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                Dim cOrderEMKL As New TrOrderEMKL
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderEMKL.Pk = CInt(idDecrypted)
                cOrderEMKL.Code = lblOrderCode.Text
                cOrderEMKL.DateOrderDocument = txtOrderDate.Text
                cOrderEMKL.FkCustomerFrom = ddlCustomerFrom.SelectedValue
                cOrderEMKL.NameCustomerPartners = txtNameCustomerPartners.Text
                cOrderEMKL.FkShip = ddlShip.SelectedValue
                cOrderEMKL.FkCustomerTo = ddlCustomerTo.SelectedValue
                cOrderEMKL.Track = ddlTrack.SelectedValue
                cOrderEMKL.DateReceivedDocument = txtReceivedDocumentDate.Text
                cOrderEMKL.ETAShip = txtETAShip.Text
                cOrderEMKL.DateMessangerReport = txtDateMessagerReport.Text
                cOrderEMKL.FkEmployee = ddlEmployee.SelectedValue
                cOrderEMKL.TypeContainer = ddlContainerType.SelectedValue
                cOrderEMKL.AJUNo = Trim(txtAJUNo.Text)
                cOrderEMKL.FkItem = ddlItem.SelectedValue
                cOrderEMKL.BLNo = Trim(txtBLNo.Text)
                cOrderEMKL.InvoiceNo = Trim(txtInvoiceNo.Text)
                cOrderEMKL.SPPB = Trim(txtSPPB.Text)
                cOrderEMKL.SPJM = Trim(txtSPJM.Text)
                cOrderEMKL.SPBL = Trim(txtSPBL.Text)
                cOrderEMKL.Status = "On Process"
                cOrderEMKL.Description = Trim(txtDescription.Text)
                cOrderEMKL.TotalTruckingPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingPrice"), Label).Text
                cOrderEMKL.TotalTruckingEMKLPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingEMKLPrice"), Label).Text
                cOrderEMKL.TotalCustomEMKLPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalCustomEMKLPrice"), Label).Text
                cOrderEMKL.TotalBehandleEMKLPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalBehandleEMKLPrice"), Label).Text
                cOrderEMKL.dtDetail = ViewState("ContainerDetail_Edit.dtContainer")
                cOrderEMKL.PICBy = Session("Username")
                cOrderEMKL.PICBranch = Session("BranchId")
                cOrderEMKL.PICPosition = Session("PositionId")

                If cOrderEMKL.EditOrderEMKL(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & lblOrderCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If
                    Session("SuccessInfo") = "Succesfully update saved Order Number " + lblOrderCode.Text + " to database."
                    Response.Redirect("orderemkl_view")
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

            End If
        Catch ex As Exception

        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton
        Dim ddlDestination As DropDownList
        Dim ddlType As DropDownList
        Dim txtContainerNo As TextBox
        Dim txtTruckingPrice As TextBox
        Dim txtTruckingEMKLPrice As TextBox
        Dim txtCustomEMKLPrice As TextBox
        Dim txtBehandleEMKLPrice As TextBox
        Dim hdnDestination As HiddenField
        Dim hdnType As HiddenField

        Dim ttlTrucking_Price As Decimal
        Dim ttlTruckingEMKL_Price As Decimal
        Dim ttlCustomEMKL_Price As Decimal
        Dim ttlBehandleEMKL_Price As Decimal

        Dim dtContainer As New DataTable
        dtContainer = ViewState("ContainerDetail_Edit.dtContainer")

        ddlDestination = e.Item.FindControl("ddlDestination")
        hdnDestination = e.Item.FindControl("hdnDestination")
        ddlType = e.Item.FindControl("ddlType")
        txtContainerNo = e.Item.FindControl("txtContainerNo")
        txtTruckingPrice = e.Item.FindControl("txtTruckingPrice")
        txtTruckingEMKLPrice = e.Item.FindControl("txtTruckingEMKLPrice")
        txtCustomEMKLPrice = e.Item.FindControl("txtCustomEMKLPrice")
        txtBehandleEMKLPrice = e.Item.FindControl("txtBehandleEMKLPrice")

        hdnType = e.Item.FindControl("hdnType")
        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")

        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex

        strErrorMessage = ""
        pnlWarning.Visible = False
        lblWarning.Text = ""
        pnlAlert.Visible = False
        lblAlert.Text = ""

        If ddlDestination.SelectedValue = 0 Then
            strErrorMessage += "Destination Level Must Be Filled In.<br />"
        End If
        If String.IsNullOrEmpty(txtContainerNo.Text) Then
            strErrorMessage += "Container Must Be Filled In.<br />"
        End If
        If txtTruckingPrice.Text = "" Then
            strErrorMessage += "Trucking Price Must Be Filled In.<br />"
        End If
        If txtTruckingEMKLPrice.Text = "" Then
            strErrorMessage += "Trucking EMKL Price Must Be Filled In.<br />"
        End If
        If txtContainerNo.Text.Length < 11 Then
            strErrorMessage += "Container No Must Be 11 Character.<br />"
        End If

        Dim parsedValue As Integer
        Dim StringValue As String = "^[a-zA-Z\s]+$"
        If Not String.IsNullOrWhiteSpace(txtContainerNo.Text) Then
            If txtContainerNo.Text.Length < 11 Then
                strErrorMessage += "Container No Must Be 11 Character.<br />"
            Else
                If Integer.TryParse(txtContainerNo.Text.Substring(7, 0), parsedValue) Then
                    ' Success: parsedValue now holds the numeric integer
                    strErrorMessage = "Valid integer: " & parsedValue.ToString()
                End If
            End If
            If Not Regex.IsMatch(txtContainerNo.Text.Substring(0, 4), StringValue) Then
                strErrorMessage = "Please enter letters only on 4 first container number"
            End If
        End If
        Dim lblTtlTruckingPrice As String = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingPrice"), Label).Text
        Dim lblTotalTruckingEMKLPrice As String = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingEMKLPrice"), Label).Text
        Dim lblTotalCustomEMKLPrice As String = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalCustomEMKLPrice"), Label).Text
        Dim lblTotalBehandleEMKLPrice As String = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalBehandleEMKLPrice"), Label).Text

        ttlTrucking_Price = CDec(IIf(lblTtlTruckingPrice = "", 0, lblTtlTruckingPrice)) + CDec(IIf(txtTruckingPrice.Text = "", 0, txtTruckingPrice.Text))
        ttlTruckingEMKL_Price = CDec(IIf(lblTotalTruckingEMKLPrice = "", 0, lblTotalTruckingEMKLPrice)) + CDec(IIf(txtTruckingEMKLPrice.Text = "", 0, txtTruckingEMKLPrice.Text))
        ttlCustomEMKL_Price = CDec(IIf(lblTotalCustomEMKLPrice = "", 0, lblTotalCustomEMKLPrice)) + CDec(IIf(txtCustomEMKLPrice.Text = "", 0, txtCustomEMKLPrice.Text))
        ttlBehandleEMKL_Price = CDec(IIf(lblTotalBehandleEMKLPrice = "", 0, lblTotalBehandleEMKLPrice)) + CDec(IIf(txtBehandleEMKLPrice.Text = "", 0, txtBehandleEMKLPrice.Text))

        If e.CommandName = "AddContainer" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                If String.IsNullOrEmpty(dtContainer.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If

                dtContainer.Rows(dtContainer.Rows.Count - 1).Item("No") = dtContainer.Rows.Count
                dtContainer.Rows(dtContainer.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                dtContainer.Rows(dtContainer.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                dtContainer.Rows(dtContainer.Rows.Count - 1).Item("Container_No") = Trim(txtContainerNo.Text)
                dtContainer.Rows(dtContainer.Rows.Count - 1).Item("Trucking_Price") = Trim(txtTruckingPrice.Text)
                dtContainer.Rows(dtContainer.Rows.Count - 1).Item("TruckingEMKL_Price") = Trim(txtTruckingEMKLPrice.Text)
                dtContainer.Rows(dtContainer.Rows.Count - 1).Item("CustomEMKL_Price") = Trim(txtCustomEMKLPrice.Text)
                dtContainer.Rows(dtContainer.Rows.Count - 1).Item("BehandleEMKL_Price") = Trim(txtBehandleEMKLPrice.Text)
                dtContainer.Rows.Add()
                ViewState("ContainerDetail_Edit.dtContainer") = dtContainer
                rptData.DataSource = dtContainer
                rptData.DataBind()
            End If

        ElseIf e.CommandName = "EditContainer" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                If String.IsNullOrEmpty(dtContainer.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If
                For i As Integer = 0 To dtContainer.Rows.Count - 1
                    dtContainer.Rows(i).Item("No") = i + 1
                Next
                dtContainer.Rows(itemIndex).Item("Fk_Destination") = ddlDestination.SelectedValue
                dtContainer.Rows(itemIndex).Item("Type") = ddlType.SelectedValue
                dtContainer.Rows(itemIndex).Item("Container_No") = Trim(txtContainerNo.Text)
                dtContainer.Rows(itemIndex).Item("Trucking_Price") = Trim(txtTruckingPrice.Text)
                dtContainer.Rows(itemIndex).Item("TruckingEMKL_Price") = Trim(txtTruckingEMKLPrice.Text)
                dtContainer.Rows(itemIndex).Item("CustomEMKL_Price") = Trim(txtCustomEMKLPrice.Text)
                dtContainer.Rows(itemIndex).Item("BehandleEMKL_Price") = Trim(txtBehandleEMKLPrice.Text)
                ViewState("ContainerDetail_Edit.dtContainer") = dtContainer
                rptData.DataSource = dtContainer
                rptData.DataBind()
            End If
        Else
            dtContainer.Rows.RemoveAt(e.Item.ItemIndex)
            If dtContainer.Rows.Count = 0 Then
                dtContainer.Rows.Add()
                ViewState("ContainerDetail_Edit.dtContainer") = dtContainer
                rptData.DataSource = dtContainer
                rptData.DataBind()
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                For i As Integer = 0 To dtContainer.Rows.Count - 1
                    dtContainer.Rows(i).Item("No") = i + 1
                Next
                ViewState("ContainerDetail_Edit.dtContainer") = dtContainer
                rptData.DataSource = dtContainer
                rptData.DataBind()
            End If

            ttlTrucking_Price = 0
            ttlTruckingEMKL_Price = 0
            ttlCustomEMKL_Price = 0
            ttlBehandleEMKL_Price = 0
        End If

        TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingPrice"), Label).Text = String.Format("{0, 0:n2}", ttlTrucking_Price)
        TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingEMKLPrice"), Label).Text = String.Format("{0, 0:n2}", ttlTruckingEMKL_Price)
        TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalCustomEMKLPrice"), Label).Text = String.Format("{0, 0:n2}", ttlCustomEMKL_Price)
        TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalBehandleEMKLPrice"), Label).Text = String.Format("{0, 0:n2}", ttlBehandleEMKL_Price)

    End Sub
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        Dim ttlTrucking_Price As Decimal
        Dim ttlTruckingEMKL_Price As Decimal
        Dim ttlCustomEMKL_Price As Decimal
        Dim ttlBehandleEMKL_Price As Decimal
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim ddlDestination As DropDownList
            Dim ddlType As DropDownList

            Dim btnAdd As LinkButton
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton

            Dim hdnDestination As HiddenField
            Dim hdnType As HiddenField

            Dim txtContainerNo As TextBox
            Dim txtTruckingPrice As TextBox
            Dim txtTruckingEMKLPrice As TextBox
            Dim txtCustomEMKLPrice As TextBox
            Dim txtBehandleEMKLPrice As TextBox

            ddlDestination = e.Item.FindControl("ddlDestination")
            hdnDestination = e.Item.FindControl("hdnDestination")
            ddlType = e.Item.FindControl("ddlType")
            hdnType = e.Item.FindControl("hdnType")
            btnAdd = e.Item.FindControl("lbAdd")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")

            txtContainerNo = e.Item.FindControl("txtContainerNo")
            txtTruckingPrice = e.Item.FindControl("txtTruckingPrice")
            txtTruckingEMKLPrice = e.Item.FindControl("txtTruckingEMKLPrice")
            txtCustomEMKLPrice = e.Item.FindControl("txtCustomEMKLPrice")
            txtBehandleEMKLPrice = e.Item.FindControl("txtBehandleEMKLPrice")

            ttlTrucking_Price = ttlTrucking_Price + CDec(IIf(txtTruckingPrice.Text = "", 0, txtTruckingPrice.Text))
            ttlTruckingEMKL_Price = ttlTruckingEMKL_Price + CDec(IIf(txtTruckingEMKLPrice.Text = "", 0, txtTruckingEMKLPrice.Text))
            ttlCustomEMKL_Price = ttlCustomEMKL_Price + CDec(IIf(txtCustomEMKLPrice.Text = "", 0, txtCustomEMKLPrice.Text))
            ttlBehandleEMKL_Price = ttlBehandleEMKL_Price + CDec(IIf(txtBehandleEMKLPrice.Text = "", 0, txtBehandleEMKLPrice.Text))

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
            ddlDestination.SelectedValue = IIf(hdnDestination.Value = "", 0, hdnDestination.Value)

            If ddlDestination.SelectedValue = 0 Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                btnAdd.Visible = False
            End If
        End If
    End Sub
End Class