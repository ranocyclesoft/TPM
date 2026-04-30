Imports clsTPM
Imports System.IO
Public Class pettycash_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cPettyCash As New MsPettyCash
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/home/dashboard")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            If Not IsPostBack Then
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cPettyCash.Pk = CInt(idDecrypted)
                If cPettyCash.RetrievePettyCash(strErrorMessage) Then
                    lblPettyCashCode.Text = cPettyCash.Code
                    txtPettyCashName.Text = cPettyCash.Name
                    txtLimit.Text = String.Format("{0, 0:n2}", cPettyCash.Limit)
                    txtDescription.Text = cPettyCash.Description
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
            If String.IsNullOrEmpty(txtPettyCashName.Text) Then
                strErrorMessage += "Petty Cash Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtLimit.Text) Then
                strErrorMessage += "Limit Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cPettyCash.Pk = CInt(idDecrypted)
                cPettyCash.Code = Trim(lblPettyCashCode.Text)
                cPettyCash.Limit = Trim(txtLimit.Text)
                cPettyCash.Name = Trim(txtPettyCashName.Text)
                cPettyCash.Description = Trim(txtDescription.Text)
                cPettyCash.PICBy = Session("Username")
                cPettyCash.PICBranch = Session("BranchId")
                cPettyCash.PICPosition = Session("PositionId")

                If cPettyCash.CheckPettyCash(strErrorMessage) Then
                    If cPettyCash.Result = cPettyCash.Pk Or cPettyCash.Result = 0 Then
                        If cPettyCash.EditPettyCash(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtPettyCashName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtPettyCashName.Text + " to database."
                            Response.Redirect("pettycash_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtPettyCashName.Text + " already exist. Please update different name " + txtPettyCashName.Text + "."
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