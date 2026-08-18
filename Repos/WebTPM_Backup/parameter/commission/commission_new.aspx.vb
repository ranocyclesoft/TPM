Imports clsTPM
Imports System.IO
Public Class commission_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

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
                LoadDestination()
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
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Commission"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
                Dim cCommission As New MsCommission
                cCommission.Code = Trim(strCode)
                cCommission.FkCustomer = Trim(ddlCustomer.SelectedValue)
                cCommission.FkDestination = Trim(ddlDestination.SelectedValue)
                cCommission.Size = Trim(ddlSize.SelectedValue)
                cCommission.Price = Trim(txtPrice.Text)
                cCommission.Description = Trim(txtDescription.Text)

                cCommission.PICBy = Session("Username")
                cCommission.PICBranch = Session("BranchId")
                cCommission.PICPosition = Session("PositionId")
                If cCommission.CheckCommission(strErrorMessage) Then
                    If cCommission.Result = 0 Then
                        If cCommission.CreateCommission(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & ddlCustomer.SelectedItem.Text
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
                            Session("SuccessInfo") = "Succesfully saved " + ddlCustomer.SelectedItem.Text + " to database."
                            Response.Redirect("commission_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Customer " + ddlCustomer.SelectedItem.Text + ", Location " + ddlDestination.SelectedItem.Text + " and Size '" & ddlSize.SelectedItem.Text & "' already exist. Please insert different Customer " + ddlCustomer.SelectedItem.Text + ", Location" + ddlDestination.SelectedItem.Text + " and Size " & ddlSize.SelectedItem.Text & "."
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