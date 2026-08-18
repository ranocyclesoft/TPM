Imports clsTPM
Imports System.IO
Public Class usergroup_edit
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
                                Response.Redirect("~/home/dashboard")
                            End If
                        Next
                    Else
                        Response.Redirect("~/default")
                    End If

                End If

                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cUserGroup As New SysUserGroup
                cUserGroup.Pk = CInt(idDecrypted)
                If cUserGroup.RetrieveUserGroup(strErrorMessage) Then
                    txtUserGroupCode.Text = cUserGroup.Code
                    txtUserGroupName.Text = cUserGroup.Name
                    txtDescription.Text = cUserGroup.Description

                    Dim dsMenu As New DataSet
                    Dim dsMenu2 As New DataSet
                    If cUserGroup.Pk > 0 Then
                        If cUserGroup.RetrieveGroupAccess(cUserGroup.Pk, dsMenu, strErrorMessage) Then
                            If dsMenu.Tables(0).Rows.Count > 0 Then
                                gvData.DataSource = dsMenu.Tables(0)
                                gvData.DataBind()
                            Else
                                If cUserGroup.RetrieveMenu(dsMenu2, strErrorMessage) Then
                                    gvData.DataSource = dsMenu2.Tables(0)
                                    gvData.DataBind()
                                Else
                                    pnlWarning.Visible = True
                                    lblWarning.Text = strErrorMessage
                                End If
                            End If
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                        End If
                    Else
                        If cUserGroup.RetrieveMenu(dsMenu, strErrorMessage) Then
                            gvData.DataSource = dsMenu.Tables(0)
                            gvData.DataBind()
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                        End If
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
            If String.IsNullOrEmpty(txtUserGroupCode.Text) Then
                strErrorMessage += "User Group Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUserGroupName.Text) Then
                strErrorMessage += "Full Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else

                Dim dtData As New DataTable
                dtData.Columns.Add("Pk_Menu")
                dtData.Columns.Add("isView")
                dtData.Columns.Add("isAdd")
                dtData.Columns.Add("isEdit")
                dtData.Columns.Add("isDelete")
                dtData.Columns.Add("isApprove")
                dtData.Columns.Add("isUnApprove")

                Dim lblMenuID As Label
                Dim chkVisible As CheckBox
                Dim chkAdd As CheckBox
                Dim chkEdit As CheckBox
                Dim chkDelete As CheckBox
                Dim chkApprove As CheckBox
                Dim chkUnApprove As CheckBox

                For i As Integer = 0 To gvData.Rows.Count - 1
                    lblMenuID = gvData.Rows(i).FindControl("lblMenuID")
                    chkVisible = gvData.Rows(i).FindControl("chkVisible")
                    chkAdd = gvData.Rows(i).FindControl("chkAdd")
                    chkEdit = gvData.Rows(i).FindControl("chkEdit")
                    chkDelete = gvData.Rows(i).FindControl("chkDelete")
                    chkApprove = gvData.Rows(i).FindControl("chkApprove")
                    chkUnApprove = gvData.Rows(i).FindControl("chkUnApprove")

                    dtData.Rows.Add()
                    dtData.Rows(i).Item("Pk_Menu") = lblMenuID.Text
                    dtData.Rows(i).Item("isView") = chkVisible.Checked
                    dtData.Rows(i).Item("isAdd") = chkAdd.Checked
                    dtData.Rows(i).Item("isEdit") = chkEdit.Checked
                    dtData.Rows(i).Item("isDelete") = chkDelete.Checked
                    dtData.Rows(i).Item("isApprove") = chkApprove.Checked
                    dtData.Rows(i).Item("isUnApprove") = chkUnApprove.Checked
                Next

                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cUserGroup As New SysUserGroup
                cUserGroup.Pk = CInt(idDecrypted)
                cUserGroup.Code = txtUserGroupCode.Text
                cUserGroup.Name = txtUserGroupName.Text
                cUserGroup.Description = txtDescription.Text
                cUserGroup.dtGroupAccess = dtData
                cUserGroup.PICBy = Session("Username")
                cUserGroup.PICDate = Date.Now
                cUserGroup.PICBranch = Session("BranchId")
                cUserGroup.PICPosition = Session("PositionId")
                If cUserGroup.CheckUserGroup(strErrorMessage) Then
                    If cUserGroup.Result = 0 Or cUserGroup.Result = cUserGroup.Pk Then
                        If cUserGroup.EditUserGroup(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtUserGroupName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtUserGroupName.Text + " to database."
                            Response.Redirect("usergroup_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "User group " + txtUserGroupName.Text + " already exist. Please Insert Different User group name."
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

    Protected Sub btnSelectAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSelectAll.Click
        Try
            For Each gvRow As GridViewRow In gvData.Rows
                Dim chkSel As CheckBox = DirectCast(gvRow.FindControl("chkVisible"), CheckBox)
                Dim chkSel1 As CheckBox = DirectCast(gvRow.FindControl("chkAdd"), CheckBox)
                Dim chkSel2 As CheckBox = DirectCast(gvRow.FindControl("chkEdit"), CheckBox)
                Dim chkSel3 As CheckBox = DirectCast(gvRow.FindControl("chkDelete"), CheckBox)
                Dim chkSel5 As CheckBox = DirectCast(gvRow.FindControl("chkApprove"), CheckBox)
                Dim chkSel6 As CheckBox = DirectCast(gvRow.FindControl("chkUnApprove"), CheckBox)
                If chkSel.Visible = True Then
                    chkSel.Checked = True
                End If
                If chkSel1.Visible = True Then
                    chkSel1.Checked = True
                End If
                If chkSel2.Visible = True Then
                    chkSel2.Checked = True
                End If
                If chkSel3.Visible = True Then
                    chkSel3.Checked = True
                End If
                If chkSel5.Visible = True Then
                    chkSel5.Checked = True
                End If
                If chkSel6.Visible = True Then
                    chkSel6.Checked = True
                End If
            Next
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnDeselectAll_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnDeselectAll.Click
        Try
            For Each gvRow As GridViewRow In gvData.Rows
                Dim chkSel As CheckBox = DirectCast(gvRow.FindControl("chkVisible"), CheckBox)
                Dim chkSel1 As CheckBox = DirectCast(gvRow.FindControl("chkAdd"), CheckBox)
                Dim chkSel2 As CheckBox = DirectCast(gvRow.FindControl("chkEdit"), CheckBox)
                Dim chkSel3 As CheckBox = DirectCast(gvRow.FindControl("chkDelete"), CheckBox)
                Dim chkSel5 As CheckBox = DirectCast(gvRow.FindControl("chkApprove"), CheckBox)
                Dim chkSel6 As CheckBox = DirectCast(gvRow.FindControl("chkUnApprove"), CheckBox)
                If chkSel.Visible = True Then
                    chkSel.Checked = False
                End If
                If chkSel1.Visible = True Then
                    chkSel1.Checked = False
                End If
                If chkSel2.Visible = True Then
                    chkSel2.Checked = False
                End If
                If chkSel3.Visible = True Then
                    chkSel3.Checked = False
                End If
                If chkSel5.Visible = True Then
                    chkSel5.Checked = False
                End If
                If chkSel6.Visible = True Then
                    chkSel6.Checked = False
                End If
            Next

        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class