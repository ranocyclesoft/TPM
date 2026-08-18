Imports clsTPM
Imports System.IO
Public Class repair_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cTrRepair As New TrRepair
    Dim idDecrypted As String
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
                LoadVehicleChecker()
                LoadEmployee()
                LoadLocation()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTrRepair.Pk = CInt(idDecrypted)
                If cTrRepair.RetrieveRepair(strErrorMessage) Then
                    lblRepairCode.Text = cTrRepair.Code
                    txtRepairDate.Text = cTrRepair.DateRepair.ToString("dd MMMM yyyy")

                    If cTrRepair.FkVehicleChecker > 0 Then
                        ddlVehicleChecker.SelectedValue = cTrRepair.FkVehicleChecker
                        ddlSparepartRequest.SelectedValue = "0"
                        ddlSparepartRequest.Attributes.Add("disabled", "disabled")
                    Else
                        ddlSparepartRequest.Attributes.Remove("disabled")
                    End If
                    If cTrRepair.FkSparepartRequest > 0 Then
                        ddlSparepartRequest.SelectedValue = cTrRepair.FkSparepartRequest
                        ddlVehicleChecker.SelectedValue = "0"
                        ddlVehicleChecker.Attributes.Add("disabled", "disabled")
                    Else
                        ddlVehicleChecker.Attributes.Remove("disabled")
                    End If

                    txtDescription.Text = cTrRepair.Description
                    ddlEmployee.SelectedValue = cTrRepair.FkEmployee
                    ddlLocation.SelectedValue = cTrRepair.FkLocation

                    Dim cMsVehicle As New MsVehicle
                    cMsVehicle.Pk = CInt(cTrRepair.FkVehicleChecker)
                    If cMsVehicle.RetrieveVehicle(strErrorMessage) Then
                        lblGarage.Text = cMsVehicle.Garage
                        lblSize.Text = cMsVehicle.Size
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                    End If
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
    Private Sub LoadVehicleChecker()
        Try
            Dim dsData As New DataSet
            Dim cTrVehicleChecker As New TrVehicleChecker
            If cTrVehicleChecker.RetrieveVehicleCheckerApproved(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlVehicleChecker.DataSource = dvData
                ddlVehicleChecker.DataValueField = "Pk_VehicleChecker"
                ddlVehicleChecker.DataTextField = "Code_Vehicle"
                ddlVehicleChecker.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVehicleChecker.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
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
    Private Sub LoadLocation()
        Try
            Dim dsData As New DataSet
            Dim cMsLocation As New MsLocation
            If cMsLocation.RetrieveLocation(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlLocation.DataSource = dvData
                ddlLocation.DataValueField = "Pk_Location"
                ddlLocation.DataTextField = "Name_Location"
                ddlLocation.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlLocation.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlVehicleChecker_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlVehicleChecker.SelectedIndexChanged
        Try
            Dim dsData As New DataSet
            Dim cMsVehicle As New MsVehicle
            Dim cMsDriver As New MsDriver
            Dim cMsEmployee As New MsEmployee
            Dim cTrVehicleChecker As New TrVehicleChecker
            cTrVehicleChecker.Pk = CInt(ddlVehicleChecker.SelectedValue)
            If cTrVehicleChecker.RetrieveVehicleChecker(strErrorMessage) Then
                cMsVehicle.Pk = cTrVehicleChecker.FkVehicle
                If cMsVehicle.RetrieveVehicle(strErrorMessage) Then
                    lblGarage.Text = cMsVehicle.Garage
                    lblSize.Text = cMsVehicle.Size
                End If
                cMsDriver.Pk = cTrVehicleChecker.FkDriver
                If cMsDriver.RetrieveDriver(strErrorMessage) Then
                    cMsEmployee.Pk = cMsDriver.FkEmployee
                    If cMsEmployee.RetrieveEmployeePK(strErrorMessage) Then
                        lblDriver.Text = cMsEmployee.NameEmployee
                    End If
                End If
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
            ddlSparepartRequest.SelectedValue = "0"
            ddlSparepartRequest.Attributes.Add("disabled", "disabled")

            ddlVehicleChecker.Attributes.Remove("disabled")
            UpdatePanel2.Update()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PopModal", "fillLabel('" + cMsVehicle.Size + "', '" + cMsVehicle.Garage + "');", True)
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
            CtrSparepartRequest.Pk = ddlSparepartRequest.SelectedValue
            If CtrSparepartRequest.RetrieveSparepartRequest(strErrorMessage) Then
                cTrVehicleChecker.Pk = CtrSparepartRequest.FkVehicleChecker
                If cTrVehicleChecker.RetrieveVehicleChecker(strErrorMessage) Then
                    cMsDriver.Pk = cTrVehicleChecker.FkDriver
                    If cMsDriver.RetrieveDriver(strErrorMessage) Then
                        cMsEmployee.Pk = cMsDriver.FkEmployee
                        If cMsEmployee.RetrieveEmployeePK(strErrorMessage) Then
                            lblDriver.Text = cMsEmployee.NameEmployee
                        End If
                    End If
                End If
            End If

            ddlVehicleChecker.SelectedValue = "0"
            ddlVehicleChecker.Attributes.Add("disabled", "disabled")

            ddlSparepartRequest.Attributes.Remove("disabled")

            lblSize.Text = ""
            lblGarage.Text = ""
            lblDriver.Text = ""
            UpdatePanel1.Update()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "PopModal", "unFillLabel();", True)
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
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "No Employee Selected.<br />"
            End If
            If ddlLocation.SelectedValue = "0" Then
                strErrorMessage += "No Location Selected.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                'save process here 
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTrRepair.Pk = CInt(idDecrypted)
                cTrRepair.Code = lblRepairCode.Text
                cTrRepair.DateRepair = txtRepairDate.Text
                cTrRepair.FkSparepartRequest = ddlSparepartRequest.SelectedValue
                cTrRepair.FkVehicleChecker = ddlVehicleChecker.SelectedValue
                cTrRepair.FkEmployee = ddlEmployee.SelectedValue
                cTrRepair.Description = Trim(txtDescription.Text)
                cTrRepair.FkLocation = ddlLocation.SelectedValue

                cTrRepair.PICBy = Session("Username")
                cTrRepair.PICBranch = Session("BranchId")
                cTrRepair.PICPosition = Session("PositionId")
                If cTrRepair.EditRepair(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & lblRepairCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully saved " + lblRepairCode.Text + " to database."
                    Response.Redirect("repair_view")
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class