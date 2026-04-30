Imports clsTPM
Imports System.IO
Public Class branch_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                If Not CType(Session("isSysAdmin"), Boolean) Then
                    If Not Session("Menu") Is Nothing Then
                        Dim dsData As DataSet = Session("Menu")
                        For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx'")
                            If Not Row.Item("isAdd_GroupAccess") Then
                                Response.Redirect("~/access_denied")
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
                        Response.Redirect("~/default")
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
            If String.IsNullOrEmpty(txtBranchName.Text) Then
                strErrorMessage += "Branch Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Branch"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

                Dim cbranch As New MsBranch
                cbranch.Code = Trim(strCode)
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
                    If cbranch.Result = 0 Then
                        If cbranch.CreateBranch(strErrorMessage) Then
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
                            'set counter 
                            If cCounter.SetCounter(strErrorMessage) Then
                            Else
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + txtBranchName.Text + " to database."
                            Response.Redirect("branch_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtBranchName.Text + " already exist. Please insert different Branch name " + txtBranchName.Text + "."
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