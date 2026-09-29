Imports clsTPM
Imports System.IO
Public Class companyinfo_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String

    Private Sub Loadbank()
        Try
            Dim dsData As New DataSet
            Dim cMsBank As New MsBank

            If cMsBank.RetrieveBank(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBank.DataSource = dvData
                ddlBank.DataValueField = "Pk_Bank"
                ddlBank.DataTextField = "Name_Bank"
                ddlBank.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBank.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadBranch()
        Try
            Dim dsData As New DataSet
            Dim cBranch As New MsBranch

            If cBranch.RetrieveBranch(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBranch.DataSource = dvData
                ddlBranch.DataValueField = "Pk_Branch"
                ddlBranch.DataTextField = "Name_Branch"
                ddlBranch.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBranch.Items.Insert(0, li)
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
            If Not Page.IsPostBack Then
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

                txtNPWPDate.Attributes.Add("readonly", "readonly")
                Loadbank()
                LoadBranch()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cCompanyInfo As New MsCompanyInfo
                cCompanyInfo.Pk = CInt(idDecrypted)
                If cCompanyInfo.RetrieveCompanyInfoByPk(strErrorMessage) Then
                    txtCompanyCode.Text = cCompanyInfo.Code
                    txtCompanyInfoName.Text = cCompanyInfo.Name
                    txtAddress.Text = cCompanyInfo.Address
                    txtZipCode.Text = cCompanyInfo.CodeZip
                    txtPhone.Text = cCompanyInfo.Phone
                    txtEmail.Text = cCompanyInfo.Email
                    ddlBranch.SelectedValue = cCompanyInfo.FkBranch
                    ddlBank.SelectedValue = cCompanyInfo.FkBank
                    txtAccNo.Text = cCompanyInfo.Accno
                    txtNPWPNo.Text = cCompanyInfo.NPWPNo
                    txtNPWPDate.Text = cCompanyInfo.NPWPDate.ToString("dd MMMM yyyy")
                    txtNPWPSigning.Text = cCompanyInfo.NPWPSigning
                    txtCOACode.Text = cCompanyInfo.COACode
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

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            pnlAlert.Visible = False
            lblAlert.Text = ""
            pnlWarning.Visible = False
            lblWarning.Text = ""

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtCompanyCode.Text) Then
                strErrorMessage += "Company Info Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCompanyInfoName.Text) Then
                strErrorMessage += "Company Info Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAddress.Text) Then
                strErrorMessage += "Address Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtZipCode.Text) Then
                strErrorMessage += "Zip Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPhone.Text) Then
                strErrorMessage += "Phone Must Be Filled In.<br />"
            End If
            If ddlBank.SelectedValue = "0" Then
                strErrorMessage += "No Bank to Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtAccNo.Text) Then
                strErrorMessage += "Account No. Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNPWPNo.Text) Then
                strErrorMessage += "NPWP No. Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtNPWPDate.Text) Then
                strErrorMessage += "NPWP Date Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cCompanyInfo As New MsCompanyInfo
                cCompanyInfo.Pk = CInt(idDecrypted)
                cCompanyInfo.Code = Trim(txtCompanyCode.Text)
                cCompanyInfo.Name = Trim(txtCompanyInfoName.Text)
                cCompanyInfo.Address = Trim(txtAddress.Text)
                cCompanyInfo.CodeZip = Trim(txtZipCode.Text)
                cCompanyInfo.Phone = Trim(txtPhone.Text)
                cCompanyInfo.Email = Trim(txtEmail.Text)
                cCompanyInfo.FkBranch = CInt(IIf(ddlBranch.SelectedValue = "", 0, ddlBranch.SelectedValue))
                cCompanyInfo.FkBank = CInt(IIf(ddlBank.SelectedValue = "", 0, ddlBank.SelectedValue))
                cCompanyInfo.Accno = Trim(txtAccNo.Text)
                cCompanyInfo.NPWPNo = Trim(txtNPWPNo.Text)
                cCompanyInfo.NPWPDate = Trim(txtNPWPDate.Text)
                cCompanyInfo.NPWPSigning = Trim(txtNPWPSigning.Text)
                cCompanyInfo.COACode = Trim(txtCOACode.Text)

                cCompanyInfo.PICBy = Session("Username")
                cCompanyInfo.PICBranch = Session("BranchId")
                cCompanyInfo.PICPosition = Session("PositionId")
                If cCompanyInfo.CheckCompanyInfo(strErrorMessage) Then
                    If cCompanyInfo.Result = cCompanyInfo.Pk Then
                        If cCompanyInfo.EditCompanyInfo(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtCompanyInfoName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtCompanyInfoName.Text + " to database."
                            Response.Redirect("CompanyInfo_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtCompanyInfoName.Text + " already exist. Please insert different Company Info name " + txtCompanyInfoName.Text + "."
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

End Class