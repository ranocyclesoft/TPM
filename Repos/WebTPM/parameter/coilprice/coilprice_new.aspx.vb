Imports clsTPM
Imports System.IO
Public Class coilprice_new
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
                LoadDestination()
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
            If ddlCustomerFrom.SelectedValue = "0" Then
                strErrorMessage += "Customer From Must Be Filled In.<br />"
            End If
            If ddlCustomerTo.SelectedValue = "0" Then
                strErrorMessage += "Customer To Must Be Filled In.<br />"
            End If
            If ddlDestination.SelectedValue = "0" Then
                strErrorMessage += "Destination Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTonasePrice.Text) Then
                strErrorMessage += "Tonase Price Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRitasePrice.Text) Then
                strErrorMessage += "Ritase Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Coil Price"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

                Dim cCoilPrice As New MsCoilPrice
                cCoilPrice.Code = Trim(strCode)
                cCoilPrice.FkCustomerFrom = Trim(ddlCustomerFrom.SelectedValue)
                cCoilPrice.FkDestination = Trim(ddlDestination.SelectedValue)
                cCoilPrice.FkCustomerTo = Trim(ddlCustomerTo.SelectedValue)
                cCoilPrice.TonasePrice = Trim(txtTonasePrice.Text)
                cCoilPrice.RitasePrice = Trim(txtRitasePrice.Text)
                cCoilPrice.Description = Trim(txtDescription.Text)
                cCoilPrice.PICBy = Session("Username")
                cCoilPrice.PICBranch = Session("BranchId")
                cCoilPrice.PICPosition = Session("PositionId")
                If cCoilPrice.CheckCoilPrice(strErrorMessage) Then
                    If cCoilPrice.Result = 0 Then
                        If cCoilPrice.CreateCoilPrice(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & ddlCustomerFrom.Text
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
                            Session("SuccessInfo") = "Succesfully saved " + ddlCustomerFrom.Text + " to database."
                            Response.Redirect("coilprice_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlCustomerFrom.Text + " Already Exist. Please insert different Coil Price " + lblCoilPriceCode.Text + "."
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