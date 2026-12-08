Imports clsTPM
Imports System.IO
Public Class stocksparepart_detail
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cStockSparepart As New TrStockSparepart
    Dim idDecrypted As String
    Dim totalQty As Int64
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
                Dim dsData As New DataSet
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cStockSparepart.Pk = CInt(idDecrypted)
                If cStockSparepart.RetrieveStockSparepart(strErrorMessage) Then
                    lblNameItem.Text = cStockSparepart.NameItem
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
                If cStockSparepart.RetrieveStockSparepartDetail(dsData, strErrorMessage) Then
                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    rptData.DataSource = dvData
                    rptData.DataBind()
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim hdnQty As HiddenField
            Dim hdnType As HiddenField
            Dim qty As Int64

            hdnQty = e.Item.FindControl("hdnQty")
            hdnType = e.Item.FindControl("hdnType")

            If hdnType.Value = "Out" Then
                qty = -CInt(IIf(hdnQty.Value = "", 0, hdnQty.Value))
            Else
                qty = CInt(IIf(hdnQty.Value = "", 0, hdnQty.Value))
            End If

            totalQty = totalQty + qty

        End If
        lblTotalStock.Text = totalQty
    End Sub
End Class