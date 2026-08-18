Imports System.IO
Imports clsTPM
Public Class userlock_view
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim EventLabel As String
    Dim EventValue As Int32
    Private Sub GetData()
        Try
            Dim cUser As New SysUser
            Dim dsData As New DataSet
            If cUser.RetrieveUser(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                rptData.DataSource = dvData
                rptData.DataBind()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If

        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx'")
                        If Not Row.Item("isView_GroupAccess") Then
                            Response.Redirect("~/home/dashboard")
                        Else
                            If Not Page.IsPostBack Then
                                Dim cAuditTrail As New SysAuditTrail
                                cAuditTrail.PICBy = Session("Username")
                                cAuditTrail.PICDate = Date.Now
                                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                                cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If
                            End If
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            If Not Page.IsPostBack Then
                pnlSuccess.Visible = False
                pnlWarning.Visible = False
                pnlAlert.Visible = False
                If Not String.IsNullOrEmpty(Session("SuccessInfo")) Then
                    pnlSuccess.Visible = True
                    lblsuccess.Text = Session("SuccessInfo").ToString()

                    Session("SuccessInfo") = ""
                End If
                GetData()
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        Dim lnkID As LinkButton
        Dim lnkID2 As LinkButton
        lnkID = e.Item.FindControl("Redirect1")
        lnkID2 = e.Item.FindControl("Redirect2")
        Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
        If e.CommandName = "LockUnlock" Then
            Dim Pk_User As String = commandArgs(0)
            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            If (lnkID.Text = "Disabled") Then
                EnabledDisabledUser(Pk_User, True)
                lnkID.Text = "Enabled"
            Else
                EnabledDisabledUser(Pk_User, False)
                lnkID.Text = "Disabled"
            End If

        ElseIf e.CommandName = "IsNotUse" Then
            Dim rowIndex As Integer = Convert.ToInt32(e.CommandArgument)
            Dim row As GridViewRow = e.Item.DataItem
            Dim Pk_User As String = commandArgs(0)
            If (lnkID2.Text = "Is Not In Used") Then
                SetInUseOrNot(Pk_User, False)
            Else
                SetInUseOrNot(Pk_User, True)
            End If
        End If
        Session("SuccessInfo") = "Succesfully update saved  " + lnkID2.Text + " to database."
        Response.Redirect("userLock_view")
    End Sub

    Sub EnabledDisabledUser(PkUser As Int32, IsDisabled As Boolean)
        Try
            Dim cUser As New SysUser
            cUser.Pk = PkUser
            cUser.PICBy = Session("Username")
            cUser.PICDate = Date.Now
            cUser.isDisabled = IsDisabled

            If cUser.EditLockUnlock(strErrorMessage) Then
                Dim cAuditTrail As New SysAuditTrail
                cAuditTrail.Type = "Lock Unlock User"
                cAuditTrail.PICBy = Session("Username")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx"
                cAuditTrail.Description = "Lock User " & Session("Username")
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    Throw New Exception(strErrorMessage)
                End If


            Else
                Throw New Exception(strErrorMessage)
            End If
        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = strErrorMessage
        End Try
    End Sub

    Sub SetInUseOrNot(PkUser As Int32, IsUse As Boolean)
        Try
            Dim cUser As New SysUser
            cUser.Pk = PkUser
            cUser.PICBy = Session("Username")
            cUser.PICDate = Date.Now
            cUser.isInUsed = IsUse

            If cUser.EditIsInUse(strErrorMessage) Then
                Dim cAuditTrail As New SysAuditTrail
                cAuditTrail.Type = "Is Not Use User"
                cAuditTrail.PICBy = Session("Username")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx"
                cAuditTrail.Description = "Is Not Use User " & Session("Username")
                If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = strErrorMessage
        End Try
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then

            Dim lnkID As LinkButton = e.Item.FindControl("Redirect1")
            Dim lnkID2 As LinkButton = e.Item.FindControl("Redirect2")
            Dim row As DataRowView = e.Item.DataItem
            Dim isDisabledRow As Boolean = row("IsDisabled")
            Dim isInUsed As Boolean = row("IsInUsed")

            If isDisabledRow = True Then
                lnkID.Text = "Enabled"
            Else
                lnkID.Text = "Disabled"
            End If

            If isInUsed = True Then
                lnkID2.Text = "Is Not In Used"
            Else
                lnkID2.Text = "Is In Used"
            End If
        End If
    End Sub
End Class