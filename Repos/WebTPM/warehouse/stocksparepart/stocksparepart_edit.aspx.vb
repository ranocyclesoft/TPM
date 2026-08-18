Imports clsTPM
Imports System.IO
Public Class stocksparepart_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cStockSparepart As New TrStockSparepart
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
                LoadItem()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cStockSparepart.Pk = CInt(idDecrypted)
                If cStockSparepart.RetrieveStockSparepart(strErrorMessage) Then
                    ddlItem.SelectedValue = cStockSparepart.FkItem
                    txtQty.Text = cStockSparepart.Qty
                    txtPrice.Text = String.Format("{0, 0:n2}", cStockSparepart.Price)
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
    Private Sub LoadItem()
        Try
            Dim dsData As New DataSet
            Dim cMsItem As New MsItem
            If cMsItem.RetrieveItem(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlItem.DataSource = dvData
                ddlItem.DataValueField = "Pk_Item"
                ddlItem.DataTextField = "Code_Item"
                ddlItem.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlItem.Items.Insert(0, li)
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
            strErrorMessage = ""
            If ddlItem.SelectedValue = "0" Then
                strErrorMessage += "No Item Selected.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtPrice.Text) Then
                strErrorMessage += "Price Must be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtQty.Text) Then
                strErrorMessage += "Qty Must be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cStockSparepart.Pk = CInt(idDecrypted)
                cStockSparepart.FkItem = ddlItem.SelectedValue
                cStockSparepart.Qty = Trim(txtQty.Text)
                cStockSparepart.Price = Trim(txtPrice.Text)

                cStockSparepart.PICBy = Session("Username")
                cStockSparepart.PICBranch = Session("BranchId")
                cStockSparepart.PICPosition = Session("PositionId")
                If cStockSparepart.CheckStockSparepart(strErrorMessage) Or cStockSparepart.Result = 0 Then
                    If cStockSparepart.EditStockSparepart(strErrorMessage) Then
                        Dim cAuditTrail As New SysAuditTrail
                        cAuditTrail.Type = "Edit"
                        cAuditTrail.PICBy = Session("Username")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                        cAuditTrail.Description = "Edit " & ddlItem.Text
                        If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                            Throw New Exception(strErrorMessage)
                        End If
                        Session("SuccessInfo") = "Succesfully update saved " + ddlItem.SelectedItem.Text + " to database."
                        Response.Redirect("stocksparepart_view")
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = "" + ddlItem.Text + " already exist. Please insert different item name " + ddlItem.SelectedItem.Text + "."
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class