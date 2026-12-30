Namespace UI.Canvas
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FRMerrorreporting
        Inherits UI.Canvas.FRMstandardFooter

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
            Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(FRMerrorreporting))
            BtnClose = New UI.Control.Btn(components)
            Tbctl1 = New UI.Control.Tbx(components)
            tp_ApplicationFault = New System.Windows.Forms.TabPage()
            Lbl4 = New UI.Control.Lbl(components)
            TxtAppBuild = New UI.Control.Txt(components)
            TxtErrorNumber = New UI.Control.Txt(components)
            Lbl3 = New UI.Control.Lbl(components)
            TxtErrorMessage = New UI.Control.Txt(components)
            Lbl2 = New UI.Control.Lbl(components)
            TxtErrorType = New UI.Control.Txt(components)
            Lbl1 = New UI.Control.Lbl(components)
            tp_SystemInformation = New System.Windows.Forms.TabPage()
            ChkErrorReporting = New UI.Control.Chk(components)
            PnlBottomButton.SuspendLayout()
            CType(SLFLogo, ComponentModel.ISupportInitialize).BeginInit()
            pnl_.SuspendLayout()
            XOPanel.SuspendLayout()
            CType(XOLogoBackground, ComponentModel.ISupportInitialize).BeginInit()
            CType(XOLogo, ComponentModel.ISupportInitialize).BeginInit()
            Tbctl1.SuspendLayout()
            tp_ApplicationFault.SuspendLayout()
            SuspendLayout()
            ' 
            ' PnlBottomButton
            ' 
            PnlBottomButton.Controls.Add(ChkErrorReporting)
            PnlBottomButton.Controls.Add(BtnClose)
            PnlBottomButton.Location = New System.Drawing.Point(0, 764)
            PnlBottomButton.Margin = New System.Windows.Forms.Padding(7, 5, 7, 5)
            PnlBottomButton.Size = New System.Drawing.Size(1086, 96)
            PnlBottomButton.Controls.SetChildIndex(BtnClose, 0)
            PnlBottomButton.Controls.SetChildIndex(ChkErrorReporting, 0)
            ' 
            ' SLFLogo
            ' 
            SLFLogo.BackColor = Drawing.Color.Red
            SLFLogo.Image = CType(resources.GetObject("SLFLogo.Image"), Drawing.Image)
            SLFLogo.Margin = New System.Windows.Forms.Padding(7, 5, 7, 5)
            ' 
            ' XOSubtitle
            ' 
            XOSubtitle.Location = New System.Drawing.Point(117, 62)
            XOSubtitle.Margin = New System.Windows.Forms.Padding(11, 0, 11, 0)
            XOSubtitle.Size = New System.Drawing.Size(955, 25)
            ' 
            ' XOFormTitle
            ' 
            XOFormTitle.Margin = New System.Windows.Forms.Padding(11, 0, 11, 0)
            XOFormTitle.Size = New System.Drawing.Size(984, 48)
            ' 
            ' pnl_
            ' 
            pnl_.Margin = New System.Windows.Forms.Padding(7, 5, 7, 5)
            pnl_.Size = New System.Drawing.Size(1086, 118)
            ' 
            ' XOPanel
            ' 
            XOPanel.Controls.Add(Tbctl1)
            XOPanel.Location = New System.Drawing.Point(0, 118)
            XOPanel.Margin = New System.Windows.Forms.Padding(7, 5, 7, 5)
            XOPanel.Size = New System.Drawing.Size(1086, 860)
            XOPanel.Controls.SetChildIndex(PnlBottomButton, 0)
            XOPanel.Controls.SetChildIndex(Tbctl1, 0)
            ' 
            ' XOLogoBackground
            ' 
            XOLogoBackground.Margin = New System.Windows.Forms.Padding(11, 20, 11, 20)
            ' 
            ' BtnClose
            ' 
            BtnClose.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right
            BtnClose.BackColor = Drawing.Color.Red
            BtnClose.Cursor = System.Windows.Forms.Cursors.Hand
            BtnClose.FlatAppearance.BorderColor = Drawing.Color.FromArgb(CByte(195), CByte(0), CByte(0))
            BtnClose.FlatAppearance.BorderSize = 2
            BtnClose.FlatAppearance.MouseOverBackColor = Drawing.Color.FromArgb(CByte(255), CByte(20), CByte(20))
            BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            BtnClose.Font = New System.Drawing.Font("Segoe UI", 12.0F, Drawing.FontStyle.Bold)
            BtnClose.ForeColor = Drawing.Color.White
            BtnClose.Location = New System.Drawing.Point(899, 14)
            BtnClose.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            BtnClose.Name = "BtnClose"
            BtnClose.Size = New System.Drawing.Size(167, 77)
            BtnClose.TabIndex = 0
            BtnClose.Text = "Close"
            BtnClose.UseVisualStyleBackColor = False
            BtnClose.XOButtonType = UI.Control.ControlCodeBase.ButtonType.No
            BtnClose.XOShowBorderOnFocus = False
            BtnClose.XOValidateAllInput = False
            BtnClose.XOValidateAllInputTag = Nothing
            ' 
            ' Tbctl1
            ' 
            Tbctl1.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            Tbctl1.Controls.Add(tp_ApplicationFault)
            Tbctl1.Controls.Add(tp_SystemInformation)
            Tbctl1.Font = New System.Drawing.Font("Segoe UI", 12.0F)
            Tbctl1.Location = New System.Drawing.Point(20, 12)
            Tbctl1.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            Tbctl1.Name = "Tbctl1"
            Tbctl1.SelectedIndex = 0
            Tbctl1.Size = New System.Drawing.Size(1046, 749)
            Tbctl1.TabIndex = 1
            ' 
            ' tp_ApplicationFault
            ' 
            tp_ApplicationFault.BackColor = Drawing.Color.FromArgb(CByte(11), CByte(28), CByte(45))
            tp_ApplicationFault.Controls.Add(Lbl4)
            tp_ApplicationFault.Controls.Add(TxtAppBuild)
            tp_ApplicationFault.Controls.Add(TxtErrorNumber)
            tp_ApplicationFault.Controls.Add(Lbl3)
            tp_ApplicationFault.Controls.Add(TxtErrorMessage)
            tp_ApplicationFault.Controls.Add(Lbl2)
            tp_ApplicationFault.Controls.Add(TxtErrorType)
            tp_ApplicationFault.Controls.Add(Lbl1)
            tp_ApplicationFault.Location = New System.Drawing.Point(4, 41)
            tp_ApplicationFault.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            tp_ApplicationFault.Name = "tp_ApplicationFault"
            tp_ApplicationFault.Padding = New System.Windows.Forms.Padding(6, 5, 6, 5)
            tp_ApplicationFault.Size = New System.Drawing.Size(1038, 704)
            tp_ApplicationFault.TabIndex = 0
            tp_ApplicationFault.Text = "APP FAULT"
            ' 
            ' Lbl4
            ' 
            Lbl4.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Lbl4.AutoSize = True
            Lbl4.Font = New System.Drawing.Font("Segoe UI", 12.0F)
            Lbl4.ForeColor = Drawing.Color.White
            Lbl4.Location = New System.Drawing.Point(423, 552)
            Lbl4.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Lbl4.Name = "Lbl4"
            Lbl4.Size = New System.Drawing.Size(207, 32)
            Lbl4.TabIndex = 7
            Lbl4.Text = "Application Build :"
            Lbl4.XOCustomElipsis = False
            ' 
            ' TxtAppBuild
            ' 
            TxtAppBuild.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            TxtAppBuild.BackColor = Drawing.Color.White
            TxtAppBuild.Font = New System.Drawing.Font("Segoe UI", 12.0F)
            TxtAppBuild.Location = New System.Drawing.Point(423, 597)
            TxtAppBuild.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            TxtAppBuild.MaxLength = 255
            TxtAppBuild.Name = "TxtAppBuild"
            TxtAppBuild.ReadOnly = True
            TxtAppBuild.Size = New System.Drawing.Size(341, 39)
            TxtAppBuild.TabIndex = 6
            TxtAppBuild.Tag = "txt"
            TxtAppBuild.XOAutoTrim = False
            TxtAppBuild.XOHighlightColor = Drawing.Color.LightYellow
            TxtAppBuild.XOHighlightOnFocus = True
            TxtAppBuild.XOIsBlank = True
            TxtAppBuild.XOIsMandatory = False
            TxtAppBuild.XOIsPlaceholder = False
            TxtAppBuild.XOIsReplaceEmptyString = False
            TxtAppBuild.XOIsSearch = False
            TxtAppBuild.XOLetterCase = UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtAppBuild.XOLinkedButton = Nothing
            TxtAppBuild.XOLinkedLabel = Nothing
            TxtAppBuild.XOMandatoryBgColor = Drawing.Color.LightPink
            TxtAppBuild.XOMandatoryBgColorDefault = Drawing.Color.White
            TxtAppBuild.XOMandatoryMessage = Nothing
            TxtAppBuild.XOPasswordLengthMin = 8
            TxtAppBuild.XOPasswordStrengthCalc = False
            TxtAppBuild.XOPasswordStrengthScore = 0
            TxtAppBuild.XOPasswordStrengthText = Nothing
            TxtAppBuild.XOPlaceholderText = "Type then press Enter"
            TxtAppBuild.XORestriction = UI.Control.ControlCodeBase.EnumRestriction.None
            TxtAppBuild.XOSelectOnFocus = False
            TxtAppBuild.XOSqlText = Nothing
            ' 
            ' TxtErrorNumber
            ' 
            TxtErrorNumber.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            TxtErrorNumber.BackColor = Drawing.Color.White
            TxtErrorNumber.Font = New System.Drawing.Font("Segoe UI", 12.0F)
            TxtErrorNumber.Location = New System.Drawing.Point(10, 597)
            TxtErrorNumber.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            TxtErrorNumber.MaxLength = 255
            TxtErrorNumber.Name = "TxtErrorNumber"
            TxtErrorNumber.ReadOnly = True
            TxtErrorNumber.Size = New System.Drawing.Size(401, 39)
            TxtErrorNumber.TabIndex = 5
            TxtErrorNumber.Tag = "txt"
            TxtErrorNumber.XOAutoTrim = False
            TxtErrorNumber.XOHighlightColor = Drawing.Color.LightYellow
            TxtErrorNumber.XOHighlightOnFocus = True
            TxtErrorNumber.XOIsBlank = True
            TxtErrorNumber.XOIsMandatory = False
            TxtErrorNumber.XOIsPlaceholder = False
            TxtErrorNumber.XOIsReplaceEmptyString = False
            TxtErrorNumber.XOIsSearch = False
            TxtErrorNumber.XOLetterCase = UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtErrorNumber.XOLinkedButton = Nothing
            TxtErrorNumber.XOLinkedLabel = Nothing
            TxtErrorNumber.XOMandatoryBgColor = Drawing.Color.LightPink
            TxtErrorNumber.XOMandatoryBgColorDefault = Drawing.Color.White
            TxtErrorNumber.XOMandatoryMessage = Nothing
            TxtErrorNumber.XOPasswordLengthMin = 8
            TxtErrorNumber.XOPasswordStrengthCalc = False
            TxtErrorNumber.XOPasswordStrengthScore = 0
            TxtErrorNumber.XOPasswordStrengthText = Nothing
            TxtErrorNumber.XOPlaceholderText = "Type then press Enter"
            TxtErrorNumber.XORestriction = UI.Control.ControlCodeBase.EnumRestriction.None
            TxtErrorNumber.XOSelectOnFocus = False
            TxtErrorNumber.XOSqlText = Nothing
            ' 
            ' Lbl3
            ' 
            Lbl3.Anchor = System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left
            Lbl3.AutoSize = True
            Lbl3.Font = New System.Drawing.Font("Segoe UI", 12.0F)
            Lbl3.ForeColor = Drawing.Color.White
            Lbl3.Location = New System.Drawing.Point(10, 552)
            Lbl3.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Lbl3.Name = "Lbl3"
            Lbl3.Size = New System.Drawing.Size(171, 32)
            Lbl3.TabIndex = 4
            Lbl3.Text = "Error Number :"
            Lbl3.XOCustomElipsis = False
            ' 
            ' TxtErrorMessage
            ' 
            TxtErrorMessage.Anchor = System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right
            TxtErrorMessage.Font = New System.Drawing.Font("Segoe UI", 12.0F)
            TxtErrorMessage.Location = New System.Drawing.Point(10, 160)
            TxtErrorMessage.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            TxtErrorMessage.MaxLength = 255
            TxtErrorMessage.Multiline = True
            TxtErrorMessage.Name = "TxtErrorMessage"
            TxtErrorMessage.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
            TxtErrorMessage.Size = New System.Drawing.Size(1009, 383)
            TxtErrorMessage.TabIndex = 3
            TxtErrorMessage.Tag = "txt"
            TxtErrorMessage.XOAutoTrim = False
            TxtErrorMessage.XOHighlightColor = Drawing.Color.LightYellow
            TxtErrorMessage.XOHighlightOnFocus = True
            TxtErrorMessage.XOIsBlank = True
            TxtErrorMessage.XOIsMandatory = False
            TxtErrorMessage.XOIsPlaceholder = False
            TxtErrorMessage.XOIsReplaceEmptyString = False
            TxtErrorMessage.XOIsSearch = False
            TxtErrorMessage.XOLetterCase = UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtErrorMessage.XOLinkedButton = Nothing
            TxtErrorMessage.XOLinkedLabel = Nothing
            TxtErrorMessage.XOMandatoryBgColor = Drawing.Color.LightPink
            TxtErrorMessage.XOMandatoryBgColorDefault = Drawing.Color.White
            TxtErrorMessage.XOMandatoryMessage = Nothing
            TxtErrorMessage.XOPasswordLengthMin = 8
            TxtErrorMessage.XOPasswordStrengthCalc = False
            TxtErrorMessage.XOPasswordStrengthScore = 0
            TxtErrorMessage.XOPasswordStrengthText = Nothing
            TxtErrorMessage.XOPlaceholderText = "Type then press Enter"
            TxtErrorMessage.XORestriction = UI.Control.ControlCodeBase.EnumRestriction.None
            TxtErrorMessage.XOSelectOnFocus = False
            TxtErrorMessage.XOSqlText = Nothing
            ' 
            ' Lbl2
            ' 
            Lbl2.AutoSize = True
            Lbl2.Font = New System.Drawing.Font("Segoe UI", 12.0F)
            Lbl2.ForeColor = Drawing.Color.White
            Lbl2.Location = New System.Drawing.Point(10, 113)
            Lbl2.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Lbl2.Name = "Lbl2"
            Lbl2.Size = New System.Drawing.Size(120, 32)
            Lbl2.TabIndex = 2
            Lbl2.Text = "Message :"
            Lbl2.XOCustomElipsis = False
            ' 
            ' TxtErrorType
            ' 
            TxtErrorType.BackColor = Drawing.Color.White
            TxtErrorType.Font = New System.Drawing.Font("Segoe UI", 12.0F)
            TxtErrorType.Location = New System.Drawing.Point(10, 52)
            TxtErrorType.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            TxtErrorType.MaxLength = 255
            TxtErrorType.Name = "TxtErrorType"
            TxtErrorType.ReadOnly = True
            TxtErrorType.Size = New System.Drawing.Size(401, 39)
            TxtErrorType.TabIndex = 1
            TxtErrorType.Tag = "txt"
            TxtErrorType.XOAutoTrim = False
            TxtErrorType.XOHighlightColor = Drawing.Color.LightYellow
            TxtErrorType.XOHighlightOnFocus = True
            TxtErrorType.XOIsBlank = True
            TxtErrorType.XOIsMandatory = False
            TxtErrorType.XOIsPlaceholder = False
            TxtErrorType.XOIsReplaceEmptyString = False
            TxtErrorType.XOIsSearch = False
            TxtErrorType.XOLetterCase = UI.Control.ControlCodeBase.EnumLetterCase.Normal
            TxtErrorType.XOLinkedButton = Nothing
            TxtErrorType.XOLinkedLabel = Nothing
            TxtErrorType.XOMandatoryBgColor = Drawing.Color.LightPink
            TxtErrorType.XOMandatoryBgColorDefault = Drawing.Color.White
            TxtErrorType.XOMandatoryMessage = Nothing
            TxtErrorType.XOPasswordLengthMin = 8
            TxtErrorType.XOPasswordStrengthCalc = False
            TxtErrorType.XOPasswordStrengthScore = 0
            TxtErrorType.XOPasswordStrengthText = Nothing
            TxtErrorType.XOPlaceholderText = "Type then press Enter"
            TxtErrorType.XORestriction = UI.Control.ControlCodeBase.EnumRestriction.None
            TxtErrorType.XOSelectOnFocus = False
            TxtErrorType.XOSqlText = Nothing
            ' 
            ' Lbl1
            ' 
            Lbl1.AutoSize = True
            Lbl1.Font = New System.Drawing.Font("Segoe UI", 12F)
            Lbl1.ForeColor = Drawing.Color.White
            Lbl1.Location = New System.Drawing.Point(10, 5)
            Lbl1.Margin = New System.Windows.Forms.Padding(6, 0, 6, 0)
            Lbl1.Name = "Lbl1"
            Lbl1.Size = New System.Drawing.Size(77, 32)
            Lbl1.TabIndex = 0
            Lbl1.Text = "Type :"
            Lbl1.XOCustomElipsis = False
            ' 
            ' tp_SystemInformation
            ' 
            tp_SystemInformation.BackColor = Drawing.Color.FromArgb(CByte(11), CByte(28), CByte(45))
            tp_SystemInformation.Location = New System.Drawing.Point(4, 41)
            tp_SystemInformation.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            tp_SystemInformation.Name = "tp_SystemInformation"
            tp_SystemInformation.Padding = New System.Windows.Forms.Padding(6, 5, 6, 5)
            tp_SystemInformation.Size = New System.Drawing.Size(1038, 704)
            tp_SystemInformation.TabIndex = 1
            tp_SystemInformation.Text = "SYSTEM INFO"
            ' 
            ' ChkErrorReporting
            ' 
            ChkErrorReporting.AutoSize = True
            ChkErrorReporting.BackColor = Drawing.Color.FromArgb(CByte(12), CByte(18), CByte(40))
            ChkErrorReporting.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            ChkErrorReporting.Font = New System.Drawing.Font("Segoe UI", 12F)
            ChkErrorReporting.ForeColor = Drawing.Color.White
            ChkErrorReporting.Location = New System.Drawing.Point(497, 28)
            ChkErrorReporting.Margin = New System.Windows.Forms.Padding(6, 5, 6, 5)
            ChkErrorReporting.Name = "ChkErrorReporting"
            ChkErrorReporting.Size = New System.Drawing.Size(365, 36)
            ChkErrorReporting.TabIndex = 1
            ChkErrorReporting.Text = "Report this error to Developer?"
            ChkErrorReporting.TextAlign = Drawing.ContentAlignment.MiddleRight
            ChkErrorReporting.UseVisualStyleBackColor = False
            ChkErrorReporting.Visible = False
            ChkErrorReporting.XOCheckColor = Drawing.Color.Empty
            ' 
            ' FRMerrorreporting
            ' 
            AutoScaleDimensions = New System.Drawing.SizeF(10F, 25F)
            ClientSize = New System.Drawing.Size(1086, 1000)
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
            Margin = New System.Windows.Forms.Padding(10, 5, 10, 5)
            MaximizeBox = False
            MaximumSize = New System.Drawing.Size(1108, 1056)
            MinimizeBox = False
            Name = "FRMerrorreporting"
            ShowInTaskbar = True
            TopMost = True
            PnlBottomButton.ResumeLayout(False)
            PnlBottomButton.PerformLayout()
            CType(SLFLogo, ComponentModel.ISupportInitialize).EndInit()
            pnl_.ResumeLayout(False)
            XOPanel.ResumeLayout(False)
            CType(XOLogoBackground, ComponentModel.ISupportInitialize).EndInit()
            CType(XOLogo, ComponentModel.ISupportInitialize).EndInit()
            Tbctl1.ResumeLayout(False)
            tp_ApplicationFault.ResumeLayout(False)
            tp_ApplicationFault.PerformLayout()
            ResumeLayout(False)
            PerformLayout()
        End Sub
        Friend WithEvents BtnClose As UI.Control.Btn
        Friend WithEvents Tbctl1 As UI.Control.Tbx
        Friend WithEvents tp_ApplicationFault As System.Windows.Forms.TabPage
        Friend WithEvents tp_SystemInformation As System.Windows.Forms.TabPage
        Friend WithEvents TxtErrorNumber As UI.Control.Txt
        Friend WithEvents Lbl3 As UI.Control.Lbl
        Friend WithEvents TxtErrorMessage As UI.Control.Txt
        Friend WithEvents Lbl2 As UI.Control.Lbl
        Friend WithEvents TxtErrorType As UI.Control.Txt
        Friend WithEvents Lbl1 As UI.Control.Lbl
        Friend WithEvents Lbl4 As UI.Control.Lbl
        Friend WithEvents TxtAppBuild As UI.Control.Txt
        Friend WithEvents ChkErrorReporting As UI.Control.Chk

    End Class
End Namespace