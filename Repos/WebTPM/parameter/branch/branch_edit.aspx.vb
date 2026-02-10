Imports clsTPM
Imports System.IO
Public Class branch_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cBranch As New MsBranch
                cBranch.Pk = CInt(idDecrypted)
                If cBranch.RetrieveBranch(strErrorMessage) Then
                    txtBranchCode.Text = cBranch.Code
                    txtBranchName.Text = cBranch.Name
                    txtAddress.Text = cBranch.Address
                    txtSubDistrict.Text = cBranch.SubDistrict
                    txtDistrict.Text = cBranch.District
                    txtCity.Text = cBranch.City
                    txtZipCode.Text = cBranch.ZipCode
                    If cBranch.isHeadOffice Then
                        chbIsHeadOffice.Checked = True
                    Else
                        chbIsHeadOffice.Checked = False
                    End If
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
            If String.IsNullOrEmpty(txtBranchCode.Text) Then
                strErrorMessage += "Branch Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBranchName.Text) Then
                strErrorMessage += "Branch Name Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cbranch As New MsBranch
                cbranch.Pk = CInt(idDecrypted)
                cbranch.Code = Trim(txtBranchCode.Text)
                cbranch.Name = Trim(txtBranchName.Text)
                cbranch.Address = Trim(txtAddress.Text)
                cbranch.SubDistrict = Trim(txtSubDistrict.Text)
                cbranch.District = Trim(txtDistrict.Text)
                cbranch.City = Trim(txtCity.Text)
                cbranch.ZipCode = Trim(txtZipCode.Text)
                If chbIsHeadOffice.Checked Then
                    cbranch.isHeadOffice = True
                Else
                    cbranch.isHeadOffice = False
                End If
                cbranch.PICBy = Session("Username")
                cbranch.PICBranch = Session("BranchId")
                cbranch.PICPosition = Session("PositionId")
                If cbranch.CheckBranch(strErrorMessage) Then
                    If cbranch.Result = cbranch.Pk Or cbranch.Result = 0 Then
                        If cbranch.EditBranch(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtBranchName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtBranchName.Text + " to database."
                            Response.Redirect("branch_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtBranchName.Text + " Already Exist. Please update different branch name" + txtBranchName.Text + "."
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