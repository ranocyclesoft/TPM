Imports clsTPM
Imports System.IO
Public Class custom_emklprice_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cCustomEMKLPrice As New MsCustomEMKLPrice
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
                cCustomEMKLPrice.Pk = CInt(idDecrypted)
                If cCustomEMKLPrice.RetrieveCustomEMKL(strErrorMessage) Then
                    lblCustomEMKLPriceCode.Text = cCustomEMKLPrice.Code
                    ddlCustomer.SelectedValue = cCustomEMKLPrice.FkCustomer
                    txtCustomFirst.Text = String.Format("{0, 0:n0}", cCustomEMKLPrice.CustomFirst)
                    txtCustomNext.Text = String.Format("{0, 0:n0}", cCustomEMKLPrice.CustomNext)
                    'txtLCLFirst.Text = String.Format("{0, 0:n0}", cCustomEMKLPrice.LCLFirst)
                    'txtLCLNext.Text = String.Format("{0, 0:n0}", cCustomEMKLPrice.LCLTo)
                    ddlSize.SelectedValue = cCustomEMKLPrice.Size
                    txtMinTonase.Text = cCustomEMKLPrice.MinTonase
                    txtDescription.Text = cCustomEMKLPrice.Description
                    If cCustomEMKLPrice.Size = "LCL" Then
                        txtMinTonase.Enabled = True
                        'pnlLCL.Enabled = True
                        'pnlNonLCL.Enabled = False
                    Else
                        txtMinTonase.Text = 0
                        txtMinTonase.Enabled = False
                        'pnlLCL.Enabled = False
                        'pnlNonLCL.Enabled = True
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
            If ddlSize.SelectedValue = "LCL" Then
                'If String.IsNullOrEmpty(txtLCLFirst.Text) Then
                '    strErrorMessage += "LCL First Must Be Filled In.<br />"
                'End If
                'If String.IsNullOrEmpty(txtLCLNext.Text) Then
                '    strErrorMessage += "LCL Next Must Be Filled In.<br />"
                'End If
                If String.IsNullOrEmpty(txtMinTonase.Text) Then
                    strErrorMessage += "Minimal Tonase Must Be Filled In.<br />"
                End If
            End If

            If String.IsNullOrEmpty(txtCustomFirst.Text) Then
                strErrorMessage += "Custome First Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomNext.Text) Then
                strErrorMessage += "Custome Next Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cCustomEMKLPrice.Pk = CInt(idDecrypted)
                cCustomEMKLPrice.Code = Trim(lblCustomEMKLPriceCode.Text)
                cCustomEMKLPrice.Size = Trim(ddlSize.SelectedValue)
                cCustomEMKLPrice.FkCustomer = Trim(ddlCustomer.SelectedValue)
                cCustomEMKLPrice.CustomFirst = Trim(txtCustomFirst.Text)
                cCustomEMKLPrice.CustomNext = Trim(txtCustomNext.Text)
                cCustomEMKLPrice.LCLFirst = 0 'Trim(IIf(txtLCLFirst.Text = "", 0, txtLCLFirst.Text))
                cCustomEMKLPrice.LCLTo = 0 'Trim(IIf(txtLCLNext.Text = "", 0, txtLCLNext.Text))
                cCustomEMKLPrice.MinTonase = Trim(IIf(txtMinTonase.Text = "", 0, txtMinTonase.Text))
                cCustomEMKLPrice.Description = Trim(txtDescription.Text)

                cCustomEMKLPrice.PICBy = Session("Username")
                cCustomEMKLPrice.PICBranch = Session("BranchId")
                cCustomEMKLPrice.PICPosition = Session("PositionId")
                If cCustomEMKLPrice.CheckCustomEMKL(strErrorMessage) Then
                    If cCustomEMKLPrice.Result = 0 Or cCustomEMKLPrice.Result = cCustomEMKLPrice.Pk Then
                        If cCustomEMKLPrice.EditCustomEMKL(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & ddlCustomer.SelectedItem.Text + " and Size " + ddlSize.SelectedValue
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + ddlCustomer.SelectedItem.Text + " and Size " + ddlSize.SelectedValue + " to database."
                            Response.Redirect("custom_emklprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Customer Name " + ddlCustomer.SelectedItem.Text + " and Size " + ddlSize.SelectedValue + " already exist. Please insert different Customer Name " + ddlCustomer.SelectedItem.Text + " and Size " + ddlSize.SelectedValue + "."
                        Exit Sub
                    End If
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlSize_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSize.SelectedIndexChanged
        Try
            If ddlSize.SelectedValue = "LCL" Then
                'pnlLCL.Enabled = True
                'pnlNonLCL.Enabled = False
                'txtCustomFirst.Text = 0
                'txtCustomNext.Text = 0
                'txtMinTonase.Enabled = True
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "LCL();", True)
            Else
                'txtLCLFirst.Text = 0
                'txtLCLNext.Text = 0
                'txtMinTonase.Text = 0
                'txtMinTonase.Enabled = False
                'pnlLCL.Enabled = False
                'pnlNonLCL.Enabled = True
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "NonLCL();", True)
            End If
            UpdatePanel1.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class