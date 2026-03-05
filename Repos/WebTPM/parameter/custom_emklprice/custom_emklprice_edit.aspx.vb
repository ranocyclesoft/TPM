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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cCustomEMKLPrice.Pk = CInt(idDecrypted)
                If cCustomEMKLPrice.RetrieveCustomEMKL(strErrorMessage) Then
                    txtCustomEMKLPriceCode.Text = cCustomEMKLPrice.Code
                    ddlCustomer.SelectedValue = cCustomEMKLPrice.FkCustomer
                    txtCustomFirst.Text = String.Format("{0, 0:n2}", cCustomEMKLPrice.CustomFirst)
                    txtCustomNext.Text = String.Format("{0, 0:n2}", cCustomEMKLPrice.CustomNext)
                    txtLCLFirst.Text = String.Format("{0, 0:n2}", cCustomEMKLPrice.LCLFirst)
                    txtLCLNext.Text = String.Format("{0, 0:n2}", cCustomEMKLPrice.LCLTo)
                    txtSize.Text = String.Format("{0, 0:n2}", cCustomEMKLPrice.Size)
                    txtGroupPrice.Text = String.Format("{0, 0:n2}", cCustomEMKLPrice.GroupPrice)
                    txtDescription.Text = cCustomEMKLPrice.Description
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
            If String.IsNullOrEmpty(txtCustomEMKLPriceCode.Text) Then
                strErrorMessage += " Custom EMKL Price Code Must Be Filled In.<br />"
            End If
            If ddlCustomer.SelectedValue = "0" Then
                strErrorMessage += "Customer From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSize.Text) Then
                strErrorMessage += "Size Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomFirst.Text) Then
                strErrorMessage += "Customer First Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomNext.Text) Then
                strErrorMessage += "Customer Next Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtLCLFirst.Text) Then
                strErrorMessage += "LCL First Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtLCLNext.Text) Then
                strErrorMessage += "LCL Next Must Be Filled In.<br />"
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

                cCustomEMKLPrice.Pk = CInt(idDecrypted)
                cCustomEMKLPrice.Code = Trim(txtCustomEMKLPriceCode.Text)
                cCustomEMKLPrice.Size = Trim(txtSize.Text)
                cCustomEMKLPrice.FkCustomer = Trim(ddlCustomer.SelectedValue)
                cCustomEMKLPrice.CustomFirst = Trim(txtCustomFirst.Text)
                cCustomEMKLPrice.CustomNext = Trim(txtCustomNext.Text)
                cCustomEMKLPrice.LCLFirst = Trim(txtLCLFirst.Text)
                cCustomEMKLPrice.LCLTo = Trim(txtLCLNext.Text)
                cCustomEMKLPrice.GroupPrice = Trim(txtGroupPrice.Text)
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
                            cAuditTrail.Description = "Edit " & txtCustomEMKLPriceCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtCustomEMKLPriceCode.Text + " to database."
                            Response.Redirect("custom_emklprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtCustomEMKLPriceCode.Text + " Already Exist. Please insert different Custom EMKL Price " + txtCustomEMKLPriceCode.Text + "."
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