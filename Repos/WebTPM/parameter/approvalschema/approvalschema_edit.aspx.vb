Imports clsTPM
Imports System.IO
Public Class approvalschema_edit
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
                LoadItemCategory()
                LoadBranch()
                LoadApprovalType()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cApprovalSchema As New MsApprovalSchema
                cApprovalSchema.Pk = CInt(idDecrypted)
                If cApprovalSchema.RetrieveApprovalSchema(strErrorMessage) Then
                    txtApprovalSchemaCode.Text = cApprovalSchema.Code
                    txtApprovalSchemaName.Text = cApprovalSchema.Name
                    txtDescription.Text = cApprovalSchema.Description.Replace("[newline]", Environment.NewLine)
                    ddlBranch.SelectedValue = cApprovalSchema.FkBranch
                    ddlItemCategory.SelectedValue = cApprovalSchema.FkItemCategory
                    ddlApprovalType.SelectedValue = cApprovalSchema.FkApprovalType

                    Dim dsDataDetail As New DataSet
                    If cApprovalSchema.RetrieveApprovalSchemaDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("ApprovalSchema_Edit.dtApproval") = ""
                        Dim dtApproval As DataTable = dsDataDetail.Tables(0)
                        ViewState("ApprovalSchema_Edit.dtApproval") = dtApproval
                        If dtApproval.Rows.Count = 0 Then
                            dtApproval.Rows.Add()
                            rptData.DataSource = dtApproval
                            rptData.DataBind()
                        Else
                            dtApproval.Rows.Add()
                            rptData.DataSource = dtApproval
                            rptData.DataBind()
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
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
    Private Sub LoadItemCategory()
        Try
            Dim dsData As New DataSet
            Dim cItemCategory As New MsItemCategory
            If cItemCategory.RetrieveItemCategory(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlItemCategory.DataSource = dvData
                ddlItemCategory.DataValueField = "Pk_ItemCategory"
                ddlItemCategory.DataTextField = "Name_ItemCategory"
                ddlItemCategory.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlItemCategory.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadBranch()
        Try
            Dim dsData As New DataSet
            Dim cBranch As New MsBranch
            If cBranch.RetrieveBranch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBranch.DataSource = dvData
                ddlBranch.DataValueField = "Pk_Branch"
                ddlBranch.DataTextField = "Name_Branch"
                ddlBranch.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBranch.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadApprovalType()
        Try
            Dim cApprovalSchema As New MsApprovalSchema
            Dim dsType As New DataSet
            If cApprovalSchema.RetrieveApprovalType(dsType, strErrorMessage) Then
                ddlApprovalType.DataSource = dsType.Tables(0)
                ddlApprovalType.DataTextField = "Name_ApprovalType"
                ddlApprovalType.DataValueField = "Pk_ApprovalType"
                ddlApprovalType.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlApprovalType.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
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
            If String.IsNullOrEmpty(txtApprovalSchemaCode.Text) Then
                strErrorMessage += "Approval Schema Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtApprovalSchemaName.Text) Then
                strErrorMessage += "Name Must Be Filled In.<br />"
            End If


            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cApprovalSchema As New MsApprovalSchema
                cApprovalSchema.Pk = CInt(idDecrypted)
                cApprovalSchema.Code = Trim(txtApprovalSchemaCode.Text)
                cApprovalSchema.Name = Trim(txtApprovalSchemaName.Text)
                cApprovalSchema.FkApprovalType = ddlApprovalType.SelectedValue
                cApprovalSchema.FkBranch = ddlBranch.SelectedValue
                cApprovalSchema.FkItemCategory = ddlItemCategory.SelectedValue
                cApprovalSchema.Description = Trim(txtDescription.Text.Replace(Environment.NewLine, "[newline]"))
                cApprovalSchema.dtDetail = ViewState("ApprovalSchema_Edit.dtApproval")
                cApprovalSchema.PICBy = Session("Username")
                cApprovalSchema.PICBranch = Session("BranchId")
                cApprovalSchema.PICPosition = Session("PositionId")

                If cApprovalSchema.CheckApprovalSchema(strErrorMessage) Then
                    If cApprovalSchema.Result <= 1 Then
                        If cApprovalSchema.EditApprovalSchema(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtApprovalSchemaCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtApprovalSchemaName.Text + " to database."
                            Response.Redirect("approvalschema_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtApprovalSchemaName.Text + " Already Exist. Please update different name " + txtApprovalSchemaName.Text + "."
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
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        Dim ddlBranch As DropDownList
        Dim ddlPosition As DropDownList
        Dim ddlAlternateBranch As DropDownList
        Dim ddlAlternatePosition As DropDownList
        Dim txtMaxPlafond As TextBox

        'get hidden value
        Dim hdnLevel As HiddenField
        Dim hdnBranchID As HiddenField
        Dim hdnPositionID As HiddenField
        Dim hdnAlternateBranchID As HiddenField
        Dim hdnAlternatePositionID As HiddenField

        ddlBranch = e.Item.FindControl("ddlBranchGv")
        ddlPosition = e.Item.FindControl("ddlPositionGv")
        ddlAlternateBranch = e.Item.FindControl("ddlAlternateBranchGv")
        ddlAlternatePosition = e.Item.FindControl("ddlAlternatePositionGv")
        txtMaxPlafond = e.Item.FindControl("txtMaxPlafond")

        hdnLevel = e.Item.FindControl("hdnLevel")
        hdnBranchID = e.Item.FindControl("hdnBranchID")
        hdnPositionID = e.Item.FindControl("hdnPositionID")
        hdnAlternateBranchID = e.Item.FindControl("hdnAlternateBranchID")
        hdnAlternatePositionID = e.Item.FindControl("hdnAlternatePositionID")

        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex

        strErrorMessage = ""
        pnlWarning.Visible = False
        lblWarning.Text = ""
        pnlAlert.Visible = False
        lblAlert.Text = ""
        If ddlBranch.SelectedValue = 0 Then
            strErrorMessage += "Branch Level Must Be Filled In.<br />"
        End If
        If ddlPosition.SelectedValue = 0 Then
            strErrorMessage += "Position Level Must Be Filled In.<br />"
        End If
        If ddlAlternateBranch.SelectedValue = 0 Then
            strErrorMessage += "Alternate Branch Must Be Filled In.<br />"
        End If
        If ddlAlternatePosition.SelectedValue = 0 Then
            strErrorMessage += "Alternate Position Must Be Filled In.<br />"
        End If

        Dim dtApproval As New DataTable
        dtApproval = ViewState("ApprovalSchema_Edit.dtApproval")

        If e.CommandName = "AddLevel" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                If String.IsNullOrEmpty(dtApproval.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If

                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("Level_ApprovalSchemaDetail") = dtApproval.Rows.Count
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("ApproverBranch_ApprovalSchemaDetail") = ddlBranch.SelectedValue
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("ApproverPosition_ApprovalSchemaDetail") = ddlPosition.SelectedValue
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("AlternateBranch_ApprovalSchemaDetail") = ddlAlternateBranch.SelectedValue
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("AlternatePosition_ApprovalSchemaDetail") = ddlAlternatePosition.SelectedValue
                dtApproval.Rows(dtApproval.Rows.Count - 1).Item("MaxPlafond_ApprovalSchemaDetail") = txtMaxPlafond.Text
                dtApproval.Rows.Add()
                ViewState("ApprovalSchema_Edit.dtApproval") = dtApproval
                rptData.DataSource = dtApproval
                rptData.DataBind()
            End If
        ElseIf e.CommandName = "EditLevel" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                If String.IsNullOrEmpty(dtApproval.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If
                dtApproval.Rows.RemoveAt(itemIndex)
                dtApproval.Rows(itemIndex).Item("Level_ApprovalSchemaDetail") = dtApproval.Rows.Count
                dtApproval.Rows(itemIndex).Item("ApproverBranch_ApprovalSchemaDetail") = ddlBranch.SelectedValue
                dtApproval.Rows(itemIndex).Item("ApproverPosition_ApprovalSchemaDetail") = ddlPosition.SelectedValue
                dtApproval.Rows(itemIndex).Item("AlternateBranch_ApprovalSchemaDetail") = ddlAlternateBranch.SelectedValue
                dtApproval.Rows(itemIndex).Item("AlternatePosition_ApprovalSchemaDetail") = ddlAlternatePosition.SelectedValue
                dtApproval.Rows(itemIndex).Item("MaxPlafond_ApprovalSchemaDetail") = txtMaxPlafond.Text
                dtApproval.Rows.Add()
                ViewState("ApprovalSchema_Edit.dtApproval") = dtApproval
                rptData.DataSource = dtApproval
                rptData.DataBind()
            End If
        ElseIf e.CommandName = "DeleteLevel" Then
            dtApproval.Rows.RemoveAt(e.Item.ItemIndex)

            If dtApproval.Rows.Count = 0 Then
                dtApproval.Rows.Add()

                ViewState("ApprovalSchema_Edit.dtApproval") = dtApproval

                rptData.DataSource = dtApproval
                rptData.DataBind()

                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                For i As Integer = 0 To dtApproval.Rows.Count - 1
                    dtApproval.Rows(i).Item("Level_ApprovalSchemaDetail") = i + 1
                Next
                ViewState("ApprovalSchema_Edit.dtApproval") = dtApproval

                rptData.DataSource = dtApproval
                rptData.DataBind()
            End If
        End If
    End Sub
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then

            Dim ddlBranch As DropDownList
            Dim ddlPosition As DropDownList
            Dim ddlAlternateBranch As DropDownList
            Dim ddlAlternatePosition As DropDownList

            Dim btnAdd As LinkButton
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton

            'get hidden value
            Dim hdnLevel As HiddenField
            Dim hdnBranchID As HiddenField
            Dim hdnPositionID As HiddenField
            Dim hdnAlternateBranchID As HiddenField
            Dim hdnAlternatePositionID As HiddenField

            ddlBranch = e.Item.FindControl("ddlBranchGv")
            ddlPosition = e.Item.FindControl("ddlPositionGv")
            ddlAlternateBranch = e.Item.FindControl("ddlAlternateBranchGv")
            ddlAlternatePosition = e.Item.FindControl("ddlAlternatePositionGv")

            hdnLevel = e.Item.FindControl("hdnLevel")
            hdnBranchID = e.Item.FindControl("hdnBranchID")
            hdnPositionID = e.Item.FindControl("hdnPositionID")
            hdnAlternateBranchID = e.Item.FindControl("hdnAlternateBranchID")
            hdnAlternatePositionID = e.Item.FindControl("hdnAlternatePositionID")

            btnAdd = e.Item.FindControl("lbAdd")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")

            Dim dsData As New DataSet
            Dim cBranch As New MsBranch
            If cBranch.RetrieveBranch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBranch.DataSource = dvData
                ddlBranch.DataValueField = "Pk_Branch"
                ddlBranch.DataTextField = "Name_Branch"
                ddlBranch.DataBind()
                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBranch.Items.Insert(0, li)

                '//////////batas///////////

                ddlAlternateBranch.DataSource = dvData
                ddlAlternateBranch.DataValueField = "Pk_Branch"
                ddlAlternateBranch.DataTextField = "Name_Branch"
                ddlAlternateBranch.DataBind()
                Dim lii As ListItem = New ListItem()
                lii.Text = "Please Select"
                lii.Value = "0"
                ddlAlternateBranch.Items.Insert(0, lii)
            End If

            Dim dsDataPosition As New DataSet
            Dim cMsPosition As New MsPosition
            If cMsPosition.RetrievePosition(dsDataPosition, strErrorMessage) Then
                Dim dvData As DataView = dsDataPosition.Tables(0).DefaultView
                ddlPosition.DataSource = dvData
                ddlPosition.DataValueField = "Pk_Position"
                ddlPosition.DataTextField = "Name_Position"
                ddlPosition.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlPosition.Items.Insert(0, li)

                ddlAlternatePosition.DataSource = dvData
                ddlAlternatePosition.DataValueField = "Pk_Position"
                ddlAlternatePosition.DataTextField = "Name_Position"
                ddlAlternatePosition.DataBind()

                Dim lii As ListItem = New ListItem()
                lii.Text = "Please Select"
                lii.Value = "0"
                ddlAlternatePosition.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If

            ddlBranch.SelectedValue = IIf(hdnBranchID.Value = "", 0, hdnBranchID.Value)
            ddlPosition.SelectedValue = IIf(hdnPositionID.Value = "", 0, hdnPositionID.Value)
            ddlAlternateBranch.SelectedValue = IIf(hdnAlternateBranchID.Value = "", 0, hdnAlternateBranchID.Value)
            ddlAlternatePosition.SelectedValue = IIf(hdnAlternatePositionID.Value = "", 0, hdnAlternatePositionID.Value)

            If ddlBranch.SelectedValue = 0 Or ddlPosition.SelectedValue = 0 Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                btnAdd.Visible = False
            End If

        End If
    End Sub

End Class