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

                    txtName13.Text = cFinishingTruckingCoil.Name13
                    txtPrice13.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price13)
                    ddlBill13.SelectedValue = cFinishingTruckingCoil.Bill13
                    chbReceipt13.Checked = cFinishingTruckingCoil.Receipt13
                    If cFinishingTruckingCoil.Bill13 = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.Price13
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.Price13
                    End If

                    txtName14.Text = cFinishingTruckingCoil.Name14
                    txtPrice14.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price14)
                    ddlBill14.SelectedValue = cFinishingTruckingCoil.Bill14
                    chbReceipt14.Checked = cFinishingTruckingCoil.Receipt14
                    If cFinishingTruckingCoil.Bill14 = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.Price14
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.Price14
                    End If

                    txtName15.Text = cFinishingTruckingCoil.Name15
                    txtPrice15.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price15)
                    ddlBill15.SelectedValue = cFinishingTruckingCoil.Bill15
                    chbReceipt15.Checked = cFinishingTruckingCoil.Receipt15
                    If cFinishingTruckingCoil.Bill15 = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.Price15
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.Price15
                    End If

                    txtName16.Text = cFinishingTruckingCoil.Name16
                    txtPrice16.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price16)
                    ddlBill16.SelectedValue = cFinishingTruckingCoil.Bill16
                    chbReceipt16.Checked = cFinishingTruckingCoil.Receipt16
                    If cFinishingTruckingCoil.Bill16 = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.Price16
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.Price16
                    End If

                    txtName17.Text = cFinishingTruckingCoil.Name17
                    txtPrice17.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price17)
                    ddlBill17.SelectedValue = cFinishingTruckingCoil.Bill17
                    chbReceipt17.Checked = cFinishingTruckingCoil.Receipt17
                    If cFinishingTruckingCoil.Bill17 = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.Price17
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.Price17
                    End If

                    txtName18.Text = cFinishingTruckingCoil.Name18
                    txtPrice18.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price18)
                    ddlBill18.SelectedValue = cFinishingTruckingCoil.Bill18
                    chbReceipt18.Checked = cFinishingTruckingCoil.Receipt18
                    If cFinishingTruckingCoil.Bill18 = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.Price18
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.Price18
                    End If

                    txtName19.Text = cFinishingTruckingCoil.Name19
                    txtPrice19.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price19)
                    ddlBill19.SelectedValue = cFinishingTruckingCoil.Bill19
                    chbReceipt19.Checked = cFinishingTruckingCoil.Receipt19
                    If cFinishingTruckingCoil.Bill19 = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.Price19
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.Price19
                    End If

                    txtName20.Text = cFinishingTruckingCoil.Name20
                    txtPrice20.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price20)
                    ddlBill20.SelectedValue = cFinishingTruckingCoil.Bill20
                    chbReceipt20.Checked = cFinishingTruckingCoil.Receipt20
                    If cFinishingTruckingCoil.Bill20 = "Invoice" Then
                        ttlInvoicePrice = ttlInvoicePrice + cFinishingTruckingCoil.Price20
                    Else
                        ttlLOPrice = ttlLOPrice + cFinishingTruckingCoil.Price20
                    End If

                    If Not String.IsNullOrWhiteSpace(cFinishingTruckingCoil.BillLiftOnOff) Then
                        hdnTotal.Value = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TotalPrice)
                        lblTotalInvoicePrice.Text = String.Format("{0, 0:n0}", ttlInvoicePrice)
                        lblTotalLO.Text = String.Format("{0, 0:n0}", ttlLOPrice)
                    Else
                        hdnTotal.Value = String.Format("{0, 0:n0}", 0)
                        lblTotalInvoicePrice.Text = String.Format("{0, 0:n0}", 0)
                        lblTotalLO.Text = String.Format("{0, 0:n0}", 0)
                    End If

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

                cFinishingTruckingCoil.Name13 = Trim(txtName13.Text)
                cFinishingTruckingCoil.Price13 = Trim(txtPrice13.Text)
                cFinishingTruckingCoil.Bill13 = ddlBill13.SelectedValue
                cFinishingTruckingCoil.Receipt13 = chbReceipt13.Checked

                cFinishingTruckingCoil.Name14 = Trim(txtName14.Text)
                cFinishingTruckingCoil.Price14 = Trim(txtPrice14.Text)
                cFinishingTruckingCoil.Bill14 = ddlBill14.SelectedValue
                cFinishingTruckingCoil.Receipt14 = chbReceipt14.Checked

                cFinishingTruckingCoil.Name15 = Trim(txtName15.Text)
                cFinishingTruckingCoil.Price15 = Trim(txtPrice15.Text)
                cFinishingTruckingCoil.Bill15 = ddlBill15.SelectedValue
                cFinishingTruckingCoil.Receipt15 = chbReceipt15.Checked

                cFinishingTruckingCoil.Name16 = Trim(txtName16.Text)
                cFinishingTruckingCoil.Price16 = Trim(txtPrice16.Text)
                cFinishingTruckingCoil.Bill16 = ddlBill16.SelectedValue
                cFinishingTruckingCoil.Receipt16 = chbReceipt16.Checked

                cFinishingTruckingCoil.Name17 = Trim(txtName17.Text)
                cFinishingTruckingCoil.Price17 = Trim(txtPrice17.Text)
                cFinishingTruckingCoil.Bill17 = ddlBill17.SelectedValue
                cFinishingTruckingCoil.Receipt17 = chbReceipt17.Checked

                cFinishingTruckingCoil.Name18 = Trim(txtName18.Text)
                cFinishingTruckingCoil.Price18 = Trim(txtPrice18.Text)
                cFinishingTruckingCoil.Bill18 = ddlBill18.SelectedValue
                cFinishingTruckingCoil.Receipt18 = chbReceipt18.Checked

                cFinishingTruckingCoil.Name19 = Trim(txtName19.Text)
                cFinishingTruckingCoil.Price19 = Trim(txtPrice19.Text)
                cFinishingTruckingCoil.Bill19 = ddlBill19.SelectedValue
                cFinishingTruckingCoil.Receipt19 = chbReceipt19.Checked

                cFinishingTruckingCoil.Name20 = Trim(txtName20.Text)
                cFinishingTruckingCoil.Price20 = Trim(txtPrice20.Text)
                cFinishingTruckingCoil.Bill20 = ddlBill20.SelectedValue
                cFinishingTruckingCoil.Receipt20 = chbReceipt20.Checked

                cFinishingTruckingCoil.TotalPrice = CDec(hdnTotal.Value)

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
                    Session("SuccessInfo") = "Succesfully update saved Container " + lblContainerNo.Text + " to database."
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
End Class