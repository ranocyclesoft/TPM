Imports clsTPM
Imports System.IO
Public Class brand_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/home/dashboard")
                        Else

                            Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                            idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                            Dim cBrand As New MsBrand
                            cBrand.Pk = CInt(idDecrypted)
                            If cBrand.RetrieveBrand(strErrorMessage) Then
                                txtBrandCode.Text = cBrand.Code
                                txtBrandName.Text = cBrand.Name
                                txtDescription.Text = cBrand.Description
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
                    Next
                Else
                    Response.Redirect("default")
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
            If String.IsNullOrEmpty(txtBrandCode.Text) Then
                strErrorMessage += "Brand Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBrandName.Text) Then
                strErrorMessage += "Brand Name Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cbrand As New MsBrand
                cbrand.Pk = CInt(idDecrypted)
                cbrand.Code = Trim(txtBrandCode.Text)
                cbrand.Name = Trim(txtBrandName.Text)
                cbrand.Description = Trim(txtDescription.Text)
                cbrand.PICBy = Session("Username")
                cbrand.PICBranch = Session("BranchId")
                cbrand.PICPosition = Session("PositionId")

                If cbrand.CheckBrand(strErrorMessage) Then
                    If cbrand.Result = cbrand.Pk Or cbrand.Result = 0 Then
                        If cbrand.EditBrand(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtBrandName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtBrandName.Text + " to database."
                            Response.Redirect("brand_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtBrandName.Text + " Already Exist. Please update different brand name" + txtBrandName.Text + "."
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