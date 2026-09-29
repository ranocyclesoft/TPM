Imports clsTPM
Imports System.IO
Public Class document_import_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cOrderEMKL As New TrOrderEMKL
    Private ttlTrucking_Price As Decimal = 0D
    Private ttlTruckingEMKL_Price As Decimal = 0D
    Private ttlCustomEMKL_Price As Decimal = 0D
    Private ttlBehandleEMKL_Price As Decimal = 0D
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
                LoadEmployee()
                Dim cMsDestination As New MsDestination
                Dim cMsCustomer As New MsCustomer
                Dim cMsShip As New MsShip
                Dim cEmployee As New MsEmployee
                Dim cMsItem As New MsItem

                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderEMKL.Pk = CInt(idDecrypted)
                If cOrderEMKL.RetrieveOrderEMKL(strErrorMessage) Then

                    lblOrderCode.Text = cOrderEMKL.Code
                    lblOrderDate.Text = cOrderEMKL.DateOrderDocument.ToString("dd MMMM yyyy")

                    cMsDestination.Pk = cOrderEMKL.FkCustomerFrom
                    If cMsDestination.RetrieveDestination(strErrorMessage) Then
                        lblCustomerFrom.Text = cMsDestination.Name
                    End If

                    lblNameCustomerPartners.Text = cOrderEMKL.NameCustomerPartners

                    cMsShip.Pk = cOrderEMKL.FkShip
                    If cMsShip.RetrieveShip(strErrorMessage) Then
                        lblShip.Text = cMsShip.Name
                    End If
                    cMsDestination.Pk = cOrderEMKL.FkCustomerTo
                    If cMsDestination.RetrieveDestination(strErrorMessage) Then
                        lblCustomerTo.Text = cMsDestination.Name
                    End If

                    lblTrack.Text = cOrderEMKL.Track
                    lblReceivedDocumentDate.Text = cOrderEMKL.DateReceivedDocument.ToString("dd MMMM yyyy")
                    lblETAShip.Text = cOrderEMKL.ETAShip.ToString("dd MMMM yyyy")
                    lblDateMessagerReport.Text = cOrderEMKL.DateMessangerReport.ToString("dd MMMM yyyy")

                    cEmployee.Pk = cOrderEMKL.FkEmployee
                    If cEmployee.RetrieveEmployeePK(strErrorMessage) Then
                        lblEmployee.Text = cEmployee.NameEmployee
                    End If

                    lblContainerType.Text = cOrderEMKL.TypeContainer
                    lblAJUNo.Text = cOrderEMKL.AJUNo
                    cMsItem.Pk = cOrderEMKL.FkItemGoods
                    If cMsItem.RetrieveItem(strErrorMessage) Then
                        lblItem.Text = cMsItem.Name
                    End If

                    lblBLNo.Text = cOrderEMKL.BLNo
                    lblInvoiceNo.Text = cOrderEMKL.InvoiceNo
                    lblSPPB.Text = cOrderEMKL.SPPB
                    lblSPJM.Text = cOrderEMKL.SPJM
                    lblSPBL.Text = cOrderEMKL.SPBL
                    lblDescription.Text = cOrderEMKL.Description

                    txtInvoiceNo.Text = cOrderEMKL.TaxInvoiceNo
                    txtDateReceivedDoc.Text = cOrderEMKL.DateReceivedDoc.ToString("dd MMMM yyyy")
                    txtDateCompleted.Text = cOrderEMKL.DateComplated.ToString("dd MMMM yyyy")
                    txtDateReportDO.Text = cOrderEMKL.DateReportDO.ToString("dd MMMM yyyy")
                    txtLocation.Text = cOrderEMKL.Location
                    ddlStaffBeaCukai.SelectedValue = cOrderEMKL.BeacukaiStaff
                    chbIsDASI.Checked = cOrderEMKL.isDASI
                    chbIsInvoicePaidDO.Checked = cOrderEMKL.isInvoicePaidDO
                    chbIsTaxInvoice.Checked = cOrderEMKL.isTaxInvoice

                    Dim dsDataDetail As New DataSet
                    If cOrderEMKL.RetrieveOrderDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtContainer As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtContainer
                        If dtContainer.Rows.Count > 0 Then
                            rptData.DataSource = dtContainer
                            rptData.DataBind()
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
    Private Sub LoadEmployee()
        Try
            Dim dsData As New DataSet
            Dim cEmployee As New MsEmployee
            If cEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ' Apply the filter
                'dvData.RowFilter = "Name_Position = 'Messenger' OR Name_Position = 'Admin Messenger'"

                ddlStaffBeaCukai.DataSource = dvData
                ddlStaffBeaCukai.DataValueField = "Pk_Employee"
                ddlStaffBeaCukai.DataTextField = "Name_Employee"
                ddlStaffBeaCukai.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlStaffBeaCukai.Items.Insert(0, li)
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
            If String.IsNullOrEmpty(txtInvoiceNo.Text) Then
                strErrorMessage += "Faktur Pajak No. Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateReceivedDoc.Text) Then
                strErrorMessage += "Date Received Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateCompleted.Text) Then
                strErrorMessage += "Date Completed Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateReportDO.Text) Then
                strErrorMessage += "Date Report DO Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtLocation.Text) Then
                strErrorMessage += "Location Must Be Filled In.<br />"
            End If
            If ddlStaffBeaCukai.SelectedValue = "0" Then
                strErrorMessage += "No Staff Beacukai Staff Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim cOrderEMKL As New TrOrderEMKL
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderEMKL.Pk = CInt(idDecrypted)
                cOrderEMKL.TaxInvoiceNo = Trim(txtInvoiceNo.Text)
                cOrderEMKL.DateReceivedDoc = txtDateReceivedDoc.Text
                cOrderEMKL.DateComplated = txtDateCompleted.Text
                cOrderEMKL.DateReportDO = txtDateReportDO.Text
                cOrderEMKL.Location = txtLocation.Text
                cOrderEMKL.BeacukaiStaff = ddlStaffBeaCukai.SelectedValue
                cOrderEMKL.isDASI = chbIsDASI.Checked
                cOrderEMKL.isInvoicePaidDO = chbIsInvoicePaidDO.Checked
                cOrderEMKL.isTaxInvoice = chbIsTaxInvoice.Checked

                cOrderEMKL.PICBy = Session("Username")
                cOrderEMKL.PICBranch = Session("BranchId")
                cOrderEMKL.PICPosition = Session("PositionId")

                If cOrderEMKL.EditOrderAdminEMKL(strErrorMessage) Then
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
                    Response.Redirect("document_import_view")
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
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        Dim lblTruckingPrice As Label
        Dim lblTruckingEMKLPrice As Label
        Dim lblCustomEMKLPrice As Label
        Dim lblBehandleEMKLPrice As Label
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblContainerNo As Label
            Dim lblDestination As Label
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblDestination = e.Item.FindControl("lblDestination")
            lblTruckingPrice = e.Item.FindControl("lblTruckingPrice")
            lblTruckingEMKLPrice = e.Item.FindControl("lblTruckingEMKLPrice")
            lblCustomEMKLPrice = e.Item.FindControl("lblCustomEMKLPrice")
            lblBehandleEMKLPrice = e.Item.FindControl("lblBehandleEMKLPrice")

            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")

            Dim hdnDestination As HiddenField

            hdnDestination = e.Item.FindControl("hdnDestination")

            ttlTrucking_Price = ttlTrucking_Price + CDec(IIf(lblTruckingPrice.Text = "", 0, lblTruckingPrice.Text))
            ttlTruckingEMKL_Price = ttlTruckingEMKL_Price + CDec(IIf(lblTruckingEMKLPrice.Text = "", 0, lblTruckingEMKLPrice.Text))
            ttlCustomEMKL_Price = ttlCustomEMKL_Price + CDec(IIf(lblCustomEMKLPrice.Text = "", 0, lblCustomEMKLPrice.Text))
            ttlBehandleEMKL_Price = ttlBehandleEMKL_Price + CDec(IIf(lblBehandleEMKLPrice.Text = "", 0, lblBehandleEMKLPrice.Text))

            Dim dsData As New DataSet
            Dim cMsDestination As New MsDestination
            cMsDestination.Pk = IIf(hdnDestination.Value = "", 0, hdnDestination.Value)
            If cMsDestination.RetrieveDestination(strErrorMessage) Then
                lblDestination.Text = cMsDestination.Name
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
            If lblTotalBehandleEMKLPrice.Text IsNot Nothing Then
                lblTotalBehandleEMKLPrice.Text = String.Format("{0, 0:n0}", ttlBehandleEMKL_Price)
            End If
        End If
    End Sub
End Class