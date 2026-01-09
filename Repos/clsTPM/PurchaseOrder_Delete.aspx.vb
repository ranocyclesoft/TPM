Imports clsKesawanFams
Imports System.Data
Imports System.IO

Partial Class PurchaseOrder_Delete
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Session("Menu") Is Nothing Then
                Dim dsData As DataSet = Session("Menu")
                For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                    If Not Row.Item("isDelete_GroupAccess") Then
                        Response.Redirect("home.aspx")
                    Else
                        If Not Page.IsPostBack Then
                            If String.IsNullOrEmpty(Session("PurchaseOrder_Delete.Pk").ToString) Then
                                Response.Redirect("PurchaseOrder_View.aspx")
                            End If
                            Dim PkId As String = Session("PurchaseOrder_Delete.Pk")

                            Dim cPurchaseOrder As New TrPurchaseOrder
                            cPurchaseOrder.Pk = PkId
                            If cPurchaseOrder.RetrievePurchaseOrder(strErrorMessage) Then
                                txtCode.Text = cPurchaseOrder.Code
                                txtDate.Text = cPurchaseOrder.TDate
                                txtBranch.Text = cPurchaseOrder.NameBranch
                                txtVendor.Text = cPurchaseOrder.NameVendor
                                txtQuoteNo.Text = cPurchaseOrder.QuoteNo
                                txtCurrency.Text = cPurchaseOrder.NameCurrency
                                txtCurrencyRate.Text = cPurchaseOrder.CurrencyRate
                                txtDescription.Text = cPurchaseOrder.Description.Replace("[newline]", Environment.NewLine)
                                lblCreatedBy.Text = cPurchaseOrder.CreatorBy
                                lblLastApprovalStatus.Text = cPurchaseOrder.ApprovalStatus
                                lblLastApprovedBy.Text = cPurchaseOrder.LastEditorBy
                                lblLastApprovalDate.Text = cPurchaseOrder.LastEditorDate
                                If String.IsNullOrEmpty(cPurchaseOrder.ApprovalRemarks) Then
                                    lblApprovalRemarks.Text = ""
                                Else
                                    lblApprovalRemarks.Text = cPurchaseOrder.ApprovalRemarks.Replace("[newline]", Environment.NewLine)
                                End If
                                If cPurchaseOrder.ApprovalStatus = "Full Approved" Or cPurchaseOrder.ApprovalStatus = "Rejected" Then
                                    lblFinishWorflow.Text = "Yes"
                                Else
                                    lblFinishWorflow.Text = "No"
                                End If
                                txtPPN.Text = cPurchaseOrder.PPN
                                txtPPH.Text = cPurchaseOrder.PPH
                                txtDiscount.Text = cPurchaseOrder.Discount
                                txtGrandTotal.Text = cPurchaseOrder.GrandTotal
                                txtPPHValue.Text = cPurchaseOrder.PPHValue

                                Dim dsDataHeader As New DataSet
                                If cPurchaseOrder.RetrievePurchaseOrderHeader(dsDataHeader, strErrorMessage) Then
                                    Dim dtHeader As DataTable = dsDataHeader.Tables(0)
                                    gvPurchaseRequest.DataSource = dtHeader
                                    gvPurchaseRequest.DataBind()

                                    txtItemGroup.Text = dtHeader.Rows(0).Item("Name_ItemGroup")
                                Else
                                    Throw New Exception(strErrorMessage)
                                End If

                                Dim dsDataDetail As New DataSet
                                If cPurchaseOrder.RetrievePurchaseOrderDetailView(dsDataDetail, strErrorMessage) Then
                                    Dim dtItem As DataTable = dsDataDetail.Tables(0)
                                    gvItem.DataSource = dtItem
                                    gvItem.DataBind()

                                    Dim SubTotal As Decimal = 0
                                    'Dim feeCost As Decimal = 0
                                    For i As Integer = 0 To dtItem.Rows.Count - 1
                                        SubTotal = SubTotal + dtItem.Rows(i).Item("SubTotal_PurchaseOrderDetail")
                                        'feeCost = feeCost + dtItem.Rows(i).Item("ServiceFee_PurchaseOrderDetail")
                                    Next
                                    txtSubTotal.Text = FormatNumber(SubTotal, 0)
                                    'txtFee.Text = FormatNumber(feeCost, 0)

                                    'Dim fee As Decimal = 0
                                    Dim Discount As Decimal = 0
                                    Dim PPN As Decimal = 0
                                    Dim PPH As Decimal = 0
                                    Dim DiscountValue As Decimal = 0
                                    Dim PPNValue As Decimal = 0
                                    Dim PPHValue As Decimal = 0
                                    'Dim ServiceFee As Decimal = 0
                                    If String.IsNullOrEmpty(txtDiscount.Text) Then txtDiscount.Text = "0"
                                    If String.IsNullOrEmpty(txtPPN.Text) Then txtPPN.Text = "0"
                                    If String.IsNullOrEmpty(txtPPH.Text) Then txtPPH.Text = "0"
                                    'If String.IsNullOrEmpty(txtFee.Text) Then txtFee.Text = "0"

                                    Discount = txtDiscount.Text
                                    PPN = txtPPN.Text
                                    PPH = txtPPH.Text
                                    txtPPHValue.Text = cPurchaseOrder.PPHValue
                                    'fee = txtFee.Text

                                    'ServiceFee = fee

                                    DiscountValue = SubTotal * (Discount / 100)
                                    txtDiscountValue.Text = FormatNumber(DiscountValue, 0)
                                    PPNValue = (SubTotal - DiscountValue) * (PPN / 100)
                                    txtPPNValue.Text = FormatNumber(PPNValue, 0)

                                    'Dim cVendor As New MsVendor
                                    'cVendor.Pk = Session("Vendor")

                                    'If cVendor.RetrieveVendor(strErrorMessage) Then
                                    '    If cVendor.VendorType = "1" Then
                                    '        PPHValue = ((ServiceFee * 0.975) * (50 / 100)) * (PPH / 100)
                                    '        txtPPHValue.Text = FormatNumber(PPHValue, 0)
                                    '    Else
                                    '        PPHValue = ServiceFee * (PPH / 100)
                                    '        txtPPHValue.Text = FormatNumber(PPHValue, 0)
                                    '    End If
                                    'Else
                                    '    Throw New Exception(strErrorMessage)
                                    'End If

                                    txtGrandTotal.Text = FormatNumber((SubTotal - DiscountValue) + PPNValue - txtPPHValue.Text, 0)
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

    Protected Sub btnDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDelete.Click
        Try
            Dim cPurchaseOrder As New TrPurchaseOrder
            cPurchaseOrder.Pk = Session("PurchaseOrder_Delete.Pk")
            cPurchaseOrder.PICBy = Session("Username")
            cPurchaseOrder.PICDate = Date.Now
            cPurchaseOrder.PICBranch = Session("BranchId")
            cPurchaseOrder.PICPosition = Session("PositionId")
            If cPurchaseOrder.RemovePurchaseOrder(strErrorMessage) Then
                Dim cAuditTrail As New SysAuditTrail
                cAuditTrail.Type = "Delete"
                cAuditTrail.PICBy = Session("Username")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.Description = "Deleting " & txtCode.Text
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
End Class
