Imports clsTPM
Imports System.IO
Public Class orderemkl_edit
    Inherits System.Web.UI.Page
    Dim strErrorMessage As String
    Dim idDecrypted As String
    Dim cOrderEMKL As New TrOrderEMKL
    Private _behandlePrice As Decimal = 0D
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
            txtBehandleEMKLPrice.Attributes.Add("readonly", "readonly")
            txtCustomEMKLPrice.Attributes.Add("readonly", "readonly")
            txtCustomEMKLNextPrice.Attributes.Add("readonly", "readonly")
            txtTruckingEMKLPrice.Attributes.Add("readonly", "readonly")
            txtTruckingPrice.Attributes.Add("readonly", "readonly")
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
                LoadCustomer()
                LoadShip()
                LoadEmployee()
                LoadItemGoods()
                LoadDestination()

                'get file
                Dim sFileDir As String = Server.MapPath("~/dist/uploadfile/")

                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderEMKL.Pk = CInt(idDecrypted)
                If cOrderEMKL.RetrieveOrderEMKL(strErrorMessage) Then

                    lblOrderCode.Text = cOrderEMKL.Code
                    txtOrderDate.Text = cOrderEMKL.DateOrderDocument.ToString("dd MMMM yyyy")
                    ddlCustomerFrom.SelectedValue = cOrderEMKL.FkCustomerFrom
                    txtNameCustomerPartners.Text = cOrderEMKL.NameCustomerPartners
                    ddlShip.SelectedValue = cOrderEMKL.FkShip
                    ddlTrack.SelectedValue = cOrderEMKL.Track
                    txtReceivedDocumentDate.Text = cOrderEMKL.DateReceivedDocument.ToString("dd MMMM yyyy")
                    txtETAShip.Text = cOrderEMKL.ETAShip.ToString("dd MMMM yyyy")
                    txtDateMessagerReport.Text = cOrderEMKL.DateMessangerReport.ToString("dd MMMM yyyy")
                    ddlEmployee.SelectedValue = cOrderEMKL.FkEmployee
                    ddlContainerType.SelectedValue = cOrderEMKL.TypeContainer
                    txtAJUNo.Text = cOrderEMKL.AJUNo
                    ddlItemGoods.SelectedValue = cOrderEMKL.FkItemGoods
                    txtBLNo.Text = cOrderEMKL.BLNo
                    txtInvoiceNo.Text = cOrderEMKL.InvoiceNo

                    Session("FileName1") = IIf(cOrderEMKL.SPPB Is Nothing, "", cOrderEMKL.SPPB)
                    Session("FileName2") = IIf(cOrderEMKL.SPJM Is Nothing, "", cOrderEMKL.SPJM)
                    Session("FileName3") = IIf(cOrderEMKL.SPBL Is Nothing, "", cOrderEMKL.SPBL)
                    Session("FileName4") = IIf(cOrderEMKL.FileCOO Is Nothing, "", cOrderEMKL.FileCOO)
                    Session("FileName5") = IIf(cOrderEMKL.FileDO Is Nothing, "", cOrderEMKL.FileDO)
                    txtVABilling.Text = cOrderEMKL.VABilling
                    chkSPPB.Checked = cOrderEMKL.isSPPB
                    chkSPBL.Checked = cOrderEMKL.isSPBL
                    chkSPJM.Checked = cOrderEMKL.isSPJM
                    chkCOO.Checked = cOrderEMKL.isCOO
                    chkPIB.Checked = cOrderEMKL.isPIB
                    txtVADO.Text = cOrderEMKL.VADO
                    txtVABilling.Text = cOrderEMKL.VABilling
                    chkCompleted.Checked = cOrderEMKL.isCompleted

                    txtDescription.Text = cOrderEMKL.Description

                    ' Setting NavigateUrl 
                    If Not String.IsNullOrWhiteSpace(cOrderEMKL.SPPB) Then
                        lnkViewFileSPPB.Visible = True
                        Me.lnkViewFileSPPB.NavigateUrl = "~/FileViewer.aspx?FileName=" & cOrderEMKL.SPPB
                    End If
                    ' Setting NavigateUrl 
                    If Not String.IsNullOrWhiteSpace(cOrderEMKL.SPJM) Then
                        lnkViewFileSPJM.Visible = True
                        Me.lnkViewFileSPJM.NavigateUrl = "~/FileViewer.aspx?FileName=" & cOrderEMKL.SPJM
                    End If
                    ' Setting NavigateUrl 
                    If Not String.IsNullOrWhiteSpace(cOrderEMKL.SPBL) Then
                        lnkViewFileSPBL.Visible = True
                        Me.lnkViewFileSPBL.NavigateUrl = "~/FileViewer.aspx?FileName=" & cOrderEMKL.SPBL
                    End If
                    ' Setting NavigateUrl 
                    If Not String.IsNullOrWhiteSpace(cOrderEMKL.FileCOO) Then
                        lnkViewFileCOO.Visible = True
                        Me.lnkViewFileCOO.NavigateUrl = "~/FileViewer.aspx?FileName=" & cOrderEMKL.FileCOO
                    End If
                    ' Setting NavigateUrl 
                    If Not String.IsNullOrWhiteSpace(cOrderEMKL.FileDO) Then
                        lnkViewFileDO.Visible = True
                        Me.lnkViewFileDO.NavigateUrl = "~/FileViewer.aspx?FileName=" & cOrderEMKL.FileDO
                    End If

                    Dim cMsTruckingPrice As New MsTruckingPrice
                    cMsTruckingPrice.FkCustomerFrom = cOrderEMKL.FkCustomerFrom
                    cMsTruckingPrice.Size = ddlContainerType.SelectedValue
                    If cMsTruckingPrice.RetrieveTruckingPriceByFkCustomer(strErrorMessage) = False Then
                        'call error to js
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If

                    Dim cMsTruckingEMKLPrice As New MsTruckingEMKLPrice
                    cMsTruckingEMKLPrice.FkCustomer = cOrderEMKL.FkCustomerFrom
                    cMsTruckingEMKLPrice.Size = ddlContainerType.SelectedValue
                    If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceByFkCustomer(strErrorMessage) = False Then
                        'call error to js
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If

                    Dim cMsCustomEMKLPrice As New MsCustomEMKLPrice
                    cMsCustomEMKLPrice.FkCustomer = cOrderEMKL.FkCustomerFrom
                    cMsCustomEMKLPrice.Size = ddlContainerType.SelectedValue
                    If cMsCustomEMKLPrice.RetrieveCustomEMKLByFkCustomer(strErrorMessage) = False Then
                        'call error to js
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If

                    Dim cMsBehandle As New MsBehandleEMKLPrice
                    cMsBehandle.FkCustomer = cOrderEMKL.FkCustomerFrom
                    cMsBehandle.Size = ddlContainerType.SelectedValue
                    If ddlContainerType.SelectedValue = "LCL" Then
                        If ddlTrack.SelectedValue = "Red" Then
                            If cMsBehandle.RetrieveBehandleEMKLPriceByFkCustomer(strErrorMessage) = False Then
                                'call error to js
                                pnlWarning.Visible = True
                                lblWarning.Text = strErrorMessage
                                Exit Sub
                            End If
                        End If
                    End If
                    _behandlePrice = cMsBehandle.Price
                    Dim stript = $"changedTrack();callPrice({cMsTruckingPrice.Price},{cMsTruckingEMKLPrice.Price},{cMsCustomEMKLPrice.CustomFirst},{cMsCustomEMKLPrice.CustomNext},{cMsBehandle.Price});"
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", stript, True)

                    Dim dsDataDetail As New DataSet
                    If cOrderEMKL.RetrieveOrderDetail(dsDataDetail, strErrorMessage) Then
                        ViewState("Detail_Edit.dtDetail") = ""
                        Dim dtContainer As DataTable = dsDataDetail.Tables(0)
                        ViewState("Detail_Edit.dtDetail") = dtContainer
                        If dtContainer.Rows.Count = 0 Then
                            dtContainer.Rows.Add()
                            rptData.DataSource = dtContainer
                            rptData.DataBind()
                        Else
                            dtContainer.Rows.Add()
                            rptData.DataSource = dtContainer
                            rptData.DataBind()
                        End If
                    Else
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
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
    Private Sub LoadDestination()
        Try
            Dim dsData As New DataSet
            Dim cMsDestination As New MsDestination
            If cMsDestination.RetrieveDestination(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlDestination.DataSource = dvData
                ddlDestination.DataValueField = "Pk_Destination"
                ddlDestination.DataTextField = "Name_Destination"
                ddlDestination.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlDestination.Items.Insert(0, li)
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
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadShip()
        Try
            Dim dsData As New DataSet
            Dim cMsShip As New MsShip
            If cMsShip.RetrieveShip(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlShip.DataSource = dvData
                ddlShip.DataValueField = "Pk_Ship"
                ddlShip.DataTextField = "Name_Ship"
                ddlShip.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlShip.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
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
                dvData.RowFilter = "Name_Position = 'Messenger' OR Name_Position = 'Admin Messenger'"

                ddlEmployee.DataSource = dvData
                ddlEmployee.DataValueField = "Pk_Employee"
                ddlEmployee.DataTextField = "Name_Employee"
                ddlEmployee.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlEmployee.Items.Insert(0, li)
            Else
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadItemGoods()
        Try
            Dim dsData As New DataSet
            Dim cMsGoods As New MsGoods
            If cMsGoods.RetrieveGoods(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlItemGoods.DataSource = dvData
                ddlItemGoods.DataValueField = "Pk_Goods"
                ddlItemGoods.DataTextField = "Name_Goods"
                ddlItemGoods.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlItemGoods.Items.Insert(0, li)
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
            strErrorMessage = ""

            'Dim lMaxFileSize As Long = 409600
            Dim sFileNameSPPB As String = ""
            Dim sFileNameSPJM As String = ""
            Dim sFileNameSPBL As String = ""
            Dim sFileNameDO As String = ""
            Dim sFileNameCOO As String = ""
            If String.IsNullOrEmpty(txtOrderDate.Text) Then
                strErrorMessage += "Order Date Must Be Filled In.<br />"
            End If
            If ddlCustomerFrom.SelectedValue = "0" Then
                strErrorMessage += "No Customer Order Selected.<br />"
            End If
            If ddlShip.SelectedValue = "0" Then
                strErrorMessage += "No Ship Name Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtReceivedDocumentDate.Text) Then
                strErrorMessage += "Received Document Date Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtDateMessagerReport.Text) Then
                strErrorMessage += "Date Messager Report Must Be Filled In.<br />"
            End If
            If ddlEmployee.SelectedValue = "0" Then
                strErrorMessage += "No Mesenger to Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtAJUNo.Text) Then
                strErrorMessage += "AJU Number Must Be Filled In.<br />"
            End If
            If ddlItemGoods.SelectedValue = "0" Then
                strErrorMessage += "No Item to Selected.<br />"
            End If
            If String.IsNullOrEmpty(txtBLNo.Text) Then
                strErrorMessage += "B/L Number Must Be Filled In.<br />"
            End If
            If String.IsNullOrEmpty(txtInvoiceNo.Text) Then
                strErrorMessage += "Invoice Number Must Be Filled In.<br />"
            End If
            Dim dtApproval As New DataTable
            dtApproval = ViewState("Detail_Edit.dtDetail")
            If dtApproval.Rows.Count <= 1 Then
                strErrorMessage += "Container Detail Must be Filled In.<br />"
            End If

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
            If (Not FileUploadSPPB.PostedFile Is Nothing) And (FileUploadSPPB.PostedFile.ContentLength > 0) Then
                FileExt = System.IO.Path.GetExtension(FileUploadSPPB.PostedFile.FileName).ToUpper
                'Check whether selected file is valid extension or not
                isValidFile = allowdFile.Contains(FileExt)
                If Not isValidFile Then
                    strErrorMessage += "File Must Be PDF.<br />"
                Else
                    sFileNameSPPB = Path.GetFileName(FileUploadSPPB.PostedFile.FileName)
                    FileUploadSPPB.PostedFile.SaveAs(sFileDir + sFileNameSPPB)
                End If
            End If
            isValidFile = False

            If (Not FileUploadSPJM.PostedFile Is Nothing) And (FileUploadSPJM.PostedFile.ContentLength > 0) Then
                FileExt = System.IO.Path.GetExtension(FileUploadSPJM.PostedFile.FileName).ToUpper
                'Check whether selected file is valid extension or not
                isValidFile = allowdFile.Contains(FileExt)
                If Not isValidFile Then
                    strErrorMessage += "File Must Be PDF.<br />"
                Else
                    sFileNameSPJM = Path.GetFileName(FileUploadSPPB.PostedFile.FileName)
                    FileUploadSPJM.PostedFile.SaveAs(sFileDir + sFileNameSPJM)
                End If
            End If
            isValidFile = False


            If (Not FileUploadSPBL.PostedFile Is Nothing) And (FileUploadSPBL.PostedFile.ContentLength > 0) Then
                FileExt = System.IO.Path.GetExtension(FileUploadSPBL.PostedFile.FileName).ToUpper
                'Check whether selected file is valid extension or not
                isValidFile = allowdFile.Contains(FileExt)
                If Not isValidFile Then
                    strErrorMessage += "File Must Be PDF.<br />"
                Else
                    sFileNameSPBL = Path.GetFileName(FileUploadSPBL.PostedFile.FileName)
                    FileUploadSPBL.PostedFile.SaveAs(sFileDir + sFileNameSPBL)
                End If
            End If

            If (Not FileUploadDO.PostedFile Is Nothing) And (FileUploadDO.PostedFile.ContentLength > 0) Then
                FileExt = System.IO.Path.GetExtension(FileUploadDO.PostedFile.FileName).ToUpper
                'Check whether selected file is valid extension or not
                isValidFile = allowdFile.Contains(FileExt)
                If Not isValidFile Then
                    strErrorMessage += "File Must Be PDF.<br />"
                Else
                    sFileNameDO = Path.GetFileName(FileUploadDO.PostedFile.FileName)
                    FileUploadDO.PostedFile.SaveAs(sFileDir + sFileNameSPBL)
                End If
            End If
            isValidFile = False

            If (Not FileUploadCOO.PostedFile Is Nothing) And (FileUploadCOO.PostedFile.ContentLength > 0) Then
                FileExt = System.IO.Path.GetExtension(FileUploadCOO.PostedFile.FileName).ToUpper
                'Check whether selected file is valid extension or not
                isValidFile = allowdFile.Contains(FileExt)
                If Not isValidFile Then
                    strErrorMessage += "File Must Be PDF.<br />"
                Else
                    sFileNameCOO = Path.GetFileName(FileUploadCOO.PostedFile.FileName)
                    FileUploadCOO.PostedFile.SaveAs(sFileDir + sFileNameSPBL)
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
            Else
                Dim cOrderEMKL As New TrOrderEMKL
                Dim id As String = HttpContext.Current.Server.UrlDecode(HttpContext.Current.Request.QueryString("id"))
                idDecrypted = Secure.Decrypt(Replace(id, " ", "+"))

                cOrderEMKL.Pk = CInt(idDecrypted)
                cOrderEMKL.Code = lblOrderCode.Text
                cOrderEMKL.DateOrderDocument = txtOrderDate.Text
                cOrderEMKL.FkCustomerFrom = ddlCustomerFrom.SelectedValue
                cOrderEMKL.NameCustomerPartners = txtNameCustomerPartners.Text
                cOrderEMKL.FkShip = ddlShip.SelectedValue
                cOrderEMKL.Track = ddlTrack.SelectedValue
                cOrderEMKL.DateReceivedDocument = txtReceivedDocumentDate.Text
                cOrderEMKL.ETAShip = IIf(txtETAShip.Text = "", Date.MinValue, txtETAShip.Text)
                cOrderEMKL.DateMessangerReport = txtDateMessagerReport.Text
                cOrderEMKL.FkEmployee = ddlEmployee.SelectedValue
                cOrderEMKL.TypeContainer = ddlContainerType.SelectedValue
                cOrderEMKL.AJUNo = Trim(txtAJUNo.Text)
                cOrderEMKL.FkItemGoods = ddlItemGoods.SelectedValue
                cOrderEMKL.BLNo = Trim(txtBLNo.Text)
                cOrderEMKL.InvoiceNo = Trim(txtInvoiceNo.Text)

                If Not String.IsNullOrWhiteSpace(sFileNameSPPB) Then
                    cOrderEMKL.SPPB = sFileNameSPPB
                Else
                    cOrderEMKL.SPPB = Session("FileName1").ToString()
                End If

                If Not String.IsNullOrWhiteSpace(sFileNameSPJM) Then
                    cOrderEMKL.SPJM = sFileNameSPJM
                Else
                    cOrderEMKL.SPJM = Session("FileName2").ToString()
                End If

                If Not String.IsNullOrWhiteSpace(sFileNameSPBL) Then
                    cOrderEMKL.SPBL = sFileNameSPBL
                Else
                    cOrderEMKL.SPBL = Session("FileName3").ToString()
                End If
                cOrderEMKL.TotalTruckingPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingPrice"), Label).Text
                cOrderEMKL.TotalTruckingEMKLPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalTruckingEMKLPrice"), Label).Text
                cOrderEMKL.TotalCustomEMKLPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalCustomEMKLPrice"), Label).Text
                cOrderEMKL.TotalBehandleEMKLPrice = TryCast(rptData.Controls(rptData.Controls.Count - 1).Controls(0).FindControl("lblTotalBehandleEMKLPrice"), Label).Text

                cOrderEMKL.isCOO = chkCOO.Checked
                If Not String.IsNullOrWhiteSpace(sFileNameCOO) Then
                    cOrderEMKL.FileCOO = sFileNameCOO
                Else
                    cOrderEMKL.FileCOO = Session("FileName4").ToString()
                End If
                cOrderEMKL.isPIB = chkPIB.Checked
                cOrderEMKL.VADO = Trim(txtVADO.Text)
                If Not String.IsNullOrWhiteSpace(sFileNameDO) Then
                    cOrderEMKL.FileDO = sFileNameDO
                Else
                    cOrderEMKL.FileDO = Session("FileName5").ToString()
                End If
                cOrderEMKL.VABilling = Trim(txtVABilling.Text)
                cOrderEMKL.isSPPB = chkSPPB.Checked
                cOrderEMKL.isSPBL = chkSPBL.Checked
                cOrderEMKL.isSPJM = chkSPJM.Checked
                cOrderEMKL.isCompleted = chkCompleted.Checked
                cOrderEMKL.Description = Trim(txtDescription.Text)

                If chkCompleted.Checked Then
                    cOrderEMKL.Status = "FINISHED"
                Else
                    cOrderEMKL.Status = "On Process"
                End If

                cOrderEMKL.dtDetail = ViewState("Detail_Edit.dtDetail")
                cOrderEMKL.PICBy = Session("Username")
                cOrderEMKL.PICBranch = Session("BranchId")
                cOrderEMKL.PICPosition = Session("PositionId")

                If cOrderEMKL.EditOrderEMKL(strErrorMessage) Then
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
                    Session("SuccessInfo") = "Succesfully update saved Order Number " + lblOrderCode.Text + " to database."
                    Response.Redirect("orderemkl_view")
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
    Protected Sub btnAdd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnAdd.Click
        Try
            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")

            If ddlDestination.SelectedValue = "0" Then
                strErrorMessage += "No Destination to Selected.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtFirst3.Text) Then
                strErrorMessage += "First Container No. Must Be Filled In.<br />"
            End If
            If Not String.IsNullOrWhiteSpace(txtFirst3.Text) Then
                If txtFirst3.Text.Length < 3 Then
                    strErrorMessage += "First Container No Must Be 3 Character.<br />"
                End If
            End If
            If String.IsNullOrWhiteSpace(txtLast7.Text) Then
                strErrorMessage += "Last Container No. Be Must Filled In.<br />"
            End If
            If Not String.IsNullOrWhiteSpace(txtLast7.Text) Then
                If txtLast7.Text.Length < 7 Then
                    strErrorMessage += "Last Container No Must Be 7 Character.<br />"
                End If
            End If
            If String.IsNullOrWhiteSpace(txtTruckingPrice.Text) Then
                strErrorMessage += "Trucking Price must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtTruckingEMKLPrice.Text) Then
                strErrorMessage += "Trucking EMKL Price must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtCustomEMKLPrice.Text) Then
                strErrorMessage += "Custom EMKL Price must Be Filled In.<br />"
            End If
            If String.IsNullOrWhiteSpace(txtBehandleEMKLPrice.Text) Then
                strErrorMessage += "Behandle EMKL Price must Be Filled In.<br />"
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                Dim stript = $"showMsgWarning('{strErrorMessage}');"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
                UpdatePanel2.Update()
            Else
                Dim containerNo As String
                containerNo = txtFirst3.Text & "" & txtU.Text & "" & txtLast7.Text
                ' cek item id ready, if not ready add new else update
                dtDetail.Select("Container_No = '" & containerNo & "' ")
                If dtDetail.Rows.Count > 1 Then
                    'delete table by fk item lalu insert kembali
                    ' Define the target ID to delete 
                    ' Find the row using the Primary Key
                    Dim targetRow() As DataRow = dtDetail.Select("Container_No = '" & containerNo & "'")
                    ' Verify a matching row was found before deleting
                    If targetRow.Length > 0 Then
                        For Each row As DataRow In targetRow
                            row.Delete()
                        Next
                        If dtDetail.Rows.Count = 1 Then
                            dtDetail.Rows.Add()
                        End If

                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_No") = Trim(containerNo)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Trucking_Price") = Trim(txtTruckingPrice.Text)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("TruckingEMKL_Price") = Trim(txtTruckingEMKLPrice.Text)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("CustomEMKL_Price") = Trim(txtCustomEMKLNextPrice.Text)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("BehandleEMKL_Price") = Trim(txtBehandleEMKLPrice.Text)
                    Else
                        If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        Else
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                        End If
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_No") = Trim(containerNo)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Trucking_Price") = Trim(txtTruckingPrice.Text)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("TruckingEMKL_Price") = Trim(txtTruckingEMKLPrice.Text)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("CustomEMKL_Price") = Trim(txtCustomEMKLNextPrice.Text)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("BehandleEMKL_Price") = Trim(txtBehandleEMKLPrice.Text)
                    End If
                Else
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_No") = Trim(containerNo)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Trucking_Price") = Trim(txtTruckingPrice.Text)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("TruckingEMKL_Price") = Trim(txtTruckingEMKLPrice.Text)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("CustomEMKL_Price") = Trim(txtCustomEMKLPrice.Text)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("BehandleEMKL_Price") = Trim(txtBehandleEMKLPrice.Text)
                End If

                _behandlePrice = Trim(txtBehandleEMKLPrice.Text)
                dtDetail.DefaultView.Sort = "No ASC"
                dtDetail = dtDetail.DefaultView.ToTable()
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                txtFirst3.Text = ""
                txtLast7.Text = ""
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();changedTrack();", True)
                UpdatePanel2.Update()
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Protected Sub rptData_ItemCommand(ByVal sender As Object, ByVal e As RepeaterCommandEventArgs) Handles rptData.ItemCommand
        'object source, RepeaterCommandEventArgs e
        Dim lblNo As Label
        Dim hdnDestination As HiddenField
        Dim lblType As Label
        Dim lblContainerNo As Label
        Dim lblTruckingPrice As Label
        Dim lblTruckingEMKLPrice As Label
        Dim lblCustomEMKLPrice As Label
        Dim lblBehandleEMKLPrice As Label
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        lblNo = e.Item.FindControl("lblNo")
        lblType = e.Item.FindControl("lblType")
        hdnDestination = e.Item.FindControl("hdnDestination")
        lblContainerNo = e.Item.FindControl("lblContainerNo")
        lblTruckingPrice = e.Item.FindControl("lblTruckingPrice")
        lblTruckingEMKLPrice = e.Item.FindControl("lblTruckingEMKLPrice")
        lblCustomEMKLPrice = e.Item.FindControl("lblCustomEMKLPrice")
        lblBehandleEMKLPrice = e.Item.FindControl("lblBehandleEMKLPrice")

        btnEdit = e.Item.FindControl("lbEdit")
        btnDelete = e.Item.FindControl("lbDelete")
        Dim itemIndex As Integer = e.Item.ItemIndex
        Dim dtDetail As New DataTable
        dtDetail = ViewState("Detail_Edit.dtDetail")

        If e.CommandName = "Edit" Then
            hdnNo.Value = lblNo.Text
            txtFirst3.Text = lblContainerNo.Text.Substring(0, 3)
            txtLast7.Text = Right(lblContainerNo.Text, 7)
            ddlType.SelectedValue = lblType.Text
            ddlDestination.SelectedValue = hdnDestination.Value
            txtTruckingPrice.Text = lblTruckingPrice.Text
            txtTruckingEMKLPrice.Text = lblTruckingEMKLPrice.Text
            txtCustomEMKLPrice.Text = lblCustomEMKLPrice.Text
            txtBehandleEMKLPrice.Text = lblBehandleEMKLPrice.Text

            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "changedTrack();", True)
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            ViewState("Detail_Edit.dtDetail") = dtDetail
            rptData.DataSource = dtDetail
            rptData.DataBind()
        Else
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            If dtDetail.Rows.Count = 0 Then
                dtDetail.Rows.Add()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                btnDelete.Visible = False
                btnEdit.Visible = False
            Else
                If dtDetail.Rows.Count > 1 Then
                    For i As Integer = 0 To dtDetail.Rows.Count - 1
                        dtDetail.Rows(i).Item("No") = i + 1
                    Next
                Else
                    dtDetail.Rows.Clear()
                    dtDetail.Rows.Add()
                End If
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
            End If
        End If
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
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblDestination = e.Item.FindControl("lblDestination")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")
            lblTruckingPrice = e.Item.FindControl("lblTruckingPrice")
            lblTruckingEMKLPrice = e.Item.FindControl("lblTruckingEMKLPrice")
            lblCustomEMKLPrice = e.Item.FindControl("lblCustomEMKLPrice")
            lblBehandleEMKLPrice = e.Item.FindControl("lblBehandleEMKLPrice")

            Dim dtDetail As New DataTable
            dtDetail = ViewState("Detail_Edit.dtDetail")

            Dim hdnDestination As HiddenField

            hdnDestination = e.Item.FindControl("hdnDestination")
            btnEdit = e.Item.FindControl("lbEdit")
            btnDelete = e.Item.FindControl("lbDelete")

            Dim dsData As New DataSet
            Dim cMsDestination As New MsDestination
            cMsDestination.Pk = IIf(hdnDestination.Value = "", 0, hdnDestination.Value)
            If cMsDestination.RetrieveDestination(strErrorMessage) Then
                lblDestination.Text = cMsDestination.Name
                If Not String.IsNullOrWhiteSpace(lblDestination.Text) Then

                    lblBehandleEMKLPrice.Text = String.Format("{0, 0:n0}", _behandlePrice)
                    ttlTrucking_Price = ttlTrucking_Price + CDec(IIf(lblTruckingPrice.Text = "", 0, lblTruckingPrice.Text))
                    ttlTruckingEMKL_Price = ttlTruckingEMKL_Price + CDec(IIf(lblTruckingEMKLPrice.Text = "", 0, lblTruckingEMKLPrice.Text))
                    ttlCustomEMKL_Price = ttlCustomEMKL_Price + CDec(IIf(lblCustomEMKLPrice.Text = "", 0, lblCustomEMKLPrice.Text))

                    ttlBehandleEMKL_Price = ttlBehandleEMKL_Price + CDec(IIf(lblBehandleEMKLPrice.Text = "", 0, lblBehandleEMKLPrice.Text))

                End If
            End If

            If String.IsNullOrWhiteSpace(lblContainerNo.Text) Then
                btnDelete.Visible = False
                btnEdit.Visible = False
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
    Protected Sub ddlContainerType_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlContainerType.SelectedIndexChanged
        Try
            Dim ErrScript As String = ""
            'get behandle
            Dim cMsTruckingPrice As New MsTruckingPrice
            cMsTruckingPrice.FkCustomerFrom = ddlCustomerFrom.SelectedValue
            cMsTruckingPrice.Size = ddlContainerType.SelectedValue
            If cMsTruckingPrice.RetrieveTruckingPriceByFkCustomer(strErrorMessage) = False Then
                'call error to js
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            Dim cMsTruckingEMKLPrice As New MsTruckingEMKLPrice
            cMsTruckingEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
            cMsTruckingEMKLPrice.Size = ddlContainerType.SelectedValue
            If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceByFkCustomer(strErrorMessage) = False Then
                'call error to js
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            Dim cMsCustomEMKLPrice As New MsCustomEMKLPrice
            cMsCustomEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
            cMsCustomEMKLPrice.Size = ddlContainerType.SelectedValue
            If cMsCustomEMKLPrice.RetrieveCustomEMKLByFkCustomer(strErrorMessage) = False Then
                'call error to js
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            Dim cMsBehandle As New MsBehandleEMKLPrice
            cMsBehandle.FkCustomer = ddlCustomerFrom.SelectedValue
            cMsBehandle.Size = ddlContainerType.SelectedValue
            If ddlType.SelectedValue = "Red" Then
                If cMsBehandle.RetrieveBehandleEMKLPriceByFkCustomer(strErrorMessage) = False Then
                    'call error to js
                    pnlWarning.Visible = True
                    lblWarning.Text = strErrorMessage
                    Exit Sub
                End If
            End If

            Dim stript = $"callPrice({cMsTruckingPrice.Price},{cMsTruckingEMKLPrice.Price},{cMsCustomEMKLPrice.CustomFirst},{cMsCustomEMKLPrice.CustomNext},{cMsBehandle.Price});"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", stript, True)
            UpdatePanel1.Update()
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
End Class