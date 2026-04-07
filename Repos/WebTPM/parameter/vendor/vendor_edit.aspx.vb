Imports clsTPM
Imports System.IO
Public Class vendor_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/home/dashboard")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            If Not IsPostBack Then
                Loadbank()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cVendor As New MsVendor
                cVendor.Pk = CInt(idDecrypted)
                If cVendor.RetrieveVendor(strErrorMessage) Then
                    lblVendorCode.Text = cVendor.Code
                    txtVendorName.Text = cVendor.Name
                    ddlVendorType.SelectedValue = cVendor.Type
                    ddlBank.SelectedValue = cVendor.FkBank
                    txtAccName.Text = cVendor.BankAccountName
                    txtAccNo.Text = cVendor.BankAccountNo
                    txtPhone.Text = cVendor.Phone
                    txtAddress.Text = cVendor.Address
                    txtDescription.Text = cVendor.Description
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
    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            pnlAlert.Visible = False
            lblAlert.Text = ""
            pnlWarning.Visible = False
            lblWarning.Text = ""

            strErrorMessage = ""
            If String.IsNullOrEmpty(txtVendorName.Text) Then
                strErrorMessage += "Vendor Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(ddlVendorType.SelectedValue) Then
                strErrorMessage += "Vendor Type Must Be Filled In.<br />"
            End If
            If ddlBank.SelectedValue = "0" Then
                strErrorMessage += "Bank Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAccName.Text) Then
                strErrorMessage += "Account Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtAddress.Text) Then
                strErrorMessage += "Address Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cVendor As New MsVendor
                cVendor.Pk = CInt(idDecrypted)
                cVendor.Code = Trim(lblVendorCode.Text)
                cVendor.Name = Trim(txtVendorName.Text)
                cVendor.Type = Trim(ddlVendorType.SelectedValue)
                cVendor.FkBank = Trim(ddlBank.SelectedValue)
                cVendor.BankAccountName = Trim(txtAccName.Text)
                cVendor.BankAccountNo = Trim(txtAccNo.Text)
                cVendor.Description = Trim(txtDescription.Text)
                cVendor.Address = Trim(txtPhone.Text)
                cVendor.Phone = Trim(txtPhone.Text)

                cVendor.PICBy = Session("Username")
                cVendor.PICBranch = Session("BranchId")
                cVendor.PICPosition = Session("PositionId")
                If cVendor.CheckVendor(strErrorMessage) Then
                    If cVendor.Result = cVendor.Pk Or cVendor.Result = 0 Then
                        If cVendor.EditVendor(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtVendorName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtVendorName.Text + " to database."
                            Response.Redirect("vendor_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtVendorName.Text + " already exist. Please update different name " + txtVendorName.Text + "."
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