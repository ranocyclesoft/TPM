Imports clsTPM
Imports System.IO
Public Class salary_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cSalary As New MsSalary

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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cSalary.Pk = CInt(idDecrypted)
                If cSalary.RetrieveSalary(strErrorMessage) Then
                    lblSalaryCode.Text = cSalary.Code
                    ddlEmployee.SelectedValue = cSalary.FkEmployee
                    txtDateSalary.Text = cSalary.DateSalary.ToString("dd MMMM yyyy")
                    txtBasicSalary.Text = String.Format("{0, 0:n0}", cSalary.BasicSalary)
                    txtMealAllowance.Text = String.Format("{0, 0:n0}", cSalary.MealAllowance)
                    txtInsentiveAllowance.Text = String.Format("{0, 0:n0}", cSalary.InsentiveAllowance)
                    If cSalary.IsWeekly Then
                        chbIsWeekly.Checked = True
                    Else
                        chbIsWeekly.Checked = False
                    End If
                    txtDescription.Text = cSalary.Description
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
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cSalary.Pk = CInt(idDecrypted)
                cSalary.Code = Trim(lblSalaryCode.Text)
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
                    If cSalary.Result = 0 Or cSalary.Result = cSalary.Pk Then
                        If cSalary.EditSalary(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & ddlEmployee.SelectedItem.Text & " and salary date " + txtDateSalary.Text + "."
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + ddlEmployee.SelectedItem.Text + " and salary date " + txtDateSalary.Text + " to database."
                            Response.Redirect("salary_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlEmployee.Text + " already exist. Please insert different Salary Code " + ddlEmployee.Text + "."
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