Imports clsTPM
Imports System.IO
Public Class vehiclechecker_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cVehicleChecker As New TrVehicleChecker
    Dim idDecrypted As String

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

            pnlWarning.Visible = False
            pnlAlert.Visible = False
            If Not String.IsNullOrEmpty(Session("WarningInfo")) Then
                pnlWarning.Visible = True
                lblWarning.Text = Session("WarningInfo").ToString()

                Session("WarningInfo") = ""
            End If
            If Not String.IsNullOrEmpty(Session("AlertInfo")) Then
                pnlAlert.Visible = True
                lblAlert.Text = Session("AlertInfo").ToString()

                Session("AlertInfo") = ""
            End If
            If Not Page.IsPostBack Then
                LoadDriver()
                LoadVehicle()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cVehicleChecker.Pk = CInt(idDecrypted)
                If cVehicleChecker.RetrieveVehicleChecker(strErrorMessage) Then
                    lblCheckerCode.Text = cVehicleChecker.Code
                    txtCheckerDate.Text = cVehicleChecker.DateVehicleChecker.ToString("dd MMMM yyyy")
                    ddlVehicle.SelectedValue = cVehicleChecker.FkVehicle
                    ddlDriver.SelectedValue = cVehicleChecker.FkDriver
                    txtDescription.Text = cVehicleChecker.Description

                    Dim dsDataDetail As New DataSet
                    If cVehicleChecker.RetrieveVehicleCheckerDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtDetail
                        If dtDetail.Rows.Count > 0 Then
                            dtDetail.Rows.Add()
                            rptData.DataSource = dtDetail
                            rptData.DataBind()
                        End If
                    End If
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
    Private Sub LoadVehicle()
        Try
            Dim dsData As New DataSet
            Dim cMsVehicle As New MsVehicle
            If cMsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlVehicle.DataSource = dvData
                ddlVehicle.DataValueField = "Pk_Vehicle"
                ddlVehicle.DataTextField = "Code_Vehicle"
                ddlVehicle.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVehicle.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDriver()
        Try
            Dim dsData As New DataSet
            Dim cMsDriver As New MsDriver
            If cMsDriver.RetrieveDriver(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlDriver.DataSource = dvData
                ddlDriver.DataValueField = "Pk_Driver"
                ddlDriver.DataTextField = "Name_Employee"
                ddlDriver.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDriver.Items.Insert(0, li)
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
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCheckerDate.Text) Then
                strErrorMessage += "Checker Date Must Be Filled In.<br />"
            End If
            If ddlVehicle.SelectedValue = "0" Then
                strErrorMessage += "No Vehicle Selected.<br />"
            End If
            If ddlDriver.SelectedValue = "0" Then
                strErrorMessage += "No Driver Selected.<br />"
            End If
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")
            If dtDetail.Rows.Count <= 1 Then
                strErrorMessage += "Order Detail Must be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                'save process here 
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cVehicleChecker.Pk = CInt(idDecrypted)
                cVehicleChecker.Code = lblCheckerCode.Text
                cVehicleChecker.DateVehicleChecker = txtCheckerDate.Text
                cVehicleChecker.FkVehicle = ddlVehicle.SelectedValue
                cVehicleChecker.FkDriver = ddlDriver.SelectedValue
                cVehicleChecker.Description = Trim(txtDescription.Text)
                cVehicleChecker.dtDetail = dtDetail

                cVehicleChecker.PICBy = Session("Username")
                cVehicleChecker.PICBranch = Session("BranchId")
                cVehicleChecker.PICPosition = Session("PositionId")
                If cVehicleChecker.EditVehicleChecker(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & lblCheckerCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully update saved checker code " + lblCheckerCode.Text + " to database."
                    Response.Redirect("vehiclechecker_view")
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
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand

        Dim ddlItem As DropDownList
        Dim hdnItem As HiddenField
        Dim hdnisOk As HiddenField
        Dim txtCondition As TextBox
        Dim chkisOK As CheckBox
        Dim txtRemarks As TextBox
        Dim btnAdd As LinkButton
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        ddlItem = e.Item.FindControl("ddlItem")
        hdnItem = e.Item.FindControl("hdnItem")
        hdnisOk = e.Item.FindControl("hdnisOk")
        txtCondition = e.Item.FindControl("txtCondition")
        chkisOK = e.Item.FindControl("chkisOK")
        txtRemarks = e.Item.FindControl("txtRemarks")
        btnAdd = e.Item.FindControl("lbAdd")
        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        Dim dtDetail As New DataTable
        dtDetail = ViewState("Detail_Edit.dtDetail")

        If ddlItem.SelectedValue = 0 Then
            strErrorMessage += "Item Must Be Filled In.<br />"
        End If
        If String.IsNullOrWhiteSpace(txtCondition.Text) Then
            strErrorMessage += "Condition Must Be Filled In.<br />"
        End If

        If e.CommandName = "Add" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                If String.IsNullOrEmpty(dtDetail.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Item") = ddlItem.SelectedValue
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Condition") = txtCondition.Text
                If chkisOK.Checked Then
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOK") = 1
                Else
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("isOK") = 0
                End If
                dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Remarks") = txtRemarks.Text
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
        ElseIf e.CommandName = "Edit" Then
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                If String.IsNullOrEmpty(dtDetail.Rows(0).Item(0).ToString) Then
                    btnDelete.Visible = True
                    btnEdit.Visible = True
                    btnAdd.Visible = False
                End If
                For i As Integer = 0 To dtDetail.Rows.Count - 1
                    dtDetail.Rows(i).Item("No") = i + 1
                Next
                dtDetail.Rows(itemIndex).Item("Fk_Item") = ddlItem.SelectedValue
                dtDetail.Rows(itemIndex).Item("Condition") = txtCondition.Text
                If chkisOK.Checked Then
                    dtDetail.Rows(itemIndex).Item("isOK") = 1
                Else
                    dtDetail.Rows(itemIndex).Item("isOK") = 0
                End If
                dtDetail.Rows(itemIndex).Item("Remarks") = txtRemarks.Text
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
        Else
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            If dtDetail.Rows.Count = 0 Then
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                For i As Integer = 0 To dtDetail.Rows.Count - 1
                    dtDetail.Rows(i).Item("No") = i + 1
                Next
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
        End If
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim ddlItem As DropDownList
            Dim hdnItem As HiddenField
            Dim hdnisOk As HiddenField
            Dim btnAdd As LinkButton
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            Dim chkisOK As CheckBox
            ddlItem = e.Item.FindControl("ddlItem")
            hdnItem = e.Item.FindControl("hdnItem")
            hdnisOk = e.Item.FindControl("hdnisOk")
            btnAdd = e.Item.FindControl("lbAdd")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            chkisOK = e.Item.FindControl("chkisOK")
            Dim itemIndex As Integer = e.Item.ItemIndex
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")

            Dim dsData As New DataSet
            Dim cItem As New MsItem
            If cItem.RetrieveItem(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlItem.DataSource = dvData
                ddlItem.DataValueField = "Pk_Item"
                ddlItem.DataTextField = "Name_Item"
                ddlItem.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlItem.Items.Insert(0, li)
            End If
            ddlItem.SelectedValue = IIf(hdnItem.Value = "", 0, hdnItem.Value)

            If ddlItem.SelectedValue = 0 Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                btnAdd.Visible = False
            End If

            If Not String.IsNullOrWhiteSpace(hdnisOk.Value) Then
                If hdnisOk.Value Then
                    chkisOK.Checked = True
                Else
                    chkisOK.Checked = False
                End If
            End If
        End If
    End Sub
End Class