Imports clsTPM
Imports System.IO
Public Class loadingunloading_new
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String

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
                LoadTruckingPrice()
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

        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadTruckingPrice()
        Try
            Dim dsData As New DataSet
            Dim cLoadingUnLoading As New MsTruckingPrice
            If cLoadingUnLoading.RetrieveTruckingPrice(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlTruckingPrice.DataSource = dvData
                ddlTruckingPrice.DataValueField = "Pk_TruckingPrice"
                ddlTruckingPrice.DataTextField = "TruckingPrice"
                ddlTruckingPrice.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlTruckingPrice.Items.Insert(0, li)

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
            If ddlTruckingPrice.SelectedValue = "0" Then
                strErrorMessage += "Trucking Price From Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtBudgetPrice.Text) Then
                strErrorMessage += "Budget Price Must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            Else
                Dim strCode As String

                Dim cCounter As New MsCounter
                cCounter.Module_ = "Loading Unloading"

                If cCounter.RunningNumber(strErrorMessage) Then
                    strCode = cCounter.AutoNumber
                Else
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If

                Dim cLoadingUnLoading As New MsLoadingUnLoading
                cLoadingUnLoading.Code = Trim(strCode)
                cLoadingUnLoading.FkTruckingPrice = Trim(ddlTruckingPrice.SelectedValue)
                cLoadingUnLoading.BudgetPrice = Trim(txtBudgetPrice.Text)
                cLoadingUnLoading.Description = Trim(txtDescription.Text)
                cLoadingUnLoading.PICBy = Session("Username")
                cLoadingUnLoading.PICBranch = Session("BranchId")
                cLoadingUnLoading.PICPosition = Session("PositionId")
                If cLoadingUnLoading.CheckLoadingUnLoading(strErrorMessage) Then
                    If cLoadingUnLoading.Result = 0 Then
                        If cLoadingUnLoading.CreateLoadingUnLoading(strErrorMessage) Then
                            Dim cAuditTrail As New SysAuditTrail
                            cAuditTrail.Type = "Create New"
                            cAuditTrail.PICBy = Session("Username")
                            cAuditTrail.PICDate = Date.Now
                            cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                            cAuditTrail.Description = "Create New " & ddlTruckingPrice.SelectedItem.Text
                            If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                            'set counter 
                            If cCounter.SetCounter(strErrorMessage) Then
                            Else
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                            End If
                            'set counter 
                            If cCounter.SetCounter(strErrorMessage) Then
                            Else
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                            End If
                            Session("SuccessInfo") = "Succesfully saved " + ddlTruckingPrice.SelectedItem.Text + " to database."
                            Response.Redirect("loadingunloading_view")
                        Else
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = "" + ddlTruckingPrice.SelectedItem.Text + " already exist. Please insert different Loading un Loading " + ddlTruckingPrice.SelectedItem.Text + "."
                        Exit Sub
                    End If
                End If
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub ddlTruckingPrice_OnSelectedIndexChanged(sender As Object, e As EventArgs)
        Try
            Dim cTruckingPrice As New MsTruckingPrice
            cTruckingPrice.Pk = CInt(ddlTruckingPrice.SelectedValue)
            If cTruckingPrice.RetrieveTruckingPrice(strErrorMessage) Then
                lblCustomerTo.Text = cTruckingPrice.CustomerToName
                lblExim.Text = cTruckingPrice.Exim
                lblSize.Text = cTruckingPrice.Size
                lblPrice.Text = String.Format("{0, 0:n0}", cTruckingPrice.Price)

                ' Construct the jQuery/JavaScript snippet with the injected value
                Dim jsScript As String = String.Format("$(document).ready(function() {{ truckingPrice('{0}','{1}','{2}','{3}'); }});", cTruckingPrice.CustomerToName, cTruckingPrice.Exim, cTruckingPrice.Size, cTruckingPrice.Price)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", jsScript, True)
            End If
            UpdatePanel1.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class