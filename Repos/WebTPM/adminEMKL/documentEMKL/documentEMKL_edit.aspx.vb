Imports clsTPM
Imports System.IO
Public Class documentEMKL_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Private ttlTrucking_Price As Decimal = 0D
    Private ttlTruckingEMKL_Price As Decimal = 0D
    Private ttlCustomEMKL_Price As Decimal = 0D
    Private ttlBehandleEMKL_Price As Decimal = 0D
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
            pnlWarning.Visible = False
            pnlAlert.Visible = False
            If Not String.IsNullOrEmpty(Session("WarningInfo")) Then
                pnlWarning.Visible = True
                lblWarning.Text = Session("WarningInfo").ToString()

                Session("WarningInfo") = ""
            End If
            If Not String.IsNullOrEmpty(Session("AlertInfo")) Then
                pnlAlert.Visible = True
                lblAlert.Text = Session("AlertInfo").ToString()

                Session("AlertInfo") = ""
            End If
            If Not Page.IsPostBack Then
                LoadEmployee()
                Dim cMsDestination As New MsDestination
                Dim cMsCustomer As New MsCustomer
                Dim cMsShip As New MsShip
                Dim cEmployee As New MsEmployee
                Dim cMsItem As New MsItem

                Dim cTrAdminEMKL As New TrAdminEMKL
                Dim cTrOrderEMKL As New TrOrderEMKL
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cTrOrderEMKL.Pk = CInt(idDecrypted)
                If cTrOrderEMKL.RetrieveOrderEMKL(strErrorMessage) Then
                    lblOrderCode.Text = cTrOrderEMKL.Code
                    lblOrderDate.Text = cTrOrderEMKL.DateOrderDocument.ToString("dd MMMM yyyy")

                    cMsDestination.Pk = cTrOrderEMKL.FkCustomerFrom
                    If cMsDestination.RetrieveDestination(strErrorMessage) Then
                        lblCustomerFrom.Text = cMsDestination.Name
                    End If

                    lblNameCustomerPartners.Text = cTrOrderEMKL.NameCustomerPartners

                    cMsShip.Pk = cTrOrderEMKL.FkShip
                    If cMsShip.RetrieveShip(strErrorMessage) Then
                        lblShip.Text = cMsShip.Name
                    End If
                    cMsDestination.Pk = cTrOrderEMKL.FkCustomerTo
                    If cMsDestination.RetrieveDestination(strErrorMessage) Then
                        lblCustomerTo.Text = cMsDestination.Name
                    End If

                    lblTrack.Text = cTrOrderEMKL.Track
                    lblReceivedDocumentDate.Text = cTrOrderEMKL.DateReceivedDocument.ToString("dd MMMM yyyy")
                    lblETAShip.Text = cTrOrderEMKL.ETAShip.ToString("dd MMMM yyyy")
                    lblDateMessagerReport.Text = cTrOrderEMKL.DateMessangerReport.ToString("dd MMMM yyyy")

                    cEmployee.Pk = cTrOrderEMKL.FkEmployee
                    If cEmployee.RetrieveEmployeePK(strErrorMessage) Then
                        lblEmployee.Text = cEmployee.NameEmployee
                    End If

                    lblContainerType.Text = cTrOrderEMKL.TypeContainer
                    lblAJUNo.Text = cTrOrderEMKL.AJUNo
                    cMsItem.Pk = cTrOrderEMKL.FkItemGoods
                    If cMsItem.RetrieveItem(strErrorMessage) Then
                        lblItem.Text = cMsItem.Name
                    End If

                    lblBLNo.Text = cTrOrderEMKL.BLNo
                    lblInvoiceNo.Text = cTrOrderEMKL.InvoiceNo
                    lblDescription.Text = cTrOrderEMKL.Description

                    Dim dsDataDetail As New DataSet
                    If cTrOrderEMKL.RetrieveOrderDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtContainer As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtContainer
                        If dtContainer.Rows.Count > 0 Then
                            rptData.DataSource = dtContainer
                            rptData.DataBind()
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                    End If
                End If

                cTrAdminEMKL.Pk = CInt(idDecrypted)
                If cTrAdminEMKL.RetrieveDocumentEMKL(strErrorMessage) Then

                    txtInvoiceNo.Text = cTrAdminEMKL.TaxInoviceNo
                    If Not String.IsNullOrWhiteSpace(cTrAdminEMKL.DateOutFinish) Then
                        txtDateOutCompleted.Text = cTrAdminEMKL.DateOutFinish.ToString("dd MMMM yyyy")
                    End If
                    If Not String.IsNullOrWhiteSpace(cTrAdminEMKL.DateReceived) Then
                        txtDateReceivedDoc.Text = cTrAdminEMKL.DateReceived.ToString("dd MMMM yyyy")
                    End If
                    If Not String.IsNullOrWhiteSpace(cTrAdminEMKL.DateDOReport) Then
                        txtDateReportDO.Text = cTrAdminEMKL.DateDOReport.ToString("dd MMMM yyyy")
                    End If
                    txtLocation.Text = cTrAdminEMKL.DropLocation
                    ddlStaffBeaCukai.SelectedValue = cTrAdminEMKL.FkEmployeeStaffBeaCukai
                    Session("FileName1") = IIf(cTrAdminEMKL.UploadEIR Is Nothing, "", cTrAdminEMKL.UploadEIR)
                    chbIsDASI.Checked = cTrAdminEMKL.isDASI
                    chbIsTaxInvoice.Checked = cTrAdminEMKL.isTaxInvoice
                    chbIsDebitNote.Checked = cTrAdminEMKL.isDebitNotes
                    chbisSP2.Checked = cTrAdminEMKL.isSP2
                    chbIsReceipt.Checked = cTrAdminEMKL.isReceipt

                    ' Setting NavigateUrl 
                    If Not String.IsNullOrWhiteSpace(cTrAdminEMKL.UploadEIR) Then
                        lnkViewFileEIR.Visible = True
                        Me.lnkViewFileEIR.NavigateUrl = "~/FileViewer.aspx?FileName=" & cTrAdminEMKL.UploadEIR
                    End If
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
    Private Sub LoadEmployee()
        Try
            Dim dsData As New DataSet
            Dim cEmployee As New MsEmployee
            If cEmployee.RetrieveEmployee(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ' Apply the filter
                dvData.RowFilter = "Name_Position = 'Messenger Dokumen'"

                ddlStaffBeaCukai.DataSource = dvData
                ddlStaffBeaCukai.DataValueField = "Pk_Employee"
                ddlStaffBeaCukai.DataTextField = "Name_Employee"
                ddlStaffBeaCukai.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlStaffBeaCukai.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub

    Private Function GetValueTable(ByVal dt As DataTable, ByRef strErrorMessage As String) As Boolean
        Try
            Dim row As DataRow
            Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
            idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName1.Checked Then
                row(1) = lblName1.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP1.Text
            row(5) = txtHPIUSD1.Text
            row(6) = txtInvoiceRP1.Text
            row(7) = txtInvoiceUSD1.Text
            row(8) = lblIncomeRP1.Text
            row(9) = lblIncomeUSD1.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName2.Checked Then
                row(1) = lblName2.Text
            Else
                row(1) = ""
            End If
            row(2) = txtDescription2.Text
            row(3) = ""
            row(4) = txtHPIRP2.Text
            row(5) = txtHPIUSD2.Text
            row(6) = txtInvoiceRP2.Text
            row(7) = txtInvoiceUSD2.Text
            row(8) = lblIncomeRP2.Text
            row(9) = lblIncomeUSD2.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName3.Checked Then
                row(1) = lblName3.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP3.Text
            row(5) = txtHPIUSD3.Text
            row(6) = txtInvoiceRP3.Text
            row(7) = txtInvoiceUSD3.Text
            row(8) = lblIncomeRP3.Text
            row(9) = lblIncomeUSD3.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName4.Checked Then
                row(1) = lblName4.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(4) = ""
            row(4) = txtHPIRP4.Text
            row(5) = txtHPIUSD4.Text
            row(6) = txtInvoiceRP4.Text
            row(7) = txtInvoiceUSD4.Text
            row(8) = lblIncomeRP4.Text
            row(9) = lblIncomeUSD4.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName5.Checked Then
                row(1) = lblName5.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP5.Text
            row(5) = txtHPIUSD5.Text
            row(6) = txtInvoiceRP5.Text
            row(7) = txtInvoiceUSD5.Text
            row(8) = lblIncomeRP5.Text
            row(9) = lblIncomeUSD5.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName6.Checked Then
                row(1) = lblName6.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP6.Text
            row(5) = txtHPIUSD6.Text
            row(6) = txtInvoiceRP6.Text
            row(7) = txtInvoiceUSD6.Text
            row(8) = lblIncomeRP6.Text
            row(9) = lblIncomeUSD6.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName7.Checked Then
                row(1) = lblName7.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP7.Text
            row(5) = txtHPIUSD7.Text
            row(6) = txtInvoiceRP7.Text
            row(7) = txtInvoiceUSD7.Text
            row(8) = lblIncomeRP7.Text
            row(9) = lblIncomeUSD7.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName8.Checked Then
                row(1) = lblName8.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP8.Text
            row(5) = txtHPIUSD8.Text
            row(6) = txtInvoiceRP8.Text
            row(7) = txtInvoiceUSD8.Text
            row(8) = lblIncomeRP8.Text
            row(9) = lblIncomeUSD8.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName9.Checked Then
                row(1) = lblName9.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP9.Text
            row(5) = txtHPIUSD9.Text
            row(6) = txtInvoiceRP9.Text
            row(7) = txtInvoiceUSD9.Text
            row(8) = lblIncomeRP9.Text
            row(9) = lblIncomeUSD9.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName10.Checked Then
                row(1) = lblName10.Text
            Else
                row(1) = ""
            End If
            row(2) = txtDescription10.Text
            row(3) = ""
            row(4) = txtHPIRP10.Text
            row(5) = txtHPIUSD10.Text
            row(6) = txtInvoiceRP10.Text
            row(7) = txtInvoiceUSD10.Text
            row(8) = lblIncomeRP10.Text
            row(9) = lblIncomeUSD10.Text
            dt.Rows.Add(row)


            row = dt.NewRow
            row(0) = idDecrypted
            If chbName11.Checked Then
                row(1) = lblName11.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP11.Text
            row(5) = txtHPIUSD11.Text
            row(6) = txtInvoiceRP11.Text
            row(7) = txtInvoiceUSD11.Text
            row(8) = lblIncomeRP11.Text
            row(9) = lblIncomeUSD11.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName12.Checked Then
                row(1) = lblName12.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP12.Text
            row(5) = txtHPIUSD12.Text
            row(6) = txtInvoiceRP12.Text
            row(7) = txtInvoiceUSD12.Text
            row(8) = lblIncomeRP12.Text
            row(9) = lblIncomeUSD12.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName13.Checked Then
                row(1) = lblName13.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP13.Text
            row(5) = txtHPIUSD13.Text
            row(6) = txtInvoiceRP13.Text
            row(7) = txtInvoiceUSD13.Text
            row(8) = lblIncomeRP13.Text
            row(9) = lblIncomeUSD13.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName14.Checked Then
                row(1) = lblName14.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP14.Text
            row(5) = txtHPIUSD14.Text
            row(6) = txtInvoiceRP14.Text
            row(7) = txtInvoiceUSD14.Text
            row(8) = lblIncomeRP14.Text
            row(9) = lblIncomeUSD14.Text
            dt.Rows.Add(row)


            row = dt.NewRow
            row(0) = idDecrypted
            If chbName15.Checked Then
                row(1) = lblName15.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP15.Text
            row(5) = txtHPIUSD15.Text
            row(6) = txtInvoiceRP15.Text
            row(7) = txtInvoiceUSD15.Text
            row(8) = lblIncomeRP15.Text
            row(9) = lblIncomeUSD15.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName16.Checked Then
                row(1) = lblName16.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP16.Text
            row(5) = txtHPIUSD16.Text
            row(6) = txtInvoiceRP16.Text
            row(7) = txtInvoiceUSD16.Text
            row(8) = lblIncomeRP16.Text
            row(9) = lblIncomeUSD16.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName17.Checked Then
                row(1) = lblName17.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP17.Text
            row(5) = txtHPIUSD17.Text
            row(6) = txtInvoiceRP17.Text
            row(7) = txtInvoiceUSD17.Text
            row(8) = lblIncomeRP17.Text
            row(9) = lblIncomeUSD17.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName18.Checked Then
                row(1) = lblName18.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP18.Text
            row(5) = txtHPIUSD18.Text
            row(6) = txtInvoiceRP18.Text
            row(7) = txtInvoiceUSD18.Text
            row(8) = lblIncomeRP18.Text
            row(9) = lblIncomeUSD18.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName19.Checked Then
                row(1) = lblName19.Text
            Else
                row(1) = ""
            End If
            row(2) = txtDescription19.Text
            row(3) = ""
            row(4) = txtHPIRP19.Text
            row(5) = txtHPIUSD19.Text
            row(6) = txtInvoiceRP19.Text
            row(7) = txtInvoiceUSD19.Text
            row(8) = lblIncomeRP19.Text
            row(9) = lblIncomeUSD19.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName20.Checked Then
                row(1) = lblName20.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP20.Text
            row(5) = txtHPIUSD20.Text
            row(6) = txtInvoiceRP20.Text
            row(7) = txtInvoiceUSD20.Text
            row(8) = lblIncomeRP20.Text
            row(9) = lblIncomeUSD20.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName21.Checked Then
                row(1) = lblName21.Text
            Else
                row(1) = ""
            End If
            row(2) = txtDescription21.Text
            row(3) = ""
            row(4) = txtHPIRP21.Text
            row(5) = txtHPIUSD21.Text
            row(6) = txtInvoiceRP21.Text
            row(7) = txtInvoiceUSD21.Text
            row(8) = lblIncomeRP21.Text
            row(9) = lblIncomeUSD21.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName22.Checked Then
                row(1) = lblName22.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP22.Text
            row(5) = txtHPIUSD22.Text
            row(6) = txtInvoiceRP22.Text
            row(7) = txtInvoiceUSD22.Text
            row(8) = lblIncomeRP22.Text
            row(9) = lblIncomeUSD22.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName23.Checked Then
                row(1) = lblName23.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP23.Text
            row(5) = txtHPIUSD23.Text
            row(6) = txtInvoiceRP23.Text
            row(7) = txtInvoiceUSD23.Text
            row(8) = lblIncomeRP23.Text
            row(9) = lblIncomeUSD23.Text
            dt.Rows.Add(row)


            row = dt.NewRow
            row(0) = idDecrypted
            If chbName24.Checked Then
                row(1) = lblName24.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ""
            row(4) = txtHPIRP24.Text
            row(5) = txtHPIUSD24.Text
            row(6) = txtInvoiceRP24.Text
            row(7) = txtInvoiceUSD24.Text
            row(8) = lblIncomeRP24.Text
            row(9) = lblIncomeUSD24.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName25.Checked Then
                row(1) = txtName25.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType25.SelectedValue
            row(4) = txtHPIRP25.Text
            row(5) = txtHPIUSD25.Text
            row(6) = txtInvoiceRP25.Text
            row(7) = txtInvoiceUSD25.Text
            row(8) = lblIncomeRP25.Text
            row(9) = lblIncomeUSD25.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName26.Checked Then
                row(1) = txtName26.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType26.SelectedValue
            row(4) = txtHPIRP26.Text
            row(5) = txtHPIUSD26.Text
            row(6) = txtInvoiceRP26.Text
            row(7) = txtInvoiceUSD26.Text
            row(8) = lblIncomeRP26.Text
            row(9) = lblIncomeUSD26.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName27.Checked Then
                row(1) = txtName27.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType27.SelectedValue
            row(4) = txtHPIRP27.Text
            row(5) = txtHPIUSD27.Text
            row(6) = txtInvoiceRP27.Text
            row(7) = txtInvoiceUSD27.Text
            row(8) = lblIncomeRP27.Text
            row(9) = lblIncomeUSD27.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName28.Checked Then
                row(1) = txtName28.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType28.SelectedValue
            row(4) = txtHPIRP28.Text
            row(5) = txtHPIUSD28.Text
            row(6) = txtInvoiceRP28.Text
            row(7) = txtInvoiceUSD28.Text
            row(8) = lblIncomeRP28.Text
            row(9) = lblIncomeUSD28.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName29.Checked Then
                row(1) = txtName29.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType29.SelectedValue
            row(4) = txtHPIRP29.Text
            row(5) = txtHPIUSD29.Text
            row(6) = txtInvoiceRP29.Text
            row(7) = txtInvoiceUSD29.Text
            row(8) = lblIncomeRP29.Text
            row(9) = lblIncomeUSD29.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName30.Checked Then
                row(1) = txtName30.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType30.SelectedValue
            row(4) = txtHPIRP30.Text
            row(5) = txtHPIUSD30.Text
            row(6) = txtInvoiceRP30.Text
            row(7) = txtInvoiceUSD30.Text
            row(8) = lblIncomeRP30.Text
            row(9) = lblIncomeUSD30.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName31.Checked Then
                row(1) = txtName31.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType31.SelectedValue
            row(4) = txtHPIRP31.Text
            row(5) = txtHPIUSD31.Text
            row(6) = txtInvoiceRP31.Text
            row(7) = txtInvoiceUSD31.Text
            row(8) = lblIncomeRP31.Text
            row(9) = lblIncomeUSD31.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName32.Checked Then
                row(1) = txtName32.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType32.SelectedValue
            row(4) = txtHPIRP32.Text
            row(5) = txtHPIUSD32.Text
            row(6) = txtInvoiceRP32.Text
            row(7) = txtInvoiceUSD32.Text
            row(8) = lblIncomeRP32.Text
            row(9) = lblIncomeUSD32.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName33.Checked Then
                row(1) = txtName33.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType33.SelectedValue
            row(4) = txtHPIRP33.Text
            row(5) = txtHPIUSD33.Text
            row(6) = txtInvoiceRP33.Text
            row(7) = txtInvoiceUSD33.Text
            row(8) = lblIncomeRP33.Text
            row(9) = lblIncomeUSD33.Text
            dt.Rows.Add(row)

            row = dt.NewRow
            row(0) = idDecrypted
            If chbName34.Checked Then
                row(1) = txtName34.Text
            Else
                row(1) = ""
            End If
            row(2) = ""
            row(3) = ddlBillType34.SelectedValue
            row(4) = txtHPIRP34.Text
            row(5) = txtHPIUSD34.Text
            row(6) = txtInvoiceRP34.Text
            row(7) = txtInvoiceUSD34.Text
            row(8) = lblIncomeRP34.Text
            row(9) = lblIncomeUSD34.Text
            dt.Rows.Add(row)
            Return True
        Catch ex As Exception
            strErrorMessage = "Error in GetValueTable :" + ex.Message
            Return False
        End Try
    End Function

    Protected Sub btnSave_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSave.Click
        Try
            strErrorMessage = ""
            Dim sFileUploadEIR As String = ""

            If String.IsNullOrEmpty(txtInvoiceNo.Text) Then
                strErrorMessage += "Faktur Pajak No. Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateOutCompleted.Text) Then
                strErrorMessage += "Date Completed Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateReceivedDoc.Text) Then
                strErrorMessage += "Date Received Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateReportDO.Text) Then
                strErrorMessage += "Date Report DO Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtLocation.Text) Then
                strErrorMessage += "Location Must Be Filled In.<br />"
            End If
            If ddlStaffBeaCukai.SelectedValue = "0" Then
                strErrorMessage += "No Staff Beacukai Staff Selected.<br />"
            End If

            Dim dtDetail As New DataTable
            dtDetail.Columns.Add("FkOrderEMKL")
            dtDetail.Columns.Add("FeeName")
            dtDetail.Columns.Add("Description")
            dtDetail.Columns.Add("BillType")
            dtDetail.Columns.Add("HPIIDRPrice")
            dtDetail.Columns.Add("HPIUSDPrice")
            dtDetail.Columns.Add("InvoiceIDRPrice")
            dtDetail.Columns.Add("InvoiceUSDPrice")
            dtDetail.Columns.Add("IncomeIDRPrice")
            dtDetail.Columns.Add("IncomeUSDPrice")

            If GetValueTable(dtDetail, strErrorMessage) Then
            Else
                strErrorMessage += "Error in GetValueTable.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else

                'get file
                Dim sFileDir As String = Server.MapPath(Request.ApplicationPath + "/dist/uploadfile/")

                'Check if the physical directory exists; if not, create it
                If Not Directory.Exists(sFileDir) Then
                    Directory.CreateDirectory(sFileDir)
                End If
                Dim allowdFile As String() = {".PDF"}

                'Here we are allowing only excel file so verifying selected file pdf or not
                Dim FileExt As String
                Dim isValidFile As Boolean = False

                'check that the file has been selected and it's a valid file
                If (Not FileUploadEIR.PostedFile Is Nothing) And (FileUploadEIR.PostedFile.ContentLength > 0) Then
                    FileExt = System.IO.Path.GetExtension(FileUploadEIR.PostedFile.FileName).ToUpper
                    'Check whether selected file is valid extension or not
                    isValidFile = allowdFile.Contains(FileExt)
                    If Not isValidFile Then
                        strErrorMessage += "File Must Be PDF.<br />"
                    Else
                        sFileUploadEIR = Path.GetFileName(FileUploadEIR.PostedFile.FileName)
                        FileUploadEIR.PostedFile.SaveAs(sFileDir + sFileUploadEIR)
                    End If
                End If
                isValidFile = False

                Dim cTrAdminEMKL As New TrAdminEMKL
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cTrAdminEMKL.Pk = CInt(idDecrypted)
                cTrAdminEMKL.TaxInoviceNo = txtInvoiceNo.Text
                cTrAdminEMKL.DateOutFinish = txtDateOutCompleted.Text
                cTrAdminEMKL.DateReceived = txtDateReceivedDoc.Text
                cTrAdminEMKL.DateDOReport = txtDateReportDO.Text
                cTrAdminEMKL.DropLocation = txtLocation.Text
                cTrAdminEMKL.FkEmployeeStaffBeaCukai = ddlStaffBeaCukai.SelectedValue
                If Not String.IsNullOrWhiteSpace(sFileUploadEIR) Then
                    cTrAdminEMKL.UploadEIR = sFileUploadEIR
                Else
                    cTrAdminEMKL.UploadEIR = Session("FileName1").ToString()
                End If
                cTrAdminEMKL.isDASI = chbIsDASI.Checked
                cTrAdminEMKL.isTaxInvoice = chbIsTaxInvoice.Checked
                cTrAdminEMKL.isDebitNotes = chbIsDebitNote.Checked
                cTrAdminEMKL.isSP2 = chbisSP2.Checked
                cTrAdminEMKL.isReceipt = chbIsReceipt.Checked

                cTrAdminEMKL.PICBy = Session("Username")
                cTrAdminEMKL.PICBranch = Session("BranchId")
                cTrAdminEMKL.PICPosition = Session("PositionId")

                If cTrAdminEMKL.EditDocumentEMKL(strErrorMessage) Then
                    Dim cAuditTrail As New SysAuditTrail
                    cAuditTrail.Type = "Edit"
                    cAuditTrail.PICBy = Session("Username")
                    cAuditTrail.PICDate = Date.Now
                    cAuditTrail.Page = Path.GetFileName(Request.PhysicalPath)
                    cAuditTrail.Description = "Edit " & lblOrderCode.Text
                    If Not cAuditTrail.CreateActionTrail(strErrorMessage) Then
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If
                    Session("SuccessInfo") = "Succesfully update saved Document Number " + lblOrderCode.Text + " to database."
                    Response.Redirect("documentEMKL_view")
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
    Protected Sub rptData_ItemDataBound(ByVal sender As Object, ByVal e As RepeaterItemEventArgs) Handles rptData.ItemDataBound
        Dim lblTruckingPrice As Label
        Dim lblTruckingEMKLPrice As Label
        Dim lblCustomEMKLPrice As Label
        Dim lblBehandleEMKLPrice As Label
        'object source, RepeaterCommandEventArgs e
        If e.Item.ItemType = ListItemType.Item Or e.Item.ItemType = ListItemType.AlternatingItem Then
            Dim lblContainerNo As Label
            Dim lblDestination As Label
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblDestination = e.Item.FindControl("lblDestination")
            lblTruckingPrice = e.Item.FindControl("lblTruckingPrice")
            lblTruckingEMKLPrice = e.Item.FindControl("lblTruckingEMKLPrice")
            lblCustomEMKLPrice = e.Item.FindControl("lblCustomEMKLPrice")
            lblBehandleEMKLPrice = e.Item.FindControl("lblBehandleEMKLPrice")

            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")

            Dim hdnDestination As HiddenField

            hdnDestination = e.Item.FindControl("hdnDestination")

            ttlTrucking_Price = ttlTrucking_Price + CDec(IIf(lblTruckingPrice.Text = "", 0, lblTruckingPrice.Text))
            ttlTruckingEMKL_Price = ttlTruckingEMKL_Price + CDec(IIf(lblTruckingEMKLPrice.Text = "", 0, lblTruckingEMKLPrice.Text))
            ttlCustomEMKL_Price = ttlCustomEMKL_Price + CDec(IIf(lblCustomEMKLPrice.Text = "", 0, lblCustomEMKLPrice.Text))
            ttlBehandleEMKL_Price = ttlBehandleEMKL_Price + CDec(IIf(lblBehandleEMKLPrice.Text = "", 0, lblBehandleEMKLPrice.Text))

            Dim dsData As New DataSet
            Dim cMsDestination As New MsDestination
            cMsDestination.Pk = IIf(hdnDestination.Value = "", 0, hdnDestination.Value)
            If cMsDestination.RetrieveDestination(strErrorMessage) Then
                lblDestination.Text = cMsDestination.Name
            End If
        End If
        If e.Item.ItemType = ListItemType.Footer Then
            Dim lblTotalTruckingPrice As Label = TryCast(e.Item.FindControl("lblTotalTruckingPrice"), Label)
            Dim lblTotalTruckingEMKLPrice As Label = TryCast(e.Item.FindControl("lblTotalTruckingEMKLPrice"), Label)
            Dim lblTotalCustomEMKLPrice As Label = TryCast(e.Item.FindControl("lblTotalCustomEMKLPrice"), Label)
            Dim lblTotalBehandleEMKLPrice As Label = TryCast(e.Item.FindControl("lblTotalBehandleEMKLPrice"), Label)
            If lblTotalTruckingPrice.Text IsNot Nothing Then
                lblTotalTruckingPrice.Text = String.Format("{0, 0:n0}", ttlTrucking_Price)
            End If
            If lblTotalTruckingEMKLPrice.Text IsNot Nothing Then
                lblTotalTruckingEMKLPrice.Text = String.Format("{0, 0:n0}", ttlTruckingEMKL_Price)
            End If
            If lblTotalCustomEMKLPrice.Text IsNot Nothing Then
                lblTotalCustomEMKLPrice.Text = String.Format("{0, 0:n0}", ttlCustomEMKL_Price)
            End If
            If lblTotalBehandleEMKLPrice.Text IsNot Nothing Then
                lblTotalBehandleEMKLPrice.Text = String.Format("{0, 0:n0}", ttlBehandleEMKL_Price)
            End If
        End If
    End Sub
End Class