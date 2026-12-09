Namespace UI.Canvas
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class FRMcdinEditor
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
            BtnSave = New CMCv.UI.Control.Btn(components)
            BtnCancel = New CMCv.UI.Control.Btn(components)
            TxtDeptCode = New CMCv.UI.Control.Txt(components)
            CboCompany = New CMCv.UI.Control.Cbo(components)
            TxtDeptName = New CMCv.UI.Control.Txt(components)
            TxtDescription = New CMCv.UI.Control.Txt(components)
            ULblCompany = New CMCv.UI.Control.ULbl()
            ULblDepartmentCode = New CMCv.UI.Control.ULbl()
            ULblDepartmentName = New CMCv.UI.Control.ULbl()
            ULblDescription = New CMCv.UI.Control.ULbl()
            ChkAddNew = New CMCv.UI.Control.Chk(components)
            TbxDepartment = New CMCv.UI.Control.Tbx(components)
            TpDetail = New TabPage()
            PnlBottomButton.SuspendLayout()
            CType(SLFLogo, ComponentModel.ISupportInitialize).BeginInit()
            pnl_.SuspendLayout()
            XOPanel.SuspendLayout()
            CType(XOLogoBackground, ComponentModel.ISupportInitialize).BeginInit()
            CType(XOLogo, ComponentModel.ISupportInitialize).BeginInit()
            TbxDepartment.SuspendLayout()
            TpDetail.SuspendLayout()
            SuspendLayout()
            ' 
            ' PnlBottomButton
            ' 
            PnlBottomButton.Controls.Add(ChkAddNew)
            PnlBottomButton.Controls.Add(BtnSave)
            PnlBottomButton.Controls.Add(BtnCancel)
            PnlBottomButton.Location = New Point(0, 736)
            PnlBottomButton.Margin = New Padding(7, 5, 7, 5)
            PnlBottomButton.Size = New Size(824, 97)
            PnlBottomButton.Controls.SetChildIndex(BtnCancel, 0)
            PnlBottomButton.Controls.SetChildIndex(BtnSave, 0)
            PnlBottomButton.Controls.SetChildIndex(ChkAddNew, 0)
            ' 
            ' XOSubtitle
            ' 
            XOSubtitle.Location = New Point(117, 60)
            XOSubtitle.Size = New Size(693, 25)
            ' 
            ' XOFormTitle
            ' 
            XOFormTitle.Location = New Point(88, 12)
            XOFormTitle.Size = New Size(722, 48)
            ' 
            ' pnl_
            ' 
            pnl_.Margin = New Padding(7, 5, 7, 5)
            pnl_.Size = New Size(824, 110)
            ' 
            ' XOPanel
            ' 
            XOPanel.Controls.Add(TbxDepartment)
            XOPanel.Margin = New Padding(7, 5, 7, 5)
            XOPanel.Size = New Size(824, 833)
            XOPanel.Controls.SetChildIndex(TbxDepartment, 0)
            XOPanel.Controls.SetChildIndex(PnlBottomButton, 0)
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
            BtnSave.Location = New Point(460, 13)
            BtnSave.Margin = New Padding(6, 5, 6, 5)
            BtnSave.Name = "BtnSave"
            BtnSave.Size = New Size(167, 77)
            BtnSave.TabIndex = 4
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
            BtnCancel.Location = New Point(637, 13)
            BtnCancel.Margin = New Padding(6, 5, 6, 5)
            BtnCancel.Name = "BtnCancel"
            BtnCancel.Size = New Size(167, 77)
            BtnCancel.TabIndex = 6
            BtnCancel.Text = "&Close"
            BtnCancel.UseVisualStyleBackColor = False
            BtnCancel.XOButtonType = CMCv.UI.Control.ControlCodeBase.ButtonType.No
            BtnCancel.XOShowBorderOnFocus = False
            BtnCancel.XOValidateAllInput = False
            BtnCancel.XOValidateAllInputTag = Nothing
            ' 
            ' TxtDeptCode
            ' 
            TxtDeptCode.Font = New Font("Segoe UI", 12F)
            TxtDeptCode.Location = New Point(306, 108)
            TxtDeptCode.Margin = New Padding(6, 5, 6, 5)
            TxtDeptCode.MaxLength = 255
            TxtDeptCode.Name = "TxtDeptCode"
            TxtDeptCode.Size = New Size(425, 39)
            TxtDeptCode.TabIndex = 1
            TxtDeptCode.Tag = "txt"
            TxtDeptCode.XOAutoTrim = True
            TxtDeptCode.XOHighlightColor = Color.LightYellow
            TxtDeptCode.XOHighlightOnFocus = True
            TxtDeptCode.XOIsBlank = True
            TxtDeptCode.XOIsMandatory = True
            TxtDeptCode.XOIsPlaceholder = False
            TxtDeptCode.XOIsReplaceEmptyString = False
            TxtDeptCode.XOIsSearch = False
            TxtDeptCode.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.UPPERCASE
            TxtDeptCode.XOLinkedButton = Nothing
            TxtDeptCode.XOLinkedLabel = ULblDepartmentCode
            TxtDeptCode.XOMandatoryBgColor = Color.LightPink
            TxtDeptCode.XOMandatoryBgColorDefault = Color.White
            TxtDeptCode.XOMandatoryMessage = Nothing
            TxtDeptCode.XOPasswordLengthMin = 8
            TxtDeptCode.XOPasswordStrengthCalc = False
            TxtDeptCode.XOPasswordStrengthScore = 0
            TxtDeptCode.XOPasswordStrengthText = Nothing
            TxtDeptCode.XOPlaceholderText = "Type then press Enter"
            TxtDeptCode.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.TextNumberNoSpace
            TxtDeptCode.XOSelectOnFocus = True
            TxtDeptCode.XOSqlText = ""
            ' 
            ' CboCompany
            ' 
            CboCompany.DropDownStyle = ComboBoxStyle.DropDownList
            CboCompany.DropDownWidth = 350
            CboCompany.FlatStyle = FlatStyle.Flat
            CboCompany.Font = New Font("Segoe UI", 12F)
            CboCompany.FormattingEnabled = True
            CboCompany.Location = New Point(306, 38)
            CboCompany.Margin = New Padding(6, 5, 6, 5)
            CboCompany.Name = "CboCompany"
            CboCompany.Size = New Size(425, 40)
            CboCompany.TabIndex = 0
            CboCompany.XOLinkedLabel = ULblCompany
            ' 
            ' TxtDeptName
            ' 
            TxtDeptName.Font = New Font("Segoe UI", 12F)
            TxtDeptName.Location = New Point(306, 178)
            TxtDeptName.Margin = New Padding(6, 5, 6, 5)
            TxtDeptName.MaxLength = 255
            TxtDeptName.Name = "TxtDeptName"
            TxtDeptName.Size = New Size(425, 39)
            TxtDeptName.TabIndex = 2
            TxtDeptName.Tag = "txt"
            TxtDeptName.XOAutoTrim = True
            TxtDeptName.XOHighlightColor = Color.LightYellow
            TxtDeptName.XOHighlightOnFocus = True
            TxtDeptName.XOIsBlank = True
            TxtDeptName.XOIsMandatory = True
            TxtDeptName.XOIsPlaceholder = False
            TxtDeptName.XOIsReplaceEmptyString = False
            TxtDeptName.XOIsSearch = False
            TxtDeptName.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.UPPERCASE
            TxtDeptName.XOLinkedButton = Nothing
            TxtDeptName.XOLinkedLabel = ULblDepartmentName
            TxtDeptName.XOMandatoryBgColor = Color.LightPink
            TxtDeptName.XOMandatoryBgColorDefault = Color.White
            TxtDeptName.XOMandatoryMessage = Nothing
            TxtDeptName.XOPasswordLengthMin = 8
            TxtDeptName.XOPasswordStrengthCalc = False
            TxtDeptName.XOPasswordStrengthScore = 0
            TxtDeptName.XOPasswordStrengthText = Nothing
            TxtDeptName.XOPlaceholderText = "Type then press Enter"
            TxtDeptName.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.TextNumberAndSpace
            TxtDeptName.XOSelectOnFocus = False
            TxtDeptName.XOSqlText = ""
            ' 
            ' TxtDescription
            ' 
            TxtDescription.Font = New Font("Segoe UI", 12F)
            TxtDescription.Location = New Point(306, 247)
            TxtDescription.Margin = New Padding(6, 5, 6, 5)
            TxtDescription.MaxLength = 255
            TxtDescription.Multiline = True
            TxtDescription.Name = "TxtDescription"
            TxtDescription.Size = New Size(425, 254)
            TxtDescription.TabIndex = 3
            TxtDescription.Tag = "txt"
            TxtDescription.XOAutoTrim = False
            TxtDescription.XOHighlightColor = Color.LightYellow
            TxtDescription.XOHighlightOnFocus = True
            TxtDescription.XOIsBlank = True
            TxtDescription.XOIsMandatory = False
            TxtDescription.XOIsPlaceholder = False
            TxtDescription.XOIsReplaceEmptyString = False
            TxtDescription.XOIsSearch = False
            TxtDescription.XOLetterCase = CMCv.UI.Control.ControlCodeBase.EnumLetterCase.UPPERCASE
            TxtDescription.XOLinkedButton = Nothing
            TxtDescription.XOLinkedLabel = ULblDescription
            TxtDescription.XOMandatoryBgColor = Color.LightPink
            TxtDescription.XOMandatoryBgColorDefault = Color.White
            TxtDescription.XOMandatoryMessage = Nothing
            TxtDescription.XOPasswordLengthMin = 8
            TxtDescription.XOPasswordStrengthCalc = False
            TxtDescription.XOPasswordStrengthScore = 0
            TxtDescription.XOPasswordStrengthText = Nothing
            TxtDescription.XOPlaceholderText = "Type then press Enter"
            TxtDescription.XORestriction = CMCv.UI.Control.ControlCodeBase.EnumRestriction.None
            TxtDescription.XOSelectOnFocus = False
            TxtDescription.XOSqlText = ""
            ' 
            ' ULblCompany
            ' 
            ULblCompany.BackColor = Color.MistyRose
            ULblCompany.Location = New Point(16, 38)
            ULblCompany.Margin = New Padding(9, 6, 9, 6)
            ULblCompany.Name = "ULblCompany"
            ULblCompany.Size = New Size(272, 39)
            ULblCompany.TabIndex = 1004
            ULblCompany.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Red
            ULblCompany.XOLinkedText = Nothing
            ULblCompany.XOText = "Company"
            ULblCompany.XOTextAdjuster = False
            ULblCompany.XOTextBorder = False
            ' 
            ' ULblDepartmentCode
            ' 
            ULblDepartmentCode.BackColor = Color.MistyRose
            ULblDepartmentCode.Location = New Point(16, 108)
            ULblDepartmentCode.Margin = New Padding(9, 6, 9, 6)
            ULblDepartmentCode.Name = "ULblDepartmentCode"
            ULblDepartmentCode.Size = New Size(272, 39)
            ULblDepartmentCode.TabIndex = 1005
            ULblDepartmentCode.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Red
            ULblDepartmentCode.XOLinkedText = Nothing
            ULblDepartmentCode.XOText = "Dept. Code"
            ULblDepartmentCode.XOTextAdjuster = False
            ULblDepartmentCode.XOTextBorder = False
            ' 
            ' ULblDepartmentName
            ' 
            ULblDepartmentName.BackColor = Color.MistyRose
            ULblDepartmentName.Location = New Point(16, 178)
            ULblDepartmentName.Margin = New Padding(9, 6, 9, 6)
            ULblDepartmentName.Name = "ULblDepartmentName"
            ULblDepartmentName.Size = New Size(272, 39)
            ULblDepartmentName.TabIndex = 1006
            ULblDepartmentName.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Red
            ULblDepartmentName.XOLinkedText = Nothing
            ULblDepartmentName.XOText = "Dept. Name"
            ULblDepartmentName.XOTextAdjuster = False
            ULblDepartmentName.XOTextBorder = False
            ' 
            ' ULblDescription
            ' 
            ULblDescription.BackColor = Color.Moccasin
            ULblDescription.Location = New Point(16, 247)
            ULblDescription.Margin = New Padding(9, 6, 9, 6)
            ULblDescription.Name = "ULblDescription"
            ULblDescription.Size = New Size(272, 254)
            ULblDescription.TabIndex = 1007
            ULblDescription.XOLabelColor = CMCv.UI.Control.ControlCodeBase.EnumColorSelect.Yellow
            ULblDescription.XOLinkedText = Nothing
            ULblDescription.XOText = "Description"
            ULblDescription.XOTextAdjuster = False
            ULblDescription.XOTextBorder = False
            ' 
            ' ChkAddNew
            ' 
            ChkAddNew.Anchor = AnchorStyles.Top Or AnchorStyles.Right
            ChkAddNew.AutoSize = True
            ChkAddNew.BackColor = Color.FromArgb(CByte(12), CByte(18), CByte(40))
            ChkAddNew.FlatStyle = FlatStyle.Flat
            ChkAddNew.Font = New Font("Segoe UI", 12F)
            ChkAddNew.ForeColor = Color.White
            ChkAddNew.Location = New Point(231, 35)
            ChkAddNew.Name = "ChkAddNew"
            ChkAddNew.Size = New Size(221, 36)
            ChkAddNew.TabIndex = 7
            ChkAddNew.Text = "Add new on Save"
            ChkAddNew.UseVisualStyleBackColor = False
            ChkAddNew.XOCheckColor = Color.White
            ' 
            ' TbxDepartment
            ' 
            TbxDepartment.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
            TbxDepartment.Controls.Add(TpDetail)
            TbxDepartment.Font = New Font("Segoe UI", 12F)
            TbxDepartment.Location = New Point(20, 25)
            TbxDepartment.Name = "TbxDepartment"
            TbxDepartment.SelectedIndex = 0
            TbxDepartment.Size = New Size(784, 700)
            TbxDepartment.TabIndex = 1008
            ' 
            ' TpDetail
            ' 
            TpDetail.AutoScroll = True
            TpDetail.BackColor = Color.FromArgb(CByte(11), CByte(28), CByte(45))
            TpDetail.Controls.Add(ULblDepartmentName)
            TpDetail.Controls.Add(ULblDescription)
            TpDetail.Controls.Add(ULblDepartmentCode)
            TpDetail.Controls.Add(TxtDescription)
            TpDetail.Controls.Add(ULblCompany)
            TpDetail.Controls.Add(TxtDeptName)
            TpDetail.Controls.Add(TxtDeptCode)
            TpDetail.Controls.Add(CboCompany)
            TpDetail.Location = New Point(4, 41)
            TpDetail.Name = "TpDetail"
            TpDetail.Padding = New Padding(3)
            TpDetail.Size = New Size(776, 655)
            TpDetail.TabIndex = 0
            TpDetail.Text = "DETAIL"
            ' 
            ' FRMcdinEditor
            ' 
            AutoScaleDimensions = New SizeF(10F, 25F)
            ClientSize = New Size(824, 965)
            Margin = New Padding(10, 5, 10, 5)
            Name = "FRMcdinEditor"
            PnlBottomButton.ResumeLayout(False)
            PnlBottomButton.PerformLayout()
            CType(SLFLogo, ComponentModel.ISupportInitialize).EndInit()
            pnl_.ResumeLayout(False)
            XOPanel.ResumeLayout(False)
            CType(XOLogoBackground, ComponentModel.ISupportInitialize).EndInit()
            CType(XOLogo, ComponentModel.ISupportInitialize).EndInit()
            TbxDepartment.ResumeLayout(False)
            TpDetail.ResumeLayout(False)
            TpDetail.PerformLayout()
            ResumeLayout(False)
            PerformLayout()
        End Sub
        Friend WithEvents BtnSave As CMCv.UI.Control.Btn
        Friend WithEvents BtnCancel As CMCv.UI.Control.Btn
        Friend WithEvents TxtDeptName As CMCv.UI.Control.Txt
        Friend WithEvents CboCompany As CMCv.UI.Control.Cbo
        Friend WithEvents TxtDeptCode As CMCv.UI.Control.Txt
        Friend WithEvents TxtDescription As CMCv.UI.Control.Txt
        Friend WithEvents ULblDepartmentName As CMCv.UI.Control.ULbl
        Friend WithEvents ULblDepartmentCode As CMCv.UI.Control.ULbl
        Friend WithEvents ULblCompany As CMCv.UI.Control.ULbl
        Friend WithEvents ULblDescription As CMCv.UI.Control.ULbl
        Friend WithEvents ChkAddNew As CMCv.UI.Control.Chk
        Friend WithEvents TbxDepartment As CMCv.UI.Control.Tbx
        Friend WithEvents TpDetail As TabPage
    End Class
End Namespace