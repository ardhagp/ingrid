Namespace UI.Canvas
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FRMdarEditor
        Inherits CMCv.UI.Canvas.FRMstandardFooter

        'Form overrides dispose to clean up the component list.
        <System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(ByVal disposing As Boolean)
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub

        'Required by the Windows Form Designer
        Private components As System.ComponentModel.IContainer

        'NOTE: The following procedure is required by the Windows Form Designer
        'It can be modified using the Windows Form Designer.  
        'Do not modify it using the code editor.
        <System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            components = New ComponentModel.Container()
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRMdarEditor))
            Dim DataGridViewCellStyle7 As DataGridViewCellStyle = New DataGridViewCellStyle()
            Dim DataGridViewCellStyle8 As DataGridViewCellStyle = New DataGridViewCellStyle()
            Dim DataGridViewCellStyle9 As DataGridViewCellStyle = New DataGridViewCellStyle()
            Dim DataGridViewCellStyle10 As DataGridViewCellStyle = New DataGridViewCellStyle()
            Dim DataGridViewCellStyle11 As DataGridViewCellStyle = New DataGridViewCellStyle()
            Dim DataGridViewCellStyle12 As DataGridViewCellStyle = New DataGridViewCellStyle()
            BtnSave = New CMCv.UI.Control.Btn(components)
            BtnCancel = New CMCv.UI.Control.Btn(components)
            CboTemplate = New CMCv.UI.Control.Cbo(components)
            DtpStart = New CMCv.UI.Control.Dtp(components)
            TxtContent = New CMCv.UI.Control.Txt(components)
            CboArea = New CMCv.UI.Control.Cbo(components)
            MebStart = New CMCv.UI.Control.Meb(components)
            BtnGETContent = New CMCv.UI.Control.Btn(components)
            ChkAddNew = New CMCv.UI.Control.Chk(components)
            MebEnd = New CMCv.UI.Control.Meb(components)
            DtpEnd = New CMCv.UI.Control.Dtp(components)
            TxtFeedback = New CMCv.UI.Control.Txt(components)
            OfdPhoto = New OpenFileDialog()
            TbctlAttachment = New CMCv.UI.Control.Tbx(components)
            tpPhotos = New TabPage()
            PnlPhoto = New CMCv.UI.Control.Pnl(components)
            BtnBrowsePhoto = New CMCv.UI.Control.Btn(components)
            PctbxPhoto = New CMCv.UI.Control.Pbx(components)
            DgnPictureList = New CMCv.UI.Control.Dgn(components)
            photo_id = New DataGridViewTextBoxColumn()
            photo_filename = New DataGridViewTextBoxColumn()
            photo_datetime = New DataGridViewTextBoxColumn()
            photo_content = New DataGridViewImageColumn()
            photo_status = New DataGridViewTextBoxColumn()
            photo_uploader = New DataGridViewTextBoxColumn()
            photo_delete = New DataGridViewButtonColumn()
            BtnPeekPhoto = New CMCv.UI.Control.Btn(components)
            TxtPhotoPath = New CMCv.UI.Control.Txt(components)
            BtnAddPhoto = New CMCv.UI.Control.Btn(components)
            tpFiles = New TabPage()
            PnlFile = New CMCv.UI.Control.Pnl(components)
            BtnBrowseFile = New CMCv.UI.Control.Btn(components)
            DgnFileList = New CMCv.UI.Control.Dgn(components)
            file_id = New DataGridViewTextBoxColumn()
            file_filename = New DataGridViewTextBoxColumn()
            file_tag = New DataGridViewTextBoxColumn()
            file_datetime = New DataGridViewTextBoxColumn()
            file_content = New DataGridViewTextBoxColumn()
            file_status = New DataGridViewTextBoxColumn()
            file_uploader = New DataGridViewTextBoxColumn()
            file_delete = New DataGridViewButtonColumn()
            CboFileTag = New CMCv.UI.Control.Cbo(components)
            TxtFilePath = New CMCv.UI.Control.Txt(components)
            BtnAddFile = New CMCv.UI.Control.Btn(components)
            BtnPeekFile = New CMCv.UI.Control.Btn(components)
            ofdFile = New OpenFileDialog()
            ULbl1 = New CMCv.UI.Control.ULbl()
            ULbl2 = New CMCv.UI.Control.ULbl()
            ULbl3 = New CMCv.UI.Control.ULbl()
            ULbl4 = New CMCv.UI.Control.ULbl()
            ULbl5 = New CMCv.UI.Control.ULbl()
            ULbl6 = New CMCv.UI.Control.ULbl()
            ULbl7 = New CMCv.UI.Control.ULbl()
            PnlBottomButton.SuspendLayout()
            CType(SLFLogo, ComponentModel.ISupportInitialize).BeginInit()
            pnl_.SuspendLayout()
            XOPanel.SuspendLayout()
            CType(XOLogoBackground, ComponentModel.ISupportInitialize).BeginInit()
            CType(XOLogo, ComponentModel.ISupportInitialize).BeginInit()
            TbctlAttachment.SuspendLayout()
            tpPhotos.SuspendLayout()
            PnlPhoto.SuspendLayout()
            CType(PctbxPhoto, ComponentModel.ISupportInitialize).BeginInit()
            CType(DgnPictureList, ComponentModel.ISupportInitialize).BeginInit()
            tpFiles.SuspendLayout()
            PnlFile.SuspendLayout()
            CType(DgnFileList, ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()
            ' 
            ' PnlBottomButton
            ' 
            PnlBottomButton.Controls.Add(ChkAddNew)
            PnlBottomButton.Controls.Add(BtnCancel)
            PnlBottomButton.Controls.Add(BtnSave)
            PnlBottomButton.Location = New Point(0, 1030)
            PnlBottomButton.Margin = New Padding(7, 5, 7, 5)
            PnlBottomButton.Size = New Size(1173, 97)
            PnlBottomButton.Controls.SetChildIndex(BtnSave, 0)
            PnlBottomButton.Controls.SetChildIndex(BtnCancel, 0)
            PnlBottomButton.Controls.SetChildIndex(ChkAddNew, 0)
            ' 
            ' XOSubtitle
            ' 
            XOSubtitle.Location = New Point(117, 62)
            XOSubtitle.Size = New Size(1068, 25)
            ' 
            ' XOFormTitle
            ' 
            XOFormTitle.Size = New Size(1097, 48)
            ' 
            ' pnl_
            ' 
            pnl_.Margin = New Padding(7, 5, 7, 5)
            pnl_.Size = New Size(1199, 110)
            ' 
            ' XOPanel
            ' 
            XOPanel.AutoScroll = True
            XOPanel.AutoScrollMinSize = New Size(1, 1)
            XOPanel.Controls.Add(ULbl7)
            XOPanel.Controls.Add(ULbl6)
            XOPanel.Controls.Add(ULbl5)
            XOPanel.Controls.Add(ULbl4)
            XOPanel.Controls.Add(ULbl3)
            XOPanel.Controls.Add(ULbl2)
            XOPanel.Controls.Add(ULbl1)
            XOPanel.Controls.Add(TbctlAttachment)
            XOPanel.Controls.Add(TxtFeedback)
            XOPanel.Controls.Add(MebEnd)
            XOPanel.Controls.Add(DtpEnd)
            XOPanel.Controls.Add(BtnGETContent)
            XOPanel.Controls.Add(MebStart)
            XOPanel.Controls.Add(CboArea)
            XOPanel.Controls.Add(TxtContent)
            XOPanel.Controls.Add(DtpStart)
            XOPanel.Controls.Add(CboTemplate)
            XOPanel.Margin = New Padding(7, 5, 7, 5)
            XOPanel.Size = New Size(1199, 1038)
            XOPanel.Controls.SetChildIndex(CboTemplate, 0)
            XOPanel.Controls.SetChildIndex(DtpStart, 0)
            XOPanel.Controls.SetChildIndex(TxtContent, 0)
            XOPanel.Controls.SetChildIndex(CboArea, 0)
            XOPanel.Controls.SetChildIndex(MebStart, 0)
            XOPanel.Controls.SetChildIndex(BtnGETContent, 0)
            XOPanel.Controls.SetChildIndex(DtpEnd, 0)
            XOPanel.Controls.SetChildIndex(MebEnd, 0)
            XOPanel.Controls.SetChildIndex(TxtFeedback, 0)
            XOPanel.Controls.SetChildIndex(TbctlAttachment, 0)
            XOPanel.Controls.SetChildIndex(PnlBottomButton, 0)
            XOPanel.Controls.SetChildIndex(ULbl1, 0)
            XOPanel.Controls.SetChildIndex(ULbl2, 0)
            XOPanel.Controls.SetChildIndex(ULbl3, 0)
            XOPanel.Controls.SetChildIndex(ULbl4, 0)
            XOPanel.Controls.SetChildIndex(ULbl5, 0)
            XOPanel.Controls.SetChildIndex(ULbl6, 0)
            XOPanel.Controls.SetChildIndex(ULbl7, 0)
            ' 
            ' BtnSave
            ' 
            BtnSave.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            BtnSave.BackColor = Color.LimeGreen
            BtnSave.Cursor = Cursors.Hand
            BtnSave.FlatAppearance.BorderColor = Color.FromArgb(CByte(50), CByte(145), CByte(50))
            BtnSave.FlatAppearance.BorderSize = 2
            BtnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(70), CByte(225), CByte(70))
            BtnSave.FlatStyle = FlatStyle.Flat
            BtnSave.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnSave.ForeColor = Color.White
            BtnSave.Location = New Point(809, 13)
            BtnSave.Margin = New Padding(6, 5, 6, 5)
            BtnSave.Name = "BtnSave"
            BtnSave.Size = New Size(167, 77)
            BtnSave.TabIndex = 600
            BtnSave.Text = "&Save"
            BtnSave.UseVisualStyleBackColor = False
            BtnSave.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Yes
            BtnSave.XOShowBorderOnFocus = False
            BtnSave.XOValidateAllInput = False
            BtnSave.XOValidateAllInputTag = Nothing
            ' 
            ' BtnCancel
            ' 
            BtnCancel.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            BtnCancel.BackColor = Color.Red
            BtnCancel.Cursor = Cursors.Hand
            BtnCancel.FlatAppearance.BorderColor = Color.FromArgb(CByte(195), CByte(0), CByte(0))
            BtnCancel.FlatAppearance.BorderSize = 2
            BtnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(255), CByte(20), CByte(20))
            BtnCancel.FlatStyle = FlatStyle.Flat
            BtnCancel.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnCancel.ForeColor = Color.White
            BtnCancel.Location = New Point(986, 13)
            BtnCancel.Margin = New Padding(6, 5, 6, 5)
            BtnCancel.Name = "BtnCancel"
            BtnCancel.Size = New Size(167, 77)
            BtnCancel.TabIndex = 602
            BtnCancel.Text = "&Close"
            BtnCancel.UseVisualStyleBackColor = False
            BtnCancel.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.No
            BtnCancel.XOShowBorderOnFocus = False
            BtnCancel.XOValidateAllInput = False
            BtnCancel.XOValidateAllInputTag = Nothing
            ' 
            ' CboTemplate
            ' 
            CboTemplate.DropDownStyle = ComboBoxStyle.DropDownList
            CboTemplate.DropDownWidth = 350
            CboTemplate.FlatStyle = FlatStyle.Flat
            CboTemplate.Font = New Font("Segoe UI", 12F)
            CboTemplate.FormattingEnabled = True
            CboTemplate.Location = New Point(280, 222)
            CboTemplate.Margin = New Padding(6, 5, 6, 5)
            CboTemplate.Name = "CboTemplate"
            CboTemplate.Size = New Size(694, 40)
            CboTemplate.TabIndex = 5
            CboTemplate.XOLinkedLabel = Nothing
            ' 
            ' DtpStart
            ' 
            DtpStart.CustomFormat = "dd MMMM yyyy"
            DtpStart.Font = New Font("Segoe UI", 12F)
            DtpStart.Format = DateTimePickerFormat.Custom
            DtpStart.Location = New Point(280, 20)
            DtpStart.Margin = New Padding(6, 5, 6, 5)
            DtpStart.MaxDate = New Date(2026, 6, 13, 0, 0, 0, 0)
            DtpStart.MinDate = New Date(1916, 6, 13, 0, 0, 0, 0)
            DtpStart.Name = "DtpStart"
            DtpStart.Size = New Size(291, 39)
            DtpStart.TabIndex = 0
            DtpStart.Value = New Date(2026, 6, 13, 0, 0, 0, 0)
            DtpStart.XOLinkedLabel = Nothing
            DtpStart.XOResetOnDisabled = False
            ' 
            ' TxtContent
            ' 
            TxtContent.Font = New Font("Segoe UI", 12F)
            TxtContent.Location = New Point(280, 288)
            TxtContent.Margin = New Padding(6, 5, 6, 5)
            TxtContent.MaxLength = 99999999
            TxtContent.Multiline = True
            TxtContent.Name = "TxtContent"
            TxtContent.ScrollBars = ScrollBars.Vertical
            TxtContent.Size = New Size(873, 227)
            TxtContent.TabIndex = 7
            TxtContent.Tag = "txt"
            TxtContent.XOAutoTrim = True
            TxtContent.XOHighlightColor = Color.LightYellow
            TxtContent.XOHighlightOnFocus = True
            TxtContent.XOIsBlank = True
            TxtContent.XOIsMandatory = True
            TxtContent.XOIsPlaceholder = False
            TxtContent.XOIsReplaceEmptyString = False
            TxtContent.XOIsSearch = False
            TxtContent.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.UPPERCASE
            TxtContent.XOLinkedButton = Nothing
            TxtContent.XOLinkedLabel = Nothing
            TxtContent.XOMandatoryBgColor = Color.LightPink
            TxtContent.XOMandatoryBgColorDefault = Color.White
            TxtContent.XOMandatoryMessage = Nothing
            TxtContent.XOPasswordLengthMin = 8
            TxtContent.XOPasswordStrengthCalc = False
            TxtContent.XOPasswordStrengthScore = 0
            TxtContent.XOPasswordStrengthText = Nothing
            TxtContent.XOPlaceholderText = "Type then press Enter"
            TxtContent.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtContent.XOSelectOnFocus = False
            TxtContent.XOSqlText = Nothing
            ' 
            ' CboArea
            ' 
            CboArea.DropDownStyle = ComboBoxStyle.DropDownList
            CboArea.DropDownWidth = 350
            CboArea.FlatStyle = FlatStyle.Flat
            CboArea.Font = New Font("Segoe UI", 12F)
            CboArea.FormattingEnabled = True
            CboArea.Location = New Point(280, 153)
            CboArea.Margin = New Padding(6, 5, 6, 5)
            CboArea.Name = "CboArea"
            CboArea.Size = New Size(694, 40)
            CboArea.TabIndex = 4
            CboArea.XOLinkedLabel = Nothing
            ' 
            ' MebStart
            ' 
            MebStart.AsciiOnly = True
            MebStart.Font = New Font("Segoe UI", 12F)
            MebStart.Location = New Point(583, 20)
            MebStart.Margin = New Padding(6, 5, 6, 5)
            MebStart.Mask = "00:00"
            MebStart.Name = "MebStart"
            MebStart.Size = New Size(78, 39)
            MebStart.TabIndex = 1
            MebStart.TextAlign = HorizontalAlignment.Center
            MebStart.ValidatingType = GetType(Date)
            MebStart.XOHighlightColor = Color.LightYellow
            MebStart.XOHighlightOnFocus = True
            MebStart.XOIsMandatory = True
            MebStart.XOMandatoryBgColor = Color.LightPink
            MebStart.XOMandatoryBgColorDefault = Color.White
            MebStart.XOSelectOnFocus = True
            ' 
            ' BtnGETContent
            ' 
            BtnGETContent.BackColor = Color.RoyalBlue
            BtnGETContent.Cursor = Cursors.Hand
            BtnGETContent.FlatAppearance.BorderColor = Color.FromArgb(CByte(5), CByte(45), CByte(165))
            BtnGETContent.FlatAppearance.BorderSize = 2
            BtnGETContent.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(85), CByte(125), CByte(245))
            BtnGETContent.FlatStyle = FlatStyle.Flat
            BtnGETContent.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnGETContent.ForeColor = Color.White
            BtnGETContent.Location = New Point(986, 201)
            BtnGETContent.Margin = New Padding(6, 5, 6, 5)
            BtnGETContent.Name = "BtnGETContent"
            BtnGETContent.Size = New Size(167, 77)
            BtnGETContent.TabIndex = 6
            BtnGETContent.Text = "Apply"
            BtnGETContent.UseVisualStyleBackColor = False
            BtnGETContent.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Default
            BtnGETContent.XOShowBorderOnFocus = False
            BtnGETContent.XOValidateAllInput = False
            BtnGETContent.XOValidateAllInputTag = Nothing
            ' 
            ' ChkAddNew
            ' 
            ChkAddNew.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            ChkAddNew.AutoSize = True
            ChkAddNew.BackColor = Color.FromArgb(CByte(12), CByte(18), CByte(40))
            ChkAddNew.FlatStyle = FlatStyle.Flat
            ChkAddNew.Font = New Font("Segoe UI", 12F)
            ChkAddNew.ForeColor = Color.Tomato
            ChkAddNew.Location = New Point(578, 28)
            ChkAddNew.Margin = New Padding(6, 5, 6, 5)
            ChkAddNew.Name = "ChkAddNew"
            ChkAddNew.Size = New Size(221, 36)
            ChkAddNew.TabIndex = 601
            ChkAddNew.Text = "Add new on Save"
            ChkAddNew.UseVisualStyleBackColor = False
            ChkAddNew.XOCheckColor = Color.Empty
            ' 
            ' MebEnd
            ' 
            MebEnd.AsciiOnly = True
            MebEnd.Font = New Font("Segoe UI", 12F)
            MebEnd.Location = New Point(583, 87)
            MebEnd.Margin = New Padding(6, 5, 6, 5)
            MebEnd.Mask = "00:00"
            MebEnd.Name = "MebEnd"
            MebEnd.Size = New Size(78, 39)
            MebEnd.TabIndex = 3
            MebEnd.TextAlign = HorizontalAlignment.Center
            MebEnd.ValidatingType = GetType(Date)
            MebEnd.XOHighlightColor = Color.LightYellow
            MebEnd.XOHighlightOnFocus = True
            MebEnd.XOIsMandatory = True
            MebEnd.XOMandatoryBgColor = Color.LightPink
            MebEnd.XOMandatoryBgColorDefault = Color.White
            MebEnd.XOSelectOnFocus = True
            ' 
            ' DtpEnd
            ' 
            DtpEnd.CustomFormat = "dd MMMM yyyy"
            DtpEnd.Font = New Font("Segoe UI", 12F)
            DtpEnd.Format = DateTimePickerFormat.Custom
            DtpEnd.Location = New Point(280, 87)
            DtpEnd.Margin = New Padding(6, 5, 6, 5)
            DtpEnd.MaxDate = New Date(2026, 6, 13, 0, 0, 0, 0)
            DtpEnd.MinDate = New Date(1916, 6, 13, 0, 0, 0, 0)
            DtpEnd.Name = "DtpEnd"
            DtpEnd.Size = New Size(291, 39)
            DtpEnd.TabIndex = 2
            DtpEnd.Value = New Date(2026, 6, 13, 0, 0, 0, 0)
            DtpEnd.XOLinkedLabel = Nothing
            DtpEnd.XOResetOnDisabled = False
            ' 
            ' TxtFeedback
            ' 
            TxtFeedback.Font = New Font("Segoe UI", 12F)
            TxtFeedback.Location = New Point(280, 530)
            TxtFeedback.Margin = New Padding(6, 5, 6, 5)
            TxtFeedback.MaxLength = 255
            TxtFeedback.Multiline = True
            TxtFeedback.Name = "TxtFeedback"
            TxtFeedback.ScrollBars = ScrollBars.Vertical
            TxtFeedback.Size = New Size(873, 116)
            TxtFeedback.TabIndex = 8
            TxtFeedback.Tag = "txt"
            TxtFeedback.XOAutoTrim = True
            TxtFeedback.XOHighlightColor = Color.LightYellow
            TxtFeedback.XOHighlightOnFocus = True
            TxtFeedback.XOIsBlank = True
            TxtFeedback.XOIsMandatory = False
            TxtFeedback.XOIsPlaceholder = False
            TxtFeedback.XOIsReplaceEmptyString = False
            TxtFeedback.XOIsSearch = False
            TxtFeedback.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.UPPERCASE
            TxtFeedback.XOLinkedButton = Nothing
            TxtFeedback.XOLinkedLabel = Nothing
            TxtFeedback.XOMandatoryBgColor = Color.LightPink
            TxtFeedback.XOMandatoryBgColorDefault = Color.White
            TxtFeedback.XOMandatoryMessage = Nothing
            TxtFeedback.XOPasswordLengthMin = 8
            TxtFeedback.XOPasswordStrengthCalc = False
            TxtFeedback.XOPasswordStrengthScore = 0
            TxtFeedback.XOPasswordStrengthText = Nothing
            TxtFeedback.XOPlaceholderText = "Type then press Enter"
            TxtFeedback.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtFeedback.XOSelectOnFocus = False
            TxtFeedback.XOSqlText = ""
            ' 
            ' OfdPhoto
            ' 
            OfdPhoto.FileName = "OpenFileDialog1"
            ' 
            ' TbctlAttachment
            ' 
            TbctlAttachment.Controls.Add(tpPhotos)
            TbctlAttachment.Controls.Add(tpFiles)
            TbctlAttachment.Font = New Font("Segoe UI", 12F)
            TbctlAttachment.Location = New Point(280, 662)
            TbctlAttachment.Margin = New Padding(6, 5, 6, 5)
            TbctlAttachment.Name = "TbctlAttachment"
            TbctlAttachment.SelectedIndex = 0
            TbctlAttachment.Size = New Size(873, 368)
            TbctlAttachment.TabIndex = 1002
            ' 
            ' tpPhotos
            ' 
            tpPhotos.AutoScroll = True
            tpPhotos.AutoScrollMinSize = New Size(1, 1)
            tpPhotos.Controls.Add(PnlPhoto)
            tpPhotos.Location = New Point(4, 41)
            tpPhotos.Margin = New Padding(6, 5, 6, 5)
            tpPhotos.Name = "tpPhotos"
            tpPhotos.Padding = New Padding(6, 5, 6, 5)
            tpPhotos.Size = New Size(865, 323)
            tpPhotos.TabIndex = 0
            tpPhotos.Text = "PHOTOS"
            tpPhotos.UseVisualStyleBackColor = True
            ' 
            ' PnlPhoto
            ' 
            PnlPhoto.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            PnlPhoto.Controls.Add(BtnBrowsePhoto)
            PnlPhoto.Controls.Add(PctbxPhoto)
            PnlPhoto.Controls.Add(DgnPictureList)
            PnlPhoto.Controls.Add(BtnPeekPhoto)
            PnlPhoto.Controls.Add(TxtPhotoPath)
            PnlPhoto.Controls.Add(BtnAddPhoto)
            PnlPhoto.Dock = DockStyle.Fill
            PnlPhoto.Location = New Point(6, 5)
            PnlPhoto.Margin = New Padding(6, 5, 6, 5)
            PnlPhoto.Name = "PnlPhoto"
            PnlPhoto.Size = New Size(853, 313)
            PnlPhoto.TabIndex = 11
            ' 
            ' BtnBrowsePhoto
            ' 
            BtnBrowsePhoto.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnBrowsePhoto.Cursor = Cursors.Hand
            BtnBrowsePhoto.FlatAppearance.BorderColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnBrowsePhoto.FlatAppearance.BorderSize = 2
            BtnBrowsePhoto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(31), CByte(48), CByte(65))
            BtnBrowsePhoto.FlatStyle = FlatStyle.Flat
            BtnBrowsePhoto.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnBrowsePhoto.ForeColor = Color.White
            BtnBrowsePhoto.Location = New Point(6, 8)
            BtnBrowsePhoto.Margin = New Padding(6, 5, 6, 5)
            BtnBrowsePhoto.Name = "BtnBrowsePhoto"
            BtnBrowsePhoto.Size = New Size(54, 55)
            BtnBrowsePhoto.TabIndex = 5
            BtnBrowsePhoto.UseVisualStyleBackColor = False
            BtnBrowsePhoto.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Custom
            BtnBrowsePhoto.XOShowBorderOnFocus = True
            BtnBrowsePhoto.XOValidateAllInput = False
            BtnBrowsePhoto.XOValidateAllInputTag = Nothing
            ' 
            ' PctbxPhoto
            ' 
            PctbxPhoto.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Right
            PctbxPhoto.BackColor = Color.DarkSlateGray
            PctbxPhoto.BackgroundImageLayout = ImageLayout.Zoom
            PctbxPhoto.ErrorImage = CType(resources.GetObject("PctbxPhoto.ErrorImage"), Image)
            PctbxPhoto.InitialImage = CType(resources.GetObject("PctbxPhoto.InitialImage"), Image)
            PctbxPhoto.Location = New Point(579, 5)
            PctbxPhoto.Margin = New Padding(6, 5, 6, 5)
            PctbxPhoto.Name = "PctbxPhoto"
            PctbxPhoto.Size = New Size(269, 308)
            PctbxPhoto.SizeMode = PictureBoxSizeMode.Zoom
            PctbxPhoto.TabIndex = 6
            PctbxPhoto.TabStop = False
            PctbxPhoto.XOBorderColor = Color.DodgerBlue
            PctbxPhoto.XOShowBorder = False
            ' 
            ' DgnPictureList
            ' 
            DgnPictureList.AllowUserToAddRows = False
            DgnPictureList.AllowUserToDeleteRows = False
            DgnPictureList.AllowUserToResizeRows = False
            DataGridViewCellStyle7.BackColor = Color.FromArgb(CByte(243), CByte(234), CByte(154))
            DgnPictureList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle7
            DgnPictureList.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            DgnPictureList.BackgroundColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            DgnPictureList.BorderStyle = BorderStyle.None
            DgnPictureList.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            DgnPictureList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            DataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle8.BackColor = Color.YellowGreen
            DataGridViewCellStyle8.Font = New Font("Verdana", 8F)
            DataGridViewCellStyle8.ForeColor = SystemColors.WindowText
            DataGridViewCellStyle8.SelectionBackColor = Color.YellowGreen
            DataGridViewCellStyle8.SelectionForeColor = Color.Black
            DataGridViewCellStyle8.WrapMode = DataGridViewTriState.True
            DgnPictureList.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle8
            DgnPictureList.ColumnHeadersHeight = 43
            DgnPictureList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            DgnPictureList.Columns.AddRange(New DataGridViewColumn() {photo_id, photo_filename, photo_datetime, photo_content, photo_status, photo_uploader, photo_delete})
            DgnPictureList.EnableHeadersVisualStyles = False
            DgnPictureList.Font = New Font("Verdana", 8F)
            DgnPictureList.Location = New Point(6, 73)
            DgnPictureList.Margin = New Padding(6, 5, 6, 5)
            DgnPictureList.MultiSelect = False
            DgnPictureList.Name = "DgnPictureList"
            DgnPictureList.ReadOnly = True
            DgnPictureList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            DataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle9.BackColor = Color.YellowGreen
            DataGridViewCellStyle9.Font = New Font("Verdana", 8F)
            DataGridViewCellStyle9.ForeColor = SystemColors.WindowText
            DataGridViewCellStyle9.SelectionBackColor = Color.Yellow
            DataGridViewCellStyle9.SelectionForeColor = Color.Black
            DataGridViewCellStyle9.WrapMode = DataGridViewTriState.True
            DgnPictureList.RowHeadersDefaultCellStyle = DataGridViewCellStyle9
            DgnPictureList.RowHeadersWidth = 62
            DgnPictureList.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
            DgnPictureList.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            DgnPictureList.Size = New Size(565, 235)
            DgnPictureList.StandardTab = True
            DgnPictureList.TabIndex = 10
            DgnPictureList.XOIsGroupFirstRow = False
            DgnPictureList.XOIsShowRowNumber = True
            ' 
            ' photo_id
            ' 
            photo_id.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            photo_id.DataPropertyName = "file_id"
            photo_id.HeaderText = "ID"
            photo_id.MinimumWidth = 8
            photo_id.Name = "photo_id"
            photo_id.ReadOnly = True
            photo_id.SortMode = DataGridViewColumnSortMode.Programmatic
            photo_id.Visible = False
            ' 
            ' photo_filename
            ' 
            photo_filename.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            photo_filename.DataPropertyName = "file_filename"
            photo_filename.HeaderText = "File Name"
            photo_filename.MinimumWidth = 8
            photo_filename.Name = "photo_filename"
            photo_filename.ReadOnly = True
            ' 
            ' photo_datetime
            ' 
            photo_datetime.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            photo_datetime.DataPropertyName = "file_datetime"
            photo_datetime.HeaderText = "Date Added"
            photo_datetime.MinimumWidth = 8
            photo_datetime.Name = "photo_datetime"
            photo_datetime.ReadOnly = True
            photo_datetime.SortMode = DataGridViewColumnSortMode.Programmatic
            photo_datetime.Width = 127
            ' 
            ' photo_content
            ' 
            photo_content.DataPropertyName = "file_content"
            photo_content.HeaderText = "Photo"
            photo_content.MinimumWidth = 8
            photo_content.Name = "photo_content"
            photo_content.ReadOnly = True
            photo_content.SortMode = DataGridViewColumnSortMode.Programmatic
            photo_content.Visible = False
            photo_content.Width = 150
            ' 
            ' photo_status
            ' 
            photo_status.DataPropertyName = "file_status"
            photo_status.HeaderText = "Status"
            photo_status.MinimumWidth = 8
            photo_status.Name = "photo_status"
            photo_status.ReadOnly = True
            photo_status.SortMode = DataGridViewColumnSortMode.NotSortable
            photo_status.Visible = False
            photo_status.Width = 150
            ' 
            ' photo_uploader
            ' 
            photo_uploader.DataPropertyName = "file_uploader"
            photo_uploader.HeaderText = "Uploader"
            photo_uploader.MinimumWidth = 8
            photo_uploader.Name = "photo_uploader"
            photo_uploader.ReadOnly = True
            photo_uploader.SortMode = DataGridViewColumnSortMode.Programmatic
            photo_uploader.Visible = False
            photo_uploader.Width = 150
            ' 
            ' photo_delete
            ' 
            photo_delete.DataPropertyName = "file_delete"
            photo_delete.HeaderText = ""
            photo_delete.MinimumWidth = 8
            photo_delete.Name = "photo_delete"
            photo_delete.ReadOnly = True
            photo_delete.Text = "🗑"
            photo_delete.ToolTipText = "Delete"
            photo_delete.UseColumnTextForButtonValue = True
            photo_delete.Width = 19
            ' 
            ' BtnPeekPhoto
            ' 
            BtnPeekPhoto.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnPeekPhoto.Cursor = Cursors.Hand
            BtnPeekPhoto.FlatAppearance.BorderColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnPeekPhoto.FlatAppearance.BorderSize = 2
            BtnPeekPhoto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(31), CByte(48), CByte(65))
            BtnPeekPhoto.FlatStyle = FlatStyle.Flat
            BtnPeekPhoto.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnPeekPhoto.ForeColor = Color.White
            BtnPeekPhoto.Location = New Point(453, 5)
            BtnPeekPhoto.Margin = New Padding(6, 5, 6, 5)
            BtnPeekPhoto.Name = "BtnPeekPhoto"
            BtnPeekPhoto.Size = New Size(54, 55)
            BtnPeekPhoto.TabIndex = 8
            BtnPeekPhoto.UseVisualStyleBackColor = False
            BtnPeekPhoto.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Custom
            BtnPeekPhoto.XOShowBorderOnFocus = True
            BtnPeekPhoto.XOValidateAllInput = False
            BtnPeekPhoto.XOValidateAllInputTag = Nothing
            ' 
            ' TxtPhotoPath
            ' 
            TxtPhotoPath.Font = New Font("Segoe UI", 12F)
            TxtPhotoPath.Location = New Point(70, 16)
            TxtPhotoPath.Margin = New Padding(6, 5, 6, 5)
            TxtPhotoPath.MaxLength = 255
            TxtPhotoPath.Name = "TxtPhotoPath"
            TxtPhotoPath.ReadOnly = True
            TxtPhotoPath.Size = New Size(371, 39)
            TxtPhotoPath.TabIndex = 7
            TxtPhotoPath.Tag = "txt"
            TxtPhotoPath.XOAutoTrim = False
            TxtPhotoPath.XOHighlightColor = Color.LightYellow
            TxtPhotoPath.XOHighlightOnFocus = False
            TxtPhotoPath.XOIsBlank = True
            TxtPhotoPath.XOIsMandatory = False
            TxtPhotoPath.XOIsPlaceholder = False
            TxtPhotoPath.XOIsReplaceEmptyString = False
            TxtPhotoPath.XOIsSearch = False
            TxtPhotoPath.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtPhotoPath.XOLinkedButton = Nothing
            TxtPhotoPath.XOLinkedLabel = Nothing
            TxtPhotoPath.XOMandatoryBgColor = Color.LightPink
            TxtPhotoPath.XOMandatoryBgColorDefault = Color.White
            TxtPhotoPath.XOMandatoryMessage = Nothing
            TxtPhotoPath.XOPasswordLengthMin = 8
            TxtPhotoPath.XOPasswordStrengthCalc = False
            TxtPhotoPath.XOPasswordStrengthScore = 0
            TxtPhotoPath.XOPasswordStrengthText = Nothing
            TxtPhotoPath.XOPlaceholderText = "Type then press Enter"
            TxtPhotoPath.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtPhotoPath.XOSelectOnFocus = False
            TxtPhotoPath.XOSqlText = ""
            ' 
            ' BtnAddPhoto
            ' 
            BtnAddPhoto.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnAddPhoto.Cursor = Cursors.Hand
            BtnAddPhoto.FlatAppearance.BorderColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnAddPhoto.FlatAppearance.BorderSize = 2
            BtnAddPhoto.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(31), CByte(48), CByte(65))
            BtnAddPhoto.FlatStyle = FlatStyle.Flat
            BtnAddPhoto.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnAddPhoto.ForeColor = Color.White
            BtnAddPhoto.Location = New Point(519, 8)
            BtnAddPhoto.Margin = New Padding(6, 5, 6, 5)
            BtnAddPhoto.Name = "BtnAddPhoto"
            BtnAddPhoto.Size = New Size(54, 55)
            BtnAddPhoto.TabIndex = 9
            BtnAddPhoto.UseVisualStyleBackColor = False
            BtnAddPhoto.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Custom
            BtnAddPhoto.XOShowBorderOnFocus = True
            BtnAddPhoto.XOValidateAllInput = False
            BtnAddPhoto.XOValidateAllInputTag = Nothing
            ' 
            ' tpFiles
            ' 
            tpFiles.Controls.Add(PnlFile)
            tpFiles.Location = New Point(4, 41)
            tpFiles.Margin = New Padding(6, 5, 6, 5)
            tpFiles.Name = "tpFiles"
            tpFiles.Padding = New Padding(6, 5, 6, 5)
            tpFiles.Size = New Size(841, 323)
            tpFiles.TabIndex = 1
            tpFiles.Text = "PDF"
            tpFiles.UseVisualStyleBackColor = True
            ' 
            ' PnlFile
            ' 
            PnlFile.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            PnlFile.Controls.Add(BtnBrowseFile)
            PnlFile.Controls.Add(DgnFileList)
            PnlFile.Controls.Add(CboFileTag)
            PnlFile.Controls.Add(TxtFilePath)
            PnlFile.Controls.Add(BtnAddFile)
            PnlFile.Controls.Add(BtnPeekFile)
            PnlFile.Dock = DockStyle.Fill
            PnlFile.Location = New Point(6, 5)
            PnlFile.Margin = New Padding(6, 5, 6, 5)
            PnlFile.Name = "PnlFile"
            PnlFile.Size = New Size(829, 313)
            PnlFile.TabIndex = 16
            ' 
            ' BtnBrowseFile
            ' 
            BtnBrowseFile.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnBrowseFile.Cursor = Cursors.Hand
            BtnBrowseFile.FlatAppearance.BorderColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnBrowseFile.FlatAppearance.BorderSize = 2
            BtnBrowseFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(31), CByte(48), CByte(65))
            BtnBrowseFile.FlatStyle = FlatStyle.Flat
            BtnBrowseFile.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnBrowseFile.ForeColor = Color.White
            BtnBrowseFile.Location = New Point(6, 8)
            BtnBrowseFile.Margin = New Padding(6, 5, 6, 5)
            BtnBrowseFile.Name = "BtnBrowseFile"
            BtnBrowseFile.Size = New Size(54, 55)
            BtnBrowseFile.TabIndex = 10
            BtnBrowseFile.UseVisualStyleBackColor = False
            BtnBrowseFile.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Custom
            BtnBrowseFile.XOShowBorderOnFocus = True
            BtnBrowseFile.XOValidateAllInput = False
            BtnBrowseFile.XOValidateAllInputTag = Nothing
            ' 
            ' DgnFileList
            ' 
            DgnFileList.AllowUserToAddRows = False
            DgnFileList.AllowUserToDeleteRows = False
            DgnFileList.AllowUserToResizeRows = False
            DataGridViewCellStyle10.BackColor = Color.FromArgb(CByte(207), CByte(242), CByte(155))
            DgnFileList.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle10
            DgnFileList.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            DgnFileList.BackgroundColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            DgnFileList.BorderStyle = BorderStyle.None
            DgnFileList.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal
            DgnFileList.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            DataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle11.BackColor = Color.YellowGreen
            DataGridViewCellStyle11.Font = New Font("Verdana", 8F)
            DataGridViewCellStyle11.ForeColor = SystemColors.WindowText
            DataGridViewCellStyle11.SelectionBackColor = Color.YellowGreen
            DataGridViewCellStyle11.SelectionForeColor = Color.Black
            DataGridViewCellStyle11.WrapMode = DataGridViewTriState.True
            DgnFileList.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle11
            DgnFileList.ColumnHeadersHeight = 43
            DgnFileList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            DgnFileList.Columns.AddRange(New DataGridViewColumn() {file_id, file_filename, file_tag, file_datetime, file_content, file_status, file_uploader, file_delete})
            DgnFileList.EnableHeadersVisualStyles = False
            DgnFileList.Font = New Font("Verdana", 8F)
            DgnFileList.Location = New Point(6, 73)
            DgnFileList.Margin = New Padding(6, 5, 6, 5)
            DgnFileList.MultiSelect = False
            DgnFileList.Name = "DgnFileList"
            DgnFileList.ReadOnly = True
            DgnFileList.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None
            DataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft
            DataGridViewCellStyle12.BackColor = Color.YellowGreen
            DataGridViewCellStyle12.Font = New Font("Verdana", 8F)
            DataGridViewCellStyle12.ForeColor = SystemColors.WindowText
            DataGridViewCellStyle12.SelectionBackColor = Color.Yellow
            DataGridViewCellStyle12.SelectionForeColor = Color.Black
            DataGridViewCellStyle12.WrapMode = DataGridViewTriState.True
            DgnFileList.RowHeadersDefaultCellStyle = DataGridViewCellStyle12
            DgnFileList.RowHeadersWidth = 62
            DgnFileList.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
            DgnFileList.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            DgnFileList.Size = New Size(819, 235)
            DgnFileList.StandardTab = True
            DgnFileList.TabIndex = 14
            DgnFileList.XOIsGroupFirstRow = False
            DgnFileList.XOIsShowRowNumber = True
            ' 
            ' file_id
            ' 
            file_id.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            file_id.DataPropertyName = "file_id"
            file_id.HeaderText = "ID"
            file_id.MinimumWidth = 8
            file_id.Name = "file_id"
            file_id.ReadOnly = True
            file_id.SortMode = DataGridViewColumnSortMode.Programmatic
            file_id.Visible = False
            ' 
            ' file_filename
            ' 
            file_filename.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            file_filename.DataPropertyName = "file_name"
            file_filename.HeaderText = "File Name"
            file_filename.MinimumWidth = 8
            file_filename.Name = "file_filename"
            file_filename.ReadOnly = True
            ' 
            ' file_tag
            ' 
            file_tag.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            file_tag.DataPropertyName = "file_tag"
            file_tag.HeaderText = "Tag"
            file_tag.MinimumWidth = 8
            file_tag.Name = "file_tag"
            file_tag.ReadOnly = True
            file_tag.SortMode = DataGridViewColumnSortMode.Programmatic
            file_tag.Width = 70
            ' 
            ' file_datetime
            ' 
            file_datetime.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            file_datetime.DataPropertyName = "file_datetime"
            file_datetime.HeaderText = "Date Added"
            file_datetime.MinimumWidth = 8
            file_datetime.Name = "file_datetime"
            file_datetime.ReadOnly = True
            file_datetime.SortMode = DataGridViewColumnSortMode.Programmatic
            file_datetime.Width = 127
            ' 
            ' file_content
            ' 
            file_content.DataPropertyName = "file_content"
            file_content.HeaderText = "File"
            file_content.MinimumWidth = 8
            file_content.Name = "file_content"
            file_content.ReadOnly = True
            file_content.Resizable = DataGridViewTriState.True
            file_content.SortMode = DataGridViewColumnSortMode.Programmatic
            file_content.Visible = False
            file_content.Width = 150
            ' 
            ' file_status
            ' 
            file_status.DataPropertyName = "file_status"
            file_status.HeaderText = "Status"
            file_status.MinimumWidth = 8
            file_status.Name = "file_status"
            file_status.ReadOnly = True
            file_status.SortMode = DataGridViewColumnSortMode.NotSortable
            file_status.Visible = False
            file_status.Width = 150
            ' 
            ' file_uploader
            ' 
            file_uploader.DataPropertyName = "file_uploader"
            file_uploader.HeaderText = "Uploader"
            file_uploader.MinimumWidth = 8
            file_uploader.Name = "file_uploader"
            file_uploader.ReadOnly = True
            file_uploader.SortMode = DataGridViewColumnSortMode.Programmatic
            file_uploader.Visible = False
            file_uploader.Width = 150
            ' 
            ' file_delete
            ' 
            file_delete.DataPropertyName = "file_delete"
            file_delete.HeaderText = ""
            file_delete.MinimumWidth = 8
            file_delete.Name = "file_delete"
            file_delete.ReadOnly = True
            file_delete.Text = "🗑"
            file_delete.ToolTipText = "Delete"
            file_delete.UseColumnTextForButtonValue = True
            file_delete.Width = 19
            ' 
            ' CboFileTag
            ' 
            CboFileTag.DropDownStyle = ComboBoxStyle.DropDownList
            CboFileTag.FlatStyle = FlatStyle.Flat
            CboFileTag.Font = New Font("Segoe UI", 12F)
            CboFileTag.FormattingEnabled = True
            CboFileTag.Location = New Point(391, 16)
            CboFileTag.Margin = New Padding(6, 5, 6, 5)
            CboFileTag.Name = "CboFileTag"
            CboFileTag.Size = New Size(310, 40)
            CboFileTag.TabIndex = 15
            CboFileTag.XOLinkedLabel = Nothing
            ' 
            ' TxtFilePath
            ' 
            TxtFilePath.Font = New Font("Segoe UI", 12F)
            TxtFilePath.Location = New Point(70, 16)
            TxtFilePath.Margin = New Padding(6, 5, 6, 5)
            TxtFilePath.MaxLength = 255
            TxtFilePath.Name = "TxtFilePath"
            TxtFilePath.ReadOnly = True
            TxtFilePath.Size = New Size(309, 39)
            TxtFilePath.TabIndex = 11
            TxtFilePath.Tag = "txt"
            TxtFilePath.XOAutoTrim = False
            TxtFilePath.XOHighlightColor = Color.LightYellow
            TxtFilePath.XOHighlightOnFocus = False
            TxtFilePath.XOIsBlank = True
            TxtFilePath.XOIsMandatory = False
            TxtFilePath.XOIsPlaceholder = False
            TxtFilePath.XOIsReplaceEmptyString = False
            TxtFilePath.XOIsSearch = False
            TxtFilePath.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtFilePath.XOLinkedButton = Nothing
            TxtFilePath.XOLinkedLabel = Nothing
            TxtFilePath.XOMandatoryBgColor = Color.LightPink
            TxtFilePath.XOMandatoryBgColorDefault = Color.White
            TxtFilePath.XOMandatoryMessage = Nothing
            TxtFilePath.XOPasswordLengthMin = 8
            TxtFilePath.XOPasswordStrengthCalc = False
            TxtFilePath.XOPasswordStrengthScore = 0
            TxtFilePath.XOPasswordStrengthText = Nothing
            TxtFilePath.XOPlaceholderText = "Type then press Enter"
            TxtFilePath.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtFilePath.XOSelectOnFocus = False
            TxtFilePath.XOSqlText = ""
            ' 
            ' BtnAddFile
            ' 
            BtnAddFile.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnAddFile.Cursor = Cursors.Hand
            BtnAddFile.FlatAppearance.BorderColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnAddFile.FlatAppearance.BorderSize = 2
            BtnAddFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(31), CByte(48), CByte(65))
            BtnAddFile.FlatStyle = FlatStyle.Flat
            BtnAddFile.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnAddFile.ForeColor = Color.DarkGray
            BtnAddFile.Location = New Point(795, 8)
            BtnAddFile.Margin = New Padding(6, 5, 6, 5)
            BtnAddFile.Name = "BtnAddFile"
            BtnAddFile.Size = New Size(54, 55)
            BtnAddFile.TabIndex = 13
            BtnAddFile.UseVisualStyleBackColor = False
            BtnAddFile.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Custom
            BtnAddFile.XOShowBorderOnFocus = True
            BtnAddFile.XOValidateAllInput = False
            BtnAddFile.XOValidateAllInputTag = Nothing
            ' 
            ' BtnPeekFile
            ' 
            BtnPeekFile.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnPeekFile.Cursor = Cursors.Hand
            BtnPeekFile.FlatAppearance.BorderColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            BtnPeekFile.FlatAppearance.BorderSize = 2
            BtnPeekFile.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(31), CByte(48), CByte(65))
            BtnPeekFile.FlatStyle = FlatStyle.Flat
            BtnPeekFile.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnPeekFile.ForeColor = Color.DarkGray
            BtnPeekFile.Location = New Point(713, 8)
            BtnPeekFile.Margin = New Padding(6, 5, 6, 5)
            BtnPeekFile.Name = "BtnPeekFile"
            BtnPeekFile.Size = New Size(54, 55)
            BtnPeekFile.TabIndex = 12
            BtnPeekFile.UseVisualStyleBackColor = False
            BtnPeekFile.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Custom
            BtnPeekFile.XOShowBorderOnFocus = True
            BtnPeekFile.XOValidateAllInput = False
            BtnPeekFile.XOValidateAllInputTag = Nothing
            ' 
            ' ofdFile
            ' 
            ofdFile.FileName = "OpenFileDialog1"
            ' 
            ' ULbl1
            ' 
            ULbl1.BackColor = Color.AliceBlue
            ULbl1.Location = New Point(20, 20)
            ULbl1.Margin = New Padding(7, 5, 7, 5)
            ULbl1.Name = "ULbl1"
            ULbl1.Size = New Size(250, 39)
            ULbl1.TabIndex = 1003
            ULbl1.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Default
            ULbl1.XOLinkedText = Nothing
            ULbl1.XOText = "Activity Start"
            ULbl1.XOTextAdjuster = False
            ULbl1.XOTextBorder = False
            ' 
            ' ULbl2
            ' 
            ULbl2.BackColor = Color.AliceBlue
            ULbl2.Location = New Point(20, 87)
            ULbl2.Margin = New Padding(7, 5, 7, 5)
            ULbl2.Name = "ULbl2"
            ULbl2.Size = New Size(250, 39)
            ULbl2.TabIndex = 1004
            ULbl2.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Default
            ULbl2.XOLinkedText = Nothing
            ULbl2.XOText = "To"
            ULbl2.XOTextAdjuster = False
            ULbl2.XOTextBorder = False
            ' 
            ' ULbl3
            ' 
            ULbl3.BackColor = Color.AliceBlue
            ULbl3.Location = New Point(20, 153)
            ULbl3.Margin = New Padding(7, 5, 7, 5)
            ULbl3.Name = "ULbl3"
            ULbl3.Size = New Size(250, 39)
            ULbl3.TabIndex = 1005
            ULbl3.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Default
            ULbl3.XOLinkedText = Nothing
            ULbl3.XOText = "Area Affected"
            ULbl3.XOTextAdjuster = False
            ULbl3.XOTextBorder = False
            ' 
            ' ULbl4
            ' 
            ULbl4.BackColor = Color.AliceBlue
            ULbl4.Location = New Point(20, 222)
            ULbl4.Margin = New Padding(7, 5, 7, 5)
            ULbl4.Name = "ULbl4"
            ULbl4.Size = New Size(250, 39)
            ULbl4.TabIndex = 1006
            ULbl4.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Default
            ULbl4.XOLinkedText = Nothing
            ULbl4.XOText = "Activity Template"
            ULbl4.XOTextAdjuster = False
            ULbl4.XOTextBorder = False
            ' 
            ' ULbl5
            ' 
            ULbl5.BackColor = Color.MistyRose
            ULbl5.Location = New Point(20, 288)
            ULbl5.Margin = New Padding(7, 5, 7, 5)
            ULbl5.Name = "ULbl5"
            ULbl5.Size = New Size(250, 227)
            ULbl5.TabIndex = 1007
            ULbl5.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Red
            ULbl5.XOLinkedText = Nothing
            ULbl5.XOText = "Description"
            ULbl5.XOTextAdjuster = False
            ULbl5.XOTextBorder = False
            ' 
            ' ULbl6
            ' 
            ULbl6.BackColor = Color.AliceBlue
            ULbl6.Location = New Point(20, 530)
            ULbl6.Margin = New Padding(7, 5, 7, 5)
            ULbl6.Name = "ULbl6"
            ULbl6.Size = New Size(250, 116)
            ULbl6.TabIndex = 1008
            ULbl6.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Default
            ULbl6.XOLinkedText = Nothing
            ULbl6.XOText = "Feedback" & vbCrLf & "(Supv. Only)"
            ULbl6.XOTextAdjuster = False
            ULbl6.XOTextBorder = False
            ' 
            ' ULbl7
            ' 
            ULbl7.BackColor = Color.AliceBlue
            ULbl7.Location = New Point(20, 662)
            ULbl7.Margin = New Padding(7, 5, 7, 5)
            ULbl7.Name = "ULbl7"
            ULbl7.Size = New Size(250, 368)
            ULbl7.TabIndex = 1009
            ULbl7.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Default
            ULbl7.XOLinkedText = Nothing
            ULbl7.XOText = "Attachment(s)"
            ULbl7.XOTextAdjuster = False
            ULbl7.XOTextBorder = False
            ' 
            ' FRMdarEditor
            ' 
            AutoScaleDimensions = New SizeF(10F, 25F)
            ClientSize = New Size(1199, 1170)
            Margin = New Padding(10, 5, 10, 5)
            Name = "FRMdarEditor"
            PnlBottomButton.ResumeLayout(False)
            PnlBottomButton.PerformLayout()
            CType(SLFLogo, ComponentModel.ISupportInitialize).EndInit()
            pnl_.ResumeLayout(False)
            XOPanel.ResumeLayout(False)
            XOPanel.PerformLayout()
            CType(XOLogoBackground, ComponentModel.ISupportInitialize).EndInit()
            CType(XOLogo, ComponentModel.ISupportInitialize).EndInit()
            TbctlAttachment.ResumeLayout(False)
            tpPhotos.ResumeLayout(False)
            PnlPhoto.ResumeLayout(False)
            PnlPhoto.PerformLayout()
            CType(PctbxPhoto, ComponentModel.ISupportInitialize).EndInit()
            CType(DgnPictureList, ComponentModel.ISupportInitialize).EndInit()
            tpFiles.ResumeLayout(False)
            PnlFile.ResumeLayout(False)
            PnlFile.PerformLayout()
            CType(DgnFileList, ComponentModel.ISupportInitialize).EndInit()
            ResumeLayout(False)
            PerformLayout()
        End Sub
        Friend WithEvents BtnSave As CMCv.UI.Control.Btn
        Friend WithEvents BtnCancel As CMCv.UI.Control.Btn
        Friend WithEvents DtpStart As CMCv.UI.Control.Dtp
        Friend WithEvents CboTemplate As CMCv.UI.Control.Cbo
        Friend WithEvents TxtContent As CMCv.UI.Control.Txt
        Friend WithEvents CboArea As CMCv.UI.Control.Cbo
        Friend WithEvents MebStart As CMCv.UI.Control.Meb
        Friend WithEvents BtnGETContent As CMCv.UI.Control.Btn
        Friend WithEvents ChkAddNew As CMCv.UI.Control.Chk
        Friend WithEvents MebEnd As CMCv.UI.Control.Meb
        Friend WithEvents DtpEnd As CMCv.UI.Control.Dtp
        Friend WithEvents TxtFeedback As CMCv.UI.Control.Txt
        Friend WithEvents OfdPhoto As OpenFileDialog
        Friend WithEvents TbctlAttachment As CMCv.UI.Control.Tbx
        Friend WithEvents tpPhotos As TabPage
        Friend WithEvents BtnPeekPhoto As CMCv.UI.Control.Btn
        Friend WithEvents BtnBrowsePhoto As CMCv.UI.Control.Btn
        Friend WithEvents BtnAddPhoto As CMCv.UI.Control.Btn
        Friend WithEvents TxtPhotoPath As CMCv.UI.Control.Txt
        Friend WithEvents DgnPictureList As CMCv.UI.Control.Dgn
        Friend WithEvents PctbxPhoto As CMCv.UI.Control.Pbx
        Friend WithEvents tpFiles As TabPage
        Friend WithEvents BtnPeekFile As CMCv.UI.Control.Btn
        Friend WithEvents BtnBrowseFile As CMCv.UI.Control.Btn
        Friend WithEvents BtnAddFile As CMCv.UI.Control.Btn
        Friend WithEvents TxtFilePath As CMCv.UI.Control.Txt
        Friend WithEvents DgnFileList As CMCv.UI.Control.Dgn
        Friend WithEvents ofdFile As OpenFileDialog
        Friend WithEvents CboFileTag As CMCv.UI.Control.Cbo
        Friend WithEvents PnlPhoto As CMCv.UI.Control.Pnl
        Friend WithEvents PnlFile As CMCv.UI.Control.Pnl
        Friend WithEvents ULbl7 As CMCv.UI.Control.ULbl
        Friend WithEvents ULbl6 As CMCv.UI.Control.ULbl
        Friend WithEvents ULbl5 As CMCv.UI.Control.ULbl
        Friend WithEvents ULbl4 As CMCv.UI.Control.ULbl
        Friend WithEvents ULbl3 As CMCv.UI.Control.ULbl
        Friend WithEvents ULbl2 As CMCv.UI.Control.ULbl
        Friend WithEvents ULbl1 As CMCv.UI.Control.ULbl
        Friend WithEvents photo_id As DataGridViewTextBoxColumn
        Friend WithEvents photo_filename As DataGridViewTextBoxColumn
        Friend WithEvents photo_datetime As DataGridViewTextBoxColumn
        Friend WithEvents photo_content As DataGridViewImageColumn
        Friend WithEvents photo_status As DataGridViewTextBoxColumn
        Friend WithEvents photo_uploader As DataGridViewTextBoxColumn
        Friend WithEvents photo_delete As DataGridViewButtonColumn
        Friend WithEvents file_id As DataGridViewTextBoxColumn
        Friend WithEvents file_filename As DataGridViewTextBoxColumn
        Friend WithEvents file_tag As DataGridViewTextBoxColumn
        Friend WithEvents file_datetime As DataGridViewTextBoxColumn
        Friend WithEvents file_content As DataGridViewTextBoxColumn
        Friend WithEvents file_status As DataGridViewTextBoxColumn
        Friend WithEvents file_uploader As DataGridViewTextBoxColumn
        Friend WithEvents file_delete As DataGridViewButtonColumn
    End Class
End Namespace