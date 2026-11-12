Imports clsTPM
Imports System.IO
Public Class trucking_emklprice_new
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
                LoadUom()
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
    Private Sub LoadUom()
        Try
            Dim dsData As New DataSet
            Dim cUom As New MsUOM
            If cUom.RetrieveUOM(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlUom.DataSource = dvData
                ddlUom.DataValueField = "Name_UOM"
                ddlUom.DataTextField = "Name_UOM"
                ddlUom.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = ""
                ddlUom.Items.Insert(0, li)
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
            If String.IsNullOrEmpty(txtPrice.Text) Then
                strErrorMessage += "Price Must Be Filled In.<br />"
            End If
            If ddlSize.SelectedValue = "LCL" Then
                If String.IsNullOrEmpty(txtMinTonase.Text) Then
                    strErrorMessage += "Minimal Tonase Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtMinVolume.Text) Then
                    strErrorMessage += "Minimal Volume Must Be Filled In.<br />"
                End If
                If String.IsNullOrEmpty(txtRange.Text) Then
                    strErrorMessage += "Range Must Be Filled In.<br />"
                End If
                If ddlUom.SelectedValue = "" Then
                    strErrorMessage += "Uom Must Be Filled In.<br />"
                End If
            Else
                If ddlType.SelectedValue = "" Then
                    strErrorMessage += "Type Container Must Be Filled In.<br />"
                End If

                txtMinTonase.Text = 0
                txtMinVolume.Text = 0
                txtRange.Text = 0
                ddlUom.SelectedValue = ""
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Trucking EMKL Price"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

                Dim cTruckingEMKLPrice As New MsTruckingEMKLPrice
                cTruckingEMKLPrice.Code = Trim(strCode)
                cTruckingEMKLPrice.FkCustomer = Trim(ddlCustomer.SelectedValue)
                cTruckingEMKLPrice.FkDestination = Trim(ddlDestination.SelectedValue)
                cTruckingEMKLPrice.Size = Trim(ddlSize.SelectedValue)
                cTruckingEMKLPrice.Type = Trim(ddlType.SelectedValue)
                cTruckingEMKLPrice.Price = Trim(txtPrice.Text)
                cTruckingEMKLPrice.NextPrice = Trim(txtNextPrice.Text)
                cTruckingEMKLPrice.MinTonase = Trim(IIf(txtMinTonase.Text = "", 0, txtMinTonase.Text))
                cTruckingEMKLPrice.MinVolume = Trim(IIf(txtMinVolume.Text = "", 0, txtMinVolume.Text))
                cTruckingEMKLPrice.Uom = ddlUom.SelectedValue
                cTruckingEMKLPrice.Range = Trim(IIf(txtRange.Text = "", 0, txtRange.Text))
                cTruckingEMKLPrice.Description = Trim(txtDescription.Text)

                cTruckingEMKLPrice.PICBy = Session("Username")
                cTruckingEMKLPrice.PICBranch = Session("BranchId")
                cTruckingEMKLPrice.PICPosition = Session("PositionId")
                If cTruckingEMKLPrice.CheckTruckingEMKLPrice(strErrorMessage) Then
                    If cTruckingEMKLPrice.Result = 0 Then
                        If cTruckingEMKLPrice.CreateTruckingEMKLPrice(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & ddlCustomer.SelectedItem.Text & " and Size " + ddlSize.SelectedValue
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
                            Session("SuccessInfo") = "Succesfully saved Customer Name " + ddlCustomer.SelectedItem.Text + " and Size " + ddlSize.SelectedValue + " to database."
                            Response.Redirect("trucking_emklprice_view")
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
    Protected Sub ddlSize_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSize.SelectedIndexChanged
        Try
            If ddlSize.SelectedValue = "LCL" Then
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "LCL();", True)
            Else
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "NonLCL();", True)
            End If

            UpdatePanel1.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlType_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlType.SelectedIndexChanged
        Try
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "Type", " $('.select2').select2();", True)

            ddlSize.Items.Clear()
            If ddlType.SelectedValue = "Lowbed" Then
                ddlSize.Items.Add(New ListItem("40", "40"))
            Else
                ' Syntaxes: New ListItem("Text Displayed", "Value")
                ddlSize.Items.Add(New ListItem("20", "20"))
                ddlSize.Items.Add(New ListItem("40", "40"))
                ddlSize.Items.Add(New ListItem("LCL", "LCL"))
            End If
            UpdatePanel1.Update()
            UpdatePanelType.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class