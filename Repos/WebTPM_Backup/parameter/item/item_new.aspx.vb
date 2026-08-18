Imports clsTPM
Imports System.IO
Public Class item_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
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

            If Not Page.IsPostBack Then
                LoadBrand()
                LoadItemCategory()
                LoadUOM()
                LoadLocation()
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
    Private Sub LoadBrand()
        Try
            Dim dsData As New DataSet
            Dim cBrand As New MsBrand
            If cBrand.RetrieveBrand(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBrand.DataSource = dvData
                ddlBrand.DataValueField = "Pk_Brand"
                ddlBrand.DataTextField = "Name_Brand"
                ddlBrand.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBrand.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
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
    Private Sub LoadUOM()
        Try
            Dim dsData As New DataSet
            Dim cUOM As New MsUOM
            If cUOM.RetrieveUOM(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlUOM.DataSource = dvData
                ddlUOM.DataValueField = "Pk_UOM"
                ddlUOM.DataTextField = "Name_UOM"
                ddlUOM.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlUOM.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadLocation()
        Try
            Dim dsData As New DataSet
            Dim cLocation As New MsLocation
            If cLocation.RetrieveLocation(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlLocation.DataSource = dvData
                ddlLocation.DataValueField = "Pk_Location"
                ddlLocation.DataTextField = "Name_Location"
                ddlLocation.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlLocation.Items.Insert(0, li)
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

            If String.IsNullOrEmpty(txtItemName.Text) Then
                strErrorMessage += "Item Name Must Be Filled In.<br />"
            End If
            If ddlBrand.SelectedValue = "0" Then
                strErrorMessage += "No Brand Selected.<br />"
            End If
            If ddlItemCategory.SelectedValue = "0" Then
                strErrorMessage += "No Item Category Selected.<br />"
            End If
            If ddlLocation.SelectedValue = "0" Then
                strErrorMessage += "No Location Selected.<br />"
            End If
            If ddlUOM.SelectedValue = "0" Then
                strErrorMessage += "No UOM Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Item"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
                Dim cItem As New MsItem
                cItem.Code = Trim(strCode)
                cItem.Name = Trim(txtItemName.Text)
                cItem.FkBrand = ddlBrand.SelectedValue
                cItem.FkItemCategory = ddlItemCategory.SelectedValue
                cItem.FkUOM = ddlUOM.SelectedValue
                cItem.FkLocation = ddlLocation.SelectedValue
                cItem.Description = Trim(txtDescription.Text)
                cItem.PICBy = Session("Username")
                cItem.PICBranch = Session("BranchId")
                cItem.PICPosition = Session("PositionId")
                If cItem.CheckItem(strErrorMessage) Then
                    If cItem.Result = 0 Then
                        If cItem.CreateItem(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & txtItemName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            'set counter 
                            If cCounter.SetCounter(strErrorMessage) Then
                            Else
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + txtItemName.Text + " to database."
                            Response.Redirect("item_View")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = " " + txtItemName.Text + " already exist. Please Insert Different  " + txtItemName.Text + "."
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

End Class