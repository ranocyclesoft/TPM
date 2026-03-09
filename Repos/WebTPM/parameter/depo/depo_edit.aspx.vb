Imports clsTPM
Imports System.IO
Public Class depo_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cDepo As New MsDepo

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
                cDepo.Pk = CInt(idDecrypted)
                If cDepo.RetrieveDepo(strErrorMessage) Then
                    txtDepoCode.Text = cDepo.Code
                    txtDepoName.Text = cDepo.Name
                    txtAddress.Text = cDepo.Address
                    txtRefundDuration.Text = cDepo.RefundDuration
                    txtRevisiDuration.Text = cDepo.RevisiDuration
                    txtReprintDuration.Text = cDepo.ReprintDuration
                    txtDescription.Text = cDepo.Description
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
            If String.IsNullOrEmpty(txtDepoCode.Text) Then
                strErrorMessage += "Depo Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDepoName.Text) Then
                strErrorMessage += "Depo Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAddress.Text) Then
                strErrorMessage += "Address Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cDepo As New MsDepo
                cDepo.Pk = CInt(idDecrypted)
                cDepo.Code = Trim(txtDepoCode.Text)
                cDepo.Name = Trim(txtDepoName.Text)
                cDepo.Address = Trim(txtAddress.Text)
                cDepo.RefundDuration = Trim(txtRefundDuration.Text)
                cDepo.ReprintDuration = Trim(txtReprintDuration.Text)
                cDepo.RevisiDuration = Trim(txtRevisiDuration.Text)
                cDepo.Description = Trim(txtDescription.Text)
                cDepo.PICBy = Session("Username")
                cDepo.PICBranch = Session("BranchId")
                cDepo.PICPosition = Session("PositionId")

                If cDepo.CheckDepo(strErrorMessage) Then
                    If cDepo.Result = cDepo.Pk Or cDepo.Result = 0 Then
                        If cDepo.EditDepo(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtDepoName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtDepoName.Text + " to database."
                            Response.Redirect("depo_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtDepoName.Text + " Already Exist. Please update different name " + txtDepoName.Text + "."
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