Imports clsTPM
Imports System.IO
Public Class counter_edit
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
                            Response.Redirect("~/access_denied")
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If
            If Not Page.IsPostBack Then
                LoadModule()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                Dim cCounter As New MsCounter
                cCounter.Pk = CInt(idDecrypted)
                If cCounter.RetrieveCounter(strErrorMessage) Then
                    ddlModule.Text = cCounter.Module_
                    txtCounter.Text = cCounter.Counter
                    txtFirst.Text = cCounter.First
                    txtMiddle.Text = cCounter.Middle
                    txtLast.Text = cCounter.Last
                    txtDigit.Text = cCounter.Digit
                    txtExample.Text = cCounter.Example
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
    Private Sub LoadModule()
        Try
            Dim dsModule As New DataTable
            Dim cCounter As New MsCounter
            If cCounter.RetrieveModule(dsModule, strErrorMessage) Then
                ddlModule.DataSource = dsModule
                ddlModule.DataMember = "DefaultView"
                ddlModule.DataValueField = "Module"
                ddlModule.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlModule.Items.Insert(0, li)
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
            If String.IsNullOrEmpty(ddlModule.Text) Then
                strErrorMessage += "Module Must Be Filled In.<br />"
            End If

            If String.IsNullOrEmpty(txtFirst.Text) And String.IsNullOrEmpty(txtMiddle.Text) And String.IsNullOrEmpty(txtLast.Text) Then
                strErrorMessage += "Code Must Be Fill In. <br />"
            End If

            If String.IsNullOrEmpty(txtCounter.Text) Then
                strErrorMessage += "Counter Must Be Fill In. <br/>"
            End If

            If String.IsNullOrEmpty(txtDigit.Text) Then
                strErrorMessage += "Digit Must Be Fill In. <br/>"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                Dim cCounter As New MsCounter
                cCounter.Pk = CInt(idDecrypted)
                cCounter.Module_ = ddlModule.Text
                cCounter.Last = txtLast.Text
                cCounter.First = txtFirst.Text
                cCounter.Middle = txtMiddle.Text
                cCounter.Counter = txtCounter.Text
                cCounter.Digit = txtDigit.Text
                cCounter.Example = Trim(txtExample.Text)
                cCounter.PICBy = Session("Username")
                cCounter.PICBranch = Session("BranchId")
                cCounter.PICPosition = Session("PositionId")

                If cCounter.CheckCounter(strErrorMessage) Then
                    If cCounter.Result = cCounter.Pk Or cCounter.Result = 0 Then
                        If cCounter.EditCounter(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtExample.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " & txtExample.Text & " to database."
                            Response.Redirect("counter_view")
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlModule.Text + " already exist. Please insert different modul name " + ddlModule.Text + "."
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
    Protected Sub txtdigit_TextChanged(sender As Object, e As EventArgs) Handles txtDigit.TextChanged
        If String.IsNullOrEmpty(txtFirst.Text) = False Or String.IsNullOrEmpty(txtMiddle.Text) Or String.IsNullOrEmpty(txtLast.Text) Then
            If String.IsNullOrEmpty(txtDigit.Text) = False And String.IsNullOrEmpty(txtCounter.Text) = False Then
                Dim kode As String
                kode = ""

                If Len(txtCounter.Text) < txtDigit.Text Then
                    For i = 0 To txtDigit.Text - Len(txtCounter.Text) - 1
                        kode = kode + "0"
                    Next
                End If
                txtExample.Text = txtFirst.Text + txtMiddle.Text + txtLast.Text + CStr((Now).ToString("yy")) + kode + CStr(CInt(txtCounter.Text) + 1)
                'txtExample.Text = txtFirst.Text + txtMiddle.Text + txtLast.Text + CStr(Month(Now)) + CStr(Year(Now)) + kode + CStr(CInt(txtCounter.Text) + 1)
            End If
        End If
    End Sub
    Protected Sub txtFirst_TextChanged(sender As Object, e As EventArgs) Handles txtFirst.TextChanged
        If String.IsNullOrEmpty(txtFirst.Text) = False Or String.IsNullOrEmpty(txtMiddle.Text) Or String.IsNullOrEmpty(txtLast.Text) Then
            If String.IsNullOrEmpty(txtDigit.Text) = False And String.IsNullOrEmpty(txtCounter.Text) = False Then
                Dim kode As String
                kode = ""

                If Len(txtCounter.Text) < txtDigit.Text Then
                    For i = 0 To txtDigit.Text - Len(txtCounter.Text) - 1
                        kode = kode + "0"
                    Next
                End If
                txtExample.Text = txtFirst.Text + txtMiddle.Text + txtLast.Text + CStr((Now).ToString("yy")) + kode + CStr(CInt(txtCounter.Text) + 1)
                'txtExample.Text = txtFirst.Text + txtMiddle.Text + txtLast.Text + CStr(Month(Now)) + CStr(Year(Now)) + kode + CStr(CInt(txtCounter.Text) + 1)
            End If
        End If
    End Sub
    Protected Sub txtMiddle_TextChanged(sender As Object, e As EventArgs) Handles txtMiddle.TextChanged
        If String.IsNullOrEmpty(txtFirst.Text) = False Or String.IsNullOrEmpty(txtMiddle.Text) Or String.IsNullOrEmpty(txtLast.Text) Then
            If String.IsNullOrEmpty(txtDigit.Text) = False And String.IsNullOrEmpty(txtCounter.Text) = False Then
                Dim kode As String
                kode = ""

                If Len(txtCounter.Text) < txtDigit.Text Then
                    For i = 0 To txtDigit.Text - Len(txtCounter.Text) - 1
                        kode = kode + "0"
                    Next
                End If
                txtExample.Text = txtFirst.Text + txtMiddle.Text + txtLast.Text + CStr((Now).ToString("yy")) + kode + CStr(CInt(txtCounter.Text) + 1)
                'txtExample.Text = txtFirst.Text + txtMiddle.Text + txtLast.Text + CStr(Month(Now)) + CStr(Year(Now)) + kode + CStr(CInt(txtCounter.Text) + 1)
            End If
        End If
    End Sub
    Protected Sub txtLast_TextChanged(sender As Object, e As EventArgs) Handles txtLast.TextChanged
        If String.IsNullOrEmpty(txtFirst.Text) = False Or String.IsNullOrEmpty(txtMiddle.Text) Or String.IsNullOrEmpty(txtLast.Text) Then
            If String.IsNullOrEmpty(txtDigit.Text) = False And String.IsNullOrEmpty(txtCounter.Text) = False Then
                Dim kode As String
                kode = ""

                If Len(txtCounter.Text) < txtDigit.Text Then
                    For i = 0 To txtDigit.Text - Len(txtCounter.Text) - 1
                        kode = kode + "0"
                    Next
                End If
                txtExample.Text = txtFirst.Text + txtMiddle.Text + txtLast.Text + CStr((Now).ToString("yy")) + kode + CStr(CInt(txtCounter.Text) + 1)
                'txtExample.Text = txtFirst.Text + txtMiddle.Text + txtLast.Text + CStr(Month(Now)) + CStr(Year(Now)) + kode + CStr(CInt(txtCounter.Text) + 1)
            End If
        End If
    End Sub
End Class