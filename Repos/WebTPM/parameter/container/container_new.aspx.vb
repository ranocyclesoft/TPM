Imports clsTPM
Imports System.IO
Public Class container_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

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


            Dim strCode As String

            Dim cCounter As New MsCounter
            cCounter.Module_ = "Container"

            If cCounter.RunningNumber(strErrorMessage) Then
                strCode = cCounter.AutoNumber
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If
            Dim cContainer As New MsContainer
            cContainer.Code = Trim(strCode)
            cContainer.Size = Trim(ddlSize.SelectedValue)
            cContainer.Garage = Trim(ddlGarage.SelectedValue)
            cContainer.Description = Trim(txtDescription.Text)
            cContainer.PICBy = Session("Username")
            cContainer.PICBranch = Session("BranchId")
            cContainer.PICPosition = Session("PositionId")
            If cContainer.CheckContainer(strErrorMessage) Then
                If cContainer.Result = 0 Then
                    If cContainer.CreateContainer(strErrorMessage) Then
                        Dim cAuditTrail As New SysAuditTrail
                        cAuditTrail.Type = "Create New"
                        cAuditTrail.PICBy = Session("Username")
                        cAuditTrail.PICDate = Date.Now
                        cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                        cAuditTrail.Description = "Create New " & ddlSize.SelectedItem.Text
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
                        Session("SuccessInfo") = "Succesfully saved " + strCode + " to database."
                        Response.Redirect("container_view")
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = "Garage " + ddlGarage.SelectedItem.Text + " and Garage " + ddlSize.SelectedItem.Text + " already exist. Please insert different Size " + ddlSize.SelectedItem.Text + " and Garage " + ddlGarage.SelectedItem.Text + "."
                    Exit Sub
                End If
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class