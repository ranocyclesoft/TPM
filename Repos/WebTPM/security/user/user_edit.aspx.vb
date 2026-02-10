Imports clsTPM
Imports System.IO
Public Class user_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not Page.IsPostBack Then
                If Not CType(Session("isSysAdmin"), Boolean) Then
                    If Not Session("Menu") Is Nothing Then
                        Dim dsData As DataSet = Session("Menu")
                        For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                            If Not Row.Item("isAdd_GroupAccess") Then
                                Response.Redirect("~/home/dashboard")
                            Else
                                LoadUserGroup()
                                LoadEmployee()
                                txtUsername.Attributes.Add("readonly", "readonly")
                                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                                Dim cUser As New SysUser
                                cUser.Pk = CInt(idDecrypted)
                                If cUser.RetrieveUser(strErrorMessage) Then
                                    txtUsername.Text = cUser.Username
                                    txtEmail.Text = cUser.Email
                                    ddlUserGroup.SelectedValue = cUser.FkUserGroup
                                    ddlEmployee.SelectedValue = cUser.FkEmployee
                                    txtFullName.Text = cUser.FullName
                                    If cUser.isSysAdmin Then
                                        chbIsAdmin.Checked = True
                                    Else
                                        chbIsAdmin.Checked = False
                                    End If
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
                        Next
                    Else
                        Response.Redirect("~/default")
                    End If
                End If

            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadUserGroup()
        Try
            Dim dsData As New DataSet
            Dim cUserGroup As New SysUserGroup
            cUserGroup.SearchTerm = " AND isActive = 1"
            cUserGroup.OrderTerm = "Name_UserGroup ASC"
            If cUserGroup.RetrieveUserGroup(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlUserGroup.DataSource = dvData
                ddlUserGroup.DataValueField = "Pk_UserGroup"
                ddlUserGroup.DataTextField = "Name_UserGroup"
                ddlUserGroup.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlUserGroup.Items.Insert(0, li)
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
            If String.IsNullOrEmpty(txtUsername.Text) Then
                strErrorMessage += "Username Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtFullName.Text) Then
                strErrorMessage += "Full Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPassword.Text) Then
                strErrorMessage += "Password Must Be Filled In.<br />"
            Else
                If txtPassword.Text.Length < ViewState("MinimumLength") Then
                    strErrorMessage += "Minimum Password Length Is " & ViewState("MinimumLength") & ".<br />"
                End If
            End If
            If String.IsNullOrEmpty(txtReEnterPassword.Text) Then
                strErrorMessage += "Re-Enter Password Must Be Filled In.<br />"
            End If
            If Not (String.IsNullOrEmpty(txtPassword.Text) And String.IsNullOrEmpty(txtReEnterPassword.Text)) Then
                If String.Compare(txtPassword.Text, txtReEnterPassword.Text) = 1 Then
                    strErrorMessage += "Password Not Matched.<br />"
                End If
            End If
            If String.IsNullOrEmpty(txtEmail.Text) Then
                strErrorMessage += "Email Must Be Filled In.<br />"
            Else
                If Not EmailAddressCheck(txtEmail.Text) Then
                    strErrorMessage += "Please Filled With Email Format.<br />"
                End If
            End If
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "Employee Must Be Filled In.<br />"
            End If
            If ddlUserGroup.SelectedValue = "0" Then
                strErrorMessage += "User Group Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cUser As New SysUser
                cUser.Pk = CInt(idDecrypted)
                cUser.Username = txtUsername.Text
                cUser.FullName = txtFullName.Text
                cUser.Email = txtEmail.Text
                cUser.FkEmployee = CInt(ddlEmployee.SelectedValue)
                cUser.FkUserGroup = CInt(ddlUserGroup.SelectedValue)
                If chbIsAdmin.Checked Then
                    cUser.isSysAdmin = True
                Else
                    cUser.isSysAdmin = False
                End If
                cUser.PICBy = Session("Username")
                cUser.PICDate = Date.Now
                cUser.PICBranch = Session("BranchId")
                cUser.PICPosition = Session("PositionId")
                If cUser.CheckUser(strErrorMessage) Then
                    If cUser.Result = cUser.Pk Or cUser.Result = 0 Then
                        If cUser.EditUser(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtUsername.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtFullName.Text + " to database."
                            Response.Redirect("user_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "Username Already Exist. Please Insert Different Username."
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If

        Catch ex As Exception
            pnlWarning.Visible = True
            lblWarning.Text = ex.Message
        End Try
    End Sub
    Function EmailAddressCheck(ByVal emailAddress As String) As Boolean

        Dim pattern As String = "^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$"
        Dim emailAddressMatch As Match = Regex.Match(emailAddress, pattern)
        If emailAddressMatch.Success Then
            EmailAddressCheck = True
        Else
            EmailAddressCheck = False
        End If
    End Function

End Class