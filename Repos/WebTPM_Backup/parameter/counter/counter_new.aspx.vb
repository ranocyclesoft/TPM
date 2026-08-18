Imports clsTPM
Imports System.IO
Public Class counter_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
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

                If Not Page.IsPostBack Then
                    LoadModule()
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
                Dim cCounter As New MsCounter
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
                    If cCounter.Result = 0 Then
                        If cCounter.CreateCounter(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath).Split("_")(0) & "_view.aspx"
                            cAuditTrail.Description = "Create New Page " & Path.GetFileName(Request.PhysicalPath).Split("_")(0) & " With Reference Code " & txtExample.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                Throw New Exception(strErrorMessage)
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + txtExample.Text + " to database."
                            Response.Redirect("counter_View")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtExample.Text + " already exist. Please insert different module name."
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
End Class