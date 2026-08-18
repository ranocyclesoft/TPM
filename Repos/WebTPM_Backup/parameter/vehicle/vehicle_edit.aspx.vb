Imports clsTPM
Imports System.IO
Public Class vehicle_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cVehicle As New MsVehicle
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
                LoadBrand()
                LoadTrailer()
                LoadContainer()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cVehicle.Pk = CInt(idDecrypted)
                If cVehicle.RetrieveVehicle(strErrorMessage) Then
                    txtVehicleCode.Text = cVehicle.Code
                    ddlRegisteredName.SelectedValue = cVehicle.RegisteredName
                    txtSTNKExpDate.Text = cVehicle.STNKExpiredDate.ToString("dd MMMM yyyy")
                    txtKIRNo.Text = cVehicle.KIRNo
                    txtKIRExpDate.Text = cVehicle.KIRExpiredDate.ToString("dd MMMM yyyy")
                    ddlBrand.SelectedValue = cVehicle.FkBrand
                    txtYear.Text = cVehicle.Year
                    ddlGarage.SelectedValue = cVehicle.Garage
                    ddlTrailer.SelectedValue = cVehicle.FkTailer
                    ddlContainer.SelectedValue = cVehicle.FkContainer
                    txtMachineNo.Text = cVehicle.MachineNo
                    txtFrameNo.Text = cVehicle.FrameNo
                    ddlType.SelectedItem.Text = cVehicle.Type
                    txtSTID.Text = cVehicle.STID
                    txtSTIDExpDate.Text = cVehicle.STIDExpiredDate.ToString("dd MMMM yyyy")
                    If cVehicle.Status Then
                        chbStatus.Checked = True
                    Else
                        chbStatus.Checked = False
                    End If
                    txtDescription.Text = cVehicle.Description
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
    Private Sub LoadBrand()
        Try
            Dim dsData As New DataSet
            Dim cBrand As New MsBrand
            If cBrand.RetrieveBrand(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBrand.DataSource = dvData
                ddlBrand.DataValueField = "Pk_Brand"
                ddlBrand.DataTextField = "Name_Brand"
                ddlBrand.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBrand.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadTrailer()
        Try
            Dim dsData As New DataSet
            Dim cTrailer As New MsTrailer
            If cTrailer.RetrieveTrailer(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlTrailer.DataSource = dvData
                ddlTrailer.DataValueField = "Pk_Trailer"
                ddlTrailer.DataTextField = "TrailerName"
                ddlTrailer.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlTrailer.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadContainer()
        Try
            Dim dsData As New DataSet
            Dim cContainer As New MsContainer
            If cContainer.RetrieveContainer(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlContainer.DataSource = dvData
                ddlContainer.DataValueField = "Pk_Container"
                ddlContainer.DataTextField = "ContainerName"
                ddlContainer.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlContainer.Items.Insert(0, li)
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
            If String.IsNullOrEmpty(txtVehicleCode.Text) Then
                strErrorMessage += "Vehicle Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtSTNKExpDate.Text) Then
                strErrorMessage += "STNK Expired Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtKIRNo.Text) Then
                strErrorMessage += "KIR No. Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtKIRExpDate.Text) Then
                strErrorMessage += "KIR Expired Date Must Be Filled In.<br />"
            End If
            If ddlBrand.SelectedValue = "0" Then
                strErrorMessage += "Brand From Must Be Filled In.<br />"
            End If
            If ddlTrailer.SelectedValue = "0" Then
                strErrorMessage += "Trailer From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtYear.Text) Then
                strErrorMessage += "Year Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cVehicle.Pk = CInt(idDecrypted)
                cVehicle.Code = Trim(txtVehicleCode.Text)
                cVehicle.RegisteredName = Trim(ddlRegisteredName.SelectedValue)
                cVehicle.STNKExpiredDate = Trim(txtSTNKExpDate.Text)
                cVehicle.KIRNo = Trim(txtKIRNo.Text)
                cVehicle.KIRExpiredDate = Trim(txtKIRExpDate.Text)
                cVehicle.FkBrand = Trim(ddlBrand.SelectedValue)
                cVehicle.Year = Trim(txtYear.Text)
                cVehicle.Garage = Trim(ddlGarage.SelectedValue)
                cVehicle.FkTailer = Trim(ddlTrailer.SelectedValue)
                cVehicle.FkContainer = Trim(ddlContainer.SelectedValue)
                cVehicle.MachineNo = Trim(txtMachineNo.Text)
                cVehicle.FrameNo = Trim(txtFrameNo.Text)
                cVehicle.Type = Trim(ddlType.Text)
                cVehicle.STID = Trim(txtSTID.Text)
                cVehicle.STIDExpiredDate = Trim(txtSTNKExpDate.Text)
                If chbStatus.Checked = True Then
                    cVehicle.Status = True
                Else
                    cVehicle.Status = False
                End If
                cVehicle.Description = Trim(txtDescription.Text)

                cVehicle.PICBy = Session("Username")
                cVehicle.PICBranch = Session("BranchId")
                cVehicle.PICPosition = Session("PositionId")
                If cVehicle.CheckVehicle(strErrorMessage) Then
                    If cVehicle.Result = 0 Or cVehicle.Result = cVehicle.Pk Then
                        If cVehicle.EditVehicle(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtVehicleCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtVehicleCode.Text + " to database."
                            Response.Redirect("Vehicle_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtVehicleCode.Text + " already exist. Please insert different Vehicle " + txtVehicleCode.Text + "."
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