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
                    ddlContainerNo.SelectedItem.Text = cFinishingTruckingCoil.ContainerNo
                    txtReturnDate.Text = cFinishingTruckingCoil.DateReturn.ToString("dd MMMM yyyy")

                    txtLiftOnOff.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.LiftOnOff)
                    txtUnloadingPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.UnloadingPrice)
                    txtLoadingPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.LoadingPrice)
                    txtParkingPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.ParkingPrice)
                    txtRepairPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.RepairPrice)
                    txtADMPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.AdmPrice)
                    txtTitipanIsi.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.TitipanPrice)
                    txtSSLPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.SSLPrice)
                    txtEscorterdPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.EscorterdPrice)
                    txtEmpityPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.EmptyPrice)
                    txtDemurragePrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.DemurragePrice)
                    txtTerpaulinPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.TarpaulinPrice)
                    txtOtherPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.OtherPrice1)
                    txtOtherPrice2.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.OtherPrice2)
                    txtOtherPrice3.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.OtherPrice3)
                    txtTotalPrice.Text = String.Format("{0, 0:n2}", cFinishingTruckingCoil.TotalPrice)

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
            End If

            'get container by pk
            Dim dsData As New DataSet
            If cOrderTruckingCoil.RetrieveOrderTruckingCoilDetail(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlContainerNo.DataSource = dvData
                ddlContainerNo.DataValueField = "Fk_OrderTruckingCoil"
                ddlContainerNo.DataTextField = "Container_No"
                ddlContainerNo.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlContainerNo.Items.Insert(0, li)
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
            If String.IsNullOrEmpty(txtReturnDate.Text) Then
                strErrorMessage += "Order Date Must Be Filled In.<br />"
            End If
            If ddlContainerNo.SelectedValue = "0" Then
                strErrorMessage += "No ContainerNo Selected.<br />"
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
            If String.IsNullOrWhiteSpace(txtTerpaulinPrice.Text) Then
                strErrorMessage += "Terpaulin Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                Dim cFinishingTruckingCoil As New TrFinishingTruckingCoil
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cFinishingTruckingCoil.Pk = CInt(idDecrypted)
                cFinishingTruckingCoil.FkOrderTruckingCoil = CInt(hdnPkOrderTruckingCoil.Value)
                cFinishingTruckingCoil.ContainerNo = Trim(ddlContainerNo.SelectedItem.Text)
                cFinishingTruckingCoil.DateReturn = Trim(txtReturnDate.Text)
                cFinishingTruckingCoil.LiftOnOff = Trim(txtLiftOnOff.Text)
                cFinishingTruckingCoil.UnloadingPrice = Trim(txtUnloadingPrice.Text)
                cFinishingTruckingCoil.LoadingPrice = Trim(txtLoadingPrice.Text)
                cFinishingTruckingCoil.ParkingPrice = Trim(txtParkingPrice.Text)
                cFinishingTruckingCoil.RepairPrice = Trim(txtRepairPrice.Text)
                cFinishingTruckingCoil.AdmPrice = Trim(txtADMPrice.Text)
                cFinishingTruckingCoil.TitipanPrice = Trim(txtTitipanIsi.Text)
                cFinishingTruckingCoil.SSLPrice = Trim(txtSSLPrice.Text)
                cFinishingTruckingCoil.EscorterdPrice = Trim(txtEscorterdPrice.Text)
                cFinishingTruckingCoil.EmptyPrice = Trim(txtEmpityPrice.Text)
                cFinishingTruckingCoil.DemurragePrice = Trim(txtDemurragePrice.Text)
                cFinishingTruckingCoil.TarpaulinPrice = Trim(txtTerpaulinPrice.Text)
                cFinishingTruckingCoil.OtherPrice1 = Trim(IIf(txtOtherPrice.Text = "", 0, txtOtherPrice.Text))
                cFinishingTruckingCoil.OtherPrice2 = Trim(IIf(txtOtherPrice2.Text = "", 0, txtOtherPrice2.Text))
                cFinishingTruckingCoil.OtherPrice3 = Trim(IIf(txtOtherPrice3.Text = "", 0, txtOtherPrice3.Text))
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
                    cAuditTrail.Description = "Edit " & lblOrderTruckingCoil.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved Order Number " + lblOrderTruckingCoil.Text + " to database."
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