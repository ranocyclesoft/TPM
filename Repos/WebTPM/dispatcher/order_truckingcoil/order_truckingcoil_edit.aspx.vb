Imports clsTPM
Imports System.IO
Public Class order_truckingcoil_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try

        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDriver()
        Try
            Dim dsData As New DataSet
            Dim cMsDriver As New MsDriver
            If cMsDriver.RetrieveDriver(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlDriver.DataSource = dvData
                ddlDriver.DataValueField = "Pk_Driver"
                ddlDriver.DataTextField = "Name_Driver"
                ddlDriver.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDriver.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadVehicle()
        Try
            Dim dsData As New DataSet
            Dim cMsVehicle As New MsVehicle
            If cMsVehicle.RetrieveVehicle(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlVehicle.DataSource = dvData
                ddlVehicle.DataValueField = "Pk_Vehicle"
                ddlVehicle.DataTextField = "Name_Vehicle"
                ddlVehicle.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDriver.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadCustomer()
        Try
            Dim dsData As New DataSet
            Dim cMsCustomer As New MsCustomer
            If cMsCustomer.RetrieveCustomer(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlCustomerFrom.DataSource = dvData
                ddlCustomerFrom.DataValueField = "Pk_Customer"
                ddlCustomerFrom.DataTextField = "Name_Customer"
                ddlCustomerFrom.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlCustomerFrom.Items.Insert(0, li)


                ddlCustomerTo.DataSource = dvData
                ddlCustomerTo.DataValueField = "Pk_Customer"
                ddlCustomerTo.DataTextField = "Name_Customer"
                ddlCustomerTo.DataBind()

                Dim lii As ListItem = New ListItem()
                lii.Text = "Please Select"
                lii.Value = "0"
                ddlCustomerTo.Items.Insert(0, li)

                ddlCustomer.DataSource = dvData
                ddlCustomer.DataValueField = "Pk_Customer"
                ddlCustomer.DataTextField = "Name_Customer"
                ddlCustomer.DataBind()

                Dim liii As ListItem = New ListItem()
                liii.Text = "Please Select"
                liii.Value = "0"
                ddlCustomer.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDepo()
        Try
            Dim dsData As New DataSet
            Dim cMsDepo As New MsDepo
            If cMsDepo.RetrieveDepo(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlDepo.DataSource = dvData
                ddlDepo.DataValueField = "Pk_Depo"
                ddlDepo.DataTextField = "Name_Depo"
                ddlDepo.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDepo.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadOrderEMKL()
        Try
            Dim dsData As New DataSet
            Dim cTrOrderEMKL As New TrOrderEMKL
            If cTrOrderEMKL.RetrieveOrderEMKL(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView

                ddlImportOrderNo.DataSource = dvData
                ddlImportOrderNo.DataValueField = "Pk_OrderEMKL"
                ddlImportOrderNo.DataTextField = "Code_OrderEMKL"
                ddlImportOrderNo.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDepo.Items.Insert(0, li)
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

    End Sub
End Class