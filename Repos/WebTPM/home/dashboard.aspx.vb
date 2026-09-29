Imports clsTPM
Imports System.IO
Public Class dashboard
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim cDashboard As New TrDashboard

    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        Try
            If cDashboard.EMKLOrderRetrieve(strErrorMessage) Then
                lblEMKLOrders.Text = cDashboard.EMKLOrder
            End If
            If cDashboard.OrderTruckingRetrieve(strErrorMessage) Then
                lblTruckingOrder.Text = cDashboard.OrderTrucking
            End If
            If cDashboard.FinishingOrderTruckingRetrieve(strErrorMessage) Then
                lblFinishingOrder.Text = cDashboard.FinishingOrderTrucking
            End If
            If cDashboard.DispatcherLetterRetrieve(strErrorMessage) Then
                lblDispatcherLetter.Text = cDashboard.DispatcherLetter
            End If
        Catch ex As Exception
        End Try
    End Sub

End Class