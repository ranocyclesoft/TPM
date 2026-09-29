Imports clsTPM
Imports System.IO
Public Class trucking_vendorprice_edit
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
                LoadVendor()
                LoadDestination()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim CTruckingVendorPrice As New MsTruckingVedorPrice
                CTruckingVendorPrice.Pk = CInt(idDecrypted)
                If CTruckingVendorPrice.RetrieveTruckingVendorPrice(strErrorMessage) Then
                    lblTruckingPriceCode.Text = CTruckingVendorPrice.Code
                    ddlVendor.SelectedValue = CTruckingVendorPrice.FkVendor
                    ddlDestination.SelectedValue = CTruckingVendorPrice.FkDestination
                    ddlExim.SelectedValue = CTruckingVendorPrice.Exim
                    ddlSize.SelectedValue = CTruckingVendorPrice.Size
                    txtPrice.Text = String.Format("{0, 0:n0}", CTruckingVendorPrice.Price)
                    txtDescription.Text = CTruckingVendorPrice.Description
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
    Private Sub LoadVendor()
        Try
            Dim dsData As New DataSet
            Dim cVendor As New MsVendor
            If cVendor.RetrieveVendor(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlVendor.DataSource = dvData
                ddlVendor.DataValueField = "Pk_Vendor"
                ddlVendor.DataTextField = "Name_Vendor"
                ddlVendor.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVendor.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDestination()
        Try
            Dim dsData As New DataSet
            Dim cDestination As New MsDestination
            If cDestination.RetrieveDestination(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlDestination.DataSource = dvData
                ddlDestination.DataValueField = "Pk_Destination"
                ddlDestination.DataTextField = "Name_Destination"
                ddlDestination.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDestination.Items.Insert(0, li)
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
            If ddlVendor.SelectedValue = "0" Then
                strErrorMessage += "Vendor Must Be Filled In.<br />"
            End If
            If ddlDestination.SelectedValue = "0" Then
                strErrorMessage += "Destination Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPrice.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim CTruckingVendorPrice As New MsTruckingVedorPrice
                CTruckingVendorPrice.Pk = CInt(idDecrypted)
                CTruckingVendorPrice.Code = Trim(lblTruckingPriceCode.Text)
                CTruckingVendorPrice.FkVendor = Trim(ddlVendor.SelectedValue)
                CTruckingVendorPrice.FkDestination = Trim(ddlDestination.SelectedValue)
                CTruckingVendorPrice.Exim = Trim(ddlExim.SelectedValue)
                CTruckingVendorPrice.Size = Trim(ddlSize.SelectedValue)
                CTruckingVendorPrice.Price = Trim(txtPrice.Text)
                CTruckingVendorPrice.Description = Trim(txtDescription.Text)
                CTruckingVendorPrice.PICBy = Session("Username")
                CTruckingVendorPrice.PICBranch = Session("BranchId")
                CTruckingVendorPrice.PICPosition = Session("PositionId")
                If CTruckingVendorPrice.CheckTruckingVendorPrice(strErrorMessage) Then
                    If CTruckingVendorPrice.Result = 0 Or CTruckingVendorPrice.Result = CTruckingVendorPrice.Pk Then
                        If CTruckingVendorPrice.EditTruckingVendorPrice(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & ddlVendor.SelectedItem.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + ddlVendor.SelectedItem.Text + " to database."
                            Response.Redirect("trucking_vendorprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlVendor.SelectedItem.Text + " already exist. Please insert different Trucking Vendor Price " + ddlVendor.SelectedItem.Text + "."
                        Exit Sub
                    End If
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class