Imports clsTPM
Imports System.IO
Public Class custom_emklprice_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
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
                If Not Page.IsPostBack Then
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
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Custom EMKL Price"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

                Dim cCustomEMKLPrice As New MsCustomEMKLPrice
                cCustomEMKLPrice.Code = Trim(strCode)
                cCustomEMKLPrice.FkCustomer = Trim(ddlCustomer.SelectedValue)
                cCustomEMKLPrice.Size = Trim(txtSize.Text)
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
                    If cCustomEMKLPrice.Result = 0 Then
                        If cCustomEMKLPrice.CreateCustomEMKL(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & lblCustomEMKLPriceCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            'set counter 
                            If cCounter.SetCounter(strErrorMessage) Then
                            Else
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + lblCustomEMKLPriceCode.Text + " to database."
                            Response.Redirect("custom_emklprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + lblCustomEMKLPriceCode.Text + " Already Exist. Please insert different Custom EMKL price " + lblCustomEMKLPriceCode.Text + "."
                        Exit Sub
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