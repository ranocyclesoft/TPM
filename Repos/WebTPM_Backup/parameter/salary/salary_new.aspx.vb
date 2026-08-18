Imports clsTPM
Imports System.IO
Public Class salary_new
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
                LoadEmployee()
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
            Dim cEmployee As New MsEmployee
            If cEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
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
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            pnlAlert.Visible = False
            lblAlert.Text = ""
            pnlWarning.Visible = False
            lblWarning.Text = ""

            strErrorMessage = ""
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "Employee From Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtDateSalary.Text) Then
                strErrorMessage += "Date Salary To Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtBasicSalary.Text) Then
                strErrorMessage += "Basic Salary Must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtMealAllowance.Text) Then
                strErrorMessage += "Meal Allowance Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else

                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Salary"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

                Dim cSalary As New MsSalary
                cSalary.Code = Trim(strCode)
                cSalary.FkEmployee = Trim(ddlEmployee.SelectedValue)
                cSalary.DateSalary = Trim(txtDateSalary.Text)
                cSalary.BasicSalary = Trim(txtBasicSalary.Text)
                cSalary.MealAllowance = Trim(txtMealAllowance.Text)
                cSalary.InsentiveAllowance = Trim(txtInsentiveAllowance.Text)
                If chbIsWeekly.Checked Then
                    cSalary.IsWeekly = 1
                Else
                    cSalary.IsWeekly = 0
                End If
                cSalary.Description = Trim(txtDescription.Text)
                cSalary.PICBy = Session("Username")
                cSalary.PICBranch = Session("BranchId")
                cSalary.PICPosition = Session("PositionId")
                If cSalary.CheckSalary(strErrorMessage) Then
                    If cSalary.Result = 0 Then
                        If cSalary.CreateSalary(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & ddlEmployee.SelectedItem.Text & " and salary date " + txtDateSalary.Text + "."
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
                            Session("SuccessInfo") = "Succesfully saved " + ddlEmployee.SelectedItem.Text + " and salary date " + txtDateSalary.Text + " to database."
                            Response.Redirect("salary_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Employee Name " + ddlEmployee.SelectedItem.Text + " and salary date " + txtDateSalary.Text + " already exist. Please insert different Employee Name " + ddlEmployee.SelectedItem.Text + " and salary date " + txtDateSalary.Text + "."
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