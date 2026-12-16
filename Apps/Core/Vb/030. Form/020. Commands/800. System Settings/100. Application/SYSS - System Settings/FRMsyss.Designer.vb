Imports Syncfusion.Windows.Forms.Tools

Namespace UI.Canvas
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FRMsyss
        Inherits CMCv.UI.Canvas.FRMstandardFind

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
            TbctlSettings = New CMCv.UI.Control.Tbx(components)
            tbInterface = New TabPage()
            GbxPanels = New CMCv.UI.Control.Gbx(components)
            ULblVisibilityShowNewsTicker = New CMCv.UI.Control.ULbl()
            ULblVisibilityShowStorage = New CMCv.UI.Control.ULbl()
            ULblVisibilityShowProfile = New CMCv.UI.Control.ULbl()
            CboProfile = New CMCv.UI.Control.Cbo(components)
            CboStorage = New CMCv.UI.Control.Cbo(components)
            CboNewsTicker = New CMCv.UI.Control.Cbo(components)
            tbStorage = New TabPage()
            GbxDatabase = New CMCv.UI.Control.Gbx(components)
            LblDbSize = New CMCv.UI.Control.Lbl(components)
            TxtDatabaseMaxSize = New CMCv.UI.Control.Txt(components)
            ULblDatabaseMaximumSize = New CMCv.UI.Control.ULbl()
            GbxCloudStorageProvider = New CMCv.UI.Control.Gbx(components)
            ULblCloudStorageBucketName = New CMCv.UI.Control.ULbl()
            TxtApiBucketName = New CMCv.UI.Control.Txt(components)
            TxtApiServiceUrl = New CMCv.UI.Control.Txt(components)
            ULblCloudStorageApiServiceUrl = New CMCv.UI.Control.ULbl()
            ULblCloudStorageApiSecret = New CMCv.UI.Control.ULbl()
            TxtApiSecret = New CMCv.UI.Control.Txt(components)
            TxtApiKey = New CMCv.UI.Control.Txt(components)
            ULblCloudStorageApiKey = New CMCv.UI.Control.ULbl()
            CboStorageProvider = New CMCv.UI.Control.Cbo(components)
            ULblCloudStorageProvider = New CMCv.UI.Control.ULbl()
            TxtFileDb = New CMCv.UI.Control.Txt(components)
            GbxWatermark = New CMCv.UI.Control.Gbx(components)
            ULblWatermarkText = New CMCv.UI.Control.ULbl()
            ULblWatermarkShowTo = New CMCv.UI.Control.ULbl()
            CboWatermark = New CMCv.UI.Control.Cbo(components)
            TxtWatermark = New CMCv.UI.Control.Txt(components)
            GbxUploadLimit = New CMCv.UI.Control.Gbx(components)
            ULblUploadLimitPdfSize = New CMCv.UI.Control.ULbl()
            ULblUploadLimitPhotoSize = New CMCv.UI.Control.ULbl()
            Lbl7 = New CMCv.UI.Control.Lbl(components)
            nudUploadPDF = New NumericUpDown()
            Lbl6 = New CMCv.UI.Control.Lbl(components)
            nudUploadPhoto = New NumericUpDown()
            tbSecurity = New TabPage()
            Gbx4 = New CMCv.UI.Control.Gbx(components)
            TxtClientName = New CMCv.UI.Control.Txt(components)
            ULblClientName = New CMCv.UI.Control.ULbl()
            TxtClientCode = New CMCv.UI.Control.Txt(components)
            ULblClientCode = New CMCv.UI.Control.ULbl()
            Gbx2 = New CMCv.UI.Control.Gbx(components)
            ULblPasswordMinimumLength = New CMCv.UI.Control.ULbl()
            nudMinPassword = New NumericUpDown()
            BtnClose = New CMCv.UI.Control.Btn(components)
            BtnSave = New CMCv.UI.Control.Btn(components)
            PnlFind.SuspendLayout()
            CType(SLFLogo, ComponentModel.ISupportInitialize).BeginInit()
            pnl_.SuspendLayout()
            XOPanel.SuspendLayout()
            CType(XOLogoBackground, ComponentModel.ISupportInitialize).BeginInit()
            CType(XOLogo, ComponentModel.ISupportInitialize).BeginInit()
            TbctlSettings.SuspendLayout()
            tbInterface.SuspendLayout()
            GbxPanels.SuspendLayout()
            tbStorage.SuspendLayout()
            GbxDatabase.SuspendLayout()
            GbxCloudStorageProvider.SuspendLayout()
            GbxWatermark.SuspendLayout()
            GbxUploadLimit.SuspendLayout()
            CType(nudUploadPDF, ComponentModel.ISupportInitialize).BeginInit()
            CType(nudUploadPhoto, ComponentModel.ISupportInitialize).BeginInit()
            tbSecurity.SuspendLayout()
            Gbx4.SuspendLayout()
            Gbx2.SuspendLayout()
            CType(nudMinPassword, ComponentModel.ISupportInitialize).BeginInit()
            SuspendLayout()
            ' 
            ' PnlFind
            ' 
            PnlFind.Controls.Add(BtnClose)
            PnlFind.Controls.Add(BtnSave)
            PnlFind.Controls.SetChildIndex(TxtFind, 0)
            PnlFind.Controls.SetChildIndex(LblFind, 0)
            PnlFind.Controls.SetChildIndex(BtnSave, 0)
            PnlFind.Controls.SetChildIndex(BtnClose, 0)
            PnlFind.Controls.SetChildIndex(BtnClear, 0)
            ' 
            ' BtnClear
            ' 
            BtnClear.FlatAppearance.BorderColor = Color.FromArgb(CByte(195), CByte(0), CByte(0))
            BtnClear.FlatAppearance.BorderSize = 2
            BtnClear.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(255), CByte(20), CByte(20))
            BtnClear.Visible = False
            ' 
            ' LblFind
            ' 
            LblFind.Visible = False
            ' 
            ' TxtFind
            ' 
            TxtFind.Margin = New Padding(7, 10, 7, 10)
            TxtFind.Visible = False
            ' 
            ' XOPanel
            ' 
            XOPanel.Controls.Add(TbctlSettings)
            XOPanel.Size = New Size(1307, 952)
            XOPanel.Controls.SetChildIndex(PnlFind, 0)
            XOPanel.Controls.SetChildIndex(TbctlSettings, 0)
            ' 
            ' TbctlSettings
            ' 
            TbctlSettings.Controls.Add(tbInterface)
            TbctlSettings.Controls.Add(tbStorage)
            TbctlSettings.Controls.Add(tbSecurity)
            TbctlSettings.Dock = DockStyle.Fill
            TbctlSettings.Font = New Font("Segoe UI", 12F)
            TbctlSettings.Location = New Point(0, 88)
            TbctlSettings.Margin = New Padding(6, 5, 6, 5)
            TbctlSettings.Name = "TbctlSettings"
            TbctlSettings.SelectedIndex = 0
            TbctlSettings.Size = New Size(1307, 864)
            TbctlSettings.TabIndex = 802
            ' 
            ' tbInterface
            ' 
            tbInterface.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            tbInterface.Controls.Add(GbxPanels)
            tbInterface.Location = New Point(4, 41)
            tbInterface.Margin = New Padding(6, 5, 6, 5)
            tbInterface.Name = "tbInterface"
            tbInterface.Padding = New Padding(6, 5, 6, 5)
            tbInterface.Size = New Size(1299, 819)
            tbInterface.TabIndex = 0
            tbInterface.Text = "INTERFACE"
            ' 
            ' GbxPanels
            ' 
            GbxPanels.Controls.Add(ULblVisibilityShowNewsTicker)
            GbxPanels.Controls.Add(ULblVisibilityShowStorage)
            GbxPanels.Controls.Add(ULblVisibilityShowProfile)
            GbxPanels.Controls.Add(CboProfile)
            GbxPanels.Controls.Add(CboStorage)
            GbxPanels.Controls.Add(CboNewsTicker)
            GbxPanels.Font = New Font("Segoe UI", 12F)
            GbxPanels.ForeColor = Color.White
            GbxPanels.Location = New Point(26, 28)
            GbxPanels.Margin = New Padding(6, 5, 6, 5)
            GbxPanels.Name = "GbxPanels"
            GbxPanels.Padding = New Padding(6, 5, 6, 5)
            GbxPanels.Size = New Size(683, 280)
            GbxPanels.TabIndex = 7
            GbxPanels.TabStop = False
            GbxPanels.Text = "Panel Visibility"
            ' 
            ' ULblVisibilityShowNewsTicker
            ' 
            ULblVisibilityShowNewsTicker.BackColor = Color.Moccasin
            ULblVisibilityShowNewsTicker.Location = New Point(11, 192)
            ULblVisibilityShowNewsTicker.Margin = New Padding(7, 10, 7, 10)
            ULblVisibilityShowNewsTicker.Name = "ULblVisibilityShowNewsTicker"
            ULblVisibilityShowNewsTicker.Size = New Size(250, 39)
            ULblVisibilityShowNewsTicker.TabIndex = 9
            ULblVisibilityShowNewsTicker.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblVisibilityShowNewsTicker.XOLinkedText = Nothing
            ULblVisibilityShowNewsTicker.XOText = "Show News Ticker"
            ULblVisibilityShowNewsTicker.XOTextAdjuster = False
            ULblVisibilityShowNewsTicker.XOTextBorder = False
            ' 
            ' ULblVisibilityShowStorage
            ' 
            ULblVisibilityShowStorage.BackColor = Color.Moccasin
            ULblVisibilityShowStorage.Location = New Point(11, 125)
            ULblVisibilityShowStorage.Margin = New Padding(7, 10, 7, 10)
            ULblVisibilityShowStorage.Name = "ULblVisibilityShowStorage"
            ULblVisibilityShowStorage.Size = New Size(250, 39)
            ULblVisibilityShowStorage.TabIndex = 8
            ULblVisibilityShowStorage.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblVisibilityShowStorage.XOLinkedText = Nothing
            ULblVisibilityShowStorage.XOText = "Show Storage"
            ULblVisibilityShowStorage.XOTextAdjuster = False
            ULblVisibilityShowStorage.XOTextBorder = False
            ' 
            ' ULblVisibilityShowProfile
            ' 
            ULblVisibilityShowProfile.BackColor = Color.Moccasin
            ULblVisibilityShowProfile.Location = New Point(11, 58)
            ULblVisibilityShowProfile.Margin = New Padding(7, 10, 7, 10)
            ULblVisibilityShowProfile.Name = "ULblVisibilityShowProfile"
            ULblVisibilityShowProfile.Size = New Size(250, 39)
            ULblVisibilityShowProfile.TabIndex = 7
            ULblVisibilityShowProfile.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblVisibilityShowProfile.XOLinkedText = Nothing
            ULblVisibilityShowProfile.XOText = "Show Profile"
            ULblVisibilityShowProfile.XOTextAdjuster = False
            ULblVisibilityShowProfile.XOTextBorder = False
            ' 
            ' CboProfile
            ' 
            CboProfile.DropDownStyle = ComboBoxStyle.DropDownList
            CboProfile.FlatStyle = FlatStyle.System
            CboProfile.Font = New Font("Segoe UI", 12F)
            CboProfile.FormattingEnabled = True
            CboProfile.Location = New Point(273, 58)
            CboProfile.Margin = New Padding(6, 5, 6, 5)
            CboProfile.Name = "CboProfile"
            CboProfile.Size = New Size(305, 40)
            CboProfile.TabIndex = 0
            CboProfile.XOLinkedLabel = ULblVisibilityShowProfile
            ' 
            ' CboStorage
            ' 
            CboStorage.DropDownStyle = ComboBoxStyle.DropDownList
            CboStorage.FlatStyle = FlatStyle.System
            CboStorage.Font = New Font("Segoe UI", 12F)
            CboStorage.FormattingEnabled = True
            CboStorage.Location = New Point(273, 125)
            CboStorage.Margin = New Padding(6, 5, 6, 5)
            CboStorage.Name = "CboStorage"
            CboStorage.Size = New Size(307, 40)
            CboStorage.TabIndex = 1
            CboStorage.XOLinkedLabel = ULblVisibilityShowStorage
            ' 
            ' CboNewsTicker
            ' 
            CboNewsTicker.DropDownStyle = ComboBoxStyle.DropDownList
            CboNewsTicker.FlatStyle = FlatStyle.System
            CboNewsTicker.Font = New Font("Segoe UI", 12F)
            CboNewsTicker.FormattingEnabled = True
            CboNewsTicker.Location = New Point(273, 192)
            CboNewsTicker.Margin = New Padding(6, 5, 6, 5)
            CboNewsTicker.Name = "CboNewsTicker"
            CboNewsTicker.Size = New Size(307, 40)
            CboNewsTicker.TabIndex = 2
            CboNewsTicker.XOLinkedLabel = ULblVisibilityShowNewsTicker
            ' 
            ' tbStorage
            ' 
            tbStorage.AutoScroll = True
            tbStorage.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            tbStorage.Controls.Add(GbxDatabase)
            tbStorage.Controls.Add(GbxCloudStorageProvider)
            tbStorage.Controls.Add(GbxWatermark)
            tbStorage.Controls.Add(GbxUploadLimit)
            tbStorage.Location = New Point(4, 41)
            tbStorage.Margin = New Padding(6, 5, 6, 5)
            tbStorage.Name = "tbStorage"
            tbStorage.Padding = New Padding(6, 5, 6, 5)
            tbStorage.Size = New Size(1299, 819)
            tbStorage.TabIndex = 1
            tbStorage.Text = "STORAGE"
            ' 
            ' GbxDatabase
            ' 
            GbxDatabase.Controls.Add(LblDbSize)
            GbxDatabase.Controls.Add(TxtDatabaseMaxSize)
            GbxDatabase.Controls.Add(ULblDatabaseMaximumSize)
            GbxDatabase.Font = New Font("Segoe UI", 12F)
            GbxDatabase.ForeColor = Color.White
            GbxDatabase.Location = New Point(26, 887)
            GbxDatabase.Name = "GbxDatabase"
            GbxDatabase.Size = New Size(683, 150)
            GbxDatabase.TabIndex = 14
            GbxDatabase.TabStop = False
            GbxDatabase.Text = "Database"
            ' 
            ' LblDbSize
            ' 
            LblDbSize.AutoSize = True
            LblDbSize.Font = New Font("Segoe UI", 12F)
            LblDbSize.Location = New Point(400, 65)
            LblDbSize.Name = "LblDbSize"
            LblDbSize.Size = New Size(44, 32)
            LblDbSize.TabIndex = 2
            LblDbSize.Text = "GB"
            LblDbSize.XOCustomElipsis = False
            ' 
            ' TxtDatabaseMaxSize
            ' 
            TxtDatabaseMaxSize.Font = New Font("Segoe UI", 12F)
            TxtDatabaseMaxSize.Location = New Point(273, 62)
            TxtDatabaseMaxSize.MaxLength = 255
            TxtDatabaseMaxSize.Name = "TxtDatabaseMaxSize"
            TxtDatabaseMaxSize.Size = New Size(121, 39)
            TxtDatabaseMaxSize.TabIndex = 1
            TxtDatabaseMaxSize.Tag = "txt"
            TxtDatabaseMaxSize.TextAlign = HorizontalAlignment.Center
            TxtDatabaseMaxSize.XOAutoTrim = False
            TxtDatabaseMaxSize.XOHighlightColor = Color.LightYellow
            TxtDatabaseMaxSize.XOHighlightOnFocus = False
            TxtDatabaseMaxSize.XOIsBlank = True
            TxtDatabaseMaxSize.XOIsMandatory = False
            TxtDatabaseMaxSize.XOIsPlaceholder = False
            TxtDatabaseMaxSize.XOIsReplaceEmptyString = False
            TxtDatabaseMaxSize.XOIsSearch = False
            TxtDatabaseMaxSize.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtDatabaseMaxSize.XOLinkedButton = Nothing
            TxtDatabaseMaxSize.XOLinkedLabel = ULblDatabaseMaximumSize
            TxtDatabaseMaxSize.XOMandatoryBgColor = Color.LightPink
            TxtDatabaseMaxSize.XOMandatoryBgColorDefault = Color.White
            TxtDatabaseMaxSize.XOMandatoryMessage = Nothing
            TxtDatabaseMaxSize.XOPasswordLengthMin = 8
            TxtDatabaseMaxSize.XOPasswordStrengthCalc = False
            TxtDatabaseMaxSize.XOPasswordStrengthScore = 0
            TxtDatabaseMaxSize.XOPasswordStrengthText = Nothing
            TxtDatabaseMaxSize.XOPlaceholderText = "Type then press Enter"
            TxtDatabaseMaxSize.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.OnlyNumber
            TxtDatabaseMaxSize.XOSelectOnFocus = True
            TxtDatabaseMaxSize.XOSqlText = ""
            ' 
            ' ULblDatabaseMaximumSize
            ' 
            ULblDatabaseMaximumSize.BackColor = Color.Moccasin
            ULblDatabaseMaximumSize.Location = New Point(11, 62)
            ULblDatabaseMaximumSize.Margin = New Padding(5, 6, 5, 6)
            ULblDatabaseMaximumSize.Name = "ULblDatabaseMaximumSize"
            ULblDatabaseMaximumSize.Size = New Size(250, 39)
            ULblDatabaseMaximumSize.TabIndex = 0
            ULblDatabaseMaximumSize.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblDatabaseMaximumSize.XOLinkedText = Nothing
            ULblDatabaseMaximumSize.XOText = "Maximum Size"
            ULblDatabaseMaximumSize.XOTextAdjuster = False
            ULblDatabaseMaximumSize.XOTextBorder = False
            ' 
            ' GbxCloudStorageProvider
            ' 
            GbxCloudStorageProvider.Controls.Add(ULblCloudStorageBucketName)
            GbxCloudStorageProvider.Controls.Add(TxtApiBucketName)
            GbxCloudStorageProvider.Controls.Add(TxtApiServiceUrl)
            GbxCloudStorageProvider.Controls.Add(ULblCloudStorageApiServiceUrl)
            GbxCloudStorageProvider.Controls.Add(ULblCloudStorageApiSecret)
            GbxCloudStorageProvider.Controls.Add(TxtApiSecret)
            GbxCloudStorageProvider.Controls.Add(TxtApiKey)
            GbxCloudStorageProvider.Controls.Add(CboStorageProvider)
            GbxCloudStorageProvider.Controls.Add(ULblCloudStorageApiKey)
            GbxCloudStorageProvider.Controls.Add(ULblCloudStorageProvider)
            GbxCloudStorageProvider.Controls.Add(TxtFileDb)
            GbxCloudStorageProvider.Font = New Font("Segoe UI", 12F)
            GbxCloudStorageProvider.ForeColor = Color.White
            GbxCloudStorageProvider.Location = New Point(26, 478)
            GbxCloudStorageProvider.Name = "GbxCloudStorageProvider"
            GbxCloudStorageProvider.Size = New Size(683, 377)
            GbxCloudStorageProvider.TabIndex = 13
            GbxCloudStorageProvider.TabStop = False
            GbxCloudStorageProvider.Text = "Cloud Storage Provider"
            ' 
            ' ULblCloudStorageBucketName
            ' 
            ULblCloudStorageBucketName.BackColor = Color.Moccasin
            ULblCloudStorageBucketName.Location = New Point(11, 316)
            ULblCloudStorageBucketName.Margin = New Padding(5, 6, 5, 6)
            ULblCloudStorageBucketName.Name = "ULblCloudStorageBucketName"
            ULblCloudStorageBucketName.Size = New Size(250, 39)
            ULblCloudStorageBucketName.TabIndex = 9
            ULblCloudStorageBucketName.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblCloudStorageBucketName.XOLinkedText = Nothing
            ULblCloudStorageBucketName.XOText = "Bucket Name"
            ULblCloudStorageBucketName.XOTextAdjuster = False
            ULblCloudStorageBucketName.XOTextBorder = False
            ' 
            ' TxtApiBucketName
            ' 
            TxtApiBucketName.Font = New Font("Segoe UI", 12F)
            TxtApiBucketName.Location = New Point(273, 316)
            TxtApiBucketName.MaxLength = 255
            TxtApiBucketName.Name = "TxtApiBucketName"
            TxtApiBucketName.Size = New Size(397, 39)
            TxtApiBucketName.TabIndex = 6
            TxtApiBucketName.Tag = "txt"
            TxtApiBucketName.XOAutoTrim = False
            TxtApiBucketName.XOHighlightColor = Color.LightYellow
            TxtApiBucketName.XOHighlightOnFocus = False
            TxtApiBucketName.XOIsBlank = True
            TxtApiBucketName.XOIsMandatory = False
            TxtApiBucketName.XOIsPlaceholder = False
            TxtApiBucketName.XOIsReplaceEmptyString = False
            TxtApiBucketName.XOIsSearch = False
            TxtApiBucketName.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtApiBucketName.XOLinkedButton = Nothing
            TxtApiBucketName.XOLinkedLabel = ULblCloudStorageBucketName
            TxtApiBucketName.XOMandatoryBgColor = Color.LightPink
            TxtApiBucketName.XOMandatoryBgColorDefault = Color.White
            TxtApiBucketName.XOMandatoryMessage = Nothing
            TxtApiBucketName.XOPasswordLengthMin = 8
            TxtApiBucketName.XOPasswordStrengthCalc = False
            TxtApiBucketName.XOPasswordStrengthScore = 0
            TxtApiBucketName.XOPasswordStrengthText = Nothing
            TxtApiBucketName.XOPlaceholderText = "Type then press Enter"
            TxtApiBucketName.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtApiBucketName.XOSelectOnFocus = False
            TxtApiBucketName.XOSqlText = ""
            ' 
            ' TxtApiServiceUrl
            ' 
            TxtApiServiceUrl.Font = New Font("Segoe UI", 12F)
            TxtApiServiceUrl.Location = New Point(273, 253)
            TxtApiServiceUrl.MaxLength = 255
            TxtApiServiceUrl.Name = "TxtApiServiceUrl"
            TxtApiServiceUrl.Size = New Size(397, 39)
            TxtApiServiceUrl.TabIndex = 5
            TxtApiServiceUrl.Tag = "txt"
            TxtApiServiceUrl.XOAutoTrim = False
            TxtApiServiceUrl.XOHighlightColor = Color.LightYellow
            TxtApiServiceUrl.XOHighlightOnFocus = True
            TxtApiServiceUrl.XOIsBlank = True
            TxtApiServiceUrl.XOIsMandatory = False
            TxtApiServiceUrl.XOIsPlaceholder = False
            TxtApiServiceUrl.XOIsReplaceEmptyString = False
            TxtApiServiceUrl.XOIsSearch = False
            TxtApiServiceUrl.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtApiServiceUrl.XOLinkedButton = Nothing
            TxtApiServiceUrl.XOLinkedLabel = ULblCloudStorageApiServiceUrl
            TxtApiServiceUrl.XOMandatoryBgColor = Color.LightPink
            TxtApiServiceUrl.XOMandatoryBgColorDefault = Color.White
            TxtApiServiceUrl.XOMandatoryMessage = Nothing
            TxtApiServiceUrl.XOPasswordLengthMin = 8
            TxtApiServiceUrl.XOPasswordStrengthCalc = False
            TxtApiServiceUrl.XOPasswordStrengthScore = 0
            TxtApiServiceUrl.XOPasswordStrengthText = Nothing
            TxtApiServiceUrl.XOPlaceholderText = "Type then press Enter"
            TxtApiServiceUrl.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtApiServiceUrl.XOSelectOnFocus = False
            TxtApiServiceUrl.XOSqlText = ""
            ' 
            ' ULblCloudStorageApiServiceUrl
            ' 
            ULblCloudStorageApiServiceUrl.BackColor = Color.Moccasin
            ULblCloudStorageApiServiceUrl.Location = New Point(11, 253)
            ULblCloudStorageApiServiceUrl.Margin = New Padding(5, 6, 5, 6)
            ULblCloudStorageApiServiceUrl.Name = "ULblCloudStorageApiServiceUrl"
            ULblCloudStorageApiServiceUrl.Size = New Size(250, 39)
            ULblCloudStorageApiServiceUrl.TabIndex = 7
            ULblCloudStorageApiServiceUrl.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblCloudStorageApiServiceUrl.XOLinkedText = Nothing
            ULblCloudStorageApiServiceUrl.XOText = "Service URL"
            ULblCloudStorageApiServiceUrl.XOTextAdjuster = False
            ULblCloudStorageApiServiceUrl.XOTextBorder = False
            ' 
            ' ULblCloudStorageApiSecret
            ' 
            ULblCloudStorageApiSecret.BackColor = Color.Moccasin
            ULblCloudStorageApiSecret.Location = New Point(11, 190)
            ULblCloudStorageApiSecret.Margin = New Padding(5, 6, 5, 6)
            ULblCloudStorageApiSecret.Name = "ULblCloudStorageApiSecret"
            ULblCloudStorageApiSecret.Size = New Size(250, 39)
            ULblCloudStorageApiSecret.TabIndex = 5
            ULblCloudStorageApiSecret.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblCloudStorageApiSecret.XOLinkedText = Nothing
            ULblCloudStorageApiSecret.XOText = "API Secret"
            ULblCloudStorageApiSecret.XOTextAdjuster = False
            ULblCloudStorageApiSecret.XOTextBorder = False
            ' 
            ' TxtApiSecret
            ' 
            TxtApiSecret.Font = New Font("Segoe UI", 12F)
            TxtApiSecret.Location = New Point(273, 190)
            TxtApiSecret.MaxLength = 255
            TxtApiSecret.Name = "TxtApiSecret"
            TxtApiSecret.Size = New Size(397, 39)
            TxtApiSecret.TabIndex = 4
            TxtApiSecret.Tag = "txt"
            TxtApiSecret.XOAutoTrim = False
            TxtApiSecret.XOHighlightColor = Color.LightYellow
            TxtApiSecret.XOHighlightOnFocus = True
            TxtApiSecret.XOIsBlank = True
            TxtApiSecret.XOIsMandatory = False
            TxtApiSecret.XOIsPlaceholder = False
            TxtApiSecret.XOIsReplaceEmptyString = False
            TxtApiSecret.XOIsSearch = False
            TxtApiSecret.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtApiSecret.XOLinkedButton = Nothing
            TxtApiSecret.XOLinkedLabel = ULblCloudStorageApiSecret
            TxtApiSecret.XOMandatoryBgColor = Color.LightPink
            TxtApiSecret.XOMandatoryBgColorDefault = Color.White
            TxtApiSecret.XOMandatoryMessage = Nothing
            TxtApiSecret.XOPasswordLengthMin = 8
            TxtApiSecret.XOPasswordStrengthCalc = False
            TxtApiSecret.XOPasswordStrengthScore = 0
            TxtApiSecret.XOPasswordStrengthText = Nothing
            TxtApiSecret.XOPlaceholderText = "Type then press Enter"
            TxtApiSecret.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtApiSecret.XOSelectOnFocus = False
            TxtApiSecret.XOSqlText = ""
            ' 
            ' TxtApiKey
            ' 
            TxtApiKey.Font = New Font("Segoe UI", 12F)
            TxtApiKey.Location = New Point(273, 128)
            TxtApiKey.MaxLength = 255
            TxtApiKey.Name = "TxtApiKey"
            TxtApiKey.Size = New Size(397, 39)
            TxtApiKey.TabIndex = 3
            TxtApiKey.Tag = "txt"
            TxtApiKey.XOAutoTrim = False
            TxtApiKey.XOHighlightColor = Color.LightYellow
            TxtApiKey.XOHighlightOnFocus = True
            TxtApiKey.XOIsBlank = True
            TxtApiKey.XOIsMandatory = False
            TxtApiKey.XOIsPlaceholder = False
            TxtApiKey.XOIsReplaceEmptyString = False
            TxtApiKey.XOIsSearch = False
            TxtApiKey.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtApiKey.XOLinkedButton = Nothing
            TxtApiKey.XOLinkedLabel = ULblCloudStorageApiKey
            TxtApiKey.XOMandatoryBgColor = Color.LightPink
            TxtApiKey.XOMandatoryBgColorDefault = Color.White
            TxtApiKey.XOMandatoryMessage = Nothing
            TxtApiKey.XOPasswordLengthMin = 8
            TxtApiKey.XOPasswordStrengthCalc = False
            TxtApiKey.XOPasswordStrengthScore = 0
            TxtApiKey.XOPasswordStrengthText = Nothing
            TxtApiKey.XOPlaceholderText = "Type then press Enter"
            TxtApiKey.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtApiKey.XOSelectOnFocus = False
            TxtApiKey.XOSqlText = ""
            ' 
            ' ULblCloudStorageApiKey
            ' 
            ULblCloudStorageApiKey.BackColor = Color.Moccasin
            ULblCloudStorageApiKey.Location = New Point(11, 128)
            ULblCloudStorageApiKey.Margin = New Padding(5, 6, 5, 6)
            ULblCloudStorageApiKey.Name = "ULblCloudStorageApiKey"
            ULblCloudStorageApiKey.Size = New Size(250, 39)
            ULblCloudStorageApiKey.TabIndex = 1
            ULblCloudStorageApiKey.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblCloudStorageApiKey.XOLinkedText = Nothing
            ULblCloudStorageApiKey.XOText = "API Key"
            ULblCloudStorageApiKey.XOTextAdjuster = False
            ULblCloudStorageApiKey.XOTextBorder = False
            ' 
            ' CboStorageProvider
            ' 
            CboStorageProvider.DropDownStyle = ComboBoxStyle.DropDownList
            CboStorageProvider.FlatStyle = FlatStyle.Flat
            CboStorageProvider.Font = New Font("Segoe UI", 12F)
            CboStorageProvider.FormattingEnabled = True
            CboStorageProvider.Location = New Point(273, 62)
            CboStorageProvider.Name = "CboStorageProvider"
            CboStorageProvider.Size = New Size(305, 40)
            CboStorageProvider.TabIndex = 2
            CboStorageProvider.XOLinkedLabel = ULblCloudStorageProvider
            ' 
            ' ULblCloudStorageProvider
            ' 
            ULblCloudStorageProvider.BackColor = Color.Moccasin
            ULblCloudStorageProvider.Location = New Point(11, 62)
            ULblCloudStorageProvider.Margin = New Padding(5, 6, 5, 6)
            ULblCloudStorageProvider.Name = "ULblCloudStorageProvider"
            ULblCloudStorageProvider.Size = New Size(250, 39)
            ULblCloudStorageProvider.TabIndex = 0
            ULblCloudStorageProvider.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblCloudStorageProvider.XOLinkedText = Nothing
            ULblCloudStorageProvider.XOText = "Service Provider"
            ULblCloudStorageProvider.XOTextAdjuster = False
            ULblCloudStorageProvider.XOTextBorder = False
            ' 
            ' TxtFileDb
            ' 
            TxtFileDb.Font = New Font("Segoe UI", 12F)
            TxtFileDb.Location = New Point(273, 128)
            TxtFileDb.MaxLength = 255
            TxtFileDb.Name = "TxtFileDb"
            TxtFileDb.Size = New Size(397, 39)
            TxtFileDb.TabIndex = 3
            TxtFileDb.Tag = "txt"
            TxtFileDb.XOAutoTrim = False
            TxtFileDb.XOHighlightColor = Color.LightYellow
            TxtFileDb.XOHighlightOnFocus = True
            TxtFileDb.XOIsBlank = True
            TxtFileDb.XOIsMandatory = False
            TxtFileDb.XOIsPlaceholder = False
            TxtFileDb.XOIsReplaceEmptyString = False
            TxtFileDb.XOIsSearch = False
            TxtFileDb.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtFileDb.XOLinkedButton = Nothing
            TxtFileDb.XOLinkedLabel = Nothing
            TxtFileDb.XOMandatoryBgColor = Color.LightPink
            TxtFileDb.XOMandatoryBgColorDefault = Color.White
            TxtFileDb.XOMandatoryMessage = Nothing
            TxtFileDb.XOPasswordLengthMin = 8
            TxtFileDb.XOPasswordStrengthCalc = False
            TxtFileDb.XOPasswordStrengthScore = 0
            TxtFileDb.XOPasswordStrengthText = Nothing
            TxtFileDb.XOPlaceholderText = "Type then press Enter"
            TxtFileDb.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtFileDb.XOSelectOnFocus = False
            TxtFileDb.XOSqlText = ""
            ' 
            ' GbxWatermark
            ' 
            GbxWatermark.Controls.Add(ULblWatermarkText)
            GbxWatermark.Controls.Add(ULblWatermarkShowTo)
            GbxWatermark.Controls.Add(CboWatermark)
            GbxWatermark.Controls.Add(TxtWatermark)
            GbxWatermark.Font = New Font("Segoe UI", 12F)
            GbxWatermark.ForeColor = Color.White
            GbxWatermark.Location = New Point(26, 248)
            GbxWatermark.Margin = New Padding(6, 5, 6, 5)
            GbxWatermark.Name = "GbxWatermark"
            GbxWatermark.Padding = New Padding(6, 5, 6, 5)
            GbxWatermark.Size = New Size(683, 205)
            GbxWatermark.TabIndex = 12
            GbxWatermark.TabStop = False
            GbxWatermark.Text = "Picture Watermark"
            ' 
            ' ULblWatermarkText
            ' 
            ULblWatermarkText.BackColor = Color.Moccasin
            ULblWatermarkText.Location = New Point(11, 125)
            ULblWatermarkText.Margin = New Padding(7, 10, 7, 10)
            ULblWatermarkText.Name = "ULblWatermarkText"
            ULblWatermarkText.Size = New Size(250, 39)
            ULblWatermarkText.TabIndex = 15
            ULblWatermarkText.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblWatermarkText.XOLinkedText = Nothing
            ULblWatermarkText.XOText = "Text"
            ULblWatermarkText.XOTextAdjuster = False
            ULblWatermarkText.XOTextBorder = False
            ' 
            ' ULblWatermarkShowTo
            ' 
            ULblWatermarkShowTo.BackColor = Color.Moccasin
            ULblWatermarkShowTo.Location = New Point(11, 58)
            ULblWatermarkShowTo.Margin = New Padding(7, 10, 7, 10)
            ULblWatermarkShowTo.Name = "ULblWatermarkShowTo"
            ULblWatermarkShowTo.Size = New Size(250, 39)
            ULblWatermarkShowTo.TabIndex = 14
            ULblWatermarkShowTo.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblWatermarkShowTo.XOLinkedText = Nothing
            ULblWatermarkShowTo.XOText = "Show To"
            ULblWatermarkShowTo.XOTextAdjuster = False
            ULblWatermarkShowTo.XOTextBorder = False
            ' 
            ' CboWatermark
            ' 
            CboWatermark.DropDownStyle = ComboBoxStyle.DropDownList
            CboWatermark.FlatStyle = FlatStyle.System
            CboWatermark.Font = New Font("Segoe UI", 12F)
            CboWatermark.FormattingEnabled = True
            CboWatermark.Location = New Point(273, 58)
            CboWatermark.Margin = New Padding(6, 5, 6, 5)
            CboWatermark.Name = "CboWatermark"
            CboWatermark.Size = New Size(305, 40)
            CboWatermark.TabIndex = 2
            CboWatermark.XOLinkedLabel = ULblWatermarkShowTo
            ' 
            ' TxtWatermark
            ' 
            TxtWatermark.Font = New Font("Segoe UI", 12F)
            TxtWatermark.Location = New Point(273, 125)
            TxtWatermark.Margin = New Padding(6, 5, 6, 5)
            TxtWatermark.MaxLength = 255
            TxtWatermark.Name = "TxtWatermark"
            TxtWatermark.Size = New Size(397, 39)
            TxtWatermark.TabIndex = 3
            TxtWatermark.Tag = "txt"
            TxtWatermark.XOAutoTrim = False
            TxtWatermark.XOHighlightColor = Color.LightYellow
            TxtWatermark.XOHighlightOnFocus = True
            TxtWatermark.XOIsBlank = True
            TxtWatermark.XOIsMandatory = False
            TxtWatermark.XOIsPlaceholder = False
            TxtWatermark.XOIsReplaceEmptyString = False
            TxtWatermark.XOIsSearch = False
            TxtWatermark.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtWatermark.XOLinkedButton = Nothing
            TxtWatermark.XOLinkedLabel = ULblWatermarkText
            TxtWatermark.XOMandatoryBgColor = Color.LightPink
            TxtWatermark.XOMandatoryBgColorDefault = Color.White
            TxtWatermark.XOMandatoryMessage = Nothing
            TxtWatermark.XOPasswordLengthMin = 8
            TxtWatermark.XOPasswordStrengthCalc = False
            TxtWatermark.XOPasswordStrengthScore = 0
            TxtWatermark.XOPasswordStrengthText = Nothing
            TxtWatermark.XOPlaceholderText = "Watermark Text"
            TxtWatermark.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtWatermark.XOSelectOnFocus = False
            TxtWatermark.XOSqlText = ""
            ' 
            ' GbxUploadLimit
            ' 
            GbxUploadLimit.Controls.Add(ULblUploadLimitPdfSize)
            GbxUploadLimit.Controls.Add(ULblUploadLimitPhotoSize)
            GbxUploadLimit.Controls.Add(Lbl7)
            GbxUploadLimit.Controls.Add(nudUploadPDF)
            GbxUploadLimit.Controls.Add(Lbl6)
            GbxUploadLimit.Controls.Add(nudUploadPhoto)
            GbxUploadLimit.Font = New Font("Segoe UI", 12F)
            GbxUploadLimit.ForeColor = Color.White
            GbxUploadLimit.Location = New Point(26, 28)
            GbxUploadLimit.Margin = New Padding(6, 5, 6, 5)
            GbxUploadLimit.Name = "GbxUploadLimit"
            GbxUploadLimit.Padding = New Padding(6, 5, 6, 5)
            GbxUploadLimit.Size = New Size(683, 208)
            GbxUploadLimit.TabIndex = 11
            GbxUploadLimit.TabStop = False
            GbxUploadLimit.Text = "Upload Limit"
            ' 
            ' ULblUploadLimitPdfSize
            ' 
            ULblUploadLimitPdfSize.BackColor = Color.Moccasin
            ULblUploadLimitPdfSize.Location = New Point(11, 125)
            ULblUploadLimitPdfSize.Margin = New Padding(7, 10, 7, 10)
            ULblUploadLimitPdfSize.Name = "ULblUploadLimitPdfSize"
            ULblUploadLimitPdfSize.Size = New Size(250, 39)
            ULblUploadLimitPdfSize.TabIndex = 17
            ULblUploadLimitPdfSize.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblUploadLimitPdfSize.XOLinkedText = Nothing
            ULblUploadLimitPdfSize.XOText = "PDF"
            ULblUploadLimitPdfSize.XOTextAdjuster = False
            ULblUploadLimitPdfSize.XOTextBorder = False
            ' 
            ' ULblUploadLimitPhotoSize
            ' 
            ULblUploadLimitPhotoSize.BackColor = Color.Moccasin
            ULblUploadLimitPhotoSize.Location = New Point(11, 58)
            ULblUploadLimitPhotoSize.Margin = New Padding(7, 10, 7, 10)
            ULblUploadLimitPhotoSize.Name = "ULblUploadLimitPhotoSize"
            ULblUploadLimitPhotoSize.Size = New Size(250, 39)
            ULblUploadLimitPhotoSize.TabIndex = 16
            ULblUploadLimitPhotoSize.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblUploadLimitPhotoSize.XOLinkedText = Nothing
            ULblUploadLimitPhotoSize.XOText = "Photo"
            ULblUploadLimitPhotoSize.XOTextAdjuster = False
            ULblUploadLimitPhotoSize.XOTextBorder = False
            ' 
            ' Lbl7
            ' 
            Lbl7.AutoSize = True
            Lbl7.Font = New Font("Segoe UI", 12F)
            Lbl7.Location = New Point(483, 128)
            Lbl7.Margin = New Padding(6, 0, 6, 0)
            Lbl7.Name = "Lbl7"
            Lbl7.Size = New Size(50, 32)
            Lbl7.TabIndex = 15
            Lbl7.Text = "MB"
            Lbl7.XOCustomElipsis = False
            ' 
            ' nudUploadPDF
            ' 
            nudUploadPDF.Location = New Point(273, 125)
            nudUploadPDF.Margin = New Padding(6, 5, 6, 5)
            nudUploadPDF.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
            nudUploadPDF.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            nudUploadPDF.Name = "nudUploadPDF"
            nudUploadPDF.Size = New Size(200, 39)
            nudUploadPDF.TabIndex = 1
            nudUploadPDF.TextAlign = HorizontalAlignment.Center
            nudUploadPDF.Value = New Decimal(New Integer() {1, 0, 0, 0})
            ' 
            ' Lbl6
            ' 
            Lbl6.AutoSize = True
            Lbl6.Font = New Font("Segoe UI", 12F)
            Lbl6.Location = New Point(483, 60)
            Lbl6.Margin = New Padding(6, 0, 6, 0)
            Lbl6.Name = "Lbl6"
            Lbl6.Size = New Size(50, 32)
            Lbl6.TabIndex = 13
            Lbl6.Text = "MB"
            Lbl6.XOCustomElipsis = False
            ' 
            ' nudUploadPhoto
            ' 
            nudUploadPhoto.Location = New Point(273, 58)
            nudUploadPhoto.Margin = New Padding(6, 5, 6, 5)
            nudUploadPhoto.Maximum = New Decimal(New Integer() {30, 0, 0, 0})
            nudUploadPhoto.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            nudUploadPhoto.Name = "nudUploadPhoto"
            nudUploadPhoto.Size = New Size(200, 39)
            nudUploadPhoto.TabIndex = 0
            nudUploadPhoto.TextAlign = HorizontalAlignment.Center
            nudUploadPhoto.Value = New Decimal(New Integer() {1, 0, 0, 0})
            ' 
            ' tbSecurity
            ' 
            tbSecurity.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            tbSecurity.Controls.Add(Gbx4)
            tbSecurity.Controls.Add(Gbx2)
            tbSecurity.Location = New Point(4, 41)
            tbSecurity.Margin = New Padding(6, 5, 6, 5)
            tbSecurity.Name = "tbSecurity"
            tbSecurity.Size = New Size(1299, 819)
            tbSecurity.TabIndex = 2
            tbSecurity.Text = "SECURITY"
            ' 
            ' Gbx4
            ' 
            Gbx4.Controls.Add(TxtClientName)
            Gbx4.Controls.Add(TxtClientCode)
            Gbx4.Controls.Add(ULblClientName)
            Gbx4.Controls.Add(ULblClientCode)
            Gbx4.Font = New Font("Segoe UI", 12F)
            Gbx4.ForeColor = Color.White
            Gbx4.Location = New Point(26, 218)
            Gbx4.Name = "Gbx4"
            Gbx4.Size = New Size(683, 187)
            Gbx4.TabIndex = 1
            Gbx4.TabStop = False
            Gbx4.Text = "Client"
            ' 
            ' TxtClientName
            ' 
            TxtClientName.Enabled = False
            TxtClientName.Font = New Font("Segoe UI", 12F)
            TxtClientName.Location = New Point(273, 120)
            TxtClientName.MaxLength = 255
            TxtClientName.Name = "TxtClientName"
            TxtClientName.Size = New Size(392, 39)
            TxtClientName.TabIndex = 2
            TxtClientName.Tag = "txt"
            TxtClientName.XOAutoTrim = False
            TxtClientName.XOHighlightColor = Color.LightYellow
            TxtClientName.XOHighlightOnFocus = True
            TxtClientName.XOIsBlank = True
            TxtClientName.XOIsMandatory = False
            TxtClientName.XOIsPlaceholder = False
            TxtClientName.XOIsReplaceEmptyString = False
            TxtClientName.XOIsSearch = False
            TxtClientName.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtClientName.XOLinkedButton = Nothing
            TxtClientName.XOLinkedLabel = ULblClientName
            TxtClientName.XOMandatoryBgColor = Color.LightPink
            TxtClientName.XOMandatoryBgColorDefault = Color.White
            TxtClientName.XOMandatoryMessage = Nothing
            TxtClientName.XOPasswordLengthMin = 8
            TxtClientName.XOPasswordStrengthCalc = False
            TxtClientName.XOPasswordStrengthScore = 0
            TxtClientName.XOPasswordStrengthText = Nothing
            TxtClientName.XOPlaceholderText = "Type then press Enter"
            TxtClientName.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtClientName.XOSelectOnFocus = False
            TxtClientName.XOSqlText = ""
            ' 
            ' ULblClientName
            ' 
            ULblClientName.BackColor = Color.Moccasin
            ULblClientName.Location = New Point(8, 120)
            ULblClientName.Margin = New Padding(5, 6, 5, 6)
            ULblClientName.Name = "ULblClientName"
            ULblClientName.Size = New Size(250, 39)
            ULblClientName.TabIndex = 1
            ULblClientName.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblClientName.XOLinkedText = Nothing
            ULblClientName.XOText = "Client Name"
            ULblClientName.XOTextAdjuster = False
            ULblClientName.XOTextBorder = False
            ' 
            ' TxtClientCode
            ' 
            TxtClientCode.Enabled = False
            TxtClientCode.Font = New Font("Segoe UI", 12F)
            TxtClientCode.Location = New Point(273, 57)
            TxtClientCode.MaxLength = 255
            TxtClientCode.Name = "TxtClientCode"
            TxtClientCode.Size = New Size(392, 39)
            TxtClientCode.TabIndex = 1
            TxtClientCode.Tag = "txt"
            TxtClientCode.XOAutoTrim = False
            TxtClientCode.XOHighlightColor = Color.LightYellow
            TxtClientCode.XOHighlightOnFocus = True
            TxtClientCode.XOIsBlank = True
            TxtClientCode.XOIsMandatory = False
            TxtClientCode.XOIsPlaceholder = False
            TxtClientCode.XOIsReplaceEmptyString = False
            TxtClientCode.XOIsSearch = False
            TxtClientCode.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtClientCode.XOLinkedButton = Nothing
            TxtClientCode.XOLinkedLabel = ULblClientCode
            TxtClientCode.XOMandatoryBgColor = Color.LightPink
            TxtClientCode.XOMandatoryBgColorDefault = Color.White
            TxtClientCode.XOMandatoryMessage = Nothing
            TxtClientCode.XOPasswordLengthMin = 8
            TxtClientCode.XOPasswordStrengthCalc = False
            TxtClientCode.XOPasswordStrengthScore = 0
            TxtClientCode.XOPasswordStrengthText = Nothing
            TxtClientCode.XOPlaceholderText = "Type then press Enter"
            TxtClientCode.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtClientCode.XOSelectOnFocus = False
            TxtClientCode.XOSqlText = ""
            ' 
            ' ULblClientCode
            ' 
            ULblClientCode.BackColor = Color.Moccasin
            ULblClientCode.Location = New Point(11, 57)
            ULblClientCode.Margin = New Padding(5, 6, 5, 6)
            ULblClientCode.Name = "ULblClientCode"
            ULblClientCode.Size = New Size(250, 39)
            ULblClientCode.TabIndex = 0
            ULblClientCode.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblClientCode.XOLinkedText = Nothing
            ULblClientCode.XOText = "Client Code"
            ULblClientCode.XOTextAdjuster = False
            ULblClientCode.XOTextBorder = False
            ' 
            ' Gbx2
            ' 
            Gbx2.Controls.Add(ULblPasswordMinimumLength)
            Gbx2.Controls.Add(nudMinPassword)
            Gbx2.Font = New Font("Segoe UI", 12F)
            Gbx2.ForeColor = Color.White
            Gbx2.Location = New Point(26, 28)
            Gbx2.Margin = New Padding(6, 5, 6, 5)
            Gbx2.Name = "Gbx2"
            Gbx2.Padding = New Padding(6, 5, 6, 5)
            Gbx2.Size = New Size(683, 165)
            Gbx2.TabIndex = 0
            Gbx2.TabStop = False
            Gbx2.Text = "Password"
            ' 
            ' ULblPasswordMinimumLength
            ' 
            ULblPasswordMinimumLength.BackColor = Color.Moccasin
            ULblPasswordMinimumLength.Location = New Point(11, 58)
            ULblPasswordMinimumLength.Margin = New Padding(7, 10, 7, 10)
            ULblPasswordMinimumLength.Name = "ULblPasswordMinimumLength"
            ULblPasswordMinimumLength.Size = New Size(250, 39)
            ULblPasswordMinimumLength.TabIndex = 2
            ULblPasswordMinimumLength.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblPasswordMinimumLength.XOLinkedText = Nothing
            ULblPasswordMinimumLength.XOText = "Minimum Length"
            ULblPasswordMinimumLength.XOTextAdjuster = False
            ULblPasswordMinimumLength.XOTextBorder = False
            ' 
            ' nudMinPassword
            ' 
            nudMinPassword.Location = New Point(273, 58)
            nudMinPassword.Margin = New Padding(6, 5, 6, 5)
            nudMinPassword.Minimum = New Decimal(New Integer() {1, 0, 0, 0})
            nudMinPassword.Name = "nudMinPassword"
            nudMinPassword.Size = New Size(200, 39)
            nudMinPassword.TabIndex = 0
            nudMinPassword.TextAlign = HorizontalAlignment.Center
            nudMinPassword.Value = New Decimal(New Integer() {1, 0, 0, 0})
            ' 
            ' BtnClose
            ' 
            BtnClose.Anchor = AnchorStyles.Right
            BtnClose.BackColor = Color.Red
            BtnClose.Cursor = Cursors.Hand
            BtnClose.FlatAppearance.BorderColor = Color.FromArgb(CByte(195), CByte(0), CByte(0))
            BtnClose.FlatAppearance.BorderSize = 2
            BtnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(255), CByte(20), CByte(20))
            BtnClose.FlatStyle = FlatStyle.Flat
            BtnClose.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnClose.ForeColor = Color.White
            BtnClose.Location = New Point(1139, 5)
            BtnClose.Margin = New Padding(6, 5, 6, 5)
            BtnClose.Name = "BtnClose"
            BtnClose.Size = New Size(167, 77)
            BtnClose.TabIndex = 805
            BtnClose.Text = "&Close"
            BtnClose.UseVisualStyleBackColor = False
            BtnClose.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.No
            BtnClose.XOShowBorderOnFocus = False
            BtnClose.XOValidateAllInput = False
            BtnClose.XOValidateAllInputTag = Nothing
            ' 
            ' BtnSave
            ' 
            BtnSave.Anchor = AnchorStyles.Right
            BtnSave.BackColor = Color.LimeGreen
            BtnSave.Cursor = Cursors.Hand
            BtnSave.FlatAppearance.BorderColor = Color.FromArgb(CByte(50), CByte(145), CByte(50))
            BtnSave.FlatAppearance.BorderSize = 2
            BtnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(CByte(70), CByte(225), CByte(70))
            BtnSave.FlatStyle = FlatStyle.Flat
            BtnSave.Font = New Font("Segoe UI", 12F, FontStyle.Bold)
            BtnSave.ForeColor = Color.White
            BtnSave.Location = New Point(961, 5)
            BtnSave.Margin = New Padding(6, 5, 6, 5)
            BtnSave.Name = "BtnSave"
            BtnSave.Size = New Size(167, 77)
            BtnSave.TabIndex = 804
            BtnSave.Text = "&Save"
            BtnSave.UseVisualStyleBackColor = False
            BtnSave.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.Yes
            BtnSave.XOShowBorderOnFocus = False
            BtnSave.XOValidateAllInput = False
            BtnSave.XOValidateAllInputTag = Nothing
            ' 
            ' FRMsyss
            ' 
            AutoScaleDimensions = New SizeF(10F, 25F)
            ClientSize = New Size(1307, 1078)
            Margin = New Padding(10, 5, 10, 5)
            Name = "FRMsyss"
            WindowState = FormWindowState.Maximized
            PnlFind.ResumeLayout(False)
            PnlFind.PerformLayout()
            CType(SLFLogo, ComponentModel.ISupportInitialize).EndInit()
            pnl_.ResumeLayout(False)
            XOPanel.ResumeLayout(False)
            CType(XOLogoBackground, ComponentModel.ISupportInitialize).EndInit()
            CType(XOLogo, ComponentModel.ISupportInitialize).EndInit()
            TbctlSettings.ResumeLayout(False)
            tbInterface.ResumeLayout(False)
            GbxPanels.ResumeLayout(False)
            tbStorage.ResumeLayout(False)
            GbxDatabase.ResumeLayout(False)
            GbxDatabase.PerformLayout()
            GbxCloudStorageProvider.ResumeLayout(False)
            GbxCloudStorageProvider.PerformLayout()
            GbxWatermark.ResumeLayout(False)
            GbxWatermark.PerformLayout()
            GbxUploadLimit.ResumeLayout(False)
            GbxUploadLimit.PerformLayout()
            CType(nudUploadPDF, ComponentModel.ISupportInitialize).EndInit()
            CType(nudUploadPhoto, ComponentModel.ISupportInitialize).EndInit()
            tbSecurity.ResumeLayout(False)
            Gbx4.ResumeLayout(False)
            Gbx4.PerformLayout()
            Gbx2.ResumeLayout(False)
            CType(nudMinPassword, ComponentModel.ISupportInitialize).EndInit()
            ResumeLayout(False)
            PerformLayout()
        End Sub
        Friend WithEvents TbctlSettings As CMCv.UI.Control.Tbx
        Friend WithEvents tbInterface As TabPage
        Friend WithEvents CboProfile As CMCv.UI.Control.Cbo
        Friend WithEvents tbStorage As TabPage
        Friend WithEvents tbSecurity As TabPage
        Friend WithEvents CboNewsTicker As CMCv.UI.Control.Cbo
        Friend WithEvents CboStorage As CMCv.UI.Control.Cbo
        Friend WithEvents GbxUploadLimit As CMCv.UI.Control.Gbx
        Friend WithEvents Lbl7 As CMCv.UI.Control.Lbl
        Friend WithEvents nudUploadPDF As NumericUpDown
        Friend WithEvents Lbl6 As CMCv.UI.Control.Lbl
        Friend WithEvents nudUploadPhoto As NumericUpDown
        Friend WithEvents GbxWatermark As CMCv.UI.Control.Gbx
        Friend WithEvents TxtWatermark As CMCv.UI.Control.Txt
        Friend WithEvents GbxPanels As CMCv.UI.Control.Gbx
        Friend WithEvents Gbx2 As CMCv.UI.Control.Gbx
        Friend WithEvents nudMinPassword As NumericUpDown
        Friend WithEvents CboWatermark As CMCv.UI.Control.Cbo
        Friend WithEvents ULblVisibilityShowNewsTicker As CMCv.UI.Control.ULbl
        Friend WithEvents ULblVisibilityShowStorage As CMCv.UI.Control.ULbl
        Friend WithEvents ULblVisibilityShowProfile As CMCv.UI.Control.ULbl
        Friend WithEvents ULblWatermarkText As CMCv.UI.Control.ULbl
        Friend WithEvents ULblWatermarkShowTo As CMCv.UI.Control.ULbl
        Friend WithEvents ULblUploadLimitPdfSize As CMCv.UI.Control.ULbl
        Friend WithEvents ULblUploadLimitPhotoSize As CMCv.UI.Control.ULbl
        Friend WithEvents ULblPasswordMinimumLength As CMCv.UI.Control.ULbl
        Friend WithEvents BtnClose As CMCv.UI.Control.Btn
        Friend WithEvents BtnSave As CMCv.UI.Control.Btn
        Friend WithEvents GbxCloudStorageProvider As CMCv.UI.Control.Gbx
        Friend WithEvents ULblCloudStorageProvider As CMCv.UI.Control.ULbl
        Friend WithEvents ULblCloudStorageApiKey As CMCv.UI.Control.ULbl
        Friend WithEvents TxtApiKey As CMCv.UI.Control.Txt
        Friend WithEvents CboStorageProvider As CMCv.UI.Control.Cbo
        Friend WithEvents TxtApiSecret As CMCv.UI.Control.Txt
        Friend WithEvents ULblCloudStorageApiSecret As CMCv.UI.Control.ULbl
        Friend WithEvents TxtFileDb As CMCv.UI.Control.Txt
        Friend WithEvents ULblCloudStorageApiServiceUrl As CMCv.UI.Control.ULbl
        Friend WithEvents TxtApiServiceUrl As CMCv.UI.Control.Txt
        Friend WithEvents Gbx4 As CMCv.UI.Control.Gbx
        Friend WithEvents ULblClientCode As CMCv.UI.Control.ULbl
        Friend WithEvents TxtClientName As CMCv.UI.Control.Txt
        Friend WithEvents TxtClientCode As CMCv.UI.Control.Txt
        Friend WithEvents ULblClientName As CMCv.UI.Control.ULbl
        Friend WithEvents ULblCloudStorageBucketName As CMCv.UI.Control.ULbl
        Friend WithEvents TxtApiBucketName As CMCv.UI.Control.Txt
        Friend WithEvents GbxDatabase As CMCv.UI.Control.Gbx
        Friend WithEvents ULblDatabaseMaximumSize As CMCv.UI.Control.ULbl
        Friend WithEvents LblDbSize As CMCv.UI.Control.Lbl
        Friend WithEvents TxtDatabaseMaxSize As CMCv.UI.Control.Txt
    End Class
End Namespace