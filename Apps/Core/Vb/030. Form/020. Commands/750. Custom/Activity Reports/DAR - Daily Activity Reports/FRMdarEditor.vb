Namespace UI.Canvas
    Public Class FRMdarEditor
        Private WithEvents Com_mms_Menu As New CMCv.UI.View.MenuStrip
        Private Frm_dar_SinglePhotoViewer As FRMaddinsDARsinglePhotoViewer
        Private Frm_dar_SinglePDFViewer As FRMaddinsDARsinglePdfViewer

        Public Event EventRecordSaved()

        Private varDataSet(2) As System.Data.DataSet
        Private varPhotoByte As Byte()
        Private varExtendedQuery As String
        Private varHour, varMinute As String

        Private Const varMessageTablesPhotoFileEditor As String = "TPhotoFileEditor"
        Private Const varMessageTableFileEditor As String = "TFileEditor"

        Private Const pCustomAffectedAreaId As String = "@CustomAffectedAreaId"
        Private Const pCustomTemplateId As String = "@CustomTemplateId"
        Private Const pCustomActivityDateStart As String = "@CustomActivityDateStart"
        Private Const pCustomActivityDateEnd As String = "@CustomActivityDateEnd"
        Private Const pCustomActivityTimeStart As String = "@CustomActivityTimeStart"
        Private Const pCustomActivityTimeEnd As String = "@CustomActivityTimeEnd"
        Private Const pCustomActivityContent As String = "@CustomActivityContent"
        Private Const pCustomActivityFeedback As String = "@CustomActivityFeedback"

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
        Private Sub GetAffectedArea()
            CMDdar.Editor.GetAffectedArea(varDataProperties, CboArea)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetTemplateTitle()
            CMDdar.Editor.GetTemplateTitle(varDataProperties, CboTemplate)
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
            varDataSet(0) = New System.Data.DataSet

            DblBuffer(DgnPictureList)
            DgnPictureList.Rows.Clear()
            TxtPhotoPath.Clear()

            varDataSet(0) = CMDdar.Editor.DisplayPhotoGrid(varDataProperties, Convert.ToString(varDataProperties.CustomDailyActivityId).ToString, DgnPictureList)

            For i As Integer = 0 To varDataSet(0).Tables(varMessageTablesPhotoFileEditor).Rows.Count - 1
                DgnPictureList.Rows.Add(varDataSet(0).Tables(varMessageTablesPhotoFileEditor).Rows(i).Item("file_id"), varDataSet(0).Tables(varMessageTablesPhotoFileEditor).Rows(i).Item("file_filename"), varDataSet(0).Tables(varMessageTablesPhotoFileEditor).Rows(i).Item("file_datetime"), varDataSet(0).Tables(varMessageTablesPhotoFileEditor).Rows(i).Item("file_content"), "", varDataSet(0).Tables(varMessageTablesPhotoFileEditor).Rows(i).Item("file_uploader"))
            Next

            If DgnPictureList.RowCount = 0 Then
                PctbxPhoto.Image = Nothing
            End If

            DgnFileList.Rows.Clear()
            TxtFilePath.Clear()

            varDataSet(1) = New System.Data.DataSet

            DblBuffer(DgnFileList)
            varDataSet(1) = CMDdar.Editor.DisplayFileGrid(varDataProperties, Convert.ToString(varDataProperties.CustomDailyActivityId).ToString, DgnFileList)

            For i As Integer = 0 To varDataSet(1).Tables(varMessageTableFileEditor).Rows.Count - 1
                DgnFileList.Rows.Add(varDataSet(1).Tables(varMessageTableFileEditor).Rows(i).Item("file_id"), varDataSet(1).Tables(varMessageTableFileEditor).Rows(i).Item("file_filename"), varDataSet(1).Tables(varMessageTableFileEditor).Rows(i).Item("file_tag"), varDataSet(1).Tables(varMessageTableFileEditor).Rows(i).Item("file_datetime"), varDataSet(1).Tables(varMessageTableFileEditor).Rows(i).Item("file_content"), "", varDataSet(1).Tables(varMessageTableFileEditor).Rows(i).Item("file_uploader"))
            Next
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMdarEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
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
                varDataProperties.CustomDailyActivityId = CMCv.Security.Encryption.MD5()
                MebStart.Text = varHour & ":" & varMinute
                MebEnd.Text = varHour & ":" & varMinute
                TxtContent.Text = String.Empty
                ChkAddNew.Visible = True
                DtpStart.MinDate = CType("01/01/" & Year(Now()), Date)
            Else
                Call LoadData()
                ChkAddNew.Visible = False
            End If

            With CboFileTag
                .Items.Add("PACKING LIST / MANIFEST")
                .SelectedIndex = 0
                .Items.Add("CERTIFICATE")
                .Items.Add("MSDS / MANUALS")
                .Items.Add("BOOK / REFERENCE")
                .Items.Add("LETTER / AGREEMENT")
                .Items.Add("REVISION")
                .Items.Add("OTHERS")
            End With

            DtpStart.MaxDate = DtpEnd.Value
            DtpEnd.MinDate = DtpStart.Value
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
                .IngridDecisionMessage = "Cannot save your record." & Environment.NewLine &
                                         "Make sure you have Start Time, End Time, Area Affected, Activity Template selected and Description are properly filled."
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Alert
            End With

            If (TxtContent.Text = String.Empty) OrElse (CboArea.Items.Count = 0) OrElse (CboTemplate.Items.Count = 0) OrElse (MebStart.Text = String.Empty) OrElse (MebEnd.Text = String.Empty) Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Return
            End If

            varActivityStartString = Format(DtpStart.Value, "yyyy-mm-dd") & " " & MebStart.Text.Replace(".", ":")
            varActivityEndString = Format(DtpEnd.Value, "yyyy-mm-dd") & " " & MebEnd.Text.Replace(".", ":")
            varActivityStartDate = CDate(varActivityStartString)
            varActivityEndDate = CDate(varActivityEndString)

            varDataProperties.IngridDecisionMessage = "Cannot save your record." & Environment.NewLine &
                                                      "Start Time should be less than End Time."

            If (varActivityStartDate > varActivityEndDate) Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Return
            End If

            With varDataProperties
                .AllParameters.Remove(pCustomAffectedAreaId)
                .AllParameters.Add(pCustomAffectedAreaId, CboArea.SelectedValue)
                .AllParameters.Remove(pCustomTemplateId)
                .AllParameters.Add(pCustomTemplateId, CboTemplate.SelectedValue)
                .AllParameters.Remove(pCustomActivityDateStart)
                .AllParameters.Add(pCustomActivityDateStart, Format(DtpStart.Value, "yyyy-mm-dd"))
                .AllParameters.Remove(pCustomActivityTimeStart)
                .AllParameters.Add(pCustomActivityTimeStart, MebStart.Text.Replace(".", ":"))
                .AllParameters.Remove(pCustomActivityTimeEnd)
                .AllParameters.Add(pCustomActivityTimeEnd, MebEnd.Text.Replace(".", ":"))
                .AllParameters.Remove(pCustomActivityContent)
                .AllParameters.Add(pCustomActivityContent, TxtContent.XOSqlText)
                .AllParameters.Remove(pCustomActivityFeedback)
                .AllParameters.Add(pCustomActivityFeedback, TxtFeedback.XOSqlText)
            End With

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
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub LoadData()
            CMDdar.Editor.GetRowValue(varDataProperties, Convert.ToString(varDataProperties.CustomDailyActivityId).ToString, DtpStart, MebStart, DtpEnd, MebEnd, CboArea, CboTemplate, TxtContent, TxtFeedback)
            Call LoadAttachment()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CboTemplate_KeyDown(sender As Object, e As KeyEventArgs) Handles CboTemplate.KeyDown
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "Do you want to replace Description with template content?"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Question

                If e.KeyCode = Keys.Enter Then
                    If Not (.CustomDailyActivityIsNew) Then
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
            DtpEnd.MinDate = DtpStart.Value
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
                End With

                If TxtPhotoPath.Text.Trim = String.Empty Then
                    varDataProperties.IngridDecisionMessage = "Plase pick your photo first."
                    varDataProperties.IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NoFileSelected
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                ElseIf Not CMCv.OperatingSystem.File.Info.IsExists(TxtPhotoPath.Text) Then
                    varDataProperties.IngridDecisionMessage = "Your photo cannot be found."
                    varDataProperties.IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.FileNotFound
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                ElseIf Not (CMCv.OperatingSystem.File.Upload.IsAllowedSize(TxtPhotoPath.Text, varMaxUploadSizePhoto, True)) Then
                    Return
                End If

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
            OfdPhoto.Title = "Ingrid Photo Picker"
            OfdPhoto.FileName = ""
            OfdPhoto.Filter = "Photo File|*.Jpg;*.Jpeg"

            If OfdPhoto.ShowDialog = DialogResult.OK Then
                TxtPhotoPath.Text = OfdPhoto.FileName
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnPeekPhoto_Click(sender As Object, e As EventArgs) Handles BtnPeekPhoto.Click
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionSubtitle = String.Empty

                If TxtPhotoPath.Text.Trim = String.Empty Then
                    .IngridDecisionMessage = "Plase pick your photo first."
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
            End With

            If TypeOf varSendergrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 AndAlso Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = DialogResult.Yes Then
                If DgnPictureList.CurrentRow.Cells("photo_status").Value IsNot "Add" Then
                    varExtendedQuery += String.Format("delete from db_universe_erp_file.dbo.sto_file where [file_id] = '{0}';", DgnPictureList.CurrentRow.Cells("photo_id").Value)
                End If

                DgnPictureList.Rows.Remove(DgnPictureList.SelectedRows(0))

                If DgnPictureList.RowCount = 0 Then
                    PctbxPhoto.Image = Nothing
                End If
            End If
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

                If TxtFilePath.Text.Trim = String.Empty Then
                    .IngridDecisionMessage = "Plase pick your file first."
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