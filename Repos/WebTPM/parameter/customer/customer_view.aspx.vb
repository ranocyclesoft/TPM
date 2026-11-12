Imports clsTPM
Imports System.IO
Public Class customer_view
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim EventLabel As String
    Dim EventValue As Int32
    Private Sub GetData()
        Try
            Dim cMsCustomer As New MsCustomer
            Dim dsData As New DataSet
            If cMsCustomer.RetrieveCustomer(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                If Not Session("ID") Is Nothing Then
                    If Not String.IsNullOrWhiteSpace(Session("ID").ToString()) Then
                        dvData.RowFilter = "Pk_Customer = " + Session("ID").ToString() + ""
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
                        Else
                            If Not Page.IsPostBack Then
                                Dim cAuditTrail As New SysAuditTrail
                                cAuditTrail.PICBy = Session("Username")
                                cAuditTrail.PICDate = Date.Now
                                cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                                cAuditTrail.Description = "Accessing Page " & Path.GetFileName(Request.PhysicalPath)
                                If Not cAuditTrail.CreateAccessTrail(strErrorMessage) Then
                                    Throw New Exception(strErrorMessage)
                                End If

                                If Not Row.Item("isAdd_GroupAccess") Then btnNew.Visible = False
                                'If Not Row.Item("isEdit_GroupAccess") Then gvData.Columns(4).Visible = False
                                'If Not Row.Item("isDelete_GroupAccess") Then gvData.Columns(5).Visible = False
                            End If
                        End If
                    Next
                Else
                    Response.Redirect("~/default")
                End If
            End If

            If Not Page.IsPostBack Then
                pnlSuccess.Visible = False
                pnlWarning.Visible = False
                pnlAlert.Visible = False
                If Not String.IsNullOrEmpty(Session("SuccessInfo")) Then
                    pnlSuccess.Visible = True
                    lblsuccess.Text = Session("SuccessInfo").ToString()

                    Session("SuccessInfo") = ""
                End If
                GetData()
                Session("ID") = ""
            Else
                'handle manual post back from javascript.
                Dim Parameter As String = Request("__EVENTARGUMENT")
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
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub btnConfirmDelete_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnConfirmDelete.Click
        Try
            If EventValue > 0 Then
                Dim cCustomer As New MsCustomer
                cCustomer.Pk = EventValue
                cCustomer.PICBy = Session("Username")
                cCustomer.PICBranch = Session("BranchId")
                cCustomer.PICPosition = Session("PositionId")
                If cCustomer.RemoveCustomer(strErrorMessage) Then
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
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        If e.CommandName = "EditCustomer" Then
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim ID As String = Secure.Encrypt(commandArgs(0))
            Session("ID") = commandArgs(0)
            'navigate to edit page with secure query string.
            Response.Redirect("customer_edit.aspx?id=" + ID)
        ElseIf e.CommandName = "NPWPDoc" Then
            Dim commandArgs As String() = e.CommandArgument.ToString().Split(New Char() {","})
            Dim NPWPDoc = commandArgs(0).ToString()

            'get file
            Dim sFileDir As String = Server.MapPath("~/dist/uploadfile/")
            Dim filePath As String = ResolveUrl(sFileDir + NPWPDoc)
            Dim fileInfo As New FileInfo(filePath)
            If fileInfo.Exists Then
                Response.Clear()
                Response.AddHeader("Content-Disposition", "attachment; filename=" & fileInfo.Name)
                Response.AddHeader("Content-Length", fileInfo.Length.ToString())
                Response.ContentType = "application/octet-stream" ' Use "application/pdf" for PDFs
                Response.WriteFile(fileInfo.FullName)
                Response.End()
            End If
        End If
    End Sub

    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        If (e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem) Then
            'find the edit button And detect the type.
            Dim btn As LinkButton = e.Item.FindControl("btnEdit")
            Dim hdnNPWPDoc As HiddenField = e.Item.FindControl("hdnNPWPDoc")
            Dim lnkViewFileUpload As HyperLink = e.Item.FindControl("lnkViewFileUpload")

            If Not String.IsNullOrEmpty(btn.CommandArgument) Then
                Dim lngID As Int32 = 0
                lngID = CInt(btn.CommandArgument)

                If lngID = 0 Then
                    btn.Visible = False
                End If

                lnkViewFileUpload.NavigateUrl = "~/FileViewer.aspx?FileName=" & hdnNPWPDoc.Value

            End If
        End If
    End Sub
End Class