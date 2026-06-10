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
                LoadDriver()
                LoadVehicle()
                LoadEmployee()
                LoadLocation()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTrRepair.Pk = CInt(idDecrypted)
                If cTrRepair.RetrieveRepair(strErrorMessage) Then
                    lblRepairCode.Text = cTrRepair.Code
                    txtRepairDate.Text = cTrRepair.DateRepair.ToString("dd MMMM yyyy")
                    ddlVehicle.SelectedValue = cTrRepair.FkVehicle
                    ddlDriver.SelectedValue = cTrRepair.FkDriver
                    txtDescription.Text = cTrRepair.Description
                    ddlEmployee.SelectedValue = cTrRepair.FkEmployee
                    ddlLocation.SelectedValue = cTrRepair.FkLocation

                    Dim cMsVehicle As New MsVehicle
                    cMsVehicle.Pk = CInt(cTrRepair.FkVehicle)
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

    Private Sub LoadVehicle()
        Try
            Dim dsData As New DataSet
            Dim cMsVehicle As New MsVehicle
            If cMsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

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
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDriver()
        Try
            Dim dsData As New DataSet
            Dim cMsDriver As New MsDriver
            If cMsDriver.RetrieveDriver(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlDriver.DataSource = dvData
                ddlDriver.DataValueField = "Pk_Driver"
                ddlDriver.DataTextField = "Name_Employee"
                ddlDriver.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDriver.Items.Insert(0, li)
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
    Protected Sub ddlVehicle_OnSelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlVehicle.SelectedIndexChanged
        Try
            Dim cMsVehicle As New MsVehicle
            cMsVehicle.Pk = CInt(ddlVehicle.SelectedValue)
            If cMsVehicle.RetrieveVehicle(strErrorMessage) Then
                lblGarage.Text = cMsVehicle.Garage
                lblSize.Text = cMsVehicle.Size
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
            strErrorMessage = ""
            If String.IsNullOrEmpty(txtRepairDate.Text) Then
                strErrorMessage += "Repair Date Must Be Filled In.<br />"
            End If
            If ddlVehicle.SelectedValue = "0" Then
                strErrorMessage += "No Vehicle Selected.<br />"
            End If
            If ddlDriver.SelectedValue = "0" Then
                strErrorMessage += "No Driver Selected.<br />"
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
                cTrRepair.FkVehicle = ddlVehicle.SelectedValue
                cTrRepair.FkDriver = ddlDriver.SelectedValue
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