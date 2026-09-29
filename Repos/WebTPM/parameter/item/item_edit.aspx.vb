Imports clsTPM
Imports System.IO
Public Class item_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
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
            If Not Page.IsPostBack Then
                LoadBrand()
                LoadItemCategory()
                LoadUOM()
                LoadLocation()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cItem As New MsItem
                cItem.Pk = CInt(idDecrypted)
                If cItem.RetrieveItem(strErrorMessage) Then
                    ddlItemCode.SelectedValue = cItem.CodeHuruf
                    lblItemCode.Text = cItem.Code
                    txtItemName.Text = cItem.Name
                    ddlBrand.SelectedValue = cItem.FkBrand
                    ddlItemCategory.SelectedValue = cItem.FkItemCategory
                    ddlLocation.SelectedValue = cItem.FkLocation
                    ddlUOM.SelectedValue = cItem.FkUOM
                    txtDescription.Text = cItem.Description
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

            Dim cItem As New MsItem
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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim strCode As String
                Dim nextNumber As Integer
                cItem.CodeHuruf = ddlItemCode.SelectedValue
                If cItem.ItemCounter(strErrorMessage) Then
                    nextNumber = cItem.Counter
                End If
                ' Format the number: "EMP-" followed by 4 digits padded with zeros (e.g., EMP-0005)
                strCode = ddlItemCode.SelectedValue & "-" & nextNumber.ToString().PadLeft(4, "0"c)

                cItem.Pk = CInt(idDecrypted)

                If Trim(strCode) <> Trim(lblItemCode.Text) Then
                    cItem.Code = Trim(strCode)
                Else
                    cItem.Code = Trim(lblItemCode.Text)
                End If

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
                    If cItem.Result = 0 Or cItem.Result = cItem.Pk Then
                        If cItem.EditItem(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtItemName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + txtItemName.Text + " to database."
                            Response.Redirect("item_View")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Item already exist. Please Insert Different Item."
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