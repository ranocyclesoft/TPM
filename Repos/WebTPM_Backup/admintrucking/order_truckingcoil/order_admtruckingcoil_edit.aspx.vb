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
                    lblImportOrderNo.Text = IIf(cOrderTruckingCoil.ImportOrderNo > 0, cOrderTruckingCoil.ImportOrderNo, "-")
                    lblServiceOrderType.Text = cOrderTruckingCoil.TypeServiceOrder
                    lblEMKLType.Text = cOrderTruckingCoil.TypeEMKL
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
                    lblHeavy.Text = cOrderTruckingCoil.Heavy
                    lblTypeCoil.Text = cOrderTruckingCoil.TypeCoil
                    lblAJUNo.Text = cOrderTruckingCoil.AJUNo
                    lblOrderNo.Text = cOrderTruckingCoil.OrderNo
                    lblDepo.Text = cOrderTruckingCoil.FkDepo
                    lblLoadingPrice.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.LoadingPrice)
                    lblRounduse.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.Rounduse)
                    lblOverTimePrice.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.Overtime)
                    If CDec(lblOverTimePrice.Text) > 0 Then
                        lblOverTime.Text = "YES"
                    Else
                        lblOverTime.Text = "NO"
                    End If
                    lblChargeStay.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.ChargeStay)
                    lblEscorterd.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.Escorterd)
                    lblMel.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.Mel)
                    lblPocketMoney.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.PocketMoney)
                    txtUJPrice.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.UJPrice)
                    lblUJRefundPrice.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.UJRefundPrice)
                    lblDescription.Text = String.Format("{0, 0:n2}", cOrderTruckingCoil.Description)

                    Dim dsDataDetail As New DataSet
                    If cOrderTruckingCoil.RetrieveOrderTruckingCoilDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail

                        If cOrderTruckingCoil.TypeEMKL = "External" Then
                            Page.ClientScript.RegisterStartupScript(Me.GetType(), "ActiveTab", "ActiveTabExternal()", True)
                            If dtDetail.Rows.Count > 0 Then
                                dtDetail.Rows.Add()
                                rptData2.DataSource = dtDetail
                                rptData2.DataBind()
                            Else
                                dtDetail.Rows.Add()
                                rptData2.DataSource = dtDetail
                                rptData2.DataBind()
                            End If
                            pnlExternal.Visible = True
                            pnlInternal.Visible = False
                        Else
                            Page.ClientScript.RegisterStartupScript(Me.GetType(), "ActiveTab", "ActiveTabInternal()", True)
                            If dtDetail.Rows.Count > 0 Then
                                dtDetail.Rows.Add()
                                rptData.DataSource = dtDetail
                                rptData.DataBind()
                            Else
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
            If String.IsNullOrWhiteSpace(txtUJPrice.Text) Then
                strErrorMessage += "UJ Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderTruckingCoil.Pk = CInt(idDecrypted)
                cOrderTruckingCoil.UJPrice = txtUJPrice.Text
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