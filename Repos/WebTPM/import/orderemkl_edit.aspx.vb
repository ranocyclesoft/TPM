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
    Private isTerbitSJ As Boolean = False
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
                LoadVendor()
                LoadUOM()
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

                    LoadDestinationTruckingEMKLPrice()
                    ContainerTypeCondition()

                    Session("FileName1") = IIf(cOrderEMKL.SPPB Is Nothing, "", cOrderEMKL.SPPB)
                    Session("FileName2") = IIf(cOrderEMKL.SPJM Is Nothing, "", cOrderEMKL.SPJM)
                    Session("FileName3") = IIf(cOrderEMKL.SPBL Is Nothing, "", cOrderEMKL.SPBL)
                    Session("FileName4") = IIf(cOrderEMKL.FileCOO Is Nothing, "", cOrderEMKL.FileCOO)
                    Session("FileName5") = IIf(cOrderEMKL.FileDO Is Nothing, "", cOrderEMKL.FileDO)
                    Session("FileName6") = IIf(cOrderEMKL.FileTILA Is Nothing, "", cOrderEMKL.FileTILA)
                    txtVABilling.Text = cOrderEMKL.VABilling
                    txtVADO.Text = cOrderEMKL.VADO
                    txtVABilling.Text = cOrderEMKL.VABilling
                    chkisPIB.Checked = cOrderEMKL.isPIB
                    ddlCOO.SelectedValue = cOrderEMKL.COO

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
                    ' Setting NavigateUrl 
                    If Not String.IsNullOrWhiteSpace(cOrderEMKL.FileTILA) Then
                        lnkViewFileTILA.Visible = True
                        Me.lnkViewFileTILA.NavigateUrl = "~/FileViewer.aspx?FileName=" & cOrderEMKL.FileTILA
                    End If

                    'buat kondisi terbit surat jalan
                    If Not String.IsNullOrWhiteSpace(cOrderEMKL.BLNo) And cOrderEMKL.COO = "YES" And cOrderEMKL.isPIB And Not String.IsNullOrWhiteSpace(cOrderEMKL.ETAShip) And Not String.IsNullOrWhiteSpace(cOrderEMKL.VADO) And Not String.IsNullOrWhiteSpace(cOrderEMKL.FileDO) And Not String.IsNullOrWhiteSpace(cOrderEMKL.VABilling) And Not String.IsNullOrWhiteSpace(cOrderEMKL.SPPB) And Not String.IsNullOrWhiteSpace(cOrderEMKL.SPJM) And Not String.IsNullOrWhiteSpace(cOrderEMKL.SPBL) And Not String.IsNullOrWhiteSpace(cOrderEMKL.FileCOO) And Not String.IsNullOrWhiteSpace(cOrderEMKL.FileTILA) Then
                        isTerbitSJ = True
                    End If

                    Dim cMsTruckingPrice As New MsTruckingPrice
                    cMsTruckingPrice.FkCustomerFrom = cOrderEMKL.FkCustomerFrom
                    cMsTruckingPrice.Size = ddlSize.SelectedValue
                    cMsTruckingPrice.FkDestination = ddlDestination.SelectedValue
                    If cMsTruckingPrice.RetrieveTruckingPriceByFkCustomer(strErrorMessage) = False Then
                        'call error to js
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If

                    Dim cMsTruckingEMKLPrice As New MsTruckingEMKLPrice
                    cMsTruckingEMKLPrice.FkCustomer = cOrderEMKL.FkCustomerFrom
                    cMsTruckingEMKLPrice.Size = ddlSize.SelectedValue
                    cMsTruckingEMKLPrice.FkDestination = ddlDestination.SelectedValue
                    cMsTruckingEMKLPrice.Type = ddlType.SelectedValue
                    cMsTruckingEMKLPrice.Uom = ddlUOM.SelectedValue
                    If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceByFkCustomer(strErrorMessage) = False Then
                        'call error to js
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If

                    Dim cMsCustomEMKLPrice As New MsCustomEMKLPrice
                    cMsCustomEMKLPrice.FkCustomer = cOrderEMKL.FkCustomerFrom
                    cMsCustomEMKLPrice.Size = ddlSize.SelectedValue
                    If cMsCustomEMKLPrice.RetrieveCustomEMKLByFkCustomer(strErrorMessage) = False Then
                        'call error to js
                        pnlWarning.Visible = True
                        lblWarning.Text = strErrorMessage
                        Exit Sub
                    End If

                    Dim cMsBehandle As New MsBehandleEMKLPrice
                    cMsBehandle.FkCustomer = cOrderEMKL.FkCustomerFrom
                    cMsBehandle.Size = ddlSize.SelectedValue

                    If ddlTrack.SelectedValue = "Red" Then
                        If cMsBehandle.RetrieveBehandleEMKLPriceByFkCustomer(strErrorMessage) = False Then
                            'call error to js
                            pnlWarning.Visible = True
                            lblWarning.Text = strErrorMessage
                            Exit Sub
                        End If
                    End If
                    _behandlePrice = cMsBehandle.Price
                    Dim stript = $"changedTrack();callPrice({cMsTruckingPrice.Price},{cMsTruckingEMKLPrice.Price},{cMsCustomEMKLPrice.CustomFirst},{cMsCustomEMKLPrice.CustomNext},{cMsBehandle.Price});"
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", stript, True)

                    Dim dsDataDetail As New DataSet
                    If cOrderEMKL.RetrieveOrderDetail(dsDataDetail, strErrorMessage) Then
                        Dim dtContainer As DataTable = dsDataDetail.Tables(0)
                        rptData.DataSource = dtContainer
                        rptData.DataBind()
                        dtContainer.Rows.Add()
                        ViewState("Detail_Edit.dtDetail") = dtContainer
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
    Private Sub LoadVendor()
        Try
            Dim dsData As New DataSet
            Dim cMsVendor As New MsVendor
            If cMsVendor.RetrieveVendor(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                dvData.RowFilter = "Type_Vendor = 'Trucking'"
                ddlVendor.DataSource = dvData
                ddlVendor.DataValueField = "Pk_Vendor"
                ddlVendor.DataTextField = "Name_Vendor"
                ddlVendor.DataBind()

                Dim li As ListItem = New ListItem()
                li.Text = "Please Select"
                li.Value = "0"
                ddlVendor.Items.Insert(0, li)
            End If
        Catch ex As Exception
            pnlAlert.Visible = True
            lblAlert.Text = ex.Message
        End Try
    End Sub
    Private Sub LoadDestinationTruckingEMKLPrice()
        Try
            Dim dsData As New DataSet

            'load trucking emkl price
            Dim cMsTruckingEMKLPrice As New MsTruckingEMKLPrice
            cMsTruckingEMKLPrice.FkCustomer = CInt(ddlCustomerFrom.SelectedValue)
            If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceDestination(dsData, strErrorMessage) Then
                Dim dvData As DataView = dsData.Tables(0).DefaultView
                ddlDestination.DataSource = dvData
                ddlDestination.DataValueField = "Fk_Destination"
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
    Private Sub LoadUOM()
        ddlUOM.Items.Add(New ListItem("Please Select", ""))
        ddlUOM.Items.Add(New ListItem("M3", "M3"))
        ddlUOM.Items.Add(New ListItem("Kg", "Kg"))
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
                dvData.RowFilter = "Name_Position = 'Messenger Customer' OR Name_Position = 'Messenger Depo & Pelayaran' OR Name_Position = 'Messenger Depo & Pelayaran' OR Name_Position = 'Messenger Dokumen'"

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
            Dim sFileNameTILA As String = ""
            If String.IsNullOrEmpty(txtOrderDate.Text) Then
                strErrorMessage += "Order Date Must Be Filled In.<br />"
            End If
            If ddlCustomerFrom.SelectedValue = "0" Then
                strErrorMessage += "No Customer Order Selected.<br />"
            End If
            If ddlShip.SelectedValue = "0" Then
                strErrorMessage += "No Ship Name Selected.<br />"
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
                    FileUploadDO.PostedFile.SaveAs(sFileDir + sFileNameDO)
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
                    FileUploadCOO.PostedFile.SaveAs(sFileDir + sFileNameCOO)
                End If
            End If

            If (Not FileUploadTILA.PostedFile Is Nothing) And (FileUploadTILA.PostedFile.ContentLength > 0) Then
                FileExt = System.IO.Path.GetExtension(FileUploadTILA.PostedFile.FileName).ToUpper
                'Check whether selected file is valid extension or not
                isValidFile = allowdFile.Contains(FileExt)
                If Not isValidFile Then
                    strErrorMessage += "File Must Be PDF.<br />"
                Else
                    sFileNameTILA = Path.GetFileName(FileUploadTILA.PostedFile.FileName)
                    FileUploadTILA.PostedFile.SaveAs(sFileDir + sFileNameTILA)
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
                If Not String.IsNullOrEmpty(txtReceivedDocumentDate.Text) Then
                    cOrderEMKL.DateReceivedDocument = txtReceivedDocumentDate.Text
                End If
                If Not String.IsNullOrEmpty(txtDateMessagerReport.Text) Then
                    cOrderEMKL.DateMessangerReport = txtDateMessagerReport.Text
                End If
                cOrderEMKL.ETAShip = IIf(txtETAShip.Text = "", Date.MinValue, txtETAShip.Text)
                cOrderEMKL.FkEmployee = ddlEmployee.SelectedValue
                cOrderEMKL.TypeContainer = ddlContainerType.SelectedValue
                cOrderEMKL.AJUNo = Trim(txtAJUNo.Text)
                cOrderEMKL.FkItemGoods = ddlItemGoods.SelectedValue
                cOrderEMKL.BLNo = Trim(txtBLNo.Text)
                cOrderEMKL.InvoiceNo = Trim(txtInvoiceNo.Text)
                cOrderEMKL.isPIB = chkisPIB.Checked
                cOrderEMKL.COO = ddlCOO.SelectedValue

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

                If Not String.IsNullOrWhiteSpace(sFileNameCOO) Then
                    cOrderEMKL.FileCOO = sFileNameCOO
                Else
                    cOrderEMKL.FileCOO = Session("FileName4").ToString()
                End If
                cOrderEMKL.VADO = Trim(txtVADO.Text)
                If Not String.IsNullOrWhiteSpace(sFileNameDO) Then
                    cOrderEMKL.FileDO = sFileNameDO
                Else
                    cOrderEMKL.FileDO = Session("FileName5").ToString()
                End If
                If Not String.IsNullOrWhiteSpace(sFileNameTILA) Then
                    cOrderEMKL.FileTILA = sFileNameTILA
                Else
                    cOrderEMKL.FileTILA = Session("FileName6").ToString()
                End If
                cOrderEMKL.VABilling = Trim(txtVABilling.Text)

                cOrderEMKL.Description = Trim(txtDescription.Text)
                cOrderEMKL.Status = "On Process"
                cOrderEMKL.dtDetail = ViewState("Detail_Edit.dtDetail")
                cOrderEMKL.PICBy = Session("Username")
                cOrderEMKL.PICBranch = Session("BranchId")
                cOrderEMKL.PICPosition = Session("PositionId")

                If cOrderEMKL.EditOrderEMKL(strErrorMessage) Then
                    'buat kondisi terbit surat jalan
                    If Not String.IsNullOrWhiteSpace(cOrderEMKL.BLNo) And cOrderEMKL.COO = "YES" And cOrderEMKL.isPIB And Not String.IsNullOrWhiteSpace(cOrderEMKL.ETAShip) And Not String.IsNullOrWhiteSpace(cOrderEMKL.VADO) And Not String.IsNullOrWhiteSpace(cOrderEMKL.FileDO) And Not String.IsNullOrWhiteSpace(cOrderEMKL.VABilling) And Not String.IsNullOrWhiteSpace(cOrderEMKL.SPPB) And Not String.IsNullOrWhiteSpace(cOrderEMKL.SPJM) And Not String.IsNullOrWhiteSpace(cOrderEMKL.SPBL) And Not String.IsNullOrWhiteSpace(cOrderEMKL.FileCOO) And Not String.IsNullOrWhiteSpace(cOrderEMKL.FileTILA) Then
                        isTerbitSJ = True
                    End If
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
                    ContainerTypeCondition()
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
            If ddlSize.SelectedValue = "0" Then
                strErrorMessage += "No Size to Selected.<br />"
            End If

            If ddlSize.SelectedValue = "LCL" Then
                If String.IsNullOrWhiteSpace(txtVolume.Text) Then
                    strErrorMessage += "Volume Must Be Filled In.<br />"
                End If
                If ddlVendor.SelectedValue = "0" Then
                    strErrorMessage += "No Vendor to Selected.<br />"
                End If
            Else
                If ddlType.SelectedValue = "Container" Then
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
                End If
            End If

            If Not String.IsNullOrEmpty(strErrorMessage) Then
                ContainerTypeCondition()
                Dim stript = $"showMsgWarning('{strErrorMessage}');"
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
                UpdatePanel2.Update()
            Else
                Dim containerNo As String = ""
                Dim customNextPrice As Decimal
                Dim truckingEMKLNextPrice As Decimal
                Dim strfilter As String = ""
                Dim newTotal As New DataTable

                If ddlContainerType.SelectedValue = "Full Container Load" And ddlType.SelectedValue = "Container" Then
                    containerNo = txtFirst3.Text & "" & txtU.Text & "" & txtLast7.Text
                    strfilter = "Container_No = '" & containerNo & "' AND Size = '" & ddlSize.SelectedValue & "'"
                    Dim foundRows() As DataRow = dtDetail.Select(strfilter)
                    'change next price
                    If foundRows.Length > 0 Then
                        customNextPrice = CDec(ViewState("CustomNextPrice"))
                        truckingEMKLNextPrice = CDec(ViewState("TruckingEMKLNextPrice"))
                        txtTruckingEMKLPrice.Text = CDec(ViewState("TruckingEMKLNextPrice"))
                        txtCustomEMKLPrice.Text = CDec(ViewState("CustomNextPrice"))
                    Else
                        truckingEMKLNextPrice = CDec(txtTruckingEMKLPrice.Text)
                        customNextPrice = CDec(txtCustomEMKLPrice.Text)
                    End If
                    'set filter
                    strfilter = "Container_No = '" & containerNo & "'"
                Else
                    strfilter = "Fk_Destination = '" & ddlDestination.SelectedValue & "'"
                End If

                ' cek item id ready, if not ready add new else update
                If dtDetail.Rows.Count > 1 Then
                    'delete table by fk item lalu insert kembali
                    ' Define the target ID to delete 
                    ' Find the row using the Primary Key
                    Dim targetRow() As DataRow = dtDetail.Select(strfilter)
                    ' Verify a matching row was found before deleting
                    If targetRow.Length > 0 Then
                        If ddlContainerType.SelectedValue = "Full Container Load" And ddlType.SelectedValue = "Container" Then
                            strErrorMessage = "There are already container no"
                            Dim stript = $"vendorChange('{ddlType.SelectedValue}');showMsgWarning('{strErrorMessage}');"
                            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
                            UpdatePanelMessage.Update()
                            Exit Sub
                        End If
                    Else

                        Dim cMsTruckingEMKLPrice As New MsTruckingEMKLPrice
                        Dim cMsCustomEMKLPrice As New MsCustomEMKLPrice
                        If ddlSize.SelectedValue = "40" Then
                            Dim valueExists40 As Boolean = dtDetail.AsEnumerable().Any(Function(row) row.Field(Of String)("Size") = "40")
                            If valueExists40 Then
                                ' Code to execute if value is found
                                'ubah Harga ke harga kedua
                                customNextPrice = CDec(ViewState("CustomNextPrice"))
                                truckingEMKLNextPrice = CDec(ViewState("TruckingEMKLNextPrice"))
                                txtTruckingEMKLPrice.Text = CDec(ViewState("TruckingEMKLNextPrice"))
                                txtCustomEMKLPrice.Text = CDec(ViewState("CustomNextPrice"))
                            Else
                                cMsTruckingEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
                                cMsTruckingEMKLPrice.Size = "40"
                                cMsTruckingEMKLPrice.FkDestination = ddlDestination.SelectedValue
                                cMsTruckingEMKLPrice.Type = ddlType.SelectedValue
                                cMsTruckingEMKLPrice.Uom = ""
                                If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceByFkCustomer(strErrorMessage) Then
                                    truckingEMKLNextPrice = String.Format("{0, 0:n0}", cMsTruckingEMKLPrice.Price)
                                End If

                                cMsCustomEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
                                cMsCustomEMKLPrice.Size = ddlSize.SelectedValue
                                If cMsCustomEMKLPrice.RetrieveCustomEMKLByFkCustomer(strErrorMessage) Then
                                    customNextPrice = String.Format("{0, 0:n0}", cMsCustomEMKLPrice.CustomFirst)
                                End If

                                'jika ada size 20 maka ubah all size 20, ke harga next
                                For Each row As DataRow In dtDetail.Rows
                                    If Not String.IsNullOrWhiteSpace(Convert.ToString(row("Size"))) Then
                                        If row("Size") = "20" Then
                                            cMsTruckingEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
                                            cMsTruckingEMKLPrice.Size = "20"
                                            cMsTruckingEMKLPrice.FkDestination = CInt(row("Fk_Destination"))
                                            cMsTruckingEMKLPrice.Type = ddlType.SelectedValue
                                            cMsTruckingEMKLPrice.Uom = ""
                                            If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceByFkCustomer(strErrorMessage) Then
                                                row("TruckingEMKL_Price") = String.Format("{0, 0:n0}", cMsTruckingEMKLPrice.NextPrice)
                                            End If

                                            cMsCustomEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
                                            cMsCustomEMKLPrice.Size = "20"
                                            If cMsCustomEMKLPrice.RetrieveCustomEMKLByFkCustomer(strErrorMessage) Then
                                                row("CustomEMKL_Price") = String.Format("{0, 0:n0}", cMsCustomEMKLPrice.CustomNext)
                                            End If

                                        End If
                                    End If
                                Next
                            End If
                        Else
                            Dim valueExists40 As Boolean = dtDetail.AsEnumerable().Any(Function(row) row.Field(Of String)("Size") = "40")
                            If valueExists40 Then
                                'size 20 harga seterusnya
                                cMsTruckingEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
                                cMsTruckingEMKLPrice.Size = "20"
                                cMsTruckingEMKLPrice.FkDestination = ddlDestination.SelectedValue
                                cMsTruckingEMKLPrice.Type = ddlType.SelectedValue
                                cMsTruckingEMKLPrice.Uom = ""
                                If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceByFkCustomer(strErrorMessage) Then
                                    truckingEMKLNextPrice = String.Format("{0, 0:n0}", cMsTruckingEMKLPrice.NextPrice)
                                End If

                                cMsCustomEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
                                cMsCustomEMKLPrice.Size = ddlSize.SelectedValue
                                If cMsCustomEMKLPrice.RetrieveCustomEMKLByFkCustomer(strErrorMessage) Then
                                    customNextPrice = String.Format("{0, 0:n0}", cMsCustomEMKLPrice.CustomNext)
                                End If
                            End If
                        End If

                        If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = hdnNo.Value
                        Else
                            dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                        End If
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_No") = Trim(containerNo)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Size") = Trim(ddlSize.SelectedValue)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Volume") = IIf(Trim(txtVolume.Text) = "", 0, txtVolume.Text)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Uom") = ddlUOM.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Vendor") = ddlVendor.SelectedValue
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Trucking_Price") = String.Format("{0, 0:n0}", Trim(txtTruckingPrice.Text))
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("TruckingEMKL_Price") = IIf(ddlSize.SelectedValue = "LCL", String.Format("{0, 0:n0}", txtTruckingEMKLPrice.Text), String.Format("{0, 0:n0}", truckingEMKLNextPrice))
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("CustomEMKL_Price") = String.Format("{0, 0:n0}", customNextPrice)
                        dtDetail.Rows(dtDetail.Rows.Count - 1).Item("BehandleEMKL_Price") = Trim(txtBehandleEMKLPrice.Text)
                        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "hideMsgWarning();", True)
                        UpdatePanelMessage.Update()
                    End If
                Else
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("No") = dtDetail.Rows.Count
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Destination") = ddlDestination.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Type") = ddlType.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Container_No") = Trim(containerNo)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Size") = Trim(ddlSize.SelectedValue)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Volume") = IIf(Trim(txtVolume.Text) = "", 0, txtVolume.Text)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Uom") = ddlUOM.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Fk_Vendor") = ddlVendor.SelectedValue
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("Trucking_Price") = String.Format("{0, 0:n0}", Trim(txtTruckingPrice.Text))
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("TruckingEMKL_Price") = IIf(ddlSize.SelectedValue = "LCL", String.Format("{0, 0:n0}", txtTruckingEMKLPrice.Text), String.Format("{0, 0:n0}", truckingEMKLNextPrice))
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("CustomEMKL_Price") = String.Format("{0, 0:n0}", customNextPrice)
                    dtDetail.Rows(dtDetail.Rows.Count - 1).Item("BehandleEMKL_Price") = Trim(txtBehandleEMKLPrice.Text)
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", "hideMsgWarning();", True)
                    UpdatePanelMessage.Update()
                End If

                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "vendorChange", "enableSaveButton()", True)
                hdnNo.Value = ""
                dtDetail.DefaultView.Sort = "No ASC"
                dtDetail = dtDetail.DefaultView.ToTable()
                ViewState("Detail_Edit.dtDetail") = dtDetail
                rptData.DataSource = dtDetail
                rptData.DataBind()
                dtDetail.Rows.Add()
                txtFirst3.Text = ""
                txtLast7.Text = ""
                txtVolume.Text = ""
                ddlUOM.SelectedValue = ""
                ddlVendor.SelectedValue = "0"
                ddlDestination.SelectedValue = "0"
                ContainerTypeCondition()
                ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "enableSaveButton();$('.select2').select2();changedTrack();iniDatatable();clearPrice();", True)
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
        Dim hdnVendor As HiddenField
        Dim lblType As Label
        Dim lblContainerNo As Label
        Dim lblSize As Label
        Dim lblVolume As Label
        Dim lblUom As Label
        Dim lblTruckingPrice As Label
        Dim lblTruckingEMKLPrice As Label
        Dim lblCustomEMKLPrice As Label
        Dim lblBehandleEMKLPrice As Label
        Dim btnEdit As LinkButton
        Dim btnDelete As LinkButton

        lblNo = e.Item.FindControl("lblNo")
        lblType = e.Item.FindControl("lblType")
        hdnDestination = e.Item.FindControl("hdnDestination")
        hdnVendor = e.Item.FindControl("hdnVendor")
        lblContainerNo = e.Item.FindControl("lblContainerNo")
        lblSize = e.Item.FindControl("lblSize")
        lblVolume = e.Item.FindControl("lblVolume")
        lblUom = e.Item.FindControl("lblUom")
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
            ContainerTypeCondition()
            hdnNo.Value = lblNo.Text
            If Not String.IsNullOrEmpty(lblType.Text) Then
                If lblType.Text = "Container" Then
                    If Not String.IsNullOrEmpty(lblContainerNo.Text) Then
                        txtFirst3.Text = lblContainerNo.Text.Substring(0, 3)
                        txtLast7.Text = Right(lblContainerNo.Text, 7)
                    Else
                        txtFirst3.Text = ""
                        txtLast7.Text = ""
                    End If
                Else
                    Dim stript = $"vendorChange('{ddlType.SelectedValue}');"
                    ScriptManager.RegisterStartupScript(Me, Me.GetType(), "vendorChange", stript, True)
                    UpdatePanel4.Update()
                End If
            End If
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "vendorChange", "disableSaveButton()", True)
            ddlSize.SelectedValue = lblSize.Text
            ddlType.SelectedValue = lblType.Text
            ddlDestination.SelectedValue = hdnDestination.Value
            txtTruckingPrice.Text = String.Format("{0, 0:n0}", lblTruckingPrice.Text)
            txtTruckingEMKLPrice.Text = String.Format("{0, 0:n0}", lblTruckingEMKLPrice.Text)
            txtCustomEMKLPrice.Text = String.Format("{0, 0:n0}", lblCustomEMKLPrice.Text)
            txtBehandleEMKLPrice.Text = String.Format("{0, 0:n0}", lblBehandleEMKLPrice.Text)
            txtVolume.Text = lblVolume.Text
            ddlUOM.SelectedValue = lblUom.Text
            ddlVendor.SelectedValue = hdnVendor.Value
            dtDetail.Rows.RemoveAt(e.Item.ItemIndex)
            ViewState("Detail_Edit.dtDetail") = dtDetail
            rptData.DataSource = dtDetail
            rptData.DataBind()
        Else
            ContainerTypeCondition()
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
            Dim lblVendor As Label
            Dim btnEdit As LinkButton
            Dim btnDelete As LinkButton
            Dim btnPrintSJ As LinkButton
            lblContainerNo = e.Item.FindControl("lblContainerNo")
            lblDestination = e.Item.FindControl("lblDestination")
            lblVendor = e.Item.FindControl("lblVendor")
            btnEdit = e.Item.FindControl("lbEdit")
            btnPrintSJ = e.Item.FindControl("lbSJ")
            btnDelete = e.Item.FindControl("lbDelete")
            lblTruckingPrice = e.Item.FindControl("lblTruckingPrice")
            lblTruckingEMKLPrice = e.Item.FindControl("lblTruckingEMKLPrice")
            lblCustomEMKLPrice = e.Item.FindControl("lblCustomEMKLPrice")
            lblBehandleEMKLPrice = e.Item.FindControl("lblBehandleEMKLPrice")

            Dim hdnDestination As HiddenField
            Dim hdnVendor As HiddenField

            hdnDestination = e.Item.FindControl("hdnDestination")
            hdnVendor = e.Item.FindControl("hdnVendor")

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

            Dim cMsVendor As New MsVendor
            cMsVendor.Pk = IIf(hdnVendor.Value = "", 0, hdnVendor.Value)
            If cMsVendor.RetrieveVendor(strErrorMessage) Then
                lblVendor.Text = cMsVendor.Name
            End If

            If String.IsNullOrEmpty(hdnDestination.Value) Then
                btnDelete.Visible = False
                btnEdit.Visible = False
            End If

            If Not String.IsNullOrWhiteSpace(hdnNo.Value) Then
                btnEdit.Visible = False
            End If

            If isTerbitSJ Then
                btnPrintSJ.Visible = True
            Else
                btnPrintSJ.Visible = False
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

    Private Sub callPrice()
        Dim cMsTruckingPrice As New MsTruckingPrice
        Dim cMsTruckingEMKLPrice As New MsTruckingEMKLPrice
        If ddlDestination.SelectedValue = "0" Then
            Dim stript_ = $"showMsgWarning('No Destination to Selected');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript_, True)
        Else
            'get price
            cMsTruckingPrice.FkCustomerFrom = ddlCustomerFrom.SelectedValue
            cMsTruckingPrice.Size = ddlSize.SelectedValue
            cMsTruckingPrice.FkDestination = ddlDestination.SelectedValue
            If cMsTruckingPrice.RetrieveTruckingPriceByFkCustomer(strErrorMessage) = False Then
                'call error to js
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If

            cMsTruckingEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
            cMsTruckingEMKLPrice.Size = ddlSize.SelectedValue
            cMsTruckingEMKLPrice.FkDestination = ddlDestination.SelectedValue
            cMsTruckingEMKLPrice.Type = ddlType.SelectedValue
            cMsTruckingEMKLPrice.Uom = ddlUOM.SelectedValue
            If cMsTruckingEMKLPrice.RetrieveTruckingEMKLPriceByFkCustomer(strErrorMessage) = False Then
                'call error to js
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If
        End If

        Dim cMsCustomEMKLPrice As New MsCustomEMKLPrice
        cMsCustomEMKLPrice.FkCustomer = ddlCustomerFrom.SelectedValue
        cMsCustomEMKLPrice.Size = ddlSize.SelectedValue
        If cMsCustomEMKLPrice.RetrieveCustomEMKLByFkCustomer(strErrorMessage) = False Then
            'call error to js
            pnlWarning.Visible = True
            lblWarning.Text = strErrorMessage
            Exit Sub
        End If

        Dim cMsBehandle As New MsBehandleEMKLPrice
        cMsBehandle.FkCustomer = ddlCustomerFrom.SelectedValue
        cMsBehandle.Size = ddlSize.SelectedValue
        If ddlTrack.SelectedValue = "Red" Then
            If cMsBehandle.RetrieveBehandleEMKLPriceByFkCustomer(strErrorMessage) = False Then
                'call error to js
                pnlWarning.Visible = True
                lblWarning.Text = strErrorMessage
                Exit Sub
            End If
        End If

        ' cek datatable harga selanjutnya
        Dim dtContainer As New DataTable
        Dim Size As String = ""
        Dim TruckingEMKLPrice As Decimal
        Dim CustomEMKLPrice As Decimal
        dtContainer = ViewState("Detail_Edit.dtDetail")

        'get size
        For Each row As DataRow In dtContainer.Rows
            If Not String.IsNullOrEmpty(row("Size").ToString()) Then
                Size = row("Size").ToString()
            End If
        Next

        TruckingEMKLPrice = cMsTruckingEMKLPrice.Price
        CustomEMKLPrice = cMsCustomEMKLPrice.CustomFirst
        'jika size sama maka harga selanjutnya
        'If cMsTruckingEMKLPrice.Size = Size Then
        '    TruckingEMKLPrice = cMsTruckingEMKLPrice.NextPrice
        '    CustomEMKLPrice = cMsCustomEMKLPrice.CustomNext
        'End If

        _behandlePrice = cMsBehandle.Price
        ViewState("TruckingEMKLPrice") = cMsTruckingEMKLPrice.Price
        ViewState("TruckingEMKLNextPrice") = cMsTruckingEMKLPrice.NextPrice
        ViewState("CustomNextPrice") = cMsCustomEMKLPrice.CustomNext
        ViewState("MinVolume") = cMsTruckingEMKLPrice.MinVolume
        ViewState("Range") = cMsTruckingEMKLPrice.Range
        Dim stript = $"callPrice({cMsTruckingPrice.Price},{cMsTruckingEMKLPrice.Price},{cMsCustomEMKLPrice.CustomFirst},{cMsBehandle.Price});"
        ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", stript, True)
        UpdatePanel1.Update()
    End Sub

    Protected Sub ddlDestination_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlDestination.SelectedIndexChanged
        Try
            callPrice()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanel2.Update()
        End Try
    End Sub
    Protected Sub ddlSize_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlSize.SelectedIndexChanged
        Try
            callPrice()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanel2.Update()
        End Try
    End Sub

    Protected Sub ddlContainerType_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlContainerType.SelectedIndexChanged
        Try
            ContainerTypeCondition()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();changedTrack();", True)
            UpdatePanel2.Update()
        End Try
    End Sub
    Protected Sub ddlType_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlType.SelectedIndexChanged
        Try
            Dim stript = $"vendorChange('{ddlType.SelectedValue}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "vendorChange", stript, True)
            UpdatePanel4.Update()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanel2.Update()
        End Try
    End Sub
    Private Sub ContainerTypeCondition()
        ddlSize.Items.Clear()
        ddlType.Items.Clear()
        If ddlContainerType.SelectedValue = "Full Container Load" Then
            ddlSize.Items.Add(New ListItem("Please Select", "0"))
            ddlSize.Items.Add(New ListItem("20", "20"))
            ddlSize.Items.Add(New ListItem("40", "40"))

            ddlType.Items.Add(New ListItem("Please Select", ""))
            ddlType.Items.Add(New ListItem("Container", "Container"))
            ddlType.Items.Add(New ListItem("Lowbed", "Lowbed"))

            'ddlUOM.Items.Add(New ListItem("Please Select", ""))
            'ddlUOM.Attributes.Add("readonly", "readonly")
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "hideCondition", "hideCondition();changedTrack();", True)
        ElseIf ddlContainerType.SelectedValue = "Less Container Load" Then
            ddlSize.Items.Add(New ListItem("LCL", "LCL"))
            ddlType.Items.Add(New ListItem("Please Select", ""))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "showCondition", "showCondition();changedTrack();", True)
        Else
            ddlSize.Items.Add(New ListItem("", ""))
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "hideCondition", "hideCondition();changedTrack();", True)
        End If

        UpdatePanel1.Update()
        UpdatePanel3.Update()
        UpdatePanel4.Update()
        UpdatePanel6.Update()
    End Sub

    Protected Sub txtVolume_OnTextChanged(sender As Object, e As EventArgs)
        Try
            'callPrice()

            'example :
            ' 1. Tentukan jenis Uom -> Kg
            ' 2. Ambil Min. Volume, harga awal, harga selanjutnya dari database dan Volume dari input 
            ' dari db min. 100 Kg, dari input user 120 Kg, harga awal = 1.000.000, harga Selanjutnya = 500.000
            '3. x = Min. volume, y = volume input, hgA = Harga Awal, hgSel = Harga Selanjutnya ||  x = 100, y = 120, hgA = 100.000, hgSel = 50.000
            '4. Ambil Nilai Range, r = 5
            'sisa qty dari harga awal adalah dibagi range, maka 20/5 = 4 * hgSel = 4 * 500.000 = 2.000.000
            ' Total Harga = 1.000.000 + 2.000.000 = 3.000.000

            'Tentukan Harga Pertama
            Dim MinVolume As Int64
            Dim NextVolume As Int64
            Dim EmklNextPrice As Decimal
            Dim TruckingEmklPrice As Decimal
            MinVolume = CInt(ViewState("MinVolume"))
            NextVolume = CInt(txtVolume.Text) - MinVolume
            'hitung harga awal

            If NextVolume > 0 And MinVolume > 0 Then
                'maka ada hitung next volume 
                EmklNextPrice = (NextVolume / CInt(ViewState("Range"))) * CDec(ViewState("TruckingEMKLNextPrice"))
            End If
            TruckingEmklPrice = String.Format("{0, 0:n0}", CDec(ViewState("TruckingEMKLPrice")) + EmklNextPrice)

            Dim stript = $"changeTruckingEmklPrice('{TruckingEmklPrice}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "EmklPrice", stript, True)
            ContainerTypeCondition()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();changedTrack();", True)
            UpdatePanel2.Update()
        End Try
    End Sub
    Protected Sub ddlUOM_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlUOM.SelectedIndexChanged
        Try
            callPrice()
            ContainerTypeCondition()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanel2.Update()
        End Try
    End Sub

    Protected Sub ddlCustomerFrom_OnSelectedIndexChanged(sender As Object, e As EventArgs) Handles ddlCustomerFrom.SelectedIndexChanged
        Try
            LoadDestinationTruckingEMKLPrice()
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();", True)
            UpdatePanelOrder.Update()
            UpdatePanelDestination.Update()
        Catch ex As Exception
            Dim stript = $"showMsgWarning('{ex.Message}');"
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "msg", stript, True)
            ScriptManager.RegisterStartupScript(Me, Me.GetType(), "combo", "$('.select2').select2();changedTrack();", True)
            UpdatePanelMessage.Update()
        End Try
    End Sub
End Class