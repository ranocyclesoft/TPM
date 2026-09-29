Imports clsTPM
Imports System.IO
Public Class trailer_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cTrailer As New MsTrailer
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
            If Not Page.IsPostBack Then
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTrailer.Pk = CInt(idDecrypted)
                If cTrailer.RetrieveTrailer(strErrorMessage) Then
                    lblTrailerCode.Text = cTrailer.Code
                    txtKIRExpDate.Text = cTrailer.KIRExpiredDate.ToString("dd MMMM yyyy")
                    txtKIRNo.Text = cTrailer.KIRNo
                    ddlSize.SelectedValue = cTrailer.Size
                    txtDescription.Text = cTrailer.Description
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
            If String.IsNullOrEmpty(txtKIRNo.Text) Then
                strErrorMessage += "KIR No. Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtKIRExpDate.Text) Then
                strErrorMessage += "KIR Date Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTrailer.Pk = CInt(idDecrypted)
                cTrailer.Code = Trim(lblTrailerCode.Text)
                cTrailer.KIRNo = Trim(txtKIRNo.Text)
                cTrailer.KIRExpiredDate = Trim(txtKIRExpDate.Text)
                cTrailer.Description = Trim(txtDescription.Text)
                cTrailer.Size = Trim(ddlSize.SelectedValue)
                cTrailer.PICBy = Session("Username")
                cTrailer.PICBranch = Session("BranchId")
                cTrailer.PICPosition = Session("PositionId")
                If cTrailer.CheckTrailer(strErrorMessage) Then
                    If cTrailer.Result = 0 Or cTrailer.Result = cTrailer.Pk Then
                        If cTrailer.EditTrailer(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtKIRNo.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtKIRNo.Text + " to database."
                            Response.Redirect("Trailer_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtKIRNo.Text + " already exist. Please insert different Trailer " + txtKIRNo.Text + "."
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