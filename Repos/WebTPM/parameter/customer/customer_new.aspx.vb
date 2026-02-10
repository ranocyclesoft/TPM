Imports clsTPM
Imports System.IO
Public Class customer_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

    Private Sub LoadBank()
        Try
            Dim dsData As New DataSet
            Dim cBank As New MsBank
            If cBank.RetrieveBank(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlBankInvoice.DataSource = dvData
                ddlBankInvoice.DataValueField = "Pk_Bank"
                ddlBankInvoice.DataTextField = "BankName"
                ddlBankInvoice.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlBankInvoice.Items.Insert(0, li)

                '<------------------------------------->'
                ddlBankDebitNote1.DataSource = dvData
                ddlBankDebitNote1.DataValueField = "Pk_Bank"
                ddlBankDebitNote1.DataTextField = "BankName"
                ddlBankDebitNote1.DataBind()

                Dim li2 As ListItem = New ListItem()
                li2.Text = "Please Select"
                li2.Value = "0"
                ddlBankDebitNote1.Items.Insert(0, li2)

                '<------------------------------------->'
                ddlBankDebitNote2.DataSource = dvData
                ddlBankDebitNote2.DataValueField = "Pk_Bank"
                ddlBankDebitNote2.DataTextField = "BankName"
                ddlBankDebitNote2.DataBind()

                Dim li3 As ListItem = New ListItem()
                li3.Text = "Please Select"
                li3.Value = "0"
                ddlBankDebitNote2.Items.Insert(0, li2)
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
                        For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_View.aspx'")
                            If Not Row.Item("isAdd_GroupAccess") Then
                                Response.Redirect("~/access_denied")
                            Else
                                If Not Page.IsPostBack Then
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
                            End If
                        Next
                    Else
                        Response.Redirect("~/default")
                    End If
                End If
                LoadBank()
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
            If String.IsNullOrEmpty(txtCustomerCode.Text) Then
                strErrorMessage += "Customer Code Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtCustomerName.Text) Then
                strErrorMessage += "Customer Name Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPhone.Text) Then
                strErrorMessage += "Customer Phone Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtPICName.Text) Then
                strErrorMessage += "Customer PIC Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else

                'get file
                Dim sFileDir As String = Server.MapPath("~/dist/uploadfile/")

                'Dim lMaxFileSize As Long = 409600
                Dim sFileName As String = ""

                'check that the file has been selected and it's a valid file
                If (Not FileUpload1.PostedFile Is Nothing) And (FileUpload1.PostedFile.ContentLength > 0) Then
                    sFileName = Path.GetFileName(FileUpload1.PostedFile.FileName)
                    FileUpload1.PostedFile.SaveAs(sFileDir + sFileName)
                End If

                Dim cCustomer As New MsCustomer
                cCustomer.Code = Trim(txtCustomerCode.Text)
                cCustomer.Name = Trim(txtCustomerName.Text)
                cCustomer.Address = Trim(txtAddress.Text)
                cCustomer.Phone = Trim(txtPhone.Text)
                cCustomer.PICName = Trim(txtPICName.Text)
                cCustomer.LetterHead = ddlLetterHead.SelectedValue
                cCustomer.FkBankInvoice = IIf(ddlBankInvoice.SelectedValue = "", 0, ddlBankInvoice.SelectedValue)
                cCustomer.AccCompanyInvoice = Trim(txtAccCompanyInvoice.Text)
                cCustomer.FkBankDebitNote1 = IIf(ddlBankDebitNote1.SelectedValue = "", 0, ddlBankDebitNote1.SelectedValue)
                cCustomer.AccCompanyDebitNote1 = Trim(txtAccCompanyDebitNote1.Text)
                cCustomer.FkBankDebitNote2 = IIf(ddlBankDebitNote2.SelectedValue = "", 0, ddlBankDebitNote2.SelectedValue)
                cCustomer.AccCompanyDebitNote2 = Trim(txtAccCompanyDebitNote2.Text)
                cCustomer.NPWPNo = Trim(txtNPWP.Text)
                If chbPPh.Checked Then
                    cCustomer.PPh = True
                Else
                    cCustomer.PPh = False
                End If
                cCustomer.PICBranch = Session("BranchId")
                cCustomer.PICPosition = Session("PositionId")

                If Not String.IsNullOrWhiteSpace(sFileName) Then
                    cCustomer.NPWPDoc = sFileName
                Else
                    cCustomer.NPWPDoc = ""
                End If

                cCustomer.PICBy = Session("Username")
                If cCustomer.CheckCustomer(strErrorMessage) Then
                    If cCustomer.Result = 0 Then
                        If cCustomer.CreateCustomer(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & txtCustomerName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + txtCustomerName.Text + " to database."
                            Response.Redirect("customer_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtCustomerName.Text + " Already Exist. Please insert different Customer name. " + txtCustomerName.Text + "."
                        Exit Sub
                    End If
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