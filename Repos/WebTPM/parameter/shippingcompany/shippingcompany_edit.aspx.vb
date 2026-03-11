Imports clsTPM
Imports System.IO
Public Class shippingcompany_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cShippingCompany As New MsShippingCompany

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
                cShippingCompany.Pk = CInt(idDecrypted)
                If cShippingCompany.RetrieveShippingCompany(strErrorMessage) Then
                    txtShippingCompanyCode.Text = cShippingCompany.Code
                    txtShippingCompanyName.Text = cShippingCompany.Name
                    txtPhone.Text = cShippingCompany.Phone
                    txtAddress.Text = cShippingCompany.Address
                    txtDescription.Text = cShippingCompany.Description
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
            If String.IsNullOrEmpty(txtShippingCompanyCode.Text) Then
                strErrorMessage += "ShippingCompany Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtShippingCompanyName.Text) Then
                strErrorMessage += "ShippingCompany Name Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cShippingCompany.Pk = CInt(idDecrypted)
                cShippingCompany.Code = Trim(txtShippingCompanyCode.Text)
                cShippingCompany.Name = Trim(txtShippingCompanyName.Text)
                cShippingCompany.Phone = Trim(txtPhone.Text)
                cShippingCompany.Address = Trim(txtAddress.Text)
                cShippingCompany.Description = Trim(txtDescription.Text)
                cShippingCompany.PICBy = Session("Username")
                cShippingCompany.PICBranch = Session("BranchId")
                cShippingCompany.PICPosition = Session("PositionId")

                If cShippingCompany.CheckShippingCompany(strErrorMessage) Then
                    If cShippingCompany.Result = cShippingCompany.Pk Or cShippingCompany.Result = 0 Then
                        If cShippingCompany.EditShippingCompany(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtShippingCompanyName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtShippingCompanyName.Text + " to database."
                            Response.Redirect("shippingcompany_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtShippingCompanyName.Text + " Already Exist. Please update different name " + txtShippingCompanyName.Text + "."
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