Imports clsKesawanFams
Imports System.Data
Imports System.IO
Imports System.Xml

Partial Class PurchaseOrder_Edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Private Sub CalcPercent()
        If ViewState("PurchaseOrder_Edit.dtTerm") IsNot Nothing Then
            Dim dtPercent As DataTable = ViewState("PurchaseOrder_Edit.dtTerm")
            Dim total As Double = 0
            For i As Integer = 0 To dtPercent.Rows.Count - 1
                total += dtPercent.Rows(i).Item("PaymentPercent_PurchaseOrderTerm")
            Next
            ViewState("TotalPercent") = total
            lblTotalPercentTerm.Text = ViewState("TotalPercent")
            If Convert.ToInt32(total) > 100 Then
                strErrorMessage += "Maximum Percent Value is 100%. <br />"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If
        End If
    End Sub

    Sub CountTransaction()
        Try
            Dim fee As Decimal = 0
            Dim subtotal As Decimal = 0
            Dim Discount As Decimal = 0
            Dim PPN As Decimal = 0
            Dim PPH As Decimal = 0
            Dim DiscountValue As Decimal = 0
            Dim PPNValue As Decimal = 0
            Dim PPHValue As Decimal = 0
            Dim ServiceFee As Decimal = 0

            If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
            If String.IsNullOrEmpty(txtSubTotal.Text) Then txtSubTotal.Text = "0"
            If String.IsNullOrEmpty(txtFee.Text) Then txtFee.Text = "0"
            subtotal = txtSubTotal.Text
            Discount = txtDiscount.Text
            PPN = txtPPN.Text
            PPH = txtPPH.Text
            fee = txtFee.Text

            ServiceFee = fee

            DiscountValue = subtotal * (Discount / 100)
            txtDiscountValue.Text = FormatNumber(DiscountValue, 0)
            PPNValue = (subtotal - DiscountValue) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 0)

            Dim cVendor As New MsVendor
            cVendor.Pk = Session("Vendor")

            If cVendor.RetrieveVendor(strErrorMessage) Then
                If cVendor.VendorType = "1" Then
                    PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
                    txtPPHValue.Text = FormatNumber(PPHValue, 0)
                Else
                    PPHValue = ServiceFee * (PPH / 100)
                    txtPPHValue.Text = FormatNumber(PPHValue, 0)
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

            txtGrandTotal.Text = FormatNumber((subtotal - DiscountValue) + PPNValue - PPHValue, 0)
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isEdit_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("PurchaseOrder_Edit.Pk").ToString) Then
                                Response.Redirect("PurchaseOrder_View.aspx")
                            End If
                            Dim PkId As String = Session("PurchaseOrder_Edit.Pk")

                            btnBrowseVendor.Attributes.Add("onclick", "javascript:return OpenPopupVendor('" & hfVendor.ClientID & "','" & txtVendor.ClientID & "')")
                            txtVendor.Attributes.Add("readonly", "readonly")
                            btnBrowseCurrency.Attributes.Add("onclick", "javascript:return OpenPopupCurrency('" & hfCurrency.ClientID & "','" & txtCurrency.ClientID & "')")
                            txtCurrency.Attributes.Add("readonly", "readonly")

                            btnBrowseDeliveredTo.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfDeliveredTo.ClientID & "','" & txtDeliveredTo.ClientID & "')")
                            txtDeliveredTo.Attributes.Add("readonly", "readonly")

                            btnBrowseDeliveredInvoiceTo.Attributes.Add("onclick", "javascript:return OpenPopupBranch('" & hfDeliveredInvoiceTo.ClientID & "','" & txtDeliveredInvoiceTo.ClientID & "')")
                            txtDeliveredInvoiceTo.Attributes.Add("readonly", "readonly")

                            txtSubTotal.Attributes.Add("readonly", "readonly")
                            txtGrandTotal.Attributes.Add("readonly", "readonly")
                            txtPPNValue.Attributes.Add("readonly", "readonly")
                            txtDiscountValue.Attributes.Add("readonly", "readonly")
                            txtPPHValue.Attributes.Add("readonly", "readonly")
                            txtFee.Attributes.Add("readonly", "readonly")

                            txtDate.Text = Format(Date.Now, "dd-MMM-yyyy")
                            txtPPN.Text = "0"
                            txtPPH.Text = "0"
                            txtDiscount.Text = "0"

                            Dim cPurchaseOrder As New TrPurchaseOrder
                            cPurchaseOrder.Pk = PkId
                            If cPurchaseOrder.RetrievePurchaseOrder(strErrorMessage) Then
                                txtCode.Text = cPurchaseOrder.Code
                                txtDate.Text = Format(cPurchaseOrder.TDate, "dd-MMM-yyyy")
                                hfBranch.Value = cPurchaseOrder.FkBranch
                                txtBranch.Text = cPurchaseOrder.NameBranch
                                txtVendor.Text = cPurchaseOrder.NameVendor
                                hfVendor.Value = cPurchaseOrder.FkVendor
                                txtQuoteNo.Text = cPurchaseOrder.QuoteNo
                                txtCurrency.Text = cPurchaseOrder.NameCurrency
                                hfCurrency.Value = cPurchaseOrder.FkCurrency

                                hfDeliveredTo.Value = cPurchaseOrder.DeliveredTo
                                txtDeliveredTo.Text = cPurchaseOrder.DeliveredToName
                                hfDeliveredInvoiceTo.Value = cPurchaseOrder.DeliveredInvoiceTo
                                txtDeliveredInvoiceTo.Text = cPurchaseOrder.DeliveredInvoiceToName

                                rdlPurchaseSite.Text = cPurchaseOrder.PurchaseSite
                                rdlPurchasePayment.Text = cPurchaseOrder.PurchasePayment
                                rdlAssetType.Text = cPurchaseOrder.AssetType

                                txtDescription.Text = cPurchaseOrder.Description.Replace("[newline]", Environment.NewLine)
                                txtPPN.Text = cPurchaseOrder.PPN
                                txtPPH.Text = cPurchaseOrder.PPH

                                txtFee.Text = cPurchaseOrder.ServiceFeePODetail

                                txtDiscount.Text = cPurchaseOrder.Discount
                                txtGrandTotal.Text = cPurchaseOrder.GrandTotal

                                Dim dsDataHeader As New DataSet
                                If cPurchaseOrder.RetrievePurchaseOrderHeader(dsDataHeader, strErrorMessage) Then
                                    ViewState("PurchaseOrder_Edit.dtHeader") = ""
                                    Dim dtHeader As DataTable = dsDataHeader.Tables(0)
                                    ViewState("PurchaseOrder_Edit.dtHeader") = dtHeader
                                    gvPurchaseRequest.DataSource = dtHeader
                                    gvPurchaseRequest.DataBind()

                                    txtItemGroup.Text = dtHeader.Rows(0).Item("Name_ItemGroup")
                                    hfItemGroup.Value = dtHeader.Rows(0).Item("Fk_ItemGroup")
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsDataDetail As New DataSet
                                If cPurchaseOrder.RetrievePurchaseOrderDetailView(dsDataDetail, strErrorMessage) Then
                                    ViewState("PurchaseOrder_Edit.dtItem") = ""
                                    Dim dtItem As DataTable = dsDataDetail.Tables(0)
                                    ViewState("PurchaseOrder_Edit.dtItem") = dtItem
                                    If dtItem.Rows.Count = 0 Then
                                        dtItem.Rows.Add()
                                        gvItem.DataSource = dtItem
                                        gvItem.DataBind()
                                        gvItem.Rows(0).Cells(11).Visible = False
                                    Else
                                        gvItem.DataSource = dtItem
                                        gvItem.DataBind()
                                    End If

                                    Dim SubTotal As Decimal = 0
                                    Dim feeCost As Decimal = 0
                                    For i As Integer = 0 To dtItem.Rows.Count - 1
                                        SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
                                        feeCost = feeCost + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
                                    Next
                                    txtSubTotal.Text = FormatNumber(SubTotal, 0)
                                    txtFee.Text = FormatNumber(feeCost, 0)

                                    Dim fee As Decimal = 0
                                    Dim Discount As Decimal = 0
                                    Dim PPN As Decimal = 0
                                    Dim PPH As Decimal = 0
                                    Dim DiscountValue As Decimal = 0
                                    Dim PPNValue As Decimal = 0
                                    Dim PPHValue As Decimal = 0
                                    Dim ServiceFee As Decimal = 0

                                    If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
                                    If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
                                    If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
                                    If String.IsNullOrEmpty(txtFee.Text) Then txtFee.Text = "0"

                                    Discount = txtDiscount.Text
                                    PPN = txtPPN.Text
                                    PPH = txtPPH.Text
                                    fee = txtFee.Text

                                    ServiceFee = fee

                                    DiscountValue = SubTotal * (Discount / 100)
                                    txtDiscountValue.Text = FormatNumber(DiscountValue, 0)
                                    PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
                                    txtPPNValue.Text = FormatNumber(PPNValue, 0)

                                    Dim cVendor As New MsVendor
                                    cVendor.Pk = Session("Vendor")

                                    If cVendor.RetrieveVendor(strErrorMessage) Then
                                        If cVendor.VendorType = "1" Then
                                            PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
                                            txtPPHValue.Text = FormatNumber(PPHValue, 0)
                                        Else
                                            PPHValue = ServiceFee * (PPH / 100)
                                            txtPPHValue.Text = FormatNumber(PPHValue, 0)
                                        End If
                                    Else
                                        Throw New Exception(strErrorMessage)
                                    End If

                                    txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                If cPurchaseOrder.RetrievePurchaseOrderHeader(strErrorMessage) Then
                                    If cPurchaseOrder.BudgetStatus = 1 Then
                                        lblBudgetStatus.Text = "Budgeted"
                                        lblBudgetStatus.ForeColor = Drawing.Color.Green
                                    ElseIf cPurchaseOrder.BudgetStatus = 0 Then
                                        lblBudgetStatus.Text = "Unbudgeted"
                                        lblBudgetStatus.ForeColor = Drawing.Color.Red
                                    Else
                                        lblBudgetStatus.Text = "Unknown"
                                    End If
                                End If

                                Dim cPurchaseOrderTerm As New TrPurchaseOrderTerm
                                Dim dsDataTerm As New DataSet
                                cPurchaseOrderTerm.CodePO = cPurchaseOrder.Code
                                If cPurchaseOrderTerm.RetreivePurchaseOrderTerm(dsDataTerm, strErrorMessage) Then
                                    ViewState("PurchaseOrder_Edit.dtTerm") = ""
                                    Dim dtTerm As DataTable = dsDataTerm.Tables(0)
                                    ViewState("PurchaseOrder_Edit.dtTerm") = dtTerm
                                    gvTermIn.DataSource = dtTerm
                                    gvTermIn.DataBind()
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                            Else
                                Throw New Exception(strErrorMessage)
                            End If

                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                            If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                        End If
                    End If
                Next
            Else
                Response.Redirect("default.aspx")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Response.Redirect("PurchaseOrder_View.aspx")
    End Sub

    Protected Sub btnUpdate_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnUpdate.Click
        Try
            strErrorMessage = ""

            If String.IsNullOrEmpty(txtVendor.Text) Then
                strErrorMessage += "Vendor Must Be Fill In.<br />"
            End If

            If String.IsNullOrEmpty(txtCurrency.Text) Then
                strErrorMessage += "Currency Must Be Fill In.<br />"
            End If

            If String.IsNullOrEmpty(txtDeliveredTo.Text) Then
                strErrorMessage += "Delivered To Must Be Fill In.<br />"
            End If
            If String.IsNullOrEmpty(txtDeliveredInvoiceTo.Text) Then
                strErrorMessage += "Delivered Invoice Must Be Fill In.<br />"
            End If

            If String.IsNullOrEmpty(txtPPN.Text) Then
                txtPPN.Text = "0"
                txtPPNValue.Text = "0"
            Else
                If Not IsNumeric(txtPPN.Text) Then
                    strErrorMessage += "PPN Must Be Numeric Only.<br />"
                End If
            End If

            If String.IsNullOrEmpty(txtPPH.Text) Then
                txtPPH.Text = "0"
                txtPPHValue.Text = "0"
            Else
                If Not IsNumeric(txtPPH.Text) Then
                    strErrorMessage += "PPH Must Be Numeric Only.<br />"
                End If
            End If

            If String.IsNullOrEmpty(txtDiscount.Text) Then
                txtDiscount.Text = "0"
                txtDiscountValue.Text = "0"
            Else
                If Not IsNumeric(txtDiscount.Text) Then
                    strErrorMessage += "Discount Must Be Numeric Only.<br />"
                End If
            End If

            Dim TotalPercentTerm As Integer = 0
            Dim dtTerm As New DataTable
            dtTerm = ViewState("PurchaseOrder_Edit.dtTerm")
            For i As Integer = 0 To dtTerm.Rows.Count - 1
                TotalPercentTerm += Convert.ToInt32(dtTerm.Rows(i).Item("PaymentPercent_PurchaseOrderTerm"))
            Next
            If TotalPercentTerm <> 100 Then
                strErrorMessage += "Term In Must Be Completed to 100%."
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            Dim cPurchaseOrder As New TrPurchaseOrder
            cPurchaseOrder.Code = txtCode.Text
            cPurchaseOrder.Pk = Session("PurchaseOrder_Edit.Pk")
            cPurchaseOrder.FkBranch = hfBranch.Value
            cPurchaseOrder.FkVendor = hfVendor.Value
            cPurchaseOrder.QuoteNo = txtQuoteNo.Text
            cPurchaseOrder.FkCurrency = hfCurrency.Value
            cPurchaseOrder.DeliveredTo = hfDeliveredTo.Value
            cPurchaseOrder.DeliveredInvoiceTo = hfDeliveredInvoiceTo.Value
            cPurchaseOrder.PurchaseSite = rdlPurchaseSite.Text
            cPurchaseOrder.PurchasePayment = rdlPurchasePayment.Text
            cPurchaseOrder.AssetType = rdlAssetType.Text
            cPurchaseOrder.Description = txtDescription.Text.Replace(Environment.NewLine, "[newline]")
            cPurchaseOrder.PPN = txtPPN.Text
            cPurchaseOrder.PPNValue = txtPPNValue.Text
            cPurchaseOrder.PPH = txtPPH.Text
            cPurchaseOrder.PPHValue = txtPPHValue.Text
            cPurchaseOrder.Discount = txtDiscount.Text
            cPurchaseOrder.DiscountValue = txtDiscountValue.Text
            cPurchaseOrder.GrandTotal = txtGrandTotal.Text
            cPurchaseOrder.dtItem = ViewState("PurchaseOrder_Edit.dtItem")
            cPurchaseOrder.dtHeader = ViewState("PurchaseOrder_Edit.dtHeader")
            cPurchaseOrder.dtTerm = ViewState("PurchaseOrder_Edit.dtTerm")

            If gvTermIn.Rows.Count > 1 Then
                cPurchaseOrder.isTermIn = 1
            Else
                cPurchaseOrder.isTermIn = 0
            End If

            cPurchaseOrder.PICBy = Session("Username")
            cPurchaseOrder.PICDate = Date.Now
            cPurchaseOrder.PICBranch = Session("BranchId")
            cPurchaseOrder.PICPosition = Session("PositionId")

            If cPurchaseOrder.EditPurchaseOrder(strErrorMessage) Then
                Dim cAuditTrail As New SysAuditTrail
                cAuditTrail.Type = "Edit"
                cAuditTrail.PICBy = Session("Username")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.Description = "Edit " & txtCode.Text
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Response.Redirect("PurchaseOrder_View.aspx")
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtDiscount_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtDiscount.TextChanged
        Try
            CountTransaction()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtPPN_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPPN.TextChanged
        Try
            CountTransaction()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtPPH_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtPPH.TextChanged
        Try
            CountTransaction()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvItem.EditIndex = e.NewEditIndex
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_Edit.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()

            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            txtSubTotalEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_Edit.dtItem")

            Dim txtQuantityEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")
            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")
            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")
            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")
            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")
            Dim txtDescriptionEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtDescriptionEdit")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPriceEdit.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            Else
                If Not IsNumeric(txtPriceEdit.Text) Then
                    strErrorMessage += "Price Must Be Numeric Only.<br />"
                End If
            End If
            If Not String.IsNullOrEmpty(txtOtherExpenseEdit.Text) Then
                If Not IsNumeric(txtOtherExpenseEdit.Text) Then
                    strErrorMessage += "Other Expense Must Be Numeric Only.<br />"
                End If
            Else
                txtOtherExpenseEdit.Text = "0"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * Convert.ToDecimal(txtPriceEdit.Text)) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)

            dtItem.Rows(gvItem.EditIndex).Item("Price_PurchaseOrderDetail") = txtPriceEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("OtherExpense_PurchaseOrderDetail") = txtOtherExpenseEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("ServiceFee_PurchaseOrderDetail") = FormatNumber(txtServiceFeeEdit.Text, 0)
            dtItem.Rows(gvItem.EditIndex).Item("SubTotal_PurchaseOrderDetail") = txtSubTotalEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("Description_PurchaseOrderDetail") = txtDescriptionEdit.Text

            Dim SubTotal As Decimal = 0
            Dim fee As Decimal = 0
            For i As Integer = 0 To dtItem.Rows.Count - 1
                SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
                fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            Next
            txtSubTotal.Text = FormatNumber(SubTotal, 0)
            txtFee.Text = FormatNumber(fee, 0)

            Dim Discount As Decimal = 0
            Dim PPN As Decimal = 0
            Dim PPH As Decimal = 0
            Dim DiscountValue As Decimal = 0
            Dim PPNValue As Decimal = 0
            Dim PPHValue As Decimal = 0
            Dim ServiceFee As Decimal = 0
            If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"

            ServiceFee = fee
            Discount = txtDiscount.Text
            PPN = txtPPN.Text
            PPH = txtPPH.Text
            DiscountValue = SubTotal * (Discount / 100)
            txtDiscountValue.Text = FormatNumber(DiscountValue, 0)
            PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 0)

            Dim cVendor As New MsVendor
            cVendor.Pk = Session("Vendor")

            If cVendor.RetrieveVendor(strErrorMessage) Then
                If cVendor.VendorType = "1" Then
                    PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
                    txtPPHValue.Text = FormatNumber(PPHValue, 0)
                Else
                    PPHValue = ServiceFee * (PPH / 100)
                    txtPPHValue.Text = FormatNumber(PPHValue, 0)
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

            txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)

            ViewState("PurchaseOrder_Edit.dtItem") = dtItem

            gvItem.EditIndex = -1
            gvItem.DataSource = dtItem
            gvItem.DataBind()

            Dim dtTerm As New DataTable
            dtTerm = ViewState("PurchaseOrder_Edit.dtTerm")
            For i As Integer = 0 To dtTerm.Rows.Count - 1
                dtTerm.Rows(i).Item("PaymentValue_PurchaseOrderTerm") = Convert.ToDecimal(dtTerm.Rows(i).Item("PaymentPercent_PurchaseOrderTerm")) * Convert.ToDouble(txtGrandTotal.Text) / 100
            Next
            gvTermIn.DataSource = dtTerm
            gvTermIn.DataBind()
            ViewState("PurchaseOrder_Edit.dtTerm") = dtTerm

        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvItem_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvItem.EditIndex = -1
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_Edit.dtItem")
            gvItem.DataSource = dtItem
            gvItem.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchaseRequest_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs)
        Try
            If e.CommandName.Equals("AddNew") Then
                Dim txtPurchaseRequest As TextBox = gvPurchaseRequest.FooterRow.FindControl("txtPurchaseRequest")
                Dim hfPurchaseRequest As HiddenField = gvPurchaseRequest.FooterRow.FindControl("hfPurchaseRequest")

                strErrorMessage = ""
                If String.IsNullOrEmpty(txtPurchaseRequest.Text) Then
                    strErrorMessage += "No Purchase Request Selected.<br />"
                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                Dim dtHeader As New DataTable
                dtHeader = ViewState("PurchaseOrder_Edit.dtHeader")

                For i As Integer = 0 To dtHeader.Rows.Count - 1
                    If hfPurchaseRequest.Value = dtHeader.Rows(i).Item("Fk_PurchaseRequest").ToString Then
                        Throw New Exception("Purchase Request Already Selected.")
                    End If
                Next

                If Not String.IsNullOrEmpty(dtHeader.Rows(0).Item(0).ToString) Then
                    dtHeader.Rows.Add()
                Else
                    gvPurchaseRequest.Rows(0).Cells(4).Visible = True
                    gvPurchaseRequest.Rows(0).Cells(5).Visible = True
                End If

                Dim cPurchaseRequest As New TrPurchaseRequest
                cPurchaseRequest.Pk = hfPurchaseRequest.Value
                If cPurchaseRequest.RetrievePurchaseRequest(strErrorMessage) Then
                    dtHeader.Rows(dtHeader.Rows.Count - 1).Item("Fk_PurchaseRequest") = hfPurchaseRequest.Value
                    dtHeader.Rows(dtHeader.Rows.Count - 1).Item("Code_PurchaseRequest") = txtPurchaseRequest.Text
                    dtHeader.Rows(dtHeader.Rows.Count - 1).Item("Date_PurchaseRequest") = cPurchaseRequest.TDate
                    dtHeader.Rows(dtHeader.Rows.Count - 1).Item("Name_ItemGroup") = cPurchaseRequest.NameItemGroup
                    txtBranch.Text = cPurchaseRequest.NameBranch
                    hfBranch.Value = cPurchaseRequest.FkBranch
                    txtItemGroup.Text = cPurchaseRequest.NameItemGroup
                    hfItemGroup.Value = cPurchaseRequest.FkItemGroup

                    ViewState("PurchaseOrder_Edit.dtHeader") = dtHeader

                    gvPurchaseRequest.DataSource = dtHeader
                    gvPurchaseRequest.DataBind()


                    ''''''''''''''Start Of Detail Zone''''''''''''''
                    Dim dsDetail As New DataSet
                    If cPurchaseRequest.RetrievePurchaseRequestDetail(dsDetail, strErrorMessage) Then
                        Dim dtItem As New DataTable
                        dtItem = ViewState("PurchaseOrder_Edit.dtItem")
                        If dtItem.Rows.Count = 1 Then
                            If String.IsNullOrEmpty(dtItem.Rows(0).Item("Fk_PurchaseRequest").ToString) Then
                                dtItem.Rows.RemoveAt(0)
                            End If
                        End If
                        For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                            dtItem.Rows.Add()
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_PurchaseRequest") = hfPurchaseRequest.Value
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Code_PurchaseRequest") = txtPurchaseRequest.Text
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_Item") = dsDetail.Tables(0).Rows(i).Item("Fk_Item")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Name_Item") = dsDetail.Tables(0).Rows(i).Item("Name_Item")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Name_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("Name_PurchaseRequestDetail")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("NeedDate_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("NeedDate_PurchaseRequestDetail")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("User_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("User_PurchaseRequestDetail")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_Section") = dsDetail.Tables(0).Rows(i).Item("Fk_Section")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Name_Section") = dsDetail.Tables(0).Rows(i).Item("Name_Section")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_Location") = dsDetail.Tables(0).Rows(i).Item("Fk_Location")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Name_Location") = dsDetail.Tables(0).Rows(i).Item("Name_Location")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Qty_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("Qty_PurchaseRequestDetail")
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Price_PurchaseOrderDetail") = "0"
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("OtherExpense_PurchaseOrderDetail") = "0"
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("SubTotal_PurchaseOrderDetail") = "0"
                            dtItem.Rows(dtItem.Rows.Count - 1).Item("Description_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("Description_PurchaseRequestDetail")
                        Next
                        ViewState("PurchaseOrder_Edit.dtItem") = dtItem
                        gvItem.DataSource = dtItem
                        gvItem.DataBind()
                        txtSubTotal.Text = "0"
                        txtGrandTotal.Text = "0"
                        txtPPNValue.Text = "0"
                        txtDiscountValue.Text = "0"
                        CountTransaction()
                    Else
                        Throw New Exception(strErrorMessage)
                    End If
                    ''''''''''''''End Of Detail Zone''''''''''''''
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchaseRequest_RowDeleting(ByVal sender As Object, ByVal e As GridViewDeleteEventArgs)
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("PurchaseOrder_Edit.dtHeader")
            Dim FkPurchaseRequest As Int64 = dtHeader.Rows(e.RowIndex).Item("Fk_PurchaseRequest")

            dtHeader.Rows.RemoveAt(e.RowIndex)

            If dtHeader.Rows.Count = 0 Then
                txtBranch.Text = ""
                hfBranch.Value = ""
                txtItemGroup.Text = ""
                hfItemGroup.Value = ""
                dtHeader.Rows.Add()

                ViewState("PurchaseOrder_Edit.dtHeader") = dtHeader

                gvPurchaseRequest.DataSource = dtHeader
                gvPurchaseRequest.DataBind()

                gvPurchaseRequest.Rows(0).Cells(4).Visible = False
                gvPurchaseRequest.Rows(0).Cells(5).Visible = False
            Else
                ViewState("PurchaseOrder_Edit.dtHeader") = dtHeader

                gvPurchaseRequest.DataSource = dtHeader
                gvPurchaseRequest.DataBind()
            End If

            ''''''''''''''Start Of Detail Zone''''''''''''''
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_Edit.dtItem")
            For i As Integer = dtItem.Rows.Count - 1 To 0 Step -1
                If dtItem.Rows(i).Item("Fk_PurchaseRequest") = FkPurchaseRequest Then
                    dtItem.Rows.RemoveAt(i)
                End If
            Next

            ViewState("PurchaseOrder_Edit.dtItem") = dtItem
            gvItem.DataSource = dtItem
            gvItem.DataBind()
            CountTransaction()
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
            ''''''''''''''End Of Detail Zone''''''''''''''
        End Try
    End Sub

    Protected Sub gvPurchaseRequest_RowEditing(ByVal sender As Object, ByVal e As GridViewEditEventArgs)
        Try
            gvPurchaseRequest.EditIndex = e.NewEditIndex
            Dim dtHeader As New DataTable
            dtHeader = ViewState("PurchaseOrder_Edit.dtHeader")
            gvPurchaseRequest.DataSource = dtHeader
            gvPurchaseRequest.DataBind()

            Dim txtPurchaseRequestEdit As TextBox = gvPurchaseRequest.Rows(gvPurchaseRequest.EditIndex).FindControl("txtPurchaseRequestEdit")
            Dim hfPurchaseRequestEdit As HiddenField = gvPurchaseRequest.Rows(gvPurchaseRequest.EditIndex).FindControl("hfPurchaseRequestEdit")
            Dim btnBrowsePurchaseRequestEdit As Button = gvPurchaseRequest.Rows(gvPurchaseRequest.EditIndex).FindControl("btnBrowsePurchaseRequestEdit")

            btnBrowsePurchaseRequestEdit.Attributes.Add("onclick", "javascript:OpenPopupPurchaseRequest('" & hfPurchaseRequestEdit.ClientID & "','" & txtPurchaseRequestEdit.ClientID & "')")
            txtPurchaseRequestEdit.Attributes.Add("readonly", "readonly")
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchaseRequest_RowUpdating(ByVal sender As Object, ByVal e As GridViewUpdateEventArgs)
        Try
            Dim dtHeader As New DataTable
            dtHeader = ViewState("PurchaseOrder_Edit.dtHeader")

            Dim txtPurchaseRequestEdit As TextBox = gvPurchaseRequest.Rows(gvPurchaseRequest.EditIndex).FindControl("txtPurchaseRequestEdit")
            Dim hfPurchaseRequestEdit As HiddenField = gvPurchaseRequest.Rows(gvPurchaseRequest.EditIndex).FindControl("hfPurchaseRequestEdit")
            Dim FkPurchaseRequest As Int64 = dtHeader.Rows(gvPurchaseRequest.EditIndex).Item("Fk_PurchaseRequest")

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtPurchaseRequestEdit.Text) Then
                strErrorMessage += "No Purchase Request Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            For i As Integer = 0 To dtHeader.Rows.Count - 1
                If i <> gvPurchaseRequest.EditIndex Then
                    If hfPurchaseRequestEdit.Value = dtHeader.Rows(i).Item("Fk_PurchaseRequest").ToString Then
                        Throw New Exception("Purchase Request Already Selected.")
                    End If
                End If
            Next

            If hfPurchaseRequestEdit.Value = FkPurchaseRequest Then
                gvPurchaseRequest.EditIndex = -1
                Exit Sub
            End If

            Dim cPurchaseRequest As New TrPurchaseRequest
            cPurchaseRequest.Pk = hfPurchaseRequestEdit.Value
            If cPurchaseRequest.RetrievePurchaseRequest(strErrorMessage) Then
                dtHeader.Rows(gvPurchaseRequest.EditIndex).Item("Fk_PurchaseRequest") = hfPurchaseRequestEdit.Value
                dtHeader.Rows(gvPurchaseRequest.EditIndex).Item("Code_PurchaseRequest") = txtPurchaseRequestEdit.Text
                dtHeader.Rows(gvPurchaseRequest.EditIndex).Item("Date_PurchaseRequest") = cPurchaseRequest.TDate
                dtHeader.Rows(gvPurchaseRequest.EditIndex).Item("Name_ItemGroup") = cPurchaseRequest.NameItemGroup
                txtBranch.Text = cPurchaseRequest.NameBranch
                hfBranch.Value = cPurchaseRequest.FkBranch
                txtItemGroup.Text = cPurchaseRequest.NameItemGroup
                hfItemGroup.Value = cPurchaseRequest.FkItemGroup
            End If

            ViewState("PurchaseOrder_Edit.dtHeader") = dtHeader

            gvPurchaseRequest.EditIndex = -1
            gvPurchaseRequest.DataSource = dtHeader
            gvPurchaseRequest.DataBind()

            ''''''''''''''Start Of Detail Zone''''''''''''''
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_Edit.dtItem")
            For i As Integer = dtItem.Rows.Count - 1 To 0 Step -1
                If dtItem.Rows(i).Item("Fk_PurchaseRequest") = FkPurchaseRequest Then
                    dtItem.Rows.RemoveAt(i)
                End If
            Next

            Dim dsDetail As New DataSet
            If cPurchaseRequest.RetrievePurchaseRequestDetail(dsDetail, strErrorMessage) Then
                For i As Integer = 0 To dsDetail.Tables(0).Rows.Count - 1
                    dtItem.Rows.Add()
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_PurchaseRequest") = hfPurchaseRequestEdit.Value
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Code_PurchaseRequest") = txtPurchaseRequestEdit.Text
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_Item") = dsDetail.Tables(0).Rows(i).Item("Fk_Item")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Name_Item") = dsDetail.Tables(0).Rows(i).Item("Name_Item")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Name_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("Name_PurchaseRequestDetail")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("NeedDate_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("NeedDate_PurchaseRequestDetail")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("User_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("User_PurchaseRequestDetail")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_Section") = dsDetail.Tables(0).Rows(i).Item("Fk_Section")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Name_Section") = dsDetail.Tables(0).Rows(i).Item("Name_Section")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Fk_Location") = dsDetail.Tables(0).Rows(i).Item("Fk_Location")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Name_Location") = dsDetail.Tables(0).Rows(i).Item("Name_Location")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Qty_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("Qty_PurchaseRequestDetail")
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Price_PurchaseOrderDetail") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("OtherExpense_PurchaseOrderDetail") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("SubTotal_PurchaseOrderDetail") = "0"
                    dtItem.Rows(dtItem.Rows.Count - 1).Item("Description_PurchaseOrderDetail") = dsDetail.Tables(0).Rows(i).Item("Description_PurchaseRequestDetail")
                Next
                ViewState("PurchaseOrder_Edit.dtItem") = dtItem
                gvItem.DataSource = dtItem
                gvItem.DataBind()
                txtFee.Text = "0"
                txtSubTotal.Text = "0"
                txtGrandTotal.Text = "0"
                txtPPNValue.Text = "0"
                txtPPHValue.Text = "0"
                txtDiscountValue.Text = "0"
                CountTransaction()
            Else
                Throw New Exception(strErrorMessage)
            End If
            ''''''''''''''End Of Detail Zone''''''''''''''
        Catch ex As Exception
            Me.cvErrorMessage.IsValid = False
            Me.cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchaseRequest_RowCancelingEdit(ByVal sender As Object, ByVal e As GridViewCancelEditEventArgs)
        Try
            gvPurchaseRequest.EditIndex = -1
            Dim dtHeader As New DataTable
            dtHeader = ViewState("PurchaseOrder_Edit.dtHeader")
            gvPurchaseRequest.DataSource = dtHeader
            gvPurchaseRequest.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvPurchaseRequest_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvPurchaseRequest.RowDataBound
        Try
            If e.Row.RowType = DataControlRowType.Footer Then
                Dim strScript As String = ""

                Dim hfPurchaseRequest As HiddenField = e.Row.FindControl("hfPurchaseRequest")
                Dim txtPurchaseRequest As TextBox = e.Row.FindControl("txtPurchaseRequest")
                Dim btnBrowsePurchaseRequest As Button = e.Row.FindControl("btnBrowsePurchaseRequest")

                btnBrowsePurchaseRequest.Attributes.Add("onclick", "javascript:OpenPopupPurchaseRequest('" & hfPurchaseRequest.ClientID & "','" & txtPurchaseRequest.ClientID & "')")
                txtPurchaseRequest.Attributes.Add("readonly", "readonly")
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtPriceEdit_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs)
        Try
            Dim dtItem As New DataTable
            dtItem = ViewState("PurchaseOrder_Edit.dtItem")

            Dim txtQuantityEdit As Label = gvItem.Rows(gvItem.EditIndex).FindControl("txtQuantityEdit")
            Dim txtPriceEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtPriceEdit")
            Dim txtOtherExpenseEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtOtherExpenseEdit")
            Dim txtServiceFeeEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtServiceFeeEdit")
            Dim txtSubTotalEdit As TextBox = gvItem.Rows(gvItem.EditIndex).FindControl("txtSubTotalEdit")

            txtSubTotalEdit.Text = (Convert.ToDecimal(txtQuantityEdit.Text) * Convert.ToDecimal(txtPriceEdit.Text)) + Convert.ToDecimal(txtOtherExpenseEdit.Text) + Convert.ToDecimal(txtServiceFeeEdit.Text)

            dtItem.Rows(gvItem.EditIndex).Item("Price_PurchaseOrderDetail") = txtPriceEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("OtherExpense_PurchaseOrderDetail") = txtOtherExpenseEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("ServiceFee_PurchaseOrderDetail") = txtServiceFeeEdit.Text
            dtItem.Rows(gvItem.EditIndex).Item("SubTotal_PurchaseOrderDetail") = txtSubTotalEdit.Text

            Dim SubTotal As Decimal = 0
            Dim fee As Decimal = 0
            For i As Integer = 0 To dtItem.Rows.Count - 1
                SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
                fee = fee + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
            Next
            txtSubTotal.Text = FormatNumber(SubTotal, 0)
            txtFee.Text = FormatNumber(fee, 0)

            Dim Discount As Decimal = 0
            Dim PPN As Decimal = 0
            Dim PPH As Decimal = 0
            Dim DiscountValue As Decimal = 0
            Dim PPNValue As Decimal = 0
            Dim PPHValue As Decimal = 0
            Dim ServiceFee As Decimal = 0
            If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
            If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
            If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"

            Discount = txtDiscount.Text
            PPN = txtPPN.Text
            PPH = txtPPH.Text
            ServiceFee = fee
            DiscountValue = SubTotal * (Discount / 100)
            txtDiscountValue.Text = FormatNumber(DiscountValue, 0)
            PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
            txtPPNValue.Text = FormatNumber(PPNValue, 0)

            Dim cVendor As New MsVendor
            cVendor.Pk = Session("Vendor")

            If cVendor.RetrieveVendor(strErrorMessage) Then
                If cVendor.VendorType = "1" Then
                    PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
                    txtPPHValue.Text = FormatNumber(PPHValue, 0)
                Else
                    PPHValue = ServiceFee * (PPH / 100)
                    txtPPHValue.Text = FormatNumber(PPHValue, 0)
                End If
            Else
                Throw New Exception(strErrorMessage)
            End If

            txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - PPHValue, 0)

        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub txtVendor_TextChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtVendor.TextChanged
        Try
            Dim cVendor As New MsVendor
            cVendor.Pk = hfVendor.Value
            If cVendor.RetrieveVendor(strErrorMessage) Then
                If String.IsNullOrEmpty(cVendor.NPWPNo) Then
                    txtPPN.Text = "0"
                    ViewState("VendorHasNPWP") = False
                Else
                    txtPPN.Text = "10"
                    ViewState("VendorHasNPWP") = True
                End If
                CountTransaction()
            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTermIn_RowCancelingEdit(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewCancelEditEventArgs) Handles gvTermIn.RowCancelingEdit
        Try
            gvTermIn.EditIndex = -1
            Dim dtTerm As New DataTable
            dtTerm = ViewState("PurchaseOrder_Edit.dtTerm")
            gvTermIn.DataSource = dtTerm
            gvTermIn.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTermIn_RowDataBound(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewRowEventArgs) Handles gvTermIn.RowDataBound
        Try
            ' Make sure the current GridViewRow is a data row.
            If e.Row.RowType = DataControlRowType.DataRow Then
                ' Make sure the current GridViewRow is either 
                ' in the normal state or an alternate row.
                If e.Row.RowState = DataControlRowState.Normal OrElse e.Row.RowState = DataControlRowState.Alternate Then
                    ' Add client-side confirmation when deleting.

                    DirectCast(e.Row.Cells(6).Controls(0), LinkButton).Attributes("onclick") = "if(!confirm('Are you certain you want to delete this field ?')) return false;"
                End If

            End If

            If e.Row.RowType = DataControlRowType.Footer Then
                Dim btnDateCalendar As HtmlControls.HtmlInputButton = e.Row.FindControl("btnDateCalendar")
                Dim txtDueDate_POTerm As TextBox = e.Row.FindControl("txtDueDate_POTerm")
                btnDateCalendar.Attributes.Add("onclick", "javascript:popUpCalendar(this, document.getElementById('" & txtDueDate_POTerm.ClientID & "'), 'dd-mmm-yyyy')")
                txtDueDate_POTerm.Attributes.Add("readonly", "readonly")
            End If

        Catch ex As Exception

        End Try
    End Sub

    Protected Sub gvTermIn_RowEditing(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewEditEventArgs) Handles gvTermIn.RowEditing
        gvTermIn.EditIndex = e.NewEditIndex
        Dim dtTerm As New DataTable
        dtTerm = ViewState("PurchaseOrder_Edit.dtTerm")
        gvTermIn.DataSource = dtTerm
        gvTermIn.DataBind()

    End Sub

    Protected Sub gvTermIn_RowUpdating(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewUpdateEventArgs) Handles gvTermIn.RowUpdating
        Try
            strErrorMessage = ""
            Dim dtTerm As New DataTable
            dtTerm = ViewState("PurchaseOrder_Edit.dtTerm")
            Dim txtEditTermDescription As TextBox = gvTermIn.Rows(gvTermIn.EditIndex).FindControl("txtEditTermDescription")
            Dim txtEditTermPercent As TextBox = gvTermIn.Rows(gvTermIn.EditIndex).FindControl("txtEditTermPercent")
            Dim lblEditValuePayment As Label = gvTermIn.Rows(gvTermIn.EditIndex).FindControl("lblEditValuePayment")

            Dim TotalPercent As Integer = 0
            For i As Integer = 0 To dtTerm.Rows.Count - 1
                TotalPercent += Convert.ToInt32(dtTerm.Rows(i).Item("PaymentPercent_PurchaseOrderTerm"))
            Next
            If TotalPercent > 100 Then
                strErrorMessage += "Term In Should Not Be More Than 100%"
            End If
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Throw New Exception(strErrorMessage)
            End If

            lblEditValuePayment.Text = Convert.ToInt32(txtEditTermPercent.Text) * Convert.ToDecimal(txtGrandTotal.Text) / 100
            dtTerm.Rows(gvTermIn.EditIndex).Item("Description_PurchaseOrderTerm") = txtEditTermDescription.Text
            dtTerm.Rows(gvTermIn.EditIndex).Item("PaymentPercent_PurchaseOrderTerm") = txtEditTermPercent.Text
            dtTerm.Rows(gvTermIn.EditIndex).Item("PaymentValue_PurchaseOrderTerm") = lblEditValuePayment.Text 'Convert.ToInt32(dtTerm.Rows(gvTermIn.EditIndex).Item("PaymentPercent_PurchaseOrderTerm")) * Convert.ToDecimal(txtGrandTotal.Text) / 100 'ValuePayment 'lblEditValuePayment.Text lblEditValuePayment.Text '

            ViewState("PurchaseOrder_Edit.dtTerm") = dtTerm

            gvTermIn.EditIndex = -1
            gvTermIn.DataSource = dtTerm
            gvTermIn.DataBind()
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
       
    End Sub

    Protected Sub gvTermIn_RowCommand(ByVal sender As Object, ByVal e As GridViewCommandEventArgs) Handles gvTermIn.RowCommand
        Try
            If e.CommandName.Equals("Add") Then
                strErrorMessage = ""
                Dim txtDueDate_POTerm As TextBox = gvTermIn.FooterRow.FindControl("txtDueDate_POTerm")
                Dim txtDescription As TextBox = gvTermIn.FooterRow.FindControl("txtDescription")
                Dim txtPercentagePayment As TextBox = gvTermIn.FooterRow.FindControl("txtPercentagePayment")
                Dim txtValuePayment As TextBox = gvTermIn.FooterRow.FindControl("txtValuePayment")

                If String.IsNullOrEmpty(txtDueDate_POTerm.Text) Then
                    strErrorMessage += "Date Must Be Selected First. <br />"
                End If

                If String.IsNullOrEmpty(txtPercentagePayment.Text) Then
                    strErrorMessage += "Percentage Payment Must Be Filled In. <br />"
                ElseIf Not IsNumeric(txtPercentagePayment.Text) Then
                    strErrorMessage += "Percentage Payment Is Numeric Only. <br />"
                End If

                'If String.IsNullOrEmpty(txtValuePayment.Text) Then
                '    strErrorMessage += "Value Payment Must Be Filled In. <br />"
                'ElseIf Not IsNumeric(txtValuePayment.Text) Then
                '    strErrorMessage += "Value Payment Is Numeric Only. <br />"
                'End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If
                Dim dtTerm As New DataTable
                dtTerm = ViewState("PurchaseOrder_Edit.dtTerm")

                Dim total As Double = 0
                Dim strTgl As String = txtDueDate_POTerm.Text
                For i As Integer = 0 To dtTerm.Rows.Count - 1
                    If CDate(strTgl) <= CDate(dtTerm.Rows(i).Item("DueDate_PurchaseOrderTerm").ToString) Then
                        Throw New Exception("Date Should Not Be Less Than Or Same The Existing Date. <br />")
                    End If

                    total += CDbl(Convert.ToDouble(dtTerm.Rows(i).Item("PaymentPercent_PurchaseOrderTerm").ToString))
                Next

                If Convert.ToInt32(txtPercentagePayment.Text) + total <> 100 Then
                    strErrorMessage += "Percent Term Must Be 100%. <br />"
                End If

                If Not String.IsNullOrEmpty(dtTerm.Rows(0).Item(0).ToString) Then
                    dtTerm.Rows.Add()
                End If

                If Not String.IsNullOrEmpty(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If

                dtTerm.Rows(dtTerm.Rows.Count - 1).Item("DueDate_PurchaseOrderTerm") = txtDueDate_POTerm.Text
                dtTerm.Rows(dtTerm.Rows.Count - 1).Item("Description_PurchaseOrderTerm") = txtDescription.Text
                'dtTerm.Rows(dtTerm.Rows.Count - 1).Item("Description_PurchaseOrderTerm") = txtDescription.Text
                dtTerm.Rows(dtTerm.Rows.Count - 1).Item("PaymentPercent_PurchaseOrderTerm") = txtPercentagePayment.Text
                dtTerm.Rows(dtTerm.Rows.Count - 1).Item("PaymentValue_PurchaseOrderTerm") = (Convert.ToInt32(txtPercentagePayment.Text) / 100) * Convert.ToDecimal(txtGrandTotal.Text)
                ViewState("PurchaseOrder_Edit.dtTerm") = dtTerm
                gvTermIn.DataSource = dtTerm
                gvTermIn.DataBind()

                'CalcPercent()
            End If
        Catch ex As Exception
            cvErrorMessage.IsValid = False
            cvErrorMessage.ErrorMessage = ex.Message
        End Try
    End Sub

    Protected Sub gvTermIn_RowDeleting(ByVal sender As Object, ByVal e As System.Web.UI.WebControls.GridViewDeleteEventArgs) Handles gvTermIn.RowDeleting
        Dim dtTermIn As New DataTable
        dtTermIn = ViewState("PurchaseOrder_Edit.dtTerm")
        Dim strDateTerm As Date = dtTermIn.Rows(e.RowIndex).Item("DueDate_PurchaseOrderTerm")
        dtTermIn.Rows.RemoveAt(e.RowIndex)

        ViewState("PurchaseOrder_Edit.dtTerm") = dtTermIn
        gvTermIn.DataSource = dtTermIn
        gvTermIn.DataBind()

        If gvTermIn.Rows.Count <= 0 Then
            dtTermIn.Rows.Add()
            gvTermIn.DataSource = dtTermIn
            gvTermIn.DataBind()
        End If

    End Sub

    'Protected Sub gvItem_RowDataBound(ByVal sender As Object, ByVal e As GridViewRowEventArgs) Handles gvItem.RowDataBound
    '    Try
    '        If e.Row.RowType = DataControlRowType.DataRow Then
    '            e.Row.Cells(9).Text = FormatNumber(DirectCast(e.Row.Cells(9).Controls(0), Label).ToString(), 6)
    '            e.Row.Cells(10).Text = Convert.ToDecimal(e.Row.Cells(10).Text).ToString("#,##0")
    '            e.Row.Cells(11).Text = Convert.ToDecimal(e.Row.Cells(11).Text).ToString("#,##0")
    '        End If
    '    Catch ex As Exception

    '    End Try
    'End Sub
End Class
