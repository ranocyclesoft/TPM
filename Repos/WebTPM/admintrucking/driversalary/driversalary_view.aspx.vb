Imports clsTPM
Imports System.IO
Public Class driversalary_view
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim EventLabel As String
    Dim EventValue As Int32
    Dim cDriverSalary As New TrDriverSalary
    Private Sub GetData()
        Try
            Dim dsData As New DataSet
            cDriverSalary.StartDate = txtDateFrom.Text
            cDriverSalary.FinishDate = txtDateTo.Text
            cDriverSalary.GarasiSearch = ddlGarasi.SelectedValue
            cDriverSalary.DriverSearch = ddlDriver.SelectedValue
            If cDriverSalary.RetrieveDriverSalary(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                If Not Session("ID") Is Nothing Then
                    If Not String.IsNullOrWhiteSpace(Session("ID").ToString()) Then
                        dvData.RowFilter = "Pk_DriverSalary = " + Session("ID").ToString() + ""
                    End If
                End If
                rptData.DataSource = dvData
                rptData.DataBind()
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx'")
                        If Not Row.Item("isView_GroupAccess") Then
                            Response.Redirect("~/access_denied")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            pnlSuccess.Visible = False
            pnlWarning.Visible = False
            pnlAlert.Visible = False
            If Not String.IsNullOrEmpty(Session("SuccessInfo")) Then
                pnlSuccess.Visible = True
                lblsuccess.Text = Session("SuccessInfo").ToString()
                Session("SuccessInfo") = ""
            End If
            If Not String.IsNullOrEmpty(Session("WarningInfo")) Then
                pnlWarning.Visible = True
                lblWarning.Text = Session("WarningInfo").ToString()
                Session("WarningInfo") = ""
            End If
            If Not Page.IsPostBack Then
                LoadDriver()
                Dim cAuditTrail As New SysAuditTrail
                cAuditTrail.PICBy = Session("Username")
                cAuditTrail.PICDate = Date.Now
                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If

                If Not String.IsNullOrWhiteSpace(Session("FromDate")) Then
                    txtDateFrom.Text = CDate(Session("FromDate")).ToString("dd MMM yyyy")
                End If
                If Not String.IsNullOrWhiteSpace(Session("ToDate")) Then
                    txtDateTo.Text = CDate(Session("ToDate")).ToString("dd MMM yyyy")
                End If
                If Not String.IsNullOrWhiteSpace(Session("Garasi")) Then
                    ddlGarasi.SelectedValue = Session("Garasi").ToString
                End If
                If Not String.IsNullOrWhiteSpace(Session("Driver")) Then
                    ddlDriver.SelectedValue = Session("Driver").ToString
                End If

                Dim dsData As New DataSet
                cDriverSalary.StartDate = IIf(String.IsNullOrWhiteSpace(Session("FromDate")), Now.AddDays(-7), Session("FromDate"))
                cDriverSalary.FinishDate = IIf(String.IsNullOrWhiteSpace(Session("ToDate")), Now, Session("ToDate"))
                cDriverSalary.GarasiSearch = ddlGarasi.SelectedValue
                cDriverSalary.DriverSearch = ddlDriver.SelectedValue
                If cDriverSalary.RetrieveDriverSalary(dsData, strErrorMessage) Then
                    Dim dvData As DataView = dsData.Tables(0).DefaultView
                    If Not Session("ID") Is Nothing Then
                        If Not String.IsNullOrWhiteSpace(Session("ID").ToString()) Then
                            dvData.RowFilter = "Pk_DriverSalary = " + Session("ID").ToString() + ""
                        End If
                    End If
                    rptData.DataSource = dvData
                    rptData.DataBind()
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If

                Session("ID") = ""
            Else

                ClientScript.GetPostBackEventReference(Me, String.Empty)
                'handle manual post back from javascript.
                Dim Parameter As String = Request("__EVENTARGUMENT")
                If Not Parameter Is Nothing Then

                    If Parameter.Contains(";") Then
                        'there Is method And parameters in argument. format Is method;value.
                        Dim method As String = Parameter.Split(";")(0)
                        EventValue = CInt(Parameter.Split(";")(1))
                        EventLabel = Parameter.Split(";")(2)

                        If method = "Delete" Then
                            btnConfirmDelete_Click(sender, e)
                        End If

                    End If
                End If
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
                li.Value = ""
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
    Protected Sub btnSearch_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSearch.Click
        Try
            GetData()
            Session("FromDate") = txtDateFrom.Text
            Session("ToDate") = txtDateTo.Text
            Session("Garasi") = ddlGarasi.SelectedValue
            Session("Driver") = ddlDriver.SelectedValue
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        If e.CommandName = "EditDriverSalary" Then
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim ID As String = commandArgs(0)
            Session("ID") = commandArgs(0)
            Dim charArray As Array = ID.Split("|")
            Dim PkDriverSalary As String = charArray(0).ToString()
            Dim PkDriver As String = charArray(1).ToString()
            Dim DriverName As String = charArray(2).ToString()

            strErrorMessage = ""
            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                cDriverSalary.Pk = CInt(PkDriverSalary)
                cDriverSalary.FkDriver = CInt(PkDriver)
                cDriverSalary.PICBy = Session("Username")
                cDriverSalary.PICBranch = Session("BranchId")
                cDriverSalary.PICPosition = Session("PositionId")
                If cDriverSalary.EditDriverSalary(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Process Generate Salary Driver"
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    pnlSuccess.Visible = True
                    lblsuccess.Text = "Succesfully Process Generate Salary Driver " & DriverName
                    btnSearch_Click(sender, e)
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If
        End If
    End Sub
    Protected Sub btnConfirmDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConfirmDelete.Click
        Try
            If EventValue > 0 Then
                cDriverSalary.Pk = EventValue
                cDriverSalary.PICBy = Session("Username")
                cDriverSalary.PICBranch = Session("BranchId")
                cDriverSalary.PICPosition = Session("PositionId")
                If cDriverSalary.RemoveDriverSalary(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Delete"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Deleting " & EventLabel
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        Throw New Exception(strErrorMessage)
                    End If
                    Session("SuccessInfo") = "Succesfully deleted record of " + EventLabel + " from database."
                    Response.Redirect(Page.Request.RawUrl, False)
                Else
                    Throw New Exception(strErrorMessage)
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

End Class