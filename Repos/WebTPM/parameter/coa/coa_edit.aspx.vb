Imports clsTPM
Imports System.IO
Public Class coa_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then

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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cCOA As New MsCOA
                cCOA.Pk = CInt(idDecrypted)
                If cCOA.RetrieveCOA(strErrorMessage) Then
                    txtCOACode.Text = cCOA.Code
                    txtCOAName.Text = cCOA.Name
                    txtCOAMasterCode.Text = cCOA.MasterCode
                    ddlCOALevel.SelectedValue = cCOA.COALevel
                    If cCOA.COAType = 1 Then
                        rdoCOAType.SelectedValue = 1
                    Else
                        rdoCOAType.SelectedValue = 2
                    End If
                    ddlCOAReport.SelectedValue = cCOA.COAReport
                    rbCOAPosition.SelectedValue = cCOA.COAPosition
                    txtCOADebet.Text = String.Format("{0, 0:n0}", cCOA.COADebit)
                    txtCOACredit.Text = String.Format("{0, 0:n0}", cCOA.COACredit)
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
            If String.IsNullOrEmpty(txtCOACode.Text) Then
                strErrorMessage += "COA Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCOAName.Text) Then
                strErrorMessage += "COA Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cCOA As New MsCOA
                cCOA.Pk = CInt(idDecrypted)
                cCOA.Code = Trim(txtCOACode.Text)
                cCOA.Name = Trim(txtCOAName.Text)
                cCOA.MasterCode = Trim(txtCOAMasterCode.Text)
                cCOA.COALevel = Trim(ddlCOALevel.SelectedValue)
                cCOA.COAType = Trim(rdoCOAType.SelectedValue)
                cCOA.COAReport = Trim(ddlCOAReport.SelectedValue)
                cCOA.COAPosition = Trim(rbCOAPosition.SelectedValue)
                cCOA.COADebit = txtCOADebet.Text
                cCOA.COACredit = txtCOACredit.Text
                cCOA.PICBy = Session("Username")
                cCOA.PICBranch = Session("BranchId")
                cCOA.PICPosition = Session("PositionId")

                If cCOA.CheckCOA(strErrorMessage) Then
                    If cCOA.Result = cCOA.Pk Or cCOA.Result = 0 Then
                        If cCOA.EditCOA(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtCOAName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtCOAName.Text + " to database."
                            Response.Redirect("coa_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "COA Name " + txtCOAName.Text + " already exist. Please update different COA name" + txtCOAName.Text + "."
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