Imports clsTPM
Imports System.IO
Public Class ujngepok_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cUJNgepok As New MsUJNgepok
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/access_denied")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If
            If Not Page.IsPostBack Then
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cUJNgepok.Pk = CInt(idDecrypted)
                If cUJNgepok.RetrieveUJNgepok(strErrorMessage) Then
                    lblUJNgepokCode.Text = cUJNgepok.Code
                    ddlGarasi.Text = cUJNgepok.Garasi
                    ddlNgepok.SelectedValue = cUJNgepok.Ngepok
                    txtUJ20.Text = String.Format("{0, 0:n2}", cUJNgepok.UJ20)
                    txtUJ40.Text = String.Format("{0, 0:n2}", cUJNgepok.UJ40)
                    txtDescription.Text = cUJNgepok.Description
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
            If String.IsNullOrEmpty(txtUJ20.Text) Then
                strErrorMessage += "UJ 20 Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUJ40.Text) Then
                strErrorMessage += "UJ 40 Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cUJNgepok.Pk = CInt(idDecrypted)
                cUJNgepok.Code = Trim(lblUJNgepokCode.Text)
                cUJNgepok.Garasi = Trim(ddlGarasi.SelectedValue)
                cUJNgepok.Ngepok = Trim(ddlNgepok.Text)
                cUJNgepok.UJ20 = Trim(txtUJ20.Text)
                cUJNgepok.UJ40 = Trim(txtUJ40.Text)
                cUJNgepok.Description = Trim(txtDescription.Text)

                cUJNgepok.PICBy = Session("Username")
                cUJNgepok.PICBranch = Session("BranchId")
                cUJNgepok.PICPosition = Session("PositionId")
                If cUJNgepok.CheckUJNgepok(strErrorMessage) Then
                    If cUJNgepok.Result = 0 Or cUJNgepok.Result = cUJNgepok.Pk Then
                        If cUJNgepok.EditUJNgepok(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & ddlGarasi.SelectedItem.Text & " and " & ddlNgepok.SelectedItem.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + ddlGarasi.SelectedItem.Text & " and " & ddlNgepok.SelectedItem.Text + " to database."
                            Response.Redirect("ujngepok_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlGarasi.SelectedItem.Text & " and " & ddlNgepok.SelectedItem.Text + " already exist. Please insert different UJ Ngepok " + ddlGarasi.SelectedItem.Text & " " & ddlNgepok.SelectedItem.Text + "."
                        Exit Sub
                    End If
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
End Class