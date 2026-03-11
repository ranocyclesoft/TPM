Imports clsTPM
Imports System.IO
Public Class goods_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/home/dashboard")
                        End If
                    Next
                Else
                    Response.Redirect("default")
                End If
            End If

            If Not IsPostBack Then
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cGoods As New MsGoods
                cGoods.Pk = CInt(idDecrypted)
                If cGoods.RetrieveGoods(strErrorMessage) Then
                    txtGoodsCode.Text = cGoods.Code
                    txtGoodsName.Text = cGoods.Name
                    txtDescription.Text = cGoods.Description
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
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
            pnlAlert.Visible = False
            lblAlert.Text = ""
            pnlWarning.Visible = False
            lblWarning.Text = ""

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtGoodsCode.Text) Then
                strErrorMessage += "Goods Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtGoodsName.Text) Then
                strErrorMessage += "Goods Name Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cGoods As New MsGoods
                cGoods.Pk = CInt(idDecrypted)
                cGoods.Code = Trim(txtGoodsCode.Text)
                cGoods.Name = Trim(txtGoodsName.Text)
                cGoods.Description = Trim(txtDescription.Text)
                cGoods.PICBy = Session("Username")
                cGoods.PICBranch = Session("BranchId")
                cGoods.PICPosition = Session("PositionId")

                If cGoods.CheckGoods(strErrorMessage) Then
                    If cGoods.Result = cGoods.Pk Or cGoods.Result = 0 Then
                        If cGoods.EditGoods(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtGoodsName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtGoodsName.Text + " to database."
                            Response.Redirect("goods_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtGoodsName.Text + " Already Exist. Please update different name " + txtGoodsName.Text + "."
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = ex.Message
        End Try
    End Sub
End Class