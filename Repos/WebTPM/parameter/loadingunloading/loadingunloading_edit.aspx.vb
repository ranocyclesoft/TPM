Imports clsTPM
Imports System.IO
Public Class loadingunloading_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cLoadingUnLoading As New MsLoadingUnLoading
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
                LoadTruckingPrice()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cLoadingUnLoading.Pk = CInt(idDecrypted)
                If cLoadingUnLoading.RetrieveLoadingUnLoading(strErrorMessage) Then
                    lblLoadingUnLoadingCode.Text = cLoadingUnLoading.Code
                    ddlTruckingPrice.SelectedValue = cLoadingUnLoading.FkTruckingPrice
                    txtBudgetPrice.Text = String.Format("{0, 0:n2}", cLoadingUnLoading.BudgetPrice)
                    txtDescription.Text = cLoadingUnLoading.Description

                    Dim cTruckingPrice As New MsTruckingPrice
                    cTruckingPrice.Pk = CInt(ddlTruckingPrice.SelectedValue)
                    If cTruckingPrice.RetrieveTruckingPrice(strErrorMessage) Then
                        lblCustomerTo.Text = cTruckingPrice.CustomerToName
                        lblExim.Text = cTruckingPrice.Exim
                        lblSize.Text = cTruckingPrice.Size
                        lblPrice.Text = String.Format("{0, 0:n2}", cTruckingPrice.Price)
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
    Private Sub LoadTruckingPrice()
        Try
            Dim dsData As New DataSet
            Dim cLoadingUnLoading As New MsTruckingPrice
            If cLoadingUnLoading.RetrieveTruckingPrice(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlTruckingPrice.DataSource = dvData
                ddlTruckingPrice.DataValueField = "Pk_TruckingPrice"
                ddlTruckingPrice.DataTextField = "TruckingPrice"
                ddlTruckingPrice.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlTruckingPrice.Items.Insert(0, li)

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
            If ddlTruckingPrice.SelectedValue = "0" Then
                strErrorMessage += "Trucking Price From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBudgetPrice.Text) Then
                strErrorMessage += "Budget Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cLoadingUnLoading.Pk = CInt(idDecrypted)
                cLoadingUnLoading.Code = Trim(lblLoadingUnLoadingCode.Text)
                cLoadingUnLoading.FkTruckingPrice = Trim(ddlTruckingPrice.SelectedValue)
                cLoadingUnLoading.BudgetPrice = Trim(txtBudgetPrice.Text)
                cLoadingUnLoading.Description = Trim(txtDescription.Text)

                cLoadingUnLoading.PICBy = Session("Username")
                cLoadingUnLoading.PICBranch = Session("BranchId")
                cLoadingUnLoading.PICPosition = Session("PositionId")
                If cLoadingUnLoading.CheckLoadingUnLoading(strErrorMessage) Then
                    If cLoadingUnLoading.Result = 0 Or cLoadingUnLoading.Result = cLoadingUnLoading.Pk Then
                        If cLoadingUnLoading.EditLoadingUnLoading(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & ddlTruckingPrice.SelectedItem.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + ddlTruckingPrice.SelectedItem.Text + " to database."
                            Response.Redirect("loadingunloading_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlTruckingPrice.SelectedItem.Text + " already exist. Please insert different Loading un Loading " + lblLoadingUnLoadingCode.Text + "."
                        Exit Sub
                    End If
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlTruckingPrice_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim cTruckingPrice As New MsTruckingPrice
            cTruckingPrice.Pk = CInt(ddlTruckingPrice.SelectedValue)
            If cTruckingPrice.RetrieveTruckingPrice(strErrorMessage) Then
                lblCustomerTo.Text = cTruckingPrice.CustomerToName
                lblExim.Text = cTruckingPrice.Exim
                lblSize.Text = cTruckingPrice.Size
                lblPrice.Text = String.Format("{0, 0:n2}", cTruckingPrice.Price)
            End If
            UpdatePanel1.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class