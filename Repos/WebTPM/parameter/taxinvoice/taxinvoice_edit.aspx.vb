Imports clsTPM
Imports System.IO
Public Class taxinvoice_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cTaxInvoice As New MsTaxInvoice
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If Not CType(Session("isSysAdmin"), Boolean) Then
                If Not Session("Menu") Is Nothing Then
                    Dim dsData As DataSet = Session("Menu")
                    For Each Row In dsData.Tables(0).Select("Link_Menu = '" & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx'")
                        If Not Row.Item("isAdd_GroupAccess") Then
                            Response.Redirect("~/home/dashboard")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            If Not IsPostBack Then
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTaxInvoice.Pk = CInt(idDecrypted)
                If cTaxInvoice.RetrieveTaxInvoice(strErrorMessage) Then
                    lblTaxInvoiceCode.Text = cTaxInvoice.Code
                    txtTaxInvoiceNo.Text = cTaxInvoice.TaxinvoiceNo
                    txtTaxInvoiceName.Text = cTaxInvoice.Name
                    txtDescription.Text = cTaxInvoice.Description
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
            If String.IsNullOrEmpty(txtTaxInvoiceNo.Text) Then
                strErrorMessage += "Tax Invoice No. Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtTaxInvoiceName.Text) Then
                strErrorMessage += "Tax Invoice Name Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cTaxInvoice.Pk = CInt(idDecrypted)
                cTaxInvoice.Code = Trim(lblTaxInvoiceCode.Text)
                cTaxInvoice.TaxinvoiceNo = Trim(txtTaxInvoiceNo.Text)
                cTaxInvoice.Name = Trim(txtTaxInvoiceName.Text)
                cTaxInvoice.Description = Trim(txtDescription.Text)
                cTaxInvoice.PICBy = Session("Username")
                cTaxInvoice.PICBranch = Session("BranchId")
                cTaxInvoice.PICPosition = Session("PositionId")

                If cTaxInvoice.CheckTaxInvoice(strErrorMessage) Then
                    If cTaxInvoice.Result = cTaxInvoice.Pk Or cTaxInvoice.Result = 0 Then
                        If cTaxInvoice.EditTaxInvoice(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtTaxInvoiceName.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtTaxInvoiceName.Text + " to database."
                            Response.Redirect("taxinvoice_view.aspx")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = txtTaxInvoiceName.Text + " already exist. Please update different name " + txtTaxInvoiceName.Text + "."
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