Imports clsTPM
Imports System.IO
Public Class coa_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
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
            If String.IsNullOrEmpty(txtCOACode.Text) Then
                strErrorMessage += "COA Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCOAName.Text) Then
                strErrorMessage += "COA Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCOALevel.Text) Then
                strErrorMessage += "COA Level Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim cCOA As New MsCOA
                cCOA.Code = Trim(txtCOACode.Text)
                cCOA.Name = Trim(txtCOAName.Text)
                cCOA.MasterCode = Trim(txtCOAMasterCode.Text)
                cCOA.COALevel = Trim(txtCOALevel.Text)
                cCOA.COAType = Trim(ddlCOAType.SelectedValue)
                cCOA.COAReport = Trim(ddlCOAReport.SelectedValue)
                cCOA.COAPosition = Trim(txtCOAPosition.Text)
                cCOA.COADebit = txtCOADebet.Text
                cCOA.COACredit = txtCOACredit.Text
                cCOA.PICBy = Session("Username")
                cCOA.PICBranch = Session("BranchId")
                cCOA.PICPosition = Session("PositionId")
                If cCOA.CheckCOA(strErrorMessage) Then
                    If cCOA.Result = 0 Then
                        If cCOA.CreateCOA(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & txtCOAName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + txtCOAName.Text + " to database."
                            Response.Redirect("coa_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtCOAName.Text + " already exist. Please insert different COA name " + txtCOAName.Text + "."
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