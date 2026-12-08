Imports clsTPM
Imports System.IO
Public Class repair_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cTrRepair As New TrRepair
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
            pnlWarning.Visible = False
            pnlAlert.Visible = False
            If Not String.IsNullOrEmpty(Session("WarningInfo")) Then
                pnlWarning.Visible = True
                lblWarning.Text = Session("WarningInfo").ToString()
                Session("WarningInfo") = ""
            End If
            If Not String.IsNullOrEmpty(Session("AlertInfo")) Then
                pnlAlert.Visible = True
                lblAlert.Text = Session("AlertInfo").ToString()

                Session("AlertInfo") = ""
            End If
            If Not Page.IsPostBack Then
                SparepartRequest()
                LoadEmployee()
                LoadDriver()
                LoadVehicle()
                rbWorkshop.Enabled = False
                rbStoring.Enabled = False
                ddlSparepartRequest.Enabled = False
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
    Private Sub LoadEmployee()
        Try
            Dim dsData As New DataSet
            Dim cMsEmployee As New MsEmployee
            If cMsEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Name_Position = 'Montir' Or Name_Position = 'Kenek Montir' Or Name_Position = 'Kepala Bengkel'"
                ddlEmployee.DataSource = dvData
                ddlEmployee.DataValueField = "Pk_Employee"
                ddlEmployee.DataTextField = "Name_Employee"
                ddlEmployee.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlEmployee.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadVehicle()
        Try
            Dim dsData As New DataSet
            Dim MsVehicle As New MsVehicle
            If MsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlVehicle.DataSource = dvData
                ddlVehicle.DataValueField = "Pk_Vehicle"
                ddlVehicle.DataTextField = "Code_Vehicle"
                ddlVehicle.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVehicle.Items.Insert(0, li)
                UpdatePanel3.Update()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDriver()
        Try
            Dim dsData As New DataSet
            Dim MsDriver As New MsDriver
            If MsDriver.RetrieveDriver(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlDriver.DataSource = dvData
                ddlDriver.DataValueField = "Pk_Driver"
                ddlDriver.DataTextField = "Name_Employee"
                ddlDriver.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDriver.Items.Insert(0, li)
                UpdatePanelDriver.Update()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub SparepartRequest()
        Try
            Dim dsData As New DataSet
            Dim cTrSparepartRequest As New TrSparepartRequest
            If cTrSparepartRequest.RetrieveSparepartRequestRepair(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlSparepartRequest.DataSource = dvData
                ddlSparepartRequest.DataValueField = "Pk_SparepartRequest"
                ddlSparepartRequest.DataTextField = "Code_SparepartRequest"
                ddlSparepartRequest.DataBind()
                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlSparepartRequest.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If

        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlGarasi_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlGarasi.SelectedIndexChanged
        Try
            Dim dsData As New DataSet
            Dim MsVehicle As New MsVehicle
            If MsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                Dim strFilter As String = ""
                strFilter = "Garage = '" + ddlGarasi.SelectedValue + "'"

                dvData.RowFilter = strFilter
                ddlVehicle.DataSource = dvData
                ddlVehicle.DataValueField = "Pk_Vehicle"
                ddlVehicle.DataTextField = "Code_Vehicle"
                ddlVehicle.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVehicle.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
            ddlSparepartRequest.SelectedValue = "0"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combocss", "$('.select2').select2();retrieveSparepart();", True)
            UpdatePanel1.Update()
            UpdatePanelGarasi.Update()
            UpdatePanel3.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Protected Sub rbStoring_OnCheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbStoring.CheckedChanged
        Try
            'get detail item form Sparepart request
            Dim dsDataDetail As New DataSet
            Dim cSparepartRequest As New TrSparepartRequest
            cSparepartRequest.Pk = CInt(ddlSparepartRequest.SelectedValue)
            If cSparepartRequest.RetrieveSparepartRequestDetail(dsDataDetail, strErrorMessage) Then
                Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                If dtDetail.Rows.Count > 0 Then
                    rptData.DataSource = dtDetail
                    rptData.DataBind()
                End If
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combocss", "$('.select2').select2();", True)
            UpdatePanelLocation.Update()
            UpdatePanelDatatable.Update()
            pnlDataTable.Visible = True
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Protected Sub rbWorkshop_OnCheckedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles rbWorkshop.CheckedChanged
        Try
            rptData.DataSource = Nothing
            rptData.DataBind()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combocss", "$('.select2').select2();", True)
            UpdatePanelLocation.Update()
            UpdatePanelDatatable.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlSparepartRequest_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlSparepartRequest.SelectedIndexChanged
        Try
            Dim CtrSparepartRequest As New TrSparepartRequest
            Dim cTrVehicleChecker As New TrVehicleChecker
            Dim cMsDriver As New MsDriver
            Dim cMsEmployee As New MsEmployee

            CtrSparepartRequest.Pk = CInt(ddlSparepartRequest.SelectedValue)
            If CtrSparepartRequest.RetrieveSparepartRequest(strErrorMessage) Then
                hdnFkVehicle.Value = CtrSparepartRequest.FkVehicle
                ddlVehicle.SelectedValue = CtrSparepartRequest.FkVehicle
                ddlGarasi.SelectedValue = CtrSparepartRequest.Garasi
                ddlDriver.SelectedValue = CtrSparepartRequest.FkDriver
                ddlEmployee.SelectedValue = CtrSparepartRequest.FkEmployee

                If CtrSparepartRequest.Location = "Workshop" Then
                    rbWorkshop.Checked = True
                ElseIf CtrSparepartRequest.Location = "Storing" Then
                    rbStoring.Checked = True
                    Dim dsDataDetail As New DataSet
                    Dim cSparepartRequest As New TrSparepartRequest
                    cSparepartRequest.Pk = CInt(ddlSparepartRequest.SelectedValue)
                    If cSparepartRequest.RetrieveSparepartRequestDetail(dsDataDetail, strErrorMessage) Then
                        Dim dtDetail As DataTable = dsDataDetail.Tables(0)
                        If dtDetail.Rows.Count > 0 Then
                            rptData.DataSource = dtDetail
                            rptData.DataBind()
                        End If
                    End If
                End If
            End If

            If CInt(ddlSparepartRequest.SelectedValue) > 0 Then
                ddlVehicle.Enabled = False
                rbWorkshop.Enabled = False
                rbStoring.Enabled = False
            Else
                ddlVehicle.Enabled = True
                rbWorkshop.Enabled = True
                rbStoring.Enabled = True
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PopModal", " $('.select2').select2();retrieveSparepart();", True)
            UpdatePanelGarasi.Update()
            UpdatePanel1.Update()
            UpdatePanel3.Update()
            UpdatePanelDriver.Update()
            UpdatePanelMechanic.Update()
            UpdatePanelLocation.Update()
            UpdatePanelDatatable.Update()
            pnlDataTable.Visible = True
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRepairDate.Text) Then
                strErrorMessage += "Repair Date Must Be Filled In.<br />"
            End If
            If ddlSparepartRequest.SelectedValue <> "0" Or String.IsNullOrWhiteSpace(ddlSparepartRequest.SelectedValue) Then
                'set Vechilce checker null
                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlSparepartRequest.Items.Insert(0, li)

            End If
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "No Mechanic Selected.<br />"
            End If

            Dim selectedLocation As String = ""
            If rbWorkshop.Checked Then
                selectedLocation = "Workshop"
            ElseIf rbStoring.Checked Then
                selectedLocation = "Storing"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                'save process here 
                cTrRepair.Code = ""
                cTrRepair.DateRepair = txtRepairDate.Text
                cTrRepair.FkSparepartRequest = ddlSparepartRequest.SelectedValue
                cTrRepair.FkVehicleChecker = 0
                cTrRepair.FkEmployee = ddlEmployee.SelectedValue
                cTrRepair.Description = Trim(txtDescription.Text)
                cTrRepair.Location = selectedLocation
                cTrRepair.FkVehicle = ddlVehicle.SelectedValue
                cTrRepair.FkDriver = ddlDriver.SelectedValue

                cTrRepair.PICBy = Session("Username")
                cTrRepair.PICBranch = Session("BranchId")
                cTrRepair.PICPosition = Session("PositionId")

                If cTrRepair.CheckRepair(strErrorMessage) Then
                    If cTrRepair.Result = 0 Then
                        If cTrRepair.CreateRepair(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & ddlVehicle.SelectedItem.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + ddlVehicle.SelectedItem.Text + " to database."
                            Response.Redirect("repair_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlSparepartRequest.SelectedItem.Text + " already exist. Please insert different sparepart code " + ddlSparepartRequest.SelectedItem.Text + "."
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