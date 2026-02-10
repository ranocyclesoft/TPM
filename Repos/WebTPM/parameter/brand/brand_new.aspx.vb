Imports clsTPM
Imports System.IO
Public Class brand_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/home/dashboard")
                        Else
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
            If String.IsNullOrEmpty(txtBranchCode.Text) Then
                strErrorMessage += "Brand Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBranchName.Text) Then
                strErrorMessage += "Brand Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim cbrand As New MsBrand
                cbrand.Code = Trim(txtBranchCode.Text)
                cbrand.Name = Trim(txtBranchName.Text)
                cbrand.Description = Trim(txtDescription.Text)
                cbrand.PICBy = Session("Username")
                cbrand.PICBranch = Session("BranchId")
                cbrand.PICPosition = Session("PositionId")
                If cbrand.CheckBrand(strErrorMessage) Then
                    If cbrand.Result = 0 Then
                        If cbrand.CreateBrand(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & txtBranchName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + txtBranchName.Text + " to database."
                            Response.Redirect("brand_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtBranchName.Text + " Already Exist. Please insert different Brand name " + txtBranchName.Text + "."
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

End Class