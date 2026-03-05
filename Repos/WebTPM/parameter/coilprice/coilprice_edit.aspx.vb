Imports clsTPM
Imports System.IO
Public Class coilprice_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cCoilPrice As New MsCoilPrice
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
                cCoilPrice.Pk = CInt(idDecrypted)
                If cCoilPrice.RetrieveCoilPrice(strErrorMessage) Then
                    txtCoilPriceCode.Text = cCoilPrice.Code
                    ddlCustomerFrom.SelectedValue = cCoilPrice.FkCustomerFrom
                    ddlDestination.SelectedValue = cCoilPrice.FkDestination
                    ddlCustomerTo.SelectedValue = cCoilPrice.FkCustomerTo
                    txtRitasePrice.Text = String.Format("{0, 0:n2}", cCoilPrice.RitasePrice)
                    txtTonasePrice.Text = String.Format("{0, 0:n2}", cCoilPrice.TonasePrice)
                    txtDescription.Text = cCoilPrice.Description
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
            Dim cCustomer As New MsCustomer
            If cCustomer.RetrieveCustomer(dsData, strErrorMessage) Then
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
            If String.IsNullOrEmpty(txtCoilPriceCode.Text) Then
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
            If String.IsNullOrEmpty(txtRitasePrice.Text) Then
                strErrorMessage += "Ritase Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTonasePrice.Text) Then
                strErrorMessage += "Tonase Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cCoilPrice.Pk = CInt(idDecrypted)
                cCoilPrice.Code = Trim(txtCoilPriceCode.Text)
                cCoilPrice.FkCustomerFrom = Trim(ddlCustomerFrom.SelectedValue)
                cCoilPrice.FkDestination = Trim(ddlDestination.SelectedValue)
                cCoilPrice.FkCustomerTo = Trim(ddlCustomerTo.SelectedValue)
                cCoilPrice.RitasePrice = Trim(txtRitasePrice.Text)
                cCoilPrice.TonasePrice = Trim(txtTonasePrice.Text)

                cCoilPrice.Description = Trim(txtDescription.Text)
                cCoilPrice.PICBy = Session("Username")
                cCoilPrice.PICBranch = Session("BranchId")
                cCoilPrice.PICPosition = Session("PositionId")
                If cCoilPrice.CheckCoilPrice(strErrorMessage) Then
                    If cCoilPrice.Result = 0 Or cCoilPrice.Result = cCoilPrice.Pk Then
                        If cCoilPrice.EditCoilPrice(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtCoilPriceCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtCoilPriceCode.Text + " to database."
                            Response.Redirect("coilprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtCoilPriceCode.Text + " Already Exist. Please insert different Coil Price " + txtCoilPriceCode.Text + "."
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