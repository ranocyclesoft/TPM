Imports clsTPM
Imports System.IO
Public Class order_admtruckingcoil_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cOrderTruckingCoil As New TrOrderTruckingCoil
    Dim cTrOrderEMKL As New TrOrderEMKL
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

                cOrderTruckingCoil.Pk = CInt(idDecrypted)
                If cOrderTruckingCoil.RetrieveOrderTruckingCoil(strErrorMessage) Then
                    lblOrderCode.Text = cOrderTruckingCoil.Code
                    lblOrderDate.Text = cOrderTruckingCoil.DateOrder.ToString("dd MMMM yyyy")
                    lblExecuteDate.Text = cOrderTruckingCoil.ExecuteDateOrder.ToString("dd MMMM yyyy")
                    lblImportOrderNo.Text = IIf(cOrderTruckingCoil.CodeOrderEMKL = "", "-", cOrderTruckingCoil.CodeOrderEMKL)
                    lblServiceOrderType.Text = cOrderTruckingCoil.TypeServiceOrder
                    lblEMKLType.Text = IIf(cOrderTruckingCoil.TypeEMKL = "0", "-", cOrderTruckingCoil.TypeEMKL)
                    lblGarasi.Text = cOrderTruckingCoil.Garasi
                    lblDriver.Text = cOrderTruckingCoil.Driver
                    If cOrderTruckingCoil.isConductor Then
                        lblConductor.Text = "YES"
                    Else
                        lblConductor.Text = "NO"
                    End If
                    lblVehicle.Text = cOrderTruckingCoil.Vehicle
                    lblCustomerFrom.Text = cOrderTruckingCoil.CustomerOrder
                    lblCustomerTo.Text = cOrderTruckingCoil.CustomerTo
                    lblNgepokType.Text = cOrderTruckingCoil.NgepokType
                    lblDestination.Text = cOrderTruckingCoil.Destination
                    lblSize.Text = cOrderTruckingCoil.Size
                    lblHeavy.Text = IIf(cOrderTruckingCoil.Heavy = "0", "-", cOrderTruckingCoil.Heavy)
                    lblTypeCoil.Text = IIf(cOrderTruckingCoil.TypeCoil = "0", "-", cOrderTruckingCoil.TypeCoil)
                    lblAJUNo.Text = cOrderTruckingCoil.AJUNo
                    lblOrderNo.Text = IIf(cOrderTruckingCoil.OrderNo = "", "-", cOrderTruckingCoil.OrderNo)
                    lblLoadingPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.LoadingPrice)
                    If cOrderTruckingCoil.isOvertime Then
                        lblOverTime.Text = "YES"
                    Else
                        lblOverTime.Text = "NO"
                    End If
                    lblEscorterd.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Escorterd)
                    lblMel.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Mel)
                    lblPocketMoney.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.PocketMoney)
                    lblUJPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.UJPrice)
                    lblUJRefundPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.UJRefundPrice)
                    txtRounduse.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Rounduse)
                    txtOverTimePrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Overtime)
                    txtChargeStay.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.ChargeStay)
                    txtVendorPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.VendorPrice)
                    txtPrice.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Price)
                    lblDescription.Text = String.Format("{0, 0:n0}", cOrderTruckingCoil.Description)

                    ' get type container, if lowbed then vendor price enable else disabled
                    cTrOrderEMKL.Pk = cOrderTruckingCoil.ImportOrderNo
                    cTrOrderEMKL.ContainerNo = cOrderTruckingCoil.ContainerNo
                    If cTrOrderEMKL.RetrieveOrderDetailByContainer(strErrorMessage) Then
                        If cTrOrderEMKL.FkVendor > 0 Then
                            ' get vendor price form param
                            Dim cMSTruckingVendorPrice As New MsTruckingVedorPrice
                            cMSTruckingVendorPrice.FkVendor = cTrOrderEMKL.FkVendor
                            cMSTruckingVendorPrice.FkDestination = cOrderTruckingCoil.FkDestination
                            cMSTruckingVendorPrice.Exim = cOrderTruckingCoil.Exim
                            cMSTruckingVendorPrice.Size = cOrderTruckingCoil.Size
                            If cMSTruckingVendorPrice.RetrieveTruckingVendorPriceByVendorDestEximSize(strErrorMessage) Then
                                txtVendorPrice.Enabled = True
                                txtVendorPrice.Text = String.Format("{0, 0:n0}", cMSTruckingVendorPrice.Price)
                            End If
                        Else
                            txtVendorPrice.Text = 0
                            txtVendorPrice.Enabled = False
                        End If
                    End If

                    'get depo

                    Dim cMsDepo As New MsDepo
                    cMsDepo.Pk = cOrderTruckingCoil.FkDepo
                    If cMsDepo.RetrieveDepo(strErrorMessage) Then
                        lblDepo.Text = cMsDepo.Name
                    End If

                    'get price from param
                    Dim cMSTruckingPrice As New MsTruckingPrice
                    cMSTruckingPrice.FkCustomerFrom = cOrderTruckingCoil.FkCustomerFrom
                    cMSTruckingPrice.FkCustomerTo = cOrderTruckingCoil.FkCustomerTo
                    cMSTruckingPrice.FkDestination = cOrderTruckingCoil.FkDestination
                    cMSTruckingPrice.Exim = cOrderTruckingCoil.Exim
                    cMSTruckingPrice.Size = cOrderTruckingCoil.Size
                    If cMSTruckingPrice.RetrieveTruckingPriceByFkCustFromCustToDestEximSize(strErrorMessage) Then
                        txtPrice.Text = String.Format("{0, 0:n0}", cMSTruckingPrice.Price)
                        If cOrderTruckingCoil.isRounduse Then
                            txtRounduse.Enabled = True
                            txtRounduse.Text = String.Format("{0, 0:n0}", cMSTruckingPrice.Price * 0.25)
                        Else
                            txtRounduse.Enabled = False
                            txtRounduse.Text = 0
                        End If
                        If cOrderTruckingCoil.isChargeStay Then
                            txtChargeStay.Enabled = True
                            txtChargeStay.Text = String.Format("{0, 0:n0}", cMSTruckingPrice.Price * 0.5)
                        Else
                            txtChargeStay.Enabled = False
                            txtChargeStay.Text = 0
                        End If
                    End If
                    If cOrderTruckingCoil.isOvertime Then
                        txtOverTimePrice.Enabled = True
                        txtOverTimePrice.Text = String.Format("{0, 0:n0}", 100000)
                    Else
                        txtOverTimePrice.Text = 0
                        txtOverTimePrice.Enabled = False
                    End If

                    Dim dsDataDetail As New DataSet
                    If cOrderTruckingCoil.RetrieveOrderTruckingCoilDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail

                        If cOrderTruckingCoil.TypeEMKL = "External" Then
                            If dtDetail.Rows.Count > 0 Then
                                dtDetail.Rows.Add()
                                rptData2.DataSource = dtDetail
                                rptData2.DataBind()
                            End If
                            pnlExternal.Visible = True
                            pnlInternal.Visible = False
                        ElseIf cOrderTruckingCoil.TypeEMKL = "Internal" Then
                            If dtDetail.Rows.Count > 0 Then
                                dtDetail.Rows.Add()
                                rptData.DataSource = dtDetail
                                rptData.DataBind()
                            End If
                            pnlExternal.Visible = False
                            pnlInternal.Visible = True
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
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            If String.IsNullOrWhiteSpace(txtVendorPrice.Text) Then
                strErrorMessage += "Vendor Price Must Be Filled In.<br />"
            End If

            If String.IsNullOrWhiteSpace(txtPrice.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderTruckingCoil.Pk = CInt(idDecrypted)
                cOrderTruckingCoil.Rounduse = txtRounduse.Text
                cOrderTruckingCoil.Overtime = txtOverTimePrice.Text
                cOrderTruckingCoil.ChargeStay = txtChargeStay.Text
                cOrderTruckingCoil.VendorPrice = txtVendorPrice.Text
                cOrderTruckingCoil.Price = txtPrice.Text
                cOrderTruckingCoil.PICBy = Session("Username")
                cOrderTruckingCoil.PICBranch = Session("BranchId")
                cOrderTruckingCoil.PICPosition = Session("PositionId")
                If cOrderTruckingCoil.EditOrderAdminTruckingCoil(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & lblOrderCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved Order Number " + lblOrderCode.Text + " to database."
                    Response.Redirect("order_admtruckingcoil_view")
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class