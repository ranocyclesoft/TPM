Imports clsTPM
Imports System.IO
Public Class truckingprice_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String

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
                LoadCustomer()
                LoadDestination()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cTruckingPrice As New MsTruckingPrice
                cTruckingPrice.Pk = CInt(idDecrypted)
                If cTruckingPrice.RetrieveTruckingPrice(strErrorMessage) Then
                    txtTruckingPriceCode.Text = cTruckingPrice.Code
                    ddlCustomerFrom.SelectedValue = cTruckingPrice.FkCustomerFrom
                    ddlDestination.SelectedValue = cTruckingPrice.FkDestination
                    ddlCustomerTo.SelectedValue = cTruckingPrice.FkCustomerTo
                    ddlExim.SelectedValue = cTruckingPrice.Exim
                    txtSize.Text = cTruckingPrice.Size
                    txtPrice.Text = String.Format("{0, 0:n2}", cTruckingPrice.Price)
                    txtDescription.Text = cTruckingPrice.Description
                    If cTruckingPrice.IsNgepok Then
                        chbIsNgepok.Checked = True
                    Else
                        chbIsNgepok.Checked = False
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
    Private Sub LoadCustomer()
        Try
            Dim dsData As New DataSet
            Dim cTruckingPrice As New MsCustomer
            If cTruckingPrice.RetrieveCustomer(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlCustomerFrom.DataSource = dvData
                ddlCustomerFrom.DataValueField = "Pk_Customer"
                ddlCustomerFrom.DataTextField = "Name_Customer"
                ddlCustomerFrom.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlCustomerFrom.Items.Insert(0, li)

                '-----
                ddlCustomerTo.DataSource = dvData
                ddlCustomerTo.DataValueField = "Pk_Customer"
                ddlCustomerTo.DataTextField = "Name_Customer"
                ddlCustomerTo.DataBind()

                Dim lii As ListItem = New ListItem()
                lii.Text = "Please Select"
                lii.Value = "0"
                ddlCustomerTo.Items.Insert(0, li)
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
            If String.IsNullOrEmpty(txtTruckingPriceCode.Text) Then
                strErrorMessage += "Trucking Price Code Must Be Filled In.<br />"
            End If
            If ddlCustomerFrom.SelectedValue = "0" Then
                strErrorMessage += "Customer From Must Be Filled In.<br />"
            End If
            If ddlCustomerTo.SelectedValue = "0" Then
                strErrorMessage += "Customer To Must Be Filled In.<br />"
            End If
            If ddlDestination.SelectedValue = "0" Then
                strErrorMessage += "Destination Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSize.Text) Then
                strErrorMessage += "Size Must Be Filled In.<br />"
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

                Dim cTruckingPrice As New MsTruckingPrice
                cTruckingPrice.Pk = CInt(idDecrypted)
                cTruckingPrice.Code = Trim(txtTruckingPriceCode.Text)
                cTruckingPrice.FkCustomerFrom = Trim(ddlCustomerFrom.SelectedValue)
                cTruckingPrice.FkDestination = Trim(ddlDestination.SelectedValue)
                cTruckingPrice.FkCustomerTo = Trim(ddlCustomerTo.SelectedValue)
                cTruckingPrice.Exim = Trim(ddlExim.SelectedValue)
                cTruckingPrice.Size = Trim(txtSize.Text)
                cTruckingPrice.Price = Trim(txtPrice.Text)
                If chbIsNgepok.Checked Then
                    cTruckingPrice.IsNgepok = True
                Else
                    cTruckingPrice.IsNgepok = False
                End If
                cTruckingPrice.Description = Trim(txtDescription.Text)
                cTruckingPrice.PICBy = Session("Username")
                cTruckingPrice.PICBranch = Session("BranchId")
                cTruckingPrice.PICPosition = Session("PositionId")
                If cTruckingPrice.CheckTruckingPrice(strErrorMessage) Then
                    If cTruckingPrice.Result = 0 Or cTruckingPrice.Result = cTruckingPrice.Pk Then
                        If cTruckingPrice.EditTruckingPrice(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtTruckingPriceCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtTruckingPriceCode.Text + " to database."
                            Response.Redirect("truckingprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtTruckingPriceCode.Text + " Already Exist. Please insert different Trucking Price " + txtTruckingPriceCode.Text + "."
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