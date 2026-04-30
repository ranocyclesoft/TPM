Imports clsTPM
Imports System.IO
Public Class behandle_emklprice_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cBehandleEMKLPrice As New MsBehandleEMKLPrice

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
                LoadCustomer()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cBehandleEMKLPrice.Pk = CInt(idDecrypted)
                If cBehandleEMKLPrice.RetrieveBehandleEMKLPrice(strErrorMessage) Then
                    lblTruckingPriceCode.Text = cBehandleEMKLPrice.Code
                    ddlCustomer.SelectedValue = cBehandleEMKLPrice.FkCustomer
                    ddlSize.SelectedValue = cBehandleEMKLPrice.Size
                    txtPrice.Text = String.Format("{0, 0:n2}", cBehandleEMKLPrice.Price)
                    txtDescription.Text = cBehandleEMKLPrice.Description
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
            Dim cBehandleEMKLPrice As New MsCustomer
            If cBehandleEMKLPrice.RetrieveCustomer(dsData, strErrorMessage) Then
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

                cBehandleEMKLPrice.Pk = CInt(idDecrypted)
                cBehandleEMKLPrice.Code = Trim(lblTruckingPriceCode.Text)
                cBehandleEMKLPrice.FkCustomer = Trim(ddlCustomer.SelectedValue)
                cBehandleEMKLPrice.Size = Trim(ddlSize.SelectedValue)
                cBehandleEMKLPrice.Price = Trim(txtPrice.Text)
                cBehandleEMKLPrice.Description = Trim(txtDescription.Text)
                cBehandleEMKLPrice.PICBy = Session("Username")
                cBehandleEMKLPrice.PICBranch = Session("BranchId")
                cBehandleEMKLPrice.PICPosition = Session("PositionId")
                If cBehandleEMKLPrice.CheckBehandleEMKLPrice(strErrorMessage) Then
                    If cBehandleEMKLPrice.Result = 0 Or cBehandleEMKLPrice.Result = cBehandleEMKLPrice.Pk Then
                        If cBehandleEMKLPrice.EditBehandleEMKLPrice(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & ddlCustomer.SelectedItem.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + ddlCustomer.SelectedItem.Text + " to database."
                            Response.Redirect("behandle_emklprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Customer " + ddlCustomer.SelectedItem.Text + " and Size " & ddlSize.SelectedItem.Text & " already exist. Please insert different Customer " + ddlCustomer.SelectedItem.Text + " and Size " & ddlSize.SelectedItem.Text & "."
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