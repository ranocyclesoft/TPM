Imports clsTPM
Imports System.IO
Public Class finishing_admtruckingcoil_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cOrderTruckingCoil As New TrOrderTruckingCoil
    Dim cFinishingTruckingCoil As New TrFinishingTruckingCoil
    Dim idDecrypted As String
    Private ttlPrice As Decimal = 0D
    Private ttlLOPrice As Decimal = 0D
    Private ttlInvoicePrice As Decimal = 0D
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
                cFinishingTruckingCoil.Pk = CInt(idDecrypted)
                If cFinishingTruckingCoil.RetrieveFinishingTruckingCoil(strErrorMessage) Then
                    hdnPkOrderTruckingCoil.Value = cFinishingTruckingCoil.FkOrderTruckingCoil
                    LoadOrderTruckingCoil(hdnPkOrderTruckingCoil.Value)
                    lblContainerNo.Text = cFinishingTruckingCoil.ContainerNo
                    lblDateReturn.Text = cFinishingTruckingCoil.DateReturn.ToString("dd MMMM yyyy")

                    txtLiftOnOff.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.LiftOnOff)
                    ddlBillLiftOnOff.SelectedValue = cFinishingTruckingCoil.BillLiftOnOff
                    chbReceiptLiftOnOff.Checked = cFinishingTruckingCoil.ReceiptLiftOnOff
                    If cFinishingTruckingCoil.BillLiftOnOff = "Invoice" Then
                        ttlInvoicePrice = cFinishingTruckingCoil.LiftOnOff
                    Else
                        ttlLOPrice = cFinishingTruckingCoil.LiftOnOff
                    End If

                    txtUnloadingPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.UnloadingPrice)
                    ddlBillUnloading.SelectedValue = cFinishingTruckingCoil.BillUnloading
                    chbReceiptUnloading.Checked = cFinishingTruckingCoil.ReceiptUnloading
                    If cFinishingTruckingCoil.BillUnloading = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.UnloadingPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.UnloadingPrice
                    End If


                    txtLoadingPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.LoadingPrice)
                    ddlBillLoading.SelectedValue = cFinishingTruckingCoil.Billloading
                    chbReceiptLoading.Checked = cFinishingTruckingCoil.ReceiptLoading
                    If cFinishingTruckingCoil.Billloading = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.LoadingPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.LoadingPrice
                    End If

                    txtParkingPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.ParkingPrice)
                    ddlBillParking.SelectedValue = cFinishingTruckingCoil.BillParking
                    chbReceiptParking.Checked = cFinishingTruckingCoil.ReceiptParking
                    If cFinishingTruckingCoil.BillParking = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.ParkingPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.ParkingPrice
                    End If

                    txtRepairPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.RepairPrice)
                    ddlBillRepair.SelectedValue = cFinishingTruckingCoil.BillRepair
                    chbReceiptRepair.Checked = cFinishingTruckingCoil.ReceiptRepair
                    If cFinishingTruckingCoil.BillParking = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.RepairPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.ParkingPrice
                    End If

                    txtADMPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.AdmPrice)
                    ddlBillAdm.SelectedValue = cFinishingTruckingCoil.BillAdm
                    chbReceiptAdm.Checked = cFinishingTruckingCoil.ReceiptAdm
                    If cFinishingTruckingCoil.BillAdm = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.AdmPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.AdmPrice
                    End If

                    txtTitipanIsi.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TitipanPrice)
                    ddlBillTitipan.SelectedValue = cFinishingTruckingCoil.BillTitipan
                    chbReceiptTitipan.Checked = cFinishingTruckingCoil.ReceiptTitipan
                    If cFinishingTruckingCoil.BillTitipan = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.TitipanPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.TitipanPrice
                    End If

                    txtSSLPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.SSLPrice)
                    ddlBillSSL.SelectedValue = cFinishingTruckingCoil.BillSSL
                    chbReceiptSSL.Checked = cFinishingTruckingCoil.ReceiptSSL
                    If cFinishingTruckingCoil.BillSSL = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.SSLPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.SSLPrice
                    End If

                    txtEscorterdPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.EscorterdPrice)
                    ddlBillEscorterd.SelectedValue = cFinishingTruckingCoil.BillEscorterd
                    chbReceiptEscorterd.Checked = cFinishingTruckingCoil.ReceiptEscorterd
                    If cFinishingTruckingCoil.BillEscorterd = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.EscorterdPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.EscorterdPrice
                    End If

                    txtEmpityPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.EmptyPrice)
                    ddlBillEmpty.SelectedValue = cFinishingTruckingCoil.BillEmpty
                    chbReceiptEmpity.Checked = cFinishingTruckingCoil.ReceiptEmpty
                    If cFinishingTruckingCoil.BillEmpty = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.EmptyPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.EmptyPrice
                    End If

                    txtDemurragePrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.DemurragePrice)
                    ddlBillDemurage.SelectedValue = cFinishingTruckingCoil.BillDemurrage
                    chbReceiptDemurage.Checked = cFinishingTruckingCoil.ReceiptDemurrage
                    If cFinishingTruckingCoil.BillDemurrage = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.DemurragePrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.DemurragePrice
                    End If

                    txtTerpalPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TarpaulinPrice)
                    ddlBillTerpaulin.SelectedValue = cFinishingTruckingCoil.BillTarpaulin
                    chbReceiptTerpaulin.Checked = cFinishingTruckingCoil.ReceiptTarpaulin
                    If cFinishingTruckingCoil.BillTarpaulin = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.TarpaulinPrice
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.TarpaulinPrice
                    End If

                    hdnTotal.Value = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TotalPrice)
                    lblTotalInvoicePrice.Text = String.Format("{0, 0:n0}", ttlInvoicePrice)
                    lblTotalLO.Text = String.Format("{0, 0:n0}", ttlLOPrice)

                    If cFinishingTruckingCoil.GoodsDeliveryNote Then
                        chkGoodsDeliveryNote.Checked = True
                    Else
                        chkGoodsDeliveryNote.Checked = False
                    End If
                    If cFinishingTruckingCoil.SP2 Then
                        chkSP2.Checked = True
                    Else
                        chkSP2.Checked = False
                    End If
                    If cFinishingTruckingCoil.SPPB Then
                        chkSPPB.Checked = True
                    Else
                        chkSPPB.Checked = False
                    End If
                    Dim dsDataDetail As New DataSet
                    If cFinishingTruckingCoil.RetrieveFinishingTruckingCoilDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail
                        rptData.DataSource = dtDetail
                        rptData.DataBind()
                        dtDetail.Rows.Add()
                        ViewState("Detail_Edit.dtDetail") = dtDetail
                        'lblTotalInvoicePrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TotalPrice - CDec(TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text))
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
    Private Sub LoadOrderTruckingCoil(ByRef id As String)
        Try
            cOrderTruckingCoil.Pk = CInt(id)
            If cOrderTruckingCoil.RetrieveOrderTruckingCoil(strErrorMessage) Then
                hdnPkOrderTruckingCoil.Value = cOrderTruckingCoil.Pk.ToString()
                lblOrderTruckingCoil.Text = cOrderTruckingCoil.Code
                lblSize.Text = cOrderTruckingCoil.Size
                lblDriver.Text = cOrderTruckingCoil.Driver
                lblVehicle.Text = cOrderTruckingCoil.Vehicle
                lblCustumerOrder.Text = cOrderTruckingCoil.CustomerOrder
                lblCustumerTo.Text = cOrderTruckingCoil.CustomerTo
                lblDestination.Text = cOrderTruckingCoil.Destination
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim dtDetail As New DataTable
            If String.IsNullOrWhiteSpace(txtLiftOnOff.Text) Then
                strErrorMessage += "Lift On/Off Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtUnloadingPrice.Text) Then
                strErrorMessage += "Unloading Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtLoadingPrice.Text) Then
                strErrorMessage += "Loading Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtParkingPrice.Text) Then
                strErrorMessage += "Parking Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtRepairPrice.Text) Then
                strErrorMessage += "Repair Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtADMPrice.Text) Then
                strErrorMessage += "ADM Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtTitipanIsi.Text) Then
                strErrorMessage += "Titipan Isi Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtSSLPrice.Text) Then
                strErrorMessage += "SSL Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtEscorterdPrice.Text) Then
                strErrorMessage += "Escorter Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtEmpityPrice.Text) Then
                strErrorMessage += "Kosongan Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtDemurragePrice.Text) Then
                strErrorMessage += "Demurrage Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtTerpalPrice.Text) Then
                strErrorMessage += "Terpaulin Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                dtDetail = ViewState("Detail_Edit.dtDetail")

                '1. add Lift Of/On
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Lift On/Off"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptLiftOnOff.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtLiftOnOff.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillLiftOnOff.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '2. Bongkar Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Bongkar Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptUnloading.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtUnloadingPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillUnloading.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '3. Bongkar Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Muat Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptLoading.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtLoadingPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillLoading.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '4. Parkir Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Parkir Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptParking.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtParkingPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillParking.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '5. Repair Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Repair Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptRepair.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtRepairPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillRepair.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '6. ADM Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "ADM Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptAdm.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtADMPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillAdm.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '7. Titipan Isi
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Titipan Isi"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptTitipan.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtTitipanIsi.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillTitipan.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '8. SSL Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "SSL Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptSSL.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtSSLPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillSSL.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '9. Kawalan Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Kawalan Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptEscorterd.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtEscorterdPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillEscorterd.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '10. Empity/Kosongan Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Empity/Kosongan Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptEmpity.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtEmpityPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillEmpty.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '11. Demurrage Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Demurrage Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptDemurage.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtDemurragePrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillDemurage.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0
                dtDetail.Rows.Add()
                '12. Terpal Price
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = 0
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = "Terpal Price"
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = chbReceiptTerpaulin.Checked
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = Trim(txtTerpalPrice.Text)
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlBillTerpaulin.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 0

                Dim cFinishingTruckingCoil As New TrFinishingTruckingCoil
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cFinishingTruckingCoil.FkOrderTruckingCoil = hdnPkOrderTruckingCoil.Value
                cFinishingTruckingCoil.Pk = CInt(idDecrypted)
                cFinishingTruckingCoil.ContainerNo = Trim(lblContainerNo.Text)
                cFinishingTruckingCoil.DateReturn = Trim(lblDateReturn.Text)
                cFinishingTruckingCoil.LiftOnOff = Trim(txtLiftOnOff.Text)
                cFinishingTruckingCoil.BillLiftOnOff = ddlBillLiftOnOff.SelectedValue
                cFinishingTruckingCoil.ReceiptLiftOnOff = chbReceiptLiftOnOff.Checked

                cFinishingTruckingCoil.UnloadingPrice = Trim(txtUnloadingPrice.Text)
                cFinishingTruckingCoil.BillUnloading = ddlBillUnloading.SelectedValue
                cFinishingTruckingCoil.ReceiptUnloading = chbReceiptUnloading.Checked

                cFinishingTruckingCoil.LoadingPrice = Trim(txtLoadingPrice.Text)
                cFinishingTruckingCoil.Billloading = ddlBillLoading.SelectedValue
                cFinishingTruckingCoil.ReceiptLoading = chbReceiptLoading.Checked

                cFinishingTruckingCoil.ParkingPrice = Trim(txtParkingPrice.Text)
                cFinishingTruckingCoil.BillParking = ddlBillParking.SelectedValue
                cFinishingTruckingCoil.ReceiptParking = chbReceiptParking.Checked

                cFinishingTruckingCoil.RepairPrice = Trim(txtRepairPrice.Text)
                cFinishingTruckingCoil.BillRepair = ddlBillRepair.SelectedValue
                cFinishingTruckingCoil.ReceiptRepair = chbReceiptRepair.Checked

                cFinishingTruckingCoil.AdmPrice = Trim(txtADMPrice.Text)
                cFinishingTruckingCoil.BillAdm = ddlBillAdm.SelectedValue
                cFinishingTruckingCoil.ReceiptAdm = chbReceiptAdm.Checked

                cFinishingTruckingCoil.TitipanPrice = Trim(txtTitipanIsi.Text)
                cFinishingTruckingCoil.BillTitipan = ddlBillTitipan.SelectedValue
                cFinishingTruckingCoil.ReceiptTitipan = chbReceiptTitipan.Checked

                cFinishingTruckingCoil.SSLPrice = Trim(txtSSLPrice.Text)
                cFinishingTruckingCoil.BillSSL = ddlBillSSL.SelectedValue
                cFinishingTruckingCoil.ReceiptSSL = chbReceiptSSL.Checked

                cFinishingTruckingCoil.EscorterdPrice = Trim(txtEscorterdPrice.Text)
                cFinishingTruckingCoil.BillEscorterd = ddlBillEscorterd.SelectedValue
                cFinishingTruckingCoil.ReceiptEscorterd = chbReceiptEscorterd.Checked

                cFinishingTruckingCoil.EmptyPrice = Trim(txtEmpityPrice.Text)
                cFinishingTruckingCoil.BillEmpty = ddlBillEmpty.SelectedValue
                cFinishingTruckingCoil.ReceiptEmpty = chbReceiptEmpity.Checked

                cFinishingTruckingCoil.DemurragePrice = Trim(txtDemurragePrice.Text)
                cFinishingTruckingCoil.BillDemurrage = ddlBillDemurage.SelectedValue
                cFinishingTruckingCoil.ReceiptDemurrage = chbReceiptDemurage.Checked

                cFinishingTruckingCoil.TarpaulinPrice = Trim(txtTerpalPrice.Text)
                cFinishingTruckingCoil.BillTarpaulin = ddlBillTerpaulin.SelectedValue
                cFinishingTruckingCoil.ReceiptTarpaulin = chbReceiptTerpaulin.Checked
                cFinishingTruckingCoil.TotalPrice = CDec(hdnTotal.Value) + CDec(TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text)

                If chkGoodsDeliveryNote.Checked Then
                    cFinishingTruckingCoil.GoodsDeliveryNote = 1
                Else
                    cFinishingTruckingCoil.GoodsDeliveryNote = 0
                End If
                If chkSP2.Checked Then
                    cFinishingTruckingCoil.SP2 = 1
                Else
                    cFinishingTruckingCoil.SP2 = 0
                End If
                If chkSPPB.Checked Then
                    cFinishingTruckingCoil.SPPB = 1
                Else
                    cFinishingTruckingCoil.SPPB = 0
                End If
                cFinishingTruckingCoil.dtDetail = dtDetail
                cFinishingTruckingCoil.PICBy = Session("Username")
                cFinishingTruckingCoil.PICBranch = Session("BranchId")
                cFinishingTruckingCoil.PICPosition = Session("PositionId")
                If cFinishingTruckingCoil.EditFinishingTruckingCoil(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & lblContainerNo.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved Contaner " + lblContainerNo.Text + " to database."
                    Response.Redirect("finishing_admtruckingcoil_view")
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
            Dim TotalPrice As Decimal
            Dim LastTotalPrice As String = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text
            TotalPrice = CDec(IIf(LastTotalPrice = "", 0, LastTotalPrice))

            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")
            If String.IsNullOrWhiteSpace(txtOtherName.Text) Then
                strErrorMessage += "Name Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtOtherPrice.Text) Then
                strErrorMessage += "Harga Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Dim stript = $"showMsgWarning('{strErrorMessage}');"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
                UpdatePanelMessage.Update()
            Else
                ' cek item id ready, if not ready add new else update 
                If dtDetail.Rows.Count > 1 Then
                    ' Find the row using the Primary Key
                    Dim targetRow() As DataRow = dtDetail.Select("Name = '" & txtOtherName.Text & "'")
                    If targetRow.Length > 0 Then
                        For Each row As DataRow In targetRow
                            row.Delete()
                        Next
                        If dtDetail.Rows.Count = 1 Then
                            dtDetail.Rows.Add()
                        End If

                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = txtOtherName.Text
                        If chbOtherReceipt.Checked Then
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = 1
                        Else
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = 0
                        End If
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = txtOtherPrice.Text
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlOtherBill.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 1
                    Else
                        If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        Else
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                        End If
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = txtOtherName.Text
                        If chbOtherReceipt.Checked Then
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = 1
                        Else
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = 0
                        End If
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = txtOtherPrice.Text
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlOtherBill.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 1
                    End If
                Else
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Name") = txtOtherName.Text
                    If chbOtherReceipt.Checked Then
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = 1
                    Else
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Receipt") = 0
                    End If
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Price") = txtOtherPrice.Text
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Bill") = ddlOtherBill.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOther") = 1
                End If
                TotalPrice = TotalPrice + CDec(txtOtherPrice.Text)
                dtDetail.DefaultView.Sort = "No ASC"
                dtDetail = dtDetail.DefaultView.ToTable()
                rptData.DataSource = dtDetail
                rptData.DataBind()
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                txtOtherName.Text = ""
                txtOtherPrice.Text = ""
                chbOtherReceipt.Checked = False
                ddlOtherBill.SelectedValue = 0
                TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text = String.Format("{0, 0:n0}", TotalPrice)
                ClientScript.RegisterStartupScript(Me.GetType(), "PopupScript", "calculateSum();", True)
                UpdatePanelMessage.Update()
                UpdatePanelDgv.Update()
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        Dim TotalPrice As Decimal
        Dim LastTotalPrice As String = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text
        TotalPrice = CDec(IIf(LastTotalPrice = "", 0, LastTotalPrice))

        Dim lblNo As Label
        Dim lblName As Label
        Dim lblPrice As Label
        Dim lblBill As Label
        Dim hdnReceiptOther As HiddenField
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        lblNo = e.Item.FindControl("lblNo")
        lblName = e.Item.FindControl("lblName")
        lblPrice = e.Item.FindControl("lblPrice")
        lblBill = e.Item.FindControl("lblBill")
        hdnReceiptOther = e.Item.FindControl("hdnReceiptOther")

        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        Dim dtDetail As New DataTable
        dtDetail = ViewState("Detail_Edit.dtDetail")
        If e.CommandName = "Edit" Then
            hdnNo.Value = lblNo.Text
            txtOtherName.Text = lblName.Text
            txtOtherPrice.Text = lblPrice.Text
            ddlOtherBill.SelectedValue = lblBill.Text

            If Not String.IsNullOrWhiteSpace(hdnReceiptOther.Value) Then
                If CBool(hdnReceiptOther.Value) Then
                    chbOtherReceipt.Checked = True
                Else
                    chbOtherReceipt.Checked = False
                End If
            End If

            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            ViewState("Detail_Edit.dtDetail") = dtDetail
            rptData.DataSource = dtDetail
            rptData.DataBind()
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

                TotalPrice = TotalPrice - CDec(lblPrice.Text)
                TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalPrice"), Label).Text = String.Format("{0, 0:n0}", TotalPrice)

            End If

        End If
    End Sub
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e

        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblName As Label
            Dim lblPrice As Label
            Dim lblBill As Label
            Dim hdnReceiptOther As HiddenField
            Dim chbReceiptOther As CheckBox
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            lblName = e.Item.FindControl("lblName")
            lblBill = e.Item.FindControl("lblBill")
            lblPrice = e.Item.FindControl("lblPrice")
            hdnReceiptOther = e.Item.FindControl("hdnReceiptOther")
            chbReceiptOther = e.Item.FindControl("chbReceiptOther")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            ttlPrice = ttlPrice + CDec(IIf(lblPrice.Text = "", 0, lblPrice.Text))
            If String.IsNullOrWhiteSpace(lblName.Text) Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            End If

            If Not String.IsNullOrWhiteSpace(hdnReceiptOther.Value) Then
                If CBool(hdnReceiptOther.Value) Then
                    chbReceiptOther.Checked = True
                Else
                    chbReceiptOther.Checked = False
                End If
            Else
                chbReceiptOther.Enabled = False
            End If

            If lblBill.Text = "0" Then
                lblBill.Text = "-"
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