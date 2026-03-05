Imports clsTPM
Imports System.IO
Public Class ujtrucking_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cUJTrucking As New MsUJTrucking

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
                LoadDestination()
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cUJTrucking.Pk = CInt(idDecrypted)
                If cUJTrucking.RetrieveUJTrucking(strErrorMessage) Then
                    txtUJTruckingCode.Text = cUJTrucking.Code
                    ddlDestination.SelectedValue = cUJTrucking.FkDestination
                    txtRegion.Text = cUJTrucking.Region
                    txtUJ20.Text = String.Format("{0, 0:n2}", cUJTrucking.UJ20)
                    txtUJ40.Text = String.Format("{0, 0:n2}", cUJTrucking.UJ40)
                    txtDescription.Text = cUJTrucking.Description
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
    Private Sub LoadDestination()
        Try
            Dim dsData As New DataSet
            Dim cDestination As New MsDestination
            If cDestination.RetrieveDestination(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlDestination.DataSource = dvData
                ddlDestination.DataValueField = "Pk_Destination"
                ddlDestination.DataTextField = "Name_Destination"
                ddlDestination.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDestination.Items.Insert(0, li)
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
            If String.IsNullOrEmpty(txtUJTruckingCode.Text) Then
                strErrorMessage += "UJ Trucking Code Must Be Filled In.<br />"
            End If
            If ddlDestination.SelectedValue = "0" Then
                strErrorMessage += "Destination From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtRegion.Text) Then
                strErrorMessage += "Region Number Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUJ20.Text) Then
                strErrorMessage += "UJ 20 Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtUJ40.Text) Then
                strErrorMessage += "UJ 40 Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))
                cUJTrucking.Pk = CInt(idDecrypted)
                cUJTrucking.Code = Trim(txtUJTruckingCode.Text)
                cUJTrucking.FkDestination = Trim(ddlDestination.SelectedValue)
                cUJTrucking.Region = Trim(txtRegion.Text)
                cUJTrucking.UJ20 = Trim(txtUJ20.Text)
                cUJTrucking.UJ40 = Trim(txtUJ40.Text)
                cUJTrucking.Description = Trim(txtDescription.Text)

                cUJTrucking.PICBy = Session("Username")
                cUJTrucking.PICBranch = Session("BranchId")
                cUJTrucking.PICPosition = Session("PositionId")
                If cUJTrucking.CheckUJTrucking(strErrorMessage) Then
                    If cUJTrucking.Result = 0 Or cUJTrucking.Result = cUJTrucking.Pk Then
                        If cUJTrucking.EditUJTrucking(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Edit"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Edit " & txtUJTruckingCode.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            Session("SuccessInfo") = "Succesfully update saved " + txtUJTruckingCode.Text + " to database."
                            Response.Redirect("ujtrucking_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + txtUJTruckingCode.Text + " Already Exist. Please insert different UJ Trucking " + txtUJTruckingCode.Text + "."
                        Exit Sub
                    End If
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class