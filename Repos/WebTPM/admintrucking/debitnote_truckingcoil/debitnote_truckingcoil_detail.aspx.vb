Imports clsTPM
Imports System.IO
Public Class debitnote_truckingcoil_detail
    Inherits System.Web.UI.Page
    Dim idDecrypted As String
    Dim strErrorMessage As String
    Dim cDebitNoteTruckingCoil As New TrDebitNoteTruckingCoil
    Dim ttlPrice As Decimal = 0D

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
            idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
            Dim idArray As Array = idDecrypted.Split(";")
            cDebitNoteTruckingCoil.Pk = CInt(idArray(0).ToString)
            Dim dsDataDetail As New DataSet
            If cDebitNoteTruckingCoil.InvoiceTruckingCoilBillRetrieve(dsDataDetail, strErrorMessage) Then
                ViewState("Detail_Edit.dtDetail") = ""
                Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                ViewState("Detail_Edit.dtDetail") = dtDetail
                If dtDetail.Rows.Count > 0 Then
                    rptBill.DataSource = dtDetail
                    rptBill.DataBind()
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnBack_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnBack.Click
        Try
            Dim id2 As String = ""
            Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
            idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
            Dim idArray As Array = idDecrypted.Split(";")
            cDebitNoteTruckingCoil.Pk = CInt(idArray(0).ToString)
            If idArray.Length > 1 Then
                id2 = idArray(1).ToString
            End If

            If Not String.IsNullOrWhiteSpace(id2) Then
                Response.Redirect("debitnote_truckingcoil_edit.aspx?id=" + Secure.Encrypt(id2))
            Else
                Response.Redirect("debitnote_truckingcoil_new.aspx")
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptBill_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptBill.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblPrice As Label
            lblPrice = e.Item.FindControl("lblPrice")
            ttlPrice = ttlPrice + CDec(IIf(lblPrice.Text = "", 0, lblPrice.Text))
        End If

        If e.Item.ItemType = ListItemType.Footer Then
            Dim lblTotal As Label = TryCast(e.Item.FindControl("lblTotalPrice"), Label)
            If lblTotal IsNot Nothing Then
                lblTotal.Text = String.Format("{0, 0:n0}", ttlPrice)
            End If
        End If
    End Sub
End Class