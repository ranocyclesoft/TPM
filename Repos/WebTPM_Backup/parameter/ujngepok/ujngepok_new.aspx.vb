Imports clsTPM
Imports System.IO
Public Class ujngepok_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cUJNgepok As New MsUJNgepok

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
                If Not Page.IsPostBack Then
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
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "UJ Ngepok"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
                cUJNgepok.Code = Trim(strCode)
                cUJNgepok.Garasi = Trim(ddlGarasi.SelectedValue)
                cUJNgepok.Ngepok = Trim(ddlNgepok.SelectedValue)
                cUJNgepok.UJ20 = Trim(txtUJ20.Text)
                cUJNgepok.UJ40 = Trim(txtUJ40.Text)
                cUJNgepok.Description = Trim(txtDescription.Text)

                cUJNgepok.PICBy = Session("Username")
                cUJNgepok.PICBranch = Session("BranchId")
                cUJNgepok.PICPosition = Session("PositionId")
                If cUJNgepok.CheckUJNgepok(strErrorMessage) Then
                    If cUJNgepok.Result = 0 Then
                        If cUJNgepok.CreateUJNgepok(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & ddlGarasi.SelectedItem.Text & " and " & ddlNgepok.SelectedItem.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            'set counter 
                            If cCounter.SetCounter(strErrorMessage) Then
                            Else
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + ddlGarasi.SelectedItem.Text & " and " & ddlNgepok.SelectedItem.Text + " to database."
                            Response.Redirect("ujngepok_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlGarasi.SelectedItem.Text & " and " & ddlNgepok.SelectedItem.Text + " already exist. Please insert different UJ Ngepok " + ddlGarasi.SelectedItem.Text & " and " & ddlNgepok.SelectedItem.Text + "."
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