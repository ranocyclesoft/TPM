Imports clsTPM
Imports System.IO
Public Class finishing_truckingcoil_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cOrderTruckingCoil As New TrOrderTruckingCoil
    Dim cFinishingTruckingCoil As New TrFinishingTruckingCoil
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
                cFinishingTruckingCoil.Pk = CInt(idDecrypted)
                If cFinishingTruckingCoil.RetrieveFinishingTruckingCoil(strErrorMessage) Then
                    hdnPkOrderTruckingCoil.Value = cFinishingTruckingCoil.FkOrderTruckingCoil
                    loadOrderTruckingCoil(hdnPkOrderTruckingCoil.Value)
                    lblContainerNo.Text = cFinishingTruckingCoil.ContainerNo
                    txtReturnDate.Text = cFinishingTruckingCoil.DateReturn.ToString("dd MMMM yyyy")

                    txtLiftOnOff.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.LiftOnOff)
                    txtUnloadingPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.UnloadingPrice)
                    txtLoadingPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.LoadingPrice)
                    txtParkingPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.ParkingPrice)
                    txtRepairPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.RepairPrice)
                    txtADMPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.AdmPrice)
                    txtTitipanIsi.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TitipanPrice)
                    txtSSLPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.SSLPrice)
                    txtEscorterdPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.EscorterdPrice)
                    txtEmpityPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.EmptyPrice)
                    txtDemurragePrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.DemurragePrice)
                    txtTerpalPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TarpaulinPrice)
                    hdnTotal.Value = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TotalPrice)

                    txtName13.Text = cFinishingTruckingCoil.Name13
                    txtPrice13.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price13)
                    txtName14.Text = cFinishingTruckingCoil.Name14
                    txtPrice14.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price14)
                    txtName15.Text = cFinishingTruckingCoil.Name15
                    txtPrice15.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price15)
                    txtName16.Text = cFinishingTruckingCoil.Name16
                    txtPrice16.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price16)
                    txtName17.Text = cFinishingTruckingCoil.Name17
                    txtPrice17.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price17)
                    txtName18.Text = cFinishingTruckingCoil.Name18
                    txtPrice18.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price18)
                    txtName19.Text = cFinishingTruckingCoil.Name19
                    txtPrice19.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price19)
                    txtName20.Text = cFinishingTruckingCoil.Name20
                    txtPrice20.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.Price20)
                    lblTotalPrice.Text = String.Format("{0, 0:n0}", cFinishingTruckingCoil.TotalPrice)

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
    Private Sub loadOrderTruckingCoil(ByRef id As String)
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
                lblContainerNo.Text = cOrderTruckingCoil.ContainerNo
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            Dim dtDetail As New DataTable
            If String.IsNullOrEmpty(txtReturnDate.Text) Then
                strErrorMessage += "Order Date Must Be Filled In.<br />"
            End If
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
                cFinishingTruckingCoil.DateReturn = Trim(txtReturnDate.Text)

                cFinishingTruckingCoil.LiftOnOff = Trim(txtLiftOnOff.Text)
                cFinishingTruckingCoil.BillLiftOnOff = ""
                cFinishingTruckingCoil.ReceiptLiftOnOff = 0

                cFinishingTruckingCoil.UnloadingPrice = Trim(txtUnloadingPrice.Text)
                cFinishingTruckingCoil.BillUnloading = ""
                cFinishingTruckingCoil.ReceiptUnloading = 0

                cFinishingTruckingCoil.LoadingPrice = Trim(txtLoadingPrice.Text)
                cFinishingTruckingCoil.Billloading = ""
                cFinishingTruckingCoil.ReceiptLoading = 0

                cFinishingTruckingCoil.ParkingPrice = Trim(txtParkingPrice.Text)
                cFinishingTruckingCoil.BillParking = ""
                cFinishingTruckingCoil.ReceiptParking = 0

                cFinishingTruckingCoil.RepairPrice = Trim(txtRepairPrice.Text)
                cFinishingTruckingCoil.BillRepair = ""
                cFinishingTruckingCoil.ReceiptRepair = 0

                cFinishingTruckingCoil.AdmPrice = Trim(txtADMPrice.Text)
                cFinishingTruckingCoil.BillAdm = ""
                cFinishingTruckingCoil.ReceiptAdm = 0

                cFinishingTruckingCoil.TitipanPrice = Trim(txtTitipanIsi.Text)
                cFinishingTruckingCoil.BillTitipan = ""
                cFinishingTruckingCoil.ReceiptTitipan = 0

                cFinishingTruckingCoil.SSLPrice = Trim(txtSSLPrice.Text)
                cFinishingTruckingCoil.BillSSL = ""
                cFinishingTruckingCoil.ReceiptSSL = 0

                cFinishingTruckingCoil.EscorterdPrice = Trim(txtEscorterdPrice.Text)
                cFinishingTruckingCoil.BillEscorterd = ""
                cFinishingTruckingCoil.ReceiptEscorterd = 0

                cFinishingTruckingCoil.EmptyPrice = Trim(txtEmpityPrice.Text)
                cFinishingTruckingCoil.BillEmpty = ""
                cFinishingTruckingCoil.ReceiptEmpty = 0

                cFinishingTruckingCoil.DemurragePrice = Trim(txtDemurragePrice.Text)
                cFinishingTruckingCoil.BillDemurrage = ""
                cFinishingTruckingCoil.ReceiptDemurrage = 0

                cFinishingTruckingCoil.TarpaulinPrice = Trim(txtTerpalPrice.Text)
                cFinishingTruckingCoil.BillTarpaulin = ""
                cFinishingTruckingCoil.ReceiptTarpaulin = 0

                cFinishingTruckingCoil.Name13 = Trim(txtName13.Text)
                cFinishingTruckingCoil.Price13 = Trim(txtPrice13.Text)
                cFinishingTruckingCoil.Bill13 = ""
                cFinishingTruckingCoil.Receipt13 = 0

                cFinishingTruckingCoil.Name14 = Trim(txtName14.Text)
                cFinishingTruckingCoil.Price14 = Trim(txtPrice14.Text)
                cFinishingTruckingCoil.Bill14 = ""
                cFinishingTruckingCoil.Receipt14 = 0

                cFinishingTruckingCoil.Name15 = Trim(txtName15.Text)
                cFinishingTruckingCoil.Price15 = Trim(txtPrice15.Text)
                cFinishingTruckingCoil.Bill15 = ""
                cFinishingTruckingCoil.Receipt15 = 0

                cFinishingTruckingCoil.Name16 = Trim(txtName16.Text)
                cFinishingTruckingCoil.Price16 = Trim(txtPrice16.Text)
                cFinishingTruckingCoil.Bill16 = ""
                cFinishingTruckingCoil.Receipt16 = 0

                cFinishingTruckingCoil.Name17 = Trim(txtName17.Text)
                cFinishingTruckingCoil.Price17 = Trim(txtPrice17.Text)
                cFinishingTruckingCoil.Bill17 = ""
                cFinishingTruckingCoil.Receipt17 = 0

                cFinishingTruckingCoil.Name18 = Trim(txtName18.Text)
                cFinishingTruckingCoil.Price18 = Trim(txtPrice18.Text)
                cFinishingTruckingCoil.Bill18 = ""
                cFinishingTruckingCoil.Receipt18 = 0

                cFinishingTruckingCoil.Name19 = Trim(txtName19.Text)
                cFinishingTruckingCoil.Price19 = Trim(txtPrice19.Text)
                cFinishingTruckingCoil.Bill19 = ""
                cFinishingTruckingCoil.Receipt19 = 0

                cFinishingTruckingCoil.Name20 = Trim(txtName20.Text)
                cFinishingTruckingCoil.Price20 = Trim(txtPrice20.Text)
                cFinishingTruckingCoil.Bill20 = ""
                cFinishingTruckingCoil.Receipt20 = 0

                cFinishingTruckingCoil.TotalPrice = CDec(txtLiftOnOff.Text) + CDec(txtUnloadingPrice.Text) + CDec(txtLoadingPrice.Text) + CDec(txtParkingPrice.Text) + CDec(txtRepairPrice.Text) + CDec(txtADMPrice.Text) + CDec(txtTitipanIsi.Text) + CDec(txtSSLPrice.Text) + CDec(txtEscorterdPrice.Text) + CDec(txtEmpityPrice.Text) + CDec(txtDemurragePrice.Text) + CDec(txtTerpalPrice.Text) + CDec(txtPrice13.Text) + CDec(txtPrice14.Text) + CDec(txtPrice15.Text) + CDec(txtPrice16.Text) + CDec(txtPrice17.Text) + CDec(txtPrice18.Text) + CDec(txtPrice19.Text) + +CDec(txtPrice20.Text)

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
                    Response.Redirect("finishing_truckingcoil_view")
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