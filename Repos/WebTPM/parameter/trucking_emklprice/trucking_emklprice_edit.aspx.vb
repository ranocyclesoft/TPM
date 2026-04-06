Imports clsTPM
Imports System.IO
Public Class trucking_emklprice_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cTruckingEMKLPrice As New MsTruckingEMKLPrice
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
                cTruckingEMKLPrice.Pk = CInt(idDecrypted)
                If cTruckingEMKLPrice.RetrieveTruckingEMKLPrice(strErrorMessage) Then
                    lblTruckingEMKLPriceCode.Text = cTruckingEMKLPrice.Code
                    ddlCustomer.SelectedValue = cTruckingEMKLPrice.FkCustomer
                    ddlDestination.SelectedValue = cTruckingEMKLPrice.FkDestination
                    txtSize.Text = cTruckingEMKLPrice.Size
                    ddlType.SelectedValue = cTruckingEMKLPrice.Type
                    txtFirstPrice.Text = String.Format("{0, 0:n2}", cTruckingEMKLPrice.FirstPrice)
                    txtNextPrice.Text = String.Format("{0, 0:n2}", cTruckingEMKLPrice.NextPrice)
                    txtGroupPrice.Text = String.Format("{0, 0:n2}", cTruckingEMKLPrice.GroupPrice)
                    txtDescription.Text = cTruckingEMKLPrice.Description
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
                ddlCustomer.DataSource = dvData
                ddlCustomer.DataValueField = "Pk_Customer"
                ddlCustomer.DataTextField = "Name_Customer"
                ddlCustomer.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlCustomer.Items.Insert(0, li)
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
            If ddlCustomer.SelectedValue = "0" Then
                strErrorMessage += "Customer From Must Be Filled In.<br />"
            End If
            If ddlDestination.SelectedValue = "0" Then
                strErrorMessage += "Destination From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSize.Text) Then
                strErrorMessage += "Size Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFirstPrice.Text) Then
                strErrorMessage += "Price First Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNextPrice.Text) Then
                strErrorMessage += "Price Next Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtGroupPrice.Text) Then
                strErrorMessage += "Group Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cTruckingEMKLPrice.Pk = CInt(idDecrypted)
                cTruckingEMKLPrice.Code = Trim(lblTruckingEMKLPriceCode.Text)
                cTruckingEMKLPrice.FkCustomer = Trim(ddlCustomer.SelectedValue)
                cTruckingEMKLPrice.FkDestination = Trim(ddlDestination.SelectedValue)
                cTruckingEMKLPrice.Size = Trim(txtSize.Text)
                cTruckingEMKLPrice.Type = Trim(ddlType.SelectedValue)
                cTruckingEMKLPrice.FirstPrice = Trim(txtFirstPrice.Text)
                cTruckingEMKLPrice.NextPrice = Trim(txtNextPrice.Text)
                cTruckingEMKLPrice.GroupPrice = Trim(txtGroupPrice.Text)
                cTruckingEMKLPrice.Description = Trim(txtDescription.Text)
                cTruckingEMKLPrice.PICBy = Session("Username")
                cTruckingEMKLPrice.PICBranch = Session("BranchId")
                cTruckingEMKLPrice.PICPosition = Session("PositionId")
                If cTruckingEMKLPrice.CheckTruckingEMKLPrice(strErrorMessage) Then
                    If cTruckingEMKLPrice.Result = 0 Or cTruckingEMKLPrice.Result = cTruckingEMKLPrice.Pk Then
                        If cTruckingEMKLPrice.EditTruckingEMKLPrice(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & lblTruckingEMKLPriceCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + lblTruckingEMKLPriceCode.Text + " to database."
                            Response.Redirect("trucking_emklprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + lblTruckingEMKLPriceCode.Text + " Already Exist. Please insert different Trucking EMKL Price " + lblTruckingEMKLPriceCode.Text + "."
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