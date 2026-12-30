Imports Microsoft.CodeAnalysis.VisualBasic.Syntax

Namespace UI.Canvas
    Public Class FRMdarEditor
        Private WithEvents Com_mms_Menu As New CMCv.UI.View.MenuStrip
        Private Frm_dar_SinglePhotoViewer As FRMaddinsDARsinglePhotoViewer
        Private Frm_dar_SinglePDFViewer As FRMaddinsDARsinglePdfViewer

        Public Event EventRecordSaved()

        Private IsLoading As Boolean
        Private varPhotoByte As Byte()
        Private varExtendedQuery As String
        Private varHour, varMinute As String

        'Private Const varMessageTablesPhotoFileEditor As String = "TPhotoFileEditor"
        Private Const varMessageTableFileEditor As String = "TFileEditor"


        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New(Optional dataproperties As LibApp.Ingrid.Global.Properties = Nothing)
            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            With dataproperties
                If dataproperties IsNot Nothing Then
                    BtnSave.Height = If(.IngridButtonHeight > 0, .IngridButtonHeight, BtnSave.Height)
                    BtnCancel.Height = If(.IngridButtonHeight > 0, .IngridButtonHeight, BtnCancel.Height)
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMdarEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Call LoadIcons()

            IsLoading = True
            Call GetAffectedArea()
            Call GetTemplateTitle()

            Com_mms_Menu.LoadIn(Me, True)
            Com_mms_Menu.ShowMenuFile(CMCv.UI.View.MenuStrip.ShowItem.Yes)

            DgnPictureList.XOGetNewColor()

            If Now.Hour.ToString.Length = 1 Then
                varHour = "0" & Now.Hour.ToString
            ElseIf Now.Hour.ToString.Length = 2 Then
                varHour = Now.Hour.ToString
            End If

            If Now.Minute.ToString.Length = 1 Then
                varMinute = "0" & Now.Minute.ToString
            ElseIf Now.Minute.ToString.Length = 2 Then
                varMinute = Now.Minute.ToString
            End If

            If (varDataProperties.CustomDailyActivityIsNew) Then
                SetValue(varDataProperties.AllParameters, tEmployeeActivity.P_EmployeeActivityToken, CMCv.Security.Encryption.MD5()) ' this will be used to identify the record when saving to mysql database
                varDataProperties.CustomDailyActivityId = CMCv.Security.Encryption.MD5() ' this will be used to identify the record when saving to old sql server database
                MebStart.Text = varHour & ":" & varMinute
                MebEnd.Text = varHour & ":" & varMinute
                TxtContent.Text = String.Empty
                ChkAddNew.Visible = True
                DtpStart.MinDate = CDate($"2015-01-01 00:00:00")
                DtpStart.MaxDate = Now.Date
                DtpStart.Value = Now.Date
                DtpEnd.MaxDate = DateAdd(DateInterval.Year, 99, Now.Date)
                DtpEnd.MinDate = CDate($"{Now.Date.Year}-{Now.Date.Month}-{Now.Date.Day} 00:00:00")
                DtpEnd.Value = Now.Date
            Else
                Call LoadData()
                ChkAddNew.Visible = False
            End If

            With CboFileTag
                .Items.Add("MANIFEST / PACKING LIST")
                .SelectedIndex = 0
                .Items.Add("CERTIFICATE")
                .Items.Add("SDS / TDS")
                .Items.Add("BOOK / REFERENCE")
                .Items.Add("LETTER / AGREEMENT")
                .Items.Add("REVISION")
                .Items.Add("OTHERS")
            End With

            DtpStart.MaxDate = DtpEnd.Value
            DtpEnd.MinDate = DtpStart.Value
            IsLoading = False
        End Sub


        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetAffectedArea()
            CMDdar.Editor.GetAffectedArea(varDataProperties, CboArea)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetTemplateTitle()
            CMDdar.Editor.GetTemplateTitle(varDataProperties, CboTemplate)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub LoadIcons()
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_EDIT, XOLogo,
                                                                        , 512, 512, True, "Module")
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Image_BROWSEFILE,
                                                                       BtnBrowsePhoto,, 24, 24, True, "Button", Me)
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Image_BROWSEFILE,
                                                                       BtnBrowseFile,, 24, 24, True, "Button", Me)
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Image_PREVIEW,
                                                                       BtnPeekPhoto,, 24, 24, True, "Button", Me)
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Image_PREVIEW,
                                                                       BtnPeekFile,, 24, 24, True, "Button", Me)
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Image_ADD,
                                                                       BtnAddPhoto,, 24, 24, True, "Button", Me)
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Image_ADD,
                                                                       BtnAddFile,, 24, 24, True, "Button", Me)

        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub CheckAllInput()
            DtpStart.Focus()
            MebStart.Focus()
            DtpEnd.Focus()
            MebEnd.Focus()
            CboArea.Focus()
            CboTemplate.Focus()
            TxtContent.Focus()
            BtnSave.Focus()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub LoadAttachment()
            Dim varDataSet As New System.Data.DataSet

            DblBuffer(DgnPictureList)
            DgnPictureList.Rows.Clear()
            TxtPhotoPath.Clear()

            DblBuffer(DgnFileList)
            DgnFileList.Rows.Clear()
            TxtFilePath.Clear()

            varDataSet = CMDdar.Editor.DisplayAttachmentGrid(varDataProperties, CULng(varDataProperties.AllParameters(tEmployeeActivity.P_EmployeeActivityId)))

            With varDataSet.Tables(tAttachment.TableName)
                If .Rows.Count > 0 Then
                    For i As Integer = 0 To .Rows.Count - 1
                        If .Rows(i).Item(tAttachment.C_AttachmentExtension).ToString.ToLower IsNot "pdf" Then
                            DgnPictureList.Rows.Add(.Rows(i).Item(tAttachment.C_AttachmentId), .Rows(i).Item(tAttachment.C_AttachmentFileNameOriginal), .Rows(i).Item(tAttachment.C_AttachmentTag), .Rows(i).Item(tAttachment.C_AttachmentDateCreated), .Rows(i).Item(tAttachment.C_AttachmentUrl), "", .Rows(i).Item(tAttachment.C_AttachmentUploader))
                        ElseIf .Rows(i).Item(tAttachment.C_AttachmentExtension).ToString.ToLower = "pdf" Then
                            DgnFileList.Rows.Add(.Rows(i).Item(tAttachment.C_AttachmentId), .Rows(i).Item(tAttachment.C_AttachmentFileNameOriginal), .Rows(i).Item(tAttachment.C_AttachmentTag), .Rows(i).Item(tAttachment.C_AttachmentDateCreated), .Rows(i).Item(tAttachment.C_AttachmentUrl), "", .Rows(i).Item(tAttachment.C_AttachmentUploader))
                        End If
                    Next
                End If
            End With
            varDataSet = Nothing

            If DgnPictureList.RowCount = 0 Then
                PctbxPhoto.Image = Nothing
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnGetContent_Click(sender As Object, e As EventArgs) Handles BtnGETContent.Click
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "Do you want to replace Description with template content?"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Question
                If Not (.CustomDailyActivityIsNew) Then
                    If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes Then
                        TxtContent.Text = CMDdar.Editor.GetTemplateContent(varDataProperties, CboTemplate)
                    End If
                Else
                    TxtContent.Text = CMDdar.Editor.GetTemplateContent(varDataProperties, CboTemplate)
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
            Call Save()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
            Me.Close()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub Save()
            Dim varActivityStartString As String
            Dim varActivityEndString As String
            Dim varActivityStartDate As Date
            Dim varActivityEndDate As Date

            Call CheckAllInput()

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Alert

                If (TxtContent.Text = String.Empty) OrElse (CboArea.Items.Count = 0) OrElse (CboTemplate.Items.Count = 0) OrElse (MebStart.Text = String.Empty) OrElse (MebEnd.Text = String.Empty) Then
                    .IngridDecisionMessage = $"Cannot save your record." & Environment.NewLine &
                                             $"Make sure you have Start Time, End Time, Area Affected, Activity Template selected and Description are properly filled."
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                varActivityStartString = $"{DtpStart.Value.Year}-{DtpStart.Value.Month}-{DtpStart.Value.Day} {MebStart.Text.Replace(".", ":")}"
                varActivityEndString = $"{DtpEnd.Value.Year}-{DtpEnd.Value.Month}-{DtpEnd.Value.Day} {MebEnd.Text.Replace(".", ":")}"
                varActivityStartDate = CDate(varActivityStartString)
                varActivityEndDate = CDate(varActivityEndString)

                If (varActivityStartDate > varActivityEndDate) Then
                    varDataProperties.IngridDecisionMessage = $"Cannot save your record." & Environment.NewLine &
                                                              $"Start Time should be less than End Time."
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                SetValue(.AllParameters, tEmployeeActivity.P_EmployeeActivityAreaAffected, CboArea.SelectedValue)
                SetValue(.AllParameters, tEmployeeActivity.P_EmployeeActivityTemplate, CboTemplate.SelectedValue)
                SetValue(.AllParameters, tEmployeeActivity.P_EmployeeActivityDateStart, $"{DtpStart.Value.Year}-{DtpStart.Value.Month}-{DtpStart.Value.Day}")
                SetValue(.AllParameters, tEmployeeActivity.P_EmployeeActivityTimeStart, MebStart.Text.Replace(".", ":"))
                SetValue(.AllParameters, tEmployeeActivity.P_EmployeeActivityDateEnd, $"{DtpEnd.Value.Year}-{DtpEnd.Value.Month}-{DtpEnd.Value.Day}")
                SetValue(.AllParameters, tEmployeeActivity.P_EmployeeActivityTimeEnd, MebEnd.Text.Replace(".", ":"))
                SetValue(.AllParameters, tEmployeeActivity.P_EmployeeActivityDescription, TxtContent.XOSqlText)
                SetValue(.AllParameters, tEmployeeActivity.P_EmployeeActivityFeedback, TxtFeedback.XOSqlText)

                If (CMDdar.Editor.PushData(varDataProperties, varExtendedQuery)) Then
                    varExtendedQuery = String.Empty
                    UI.Canvas.FRMmainframe6.Ts_status.Text = "Success"

                    Dim varNewPhotoAdded As Integer = 0
                    For Each eachrow As DataGridViewRow In DgnPictureList.Rows
                        If eachrow.Cells("photo_status").Value.ToString Is "Add" Then
                            varNewPhotoAdded += 1
                        End If
                    Next

                    If varNewPhotoAdded > 0 Then
                        If (CMDdar.Editor.PushPhoto(varDataProperties, DgnPictureList, Convert.ToString(varDataProperties.CustomDailyActivityId).ToString, varDataProperties.CustomDailyActivityIsNew, DtpStart.Value)) Then
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Success + All pictures has been added"
                        Else
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Success + With errors while adding pictures"
                        End If

                        DgnPictureList.Rows.Clear()
                        PctbxPhoto.Image = Nothing
                    End If

                    'Add new File
                    Dim varNewFileAdded As Integer = 0
                    For Each eachrow As DataGridViewRow In DgnFileList.Rows
                        If eachrow.Cells("file_status").Value.ToString Is "Add" Then
                            varNewFileAdded += 1
                        End If
                    Next

                    If varNewFileAdded > 0 Then
                        If (CMDdar.Editor.PushFile(varDataProperties, DgnFileList, Convert.ToString(varDataProperties.CustomDailyActivityId).ToString, varDataProperties.CustomDailyActivityIsNew, DtpStart.Value)) Then
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Success + All file has been added"
                        Else
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Success + With errors while adding files"
                        End If

                        DgnFileList.Rows.Clear()
                        PctbxPhoto.Image = Nothing
                    End If
                    RaiseEvent EventRecordSaved()
                Else
                    UI.Canvas.FRMmainframe6.Ts_status.Text = "Failed to save"
                    Return
                End If

                TxtContent.Text = String.Empty

                If Not (ChkAddNew.Checked) Then
                    Me.Close()
                Else
                    varDataProperties.CustomDailyActivityId = CMCv.Security.Encryption.MD5()
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub LoadData()
            CMDdar.Editor.GetEmployeeActivityProperties(varDataProperties, varDatasetIngrid)
            If varDatasetIngrid.Tables(tEmployeeActivity.TableName).Rows.Count = 0 Then
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    .IngridDecisionSubtitle = "Record not found"
                    .IngridDecisionMessage = "This record cannot be found, it may deleted or locked recently"
                    .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                    .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)

                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Me.Close()
                    Return
                End With
            End If
            With varDatasetIngrid.Tables(tEmployeeActivity.TableName).Rows(0)
                DtpEnd.MaxDate = DateAdd(DateInterval.Year, 99, CDate(.Item(tEmployeeActivity.C_EmployeeActivityDateEnd)))
                DtpEnd.MinDate = CDate(.Item(tEmployeeActivity.C_EmployeeActivityDateStart))
                DtpStart.MaxDate = CDate(.Item(tEmployeeActivity.C_EmployeeActivityDateStart))
                DtpStart.Value = CDate(.Item(tEmployeeActivity.C_EmployeeActivityDateStart))
                DtpEnd.Value = CDate(.Item(tEmployeeActivity.C_EmployeeActivityDateEnd))
                MebStart.Text = .Item(tEmployeeActivity.C_EmployeeActivityTimeStart).ToString
                MebEnd.Text = .Item(tEmployeeActivity.C_EmployeeActivityTimeEnd).ToString
                CboArea.SelectedValue = .Item(tEmployeeActivity.C_EmployeeActivityAreaAffected).ToString
                CboTemplate.SelectedValue = .Item(tEmployeeActivity.C_EmployeeActivityTemplate).ToString
                TxtContent.Text = .Item(tEmployeeActivity.C_EmployeeActivityDescription).ToString
                TxtFeedback.Text = .Item(tEmployeeActivity.C_EmployeeActivityFeedback).ToString
            End With
            Call LoadAttachment()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CboTemplate_KeyDown(sender As Object, e As KeyEventArgs) Handles CboTemplate.KeyDown
            With varDataProperties
                If e.KeyCode = Keys.Enter Then
                    If Not (.CustomDailyActivityIsNew) Then
                        .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                        .IngridDecisionMessage = "Do you want to replace Description with template content?"
                        .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Question

                        If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes Then
                            TxtContent.Text = CMDdar.Editor.GetTemplateContent(varDataProperties, CboTemplate)
                        End If
                    Else
                        TxtContent.Text = CMDdar.Editor.GetTemplateContent(varDataProperties, CboTemplate)
                    End If
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DtpStart_ValueChanged(sender As Object, e As EventArgs) Handles DtpStart.ValueChanged
            If Not IsLoading Then
                DtpEnd.MinDate = DtpStart.Value
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DtpEnd_ValueChanged(sender As Object, e As EventArgs) Handles DtpEnd.ValueChanged
            DtpStart.MaxDate = DtpEnd.Value
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnAddPhoto_Click(sender As Object, e As EventArgs) Handles BtnAddPhoto.Click
            Try
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionSubtitle = String.Empty
                    .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                    .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)

                    If TxtPhotoPath.Text.Trim = String.Empty Then
                        .IngridDecisionMessage = "Please select your photo"
                        .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NoFileSelected
                        Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                        Return
                    ElseIf Not CMCv.OperatingSystem.File.Info.IsExists(TxtPhotoPath.Text) Then
                        .IngridDecisionMessage = "Your photo cannot be found."
                        .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.FileNotFound
                        Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                        Return
                    ElseIf Not (CMCv.OperatingSystem.File.Upload.IsAllowedSize(TxtPhotoPath.Text, varMaxUploadSizePhoto, True)) Then
                        Return
                    End If
                End With


                Dim varRow As Object() = Nothing
                Dim varDate As Date = Now
                Dim varPhoto As System.Drawing.Image = CMCv.ImageEditor.Proccessor.Compress.OutputAsImage(TxtPhotoPath.Text) 'System.Drawing.Image.FromFile(TxtPhotoPath.Text)

                varRow = New Object() {CMCv.Security.Encryption.MD5(), IO.Path.GetFileNameWithoutExtension(TxtPhotoPath.Text), varDate, varPhoto, "Add", varDataProperties.EmployeeId}

                With DgnPictureList.Rows
                    .Add(varRow)
                End With

                TxtPhotoPath.Text = String.Empty
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnBrowsePhoto_Click(sender As Object, e As EventArgs) Handles BtnBrowsePhoto.Click
            With varDataProperties
                OfdPhoto.Title = My.Application.Info.AssemblyName.ToUpper & " - Select Photo"
                OfdPhoto.FileName = ""
                OfdPhoto.Filter = "Image File|*.Jpg;*.Jpeg"

                ' If the user selects a file and clicks "OK," validate the file format and size. If the file is valid, process it and update the employee's photo properties. If the user cancels the dialog or selects an invalid file, handle accordingly.
                If OfdPhoto.ShowDialog = DialogResult.OK Then
                    Dim result = LibAPI.Api.Magika.Validate(OfdPhoto.FileName, {"jpg", "jpeg"})

                    ' If the selected file is not a valid JPG or JPEG format, display an alert message and exit the subroutine.
                    If Not result.IsValid Then
                        .IngridDecisionMessage = result.Reason & Environment.NewLine &
                                                     "Please select a JPG or JPEG file."
                        .IngridDecisionSubtitle = "Invalid Photo Format"
                        .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                        .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)
                        Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                        Return
                    End If

                    ' Update the employee's photo properties with the selected file's name and extension.
                    'SetValue(varDataProperties.AllParameters, tAttachment.P_AttachmentFileNameOriginal, IO.Path.GetFileName(OfdPhoto.FileName))
                    'Dim ext As String = IO.Path.GetExtension(OfdPhoto.FileName).ToLower()

                    TxtPhotoPath.Text = OfdPhoto.FileName
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnPeekPhoto_Click(sender As Object, e As EventArgs) Handles BtnPeekPhoto.Click
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionSubtitle = String.Empty
                .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)

                If TxtPhotoPath.Text.Trim = String.Empty Then
                    .IngridDecisionMessage = "Please select your photo"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NoFileSelected
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                ElseIf Not CMCv.OperatingSystem.File.Info.IsExists(TxtPhotoPath.Text) Then
                    .IngridDecisionMessage = "Your photo cannot be found."
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.FileNotFound
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                Frm_dar_SinglePhotoViewer = New FRMaddinsDARsinglePhotoViewer(TxtPhotoPath.Text)
                .IngridFormImage = ImageDb.Main.ImageLibrary.PCTPRV_ICON
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridFormTitle = "Photo Viewer"
                .IngridFormSubtitle = "Preview your photo"
                .IngridFormIsDialog = True
                Display(Frm_dar_SinglePhotoViewer,, varDataProperties)
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnPictureList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnPictureList.CellContentClick
            Dim varSendergrid = DirectCast(sender, CMCv.UI.Control.Dgn)

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "Do you want to remove selected photo?"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Delete
                .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)

                If TypeOf varSendergrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 AndAlso Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = DialogResult.Yes Then
                    If DgnPictureList.CurrentRow.Cells("photo_status").Value IsNot "Add" Then
                        varExtendedQuery += String.Format("delete from db_universe_erp_file.dbo.sto_file where [file_id] = '{0}';", DgnPictureList.CurrentRow.Cells("photo_id").Value)
                    End If

                    DgnPictureList.Rows.Remove(DgnPictureList.SelectedRows(0))

                    If DgnPictureList.RowCount = 0 Then
                        PctbxPhoto.Image = Nothing
                    End If
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnPictureListSlf_Selected() Handles DgnPictureList.XOSelected
            If DgnPictureList.RowCount <> 0 Then
                If DgnPictureList.CurrentRow.Cells("photo_status").Value.ToString Is "Add" Then
                    PctbxPhoto.Image = CType(DgnPictureList.CurrentRow.Cells("photo_content").Value, Image)
                Else
                    'Dim string64 As String
                    'string64 = DgnPictureList.CurrentRow.Cells("photo_content").Value.ToString
                    '_PhotoByte = Convert.FromBase64String(string64)

                    varPhotoByte = CType(DgnPictureList.CurrentRow.Cells("photo_content").Value, Byte())

                    Dim varPhotoStream = New System.IO.MemoryStream(varPhotoByte)
                    PctbxPhoto.Image = System.Drawing.Image.FromStream(varPhotoStream)
                End If
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnBrowseFile_Click(sender As Object, e As EventArgs) Handles BtnBrowseFile.Click
            ofdFile.Title = "Ingrid File Picker"
            ofdFile.FileName = ""
            ofdFile.Filter = "PDF File|*.pdf;"

            If ofdFile.ShowDialog = DialogResult.OK Then
                TxtFilePath.Text = ofdFile.FileName
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnPeekFile_Click(sender As Object, e As EventArgs) Handles BtnPeekFile.Click
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionSubtitle = String.Empty
                .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)

                If TxtFilePath.Text.Trim = String.Empty Then
                    .IngridDecisionMessage = "Please select your file first."
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NoFileSelected
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                ElseIf Not (CMCv.OperatingSystem.File.Info.IsExists(TxtFilePath.Text)) Then
                    .IngridDecisionMessage = "Your file cannot be found."
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.FileNotFound
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                Frm_dar_SinglePDFViewer = New FRMaddinsDARsinglePdfViewer(TxtFilePath.Text, "", False)
                .IngridFormImage = ImageDb.Main.ImageLibrary.PDFPRV_ICON
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridFormTitle = "PDF Viewer"
                .IngridFormIsDialog = True
                Display(Frm_dar_SinglePDFViewer,, varDataProperties)
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnAddFile_Click(sender As Object, e As EventArgs) Handles BtnAddFile.Click
            Try
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                    .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)

                    If TxtFilePath.Text.Trim = String.Empty Then
                        .IngridDecisionMessage = "Plase pick your PDF file first."
                        .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NoFileSelected
                        Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                        Return
                    ElseIf Not (CMCv.OperatingSystem.File.Info.IsExists(TxtFilePath.Text)) Then
                        .IngridDecisionMessage = "Your file cannot be found."
                        .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.FileNotFound
                        Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                        Return
                    ElseIf Not (CMCv.OperatingSystem.File.Upload.IsAllowedSize(TxtFilePath.Text, varMaxUploadSizePDF, True)) Then
                        Return
                    End If
                End With

                Dim varRow As Object() = Nothing
                Dim varDate As Date = Now
                'Dim _PDFFile As Object = New IO.FileStream(TxtFilePath.Text, FileMode.Open, FileAccess.Read) 'System.Drawing.Image.FromFile(TxtPhotoPath.Text)

                varRow = New Object() {CMCv.Security.Encryption.MD5(), IO.Path.GetFileNameWithoutExtension(TxtFilePath.Text), CboFileTag.Text, varDate, TxtFilePath.Text, "Add", varDataProperties.EmployeeId}

                With DgnFileList.Rows
                    .Add(varRow)
                End With

                TxtFilePath.Text = String.Empty
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try

        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnFileList_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnFileList.CellContentClick
            Dim varSendergrid = DirectCast(sender, CMCv.UI.Control.Dgn)

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "Do you want to remove selected file?"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Question
                .IngridDecisionSubtitle = String.Empty
                .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)
            End With

            If TypeOf varSendergrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 AndAlso Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = DialogResult.Yes Then
                If DgnFileList.CurrentRow.Cells("file_status").Value IsNot "Add" Then
                    varExtendedQuery += String.Format("delete from db_universe_erp_file.dbo.sto_file where [file_id] = '{0}';", DgnFileList.CurrentRow.Cells("file_id").Value)
                End If
                DgnFileList.Rows.Remove(DgnFileList.SelectedRows(0))
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventFileSave() Handles Com_mms_Menu.EventFileSave
            Call Save()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventFileCancel() Handles Com_mms_Menu.EventFileCancel
            Me.Close()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventFileUndoAll() Handles Com_mms_Menu.EventFileUndoAll
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "Do you want to undo all changes?"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Question
                .IngridDecisionSubtitle = String.Empty
                .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)
            End With

            If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = DialogResult.Yes Then
                If (varDataProperties.CustomDailyActivityIsNew) Then
                    DtpStart.Value = Now.Date
                    DtpEnd.Value = Now.Date
                    CboArea.SelectedIndex = 0
                    CboTemplate.SelectedIndex = 0
                    TxtContent.Clear()
                    TxtFeedback.Clear()
                    TxtPhotoPath.Clear()
                    DgnPictureList.Rows.Clear()
                    PctbxPhoto.Image = Nothing
                    CboFileTag.SelectedIndex = 0
                    DgnFileList.Rows.Clear()
                    TxtFilePath.Clear()
                Else
                    Call LoadData()
                End If
            End If
        End Sub
    End Class
End Namespace