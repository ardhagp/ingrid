Namespace UI.Canvas
    Public Class FRMdar
        ' ----------------------------------------------------------
        '  Variables
        ' ----------------------------------------------------------
        Private WithEvents Frm_dar_SinglePhotoViewer As UI.Canvas.FRMaddinsDARsinglePhotoViewer
        Private WithEvents Frm_dar_SinglePDFViewer As UI.Canvas.FRMaddinsDARsinglePdfViewer
        Private WithEvents Frm_dar_Editor As UI.Canvas.FRMdarEditor
        Private WithEvents Frm_dar_Reports As UI.Canvas.FRMreportsDARfilter
        Private WithEvents Com_mms_Menu As New CMCv.UI.View.MenuStrip
        Private WithEvents Com_cs_Menu As New CMCv.UI.View.ContextMenu

        Private varShowAttachment As Boolean
        Private varContentID As String
        Private varLoadDgDateFinished As Boolean
        Private varLoadDgContentFinished As Boolean
        Private varPhotoByte As Byte()
        Private varPhotoRow As Integer = 0
        Private varCurrentDate As Date
        Private varCurrentDateString As String

        Private Const varMessageViewAttachment As String = "EventToolsViewAttachment"

        Private Const pCommand As String = "@Command"
        Private Const pCustomActivityId As String = "@pCustomActivityId"

        ' ----------------------------------------------------------
        ' Form Events Handlers
        ' ----------------------------------------------------------
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMdar_Activated(sender As Object, e As EventArgs) Handles Me.Activated
            ' Set active module to UserParameters
            SetModuleIdentifier(varDataProperties.AllParameters, XOModuleCode, XOModuleId)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMdarEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_DAR, XOLogo,, 512, 512, True, "Module")

            ' Set active module to UserParameters
            With varDataProperties
                SetValue(.AllParameters, tIngrid.P_ModuleCode, XOModuleCode)
                XOModuleId = CMDmods.View.GetModuleIdByCode(varDataProperties, varDataProperties.AllParameters)
                SetModuleIdentifier(varDataProperties.AllParameters, XOModuleCode, XOModuleId)
            End With

            ' Load menu
            Call LoadMenu()

            ' Load datagrid for date, activity, photo and file
            Call LoadDgn()

            ' Clear all filters and load default data
            Call ClearFind()
        End Sub

        ''' <summary>
        ''' Mengisi CBOBy dengan data karyawan
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FillEmployee()
            CMDdar.View.FillEmployee(varDataProperties, CboBy)
        End Sub

        ''' <summary>
        ''' Menampilkan data awal
        ''' </summary>
        ''' <param name="ForceRefresh">Boolean</param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetData(Optional forcerefresh As Boolean = False)
            varLoadDgDateFinished = False
            varLoadDgContentFinished = False

            DblBuffer(DgnDARDate)
            DblBuffer(DgnDARActivity)

            'varShowAttachment = Com_mms_Menu.Checked(varMessageViewAttachment)

            CMDdar.View.DisplayMainGrid(varDataProperties, TxtFind, DgnDARDate, XOStatus, SttActivity, ChkEnableDateFilter, DtpMonth, ChkEnableByFilter, CboBy, forcerefresh)

            Call OnDgnDateChange()
        End Sub

        ''' <summary>
        ''' Menyisipkan menu pada form saat pertama kali dimuat.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub LoadMenu()
            ' Insert menu to form
            Com_mms_Menu.LoadIn(Me)

            ' Show menu DATA
            Com_mms_Menu.ShowMenuData(CMCv.UI.View.MenuStrip.ShowItem.Yes)

            ' Show menu TOOLS
            Com_mms_Menu.ShowMenuTools(CMCv.UI.View.MenuStrip.ShowItem.Yes)

            ' Show menu REPORTS
            Com_mms_Menu.ShowMenuReports(CMCv.UI.View.MenuStrip.ShowItem.Yes)

            ' Show menu TOOLS > View Attachment
            Com_mms_Menu.Visible(varMessageViewAttachment, CType(True, CMCv.UI.View.MenuStrip.ShowItem))

            ' Retrieve the value from the database usersettings, if yes then show Menu Show Attachment
            If (CMDdar.View.CheckSettings(varDataProperties, "viewphototab")) Then
                Com_mms_Menu.Checked(varMessageViewAttachment, CType(True, CMCv.UI.View.MenuStrip.ShowItem))
                SpcContent.Panel2Collapsed = False
                Call LoadAttachment(varShowAttachment)
            Else
                SpcContent.Panel2Collapsed = True
            End If
        End Sub

        ''' <summary>
        ''' Load datagrid settings
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub LoadDgn()
            ' Load random colors
            DgnDARDate.XOGetNewColor()
            DgnDARActivity.XOGetNewColor()
            DgnPhoto.XOGetNewColor()
            DgnFile.XOGetNewColor()

            ' Load right-click menu
            Com_cs_Menu.LoadInGrid(DgnDARActivity)
        End Sub

        ''' <summary>
        ''' Handle changes in the DARDate datagrid
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub OnDgnDateChange()
            If DgnDARDate.RowCount <> 0 Then
                varCurrentDate = CType(DgnDARDate.CurrentRow.Cells("employeeactivity_datetime").Value, Date)
                varCurrentDateString = varCurrentDate.Year & "-" & varCurrentDate.Month & "-" & varCurrentDate.Day
            Else
                varCurrentDate = Now.AddYears(2)
                varCurrentDateString = "9999-12-31"
            End If
            CMDdar.View.DisplaySecondGrid(varDataProperties, varCurrentDateString, DgnDARActivity, SttActivity, TxtFind, varShowAttachment, DgnPhoto, DgnFile)

            'Call PhotoPlugin(varShowAttachment)
        End Sub

        ''' <summary>
        ''' 
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnDarActivity_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnDARActivity.CellClick
            Call OnDgnActivityChange()
        End Sub

        ''' <summary>
        ''' Menampilkan foto pada picture box
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub PhotoPlugin(ByVal istabattachmentvisible As Boolean)
            If (istabattachmentvisible) Then
                If DgnPhoto.RowCount = 0 Then
                    PctbxActivityPhoto.Image = Nothing
                    BtnCopyPhoto.Enabled = False
                    BtnSave.Enabled = False
                    BtnLike.Enabled = False
                Else
                    varPhotoByte = CType(DgnPhoto.CurrentRow.Cells("photo_content").Value, Byte())
                    Dim varPhotoStream = New System.IO.MemoryStream(varPhotoByte)

                    PctbxActivityPhoto.Image = System.Drawing.Image.FromStream(varPhotoStream)
                    BtnCopyPhoto.Enabled = True
                    BtnSave.Enabled = True
                    BtnLike.Enabled = True
                End If
            End If
        End Sub

        ''' <summary>
        ''' Get photo by option
        ''' </summary>
        ''' <param name="IsTabOpen"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub GetPhotos(Optional istabopen As Boolean = False)
            If (istabopen) AndAlso (DgnDARActivity.RowCount <> 0) Then
                'waiting some code
            End If
        End Sub

        ''' <summary>
        ''' Get row ID on record clicked
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetRowID()
            With varDataProperties
                If DgnDARActivity.RowCount = 0 Then
                    .CustomDailyActivityIsNew = True
                Else
                    .CustomDailyActivityIsNew = False
                    .AllParameters.Remove(pCustomActivityId)
                    .AllParameters.Add(pCustomActivityId, CLng(DgnDARActivity.CurrentRow.Cells("employeeactivity_id").Value))
                End If
            End With
        End Sub

        ''' <summary>
        ''' Clearing filters and load default data
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub ClearFind()
            Try
                TxtFind.Clear()
                TxtFind.ClearSearch()
                ChkEnableDateFilter.Checked = False
                ChkEnableByFilter.Checked = False
                DtpMonth.Enabled = False
                DtpMonth.MaxDate = Now
                DtpMonth.MinDate = CType(2015 & "-" & Now.Month & "-1", Date)
                DtpMonth.Value = CType(Now.Year & "-" & Now.Month & "-1", Date)
                CboBy.Enabled = False
                Call GetData(True)
                Call FillEmployee()
            Catch ex As Exception
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionMessage = "Error : " & ex.Message
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    .IngridDecisionSubtitle = String.Empty
                End With
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Return
            End Try
        End Sub

        ''' <summary>
        ''' Load attachment
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub LoadAttachment(ByVal istabattachmentvisible As Boolean)
            If (istabattachmentvisible) Then
                DblBuffer(DgnPhoto)
                CMDdar.View.DisplayPhotoGrid(varDataProperties, varContentID, DgnPhoto)

                Call PhotoPlugin(varShowAttachment)

                DblBuffer(DgnFile)
                CMDdar.View.DisplayFileGrid(varDataProperties, varContentID, DgnFile)
            End If
        End Sub

        ''' <summary>
        ''' Add new data
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataAddNew() Handles Com_mms_Menu.EventDataAddNew
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Add
                .AllParameters.Remove(pCommand)
                .AllParameters.Add(pCommand, "DAR")
                .IngridDecisionSubtitle = String.Empty

                If Not (varUserAccess.User(varDataProperties)) Then
                    .IngridDecisionMessage = "You are not authorized to : Add new record"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                .CustomDailyActivityIsNew = True
                .IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridFormTitle = "Add New Record"
                .IngridFormSubtitle = "Add new activity"
                .IngridFormIsDialog = True
                .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 830)
                .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 800)
                .IngridButtonHeight = CMCv.DpiHelper.PixelScale(Me, 52)
                Frm_dar_Editor = New FRMdarEditor(varDataProperties)
                Display(Frm_dar_Editor,, varDataProperties)
                UI.Canvas.FRMmainframe6.Ts_status.Text = String.Empty
            End With
        End Sub

        ''' <summary>
        ''' Edit existing data
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub EventDataEdit() Handles Com_mms_Menu.EventDataEdit
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Edit
                .AllParameters.Remove(pCommand)
                .AllParameters.Add(pCommand, "DAR")
                .IngridDecisionSubtitle = String.Empty

                If Not (varUserAccess.User(varDataProperties)) Then
                    .IngridDecisionMessage = "You are not authorized to : Modify existing record"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                Call GetRowID()

                .CustomDailyActivityIsNew = False

                If .CustomDailyActivityIsNew Then
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    .IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridFormTitle = "Update Record"
                    .IngridFormSubtitle = "Update activity"
                    .IngridFormIsDialog = True
                    .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 830)
                    .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 800)
                    .IngridButtonHeight = CMCv.DpiHelper.PixelScale(Me, 52)
                    Frm_dar_Editor = New FRMdarEditor(varDataProperties)
                    Display(Frm_dar_Editor,, varDataProperties)
                End If
                UI.Canvas.FRMmainframe6.Ts_status.Text = String.Empty
            End With
        End Sub

        ''' <summary>
        ''' Delete selected data
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataDelete() Handles Com_mms_Menu.EventDataDelete
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Delete
                .AllParameters.Remove(pCommand)
                .AllParameters.Add(pCommand, "DAR")

                If Not (varUserAccess.User(varDataProperties)) Then
                    .IngridDecisionMessage = "You are not authorized to : Delete record"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                Call GetRowID()

                If Convert.ToString(.CustomDailyActivityId) Is "-1" Then
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    .CustomDailyActivityIsNew = False
                    .IngridDecisionMessage = "Do you want to delete this record?" & vbCrLf & vbCrLf & "=======================================================" & vbCrLf & DgnDARActivity.CurrentRow.Cells("employeeactivity_description").Value.ToString & vbCrLf & "======================================================="
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Question

                    If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes Then
                        If (CMDdar.View.DeleteData(varDataProperties, Convert.ToString(varDataProperties.CustomDailyActivityId).ToString)) Then
                            Call GetData(True)
                            Call FillEmployee()
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Success"
                        Else
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Delete failed"
                        End If
                    End If
                End If
            End With
        End Sub

        ''' <summary>
        ''' Load data with filter applied
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataRefresh() Handles Com_mms_Menu.EventDataRefresh
            TxtFind.Clear()
            ChkEnableDateFilter.Checked = False
            Call GetData(True)
        End Sub

        ''' <summary>
        ''' Close form
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataClose() Handles Com_mms_Menu.EventDataClose
            Me.Close()
        End Sub

        ''' <summary>
        ''' Search mode
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventToolsFind() Handles Com_mms_Menu.EventToolsFind
            TxtFind.Focus()
        End Sub

        ''' <summary>
        ''' Toogle view photo menu
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventToolsViewAttachment() Handles Com_mms_Menu.EventToolsViewAttachment
            If (Com_mms_Menu.Checked(varMessageViewAttachment)) Then
                Com_mms_Menu.Checked(varMessageViewAttachment, CType(False, CMCv.UI.View.MenuStrip.ShowItem))
                SpcContent.Panel2Collapsed = True
                varShowAttachment = False
            Else
                Com_mms_Menu.Checked(varMessageViewAttachment, CType(True, CMCv.UI.View.MenuStrip.ShowItem))
                SpcContent.Panel2Collapsed = False
                SpcContent.SplitterDistance = 200
                SpcPhoto.SplitterDistance = (TPPhotos.Width - (300 + SpcPhoto.SplitterWidth))
                varShowAttachment = True
            End If
            Call LoadAttachment(varShowAttachment)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub ContextCopy() Handles Com_cs_Menu.ContextCopy
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "No record selected"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                .IngridDecisionSubtitle = String.Empty

                If DgnDARActivity.RowCount = 0 Then
                    .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 750)
                    .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 450)
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    Clipboard.SetText(DgnDARActivity.CurrentRow.Cells("employeeactivity_description").Value.ToString)
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub TxtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFind.KeyDown
            If e.KeyCode = Keys.Enter Then
                Call GetData(False)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DtpMonth_KeyDown(sender As Object, e As KeyEventArgs) Handles DtpMonth.KeyDown
            If e.KeyCode = Keys.Enter Then
                Call GetData(False)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
            Call ClearFind()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub ChkEnableDateFilter_CheckedChanged(sender As Object, e As EventArgs) Handles ChkEnableDateFilter.CheckedChanged
            DtpMonth.Enabled = ChkEnableDateFilter.Checked
        End Sub

        '<System.Runtime.Versioning.SupportedOSPlatform("windows")>
        'Private Sub FRMdar_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        '    'Memuat Menu
        '    Call LoadMenu()

        '    'Memuat Datagrid
        '    Call LoadDgn()

        '    'Memuat Data
        '    Call ClearFind()
        'End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMdar_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
            If (Com_mms_Menu.Checked(varMessageViewAttachment)) Then
                CMDdar.View.SaveSettings(varDataProperties, "ViewPhotoTab", "True")
            Else
                CMDdar.View.SaveSettings(varDataProperties, "ViewPhotoTab", "False")
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMdar_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
            SpcDate.SplitterDistance = 190
            If (Com_mms_Menu.Checked(varMessageViewAttachment)) Then
                'SpcContent.SplitterDistance = 200
            End If
            SpcPhoto.SplitterDistance = (TPPhotos.Width - (300 + SpcPhoto.SplitterWidth))
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CboBy_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboBy.SelectedIndexChanged
            If (ChkEnableByFilter.Checked) Then
                Call GetData(False)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub ByFilterChkEnableBy_CheckedChanged(sender As Object, e As EventArgs) Handles ChkEnableByFilter.CheckedChanged
            CboBy.Enabled = ChkEnableByFilter.Checked
            If (ChkEnableByFilter.Checked) Then
                Call GetData(False)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgndarDate_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnDARDate.CellClick
            If DgnDARDate.RowCount <> 0 Then
                Call OnDgnDateChange()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgndarDate_KeyUp(sender As Object, e As KeyEventArgs) Handles DgnDARDate.KeyUp
            If ((e.KeyCode = Keys.Up) OrElse (e.KeyCode = Keys.Down)) AndAlso (DgnDARDate.RowCount > 1) Then
                Call OnDgnDateChange()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub OnDgnActivityChange()
            If DgnDARActivity.RowCount <> 0 Then
                varContentID = DgnDARActivity.CurrentRow.Cells("employeeactivity_id").Value.ToString
            Else
                varContentID = "-1"
            End If

            Call LoadAttachment(varShowAttachment)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgndarActivity_KeyUp(sender As Object, e As KeyEventArgs) Handles DgnDARActivity.KeyUp
            If ((e.KeyCode = Keys.Up) OrElse (e.KeyCode = Keys.Down)) AndAlso (DgnDARActivity.RowCount > 1) Then
                Call OnDgnActivityChange()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnPhoto_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnPhoto.CellContentClick
            With varDataProperties
                Dim sendergrid = DirectCast(sender, CMCv.UI.Control.Dgn)

                If TypeOf sendergrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 Then
                    Frm_dar_SinglePhotoViewer = New FRMaddinsDARsinglePhotoViewer(PctbxActivityPhoto.Image)
                    .IngridFormImage = ImageDb.Main.ImageLibrary.PCTPRV_ICON
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridFormTitle = "Photo Viewer"
                    .IngridFormSubtitle = "Preview your photo"
                    .IngridFormIsDialog = True
                    Display(Frm_dar_SinglePhotoViewer,, varDataProperties)
                    UI.Canvas.FRMmainframe6.Ts_status.Text = String.Empty
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnPhoto_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnPhoto.CellClick
            Call PhotoPlugin(varShowAttachment)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnPhoto_KeyUp(sender As Object, e As KeyEventArgs) Handles DgnPhoto.KeyUp
            If ((e.KeyCode = Keys.Up) OrElse (e.KeyCode = Keys.Down)) AndAlso (DgnPhoto.RowCount > 1) Then
                Call PhotoPlugin(varShowAttachment)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnFile_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnFile.CellContentClick
            With varDataProperties
                Dim sendergrid = DirectCast(sender, CMCv.UI.Control.Dgn)
                Dim varBytes As Byte()

                Try
                    If TypeOf sendergrid.Columns(e.ColumnIndex) Is DataGridViewButtonColumn AndAlso e.RowIndex >= 0 Then
                        Dim varFileName As String = DgnFile.CurrentRow.Cells("file_id").Value.ToString
                        Dim varFullPath As String = Nothing
                        Dim varDirTempLocation As String = Nothing

                        'Cek apakah folder sudah ada
                        varDirTempLocation = CheckRequiredFolder(DirName.PDF)

                        varFullPath = varDirTempLocation & varFileName & ".pdf"

                        If (Not System.IO.File.Exists(varFullPath)) Then
                            varBytes = CType(CMDdar.View.GetPdfFile(varDataProperties, varFileName), Byte())
                            System.IO.File.WriteAllBytes(varFullPath, varBytes)
                        End If

                        Frm_dar_SinglePDFViewer = New UI.Canvas.FRMaddinsDARsinglePdfViewer(varFullPath, varFileName, True)
                        .IngridFormImage = ImageDb.Main.ImageLibrary.PDFPRV_ICON
                        .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                        .IngridFormTitle = "PDF Viewer"
                        .IngridFormSubtitle = "Preview your file"
                        .IngridFormIsDialog = True
                        Display(Frm_dar_SinglePDFViewer,, varDataProperties)
                        UI.Canvas.FRMmainframe6.Ts_status.Text = String.Empty

                        varBytes = Nothing
                    End If
                Catch ex As Exception
                    MsgBox(ex.ToString)
                End Try
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnCopyPhoto_Click(sender As Object, e As EventArgs) Handles BtnCopyPhoto.Click
            Dim varCopyPicture As Image = Nothing

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "No photo selected."
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Alert
                .IngridDecisionSubtitle = String.Empty
            End With

            If PctbxActivityPhoto.Image Is Nothing Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Return
            Else
                If varTextmark = String.Empty Then
                    varCopyPicture = PctbxActivityPhoto.Image
                Else
                    varCopyPicture = CMCv.ImageEditor.Proccessor.Editor.WaterMarker(PctbxActivityPhoto.Image, varTextmark)
                End If
                Clipboard.SetImage(varCopyPicture)
                varCopyPicture.Dispose()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
            Dim varSavePicture As Image = Nothing

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "No photo selected."
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Alert
                .IngridDecisionSubtitle = String.Empty
            End With

            If PctbxActivityPhoto.Image Is Nothing Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                SfdPhoto.Title = "Ingrid Photo - Save As..."
                SfdPhoto.FileName = DgnPhoto.CurrentRow.Cells("photo_id").Value.ToString & ".jpg"
                SfdPhoto.Filter = "Photo File|*.jpg"

                If SfdPhoto.ShowDialog = DialogResult.OK Then
                    If varTextmark = String.Empty Then
                        varSavePicture = PctbxActivityPhoto.Image
                    Else
                        varSavePicture = CMCv.ImageEditor.Proccessor.Editor.WaterMarker(PctbxActivityPhoto.Image, varTextmark)
                    End If
                    varSavePicture.Save(SfdPhoto.FileName, System.Drawing.Imaging.ImageFormat.Jpeg)
                    varSavePicture.Dispose()
                Else
                    Return
                End If
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnLike_Click(sender As Object, e As EventArgs) Handles BtnLike.Click
            If PctbxActivityPhoto.Image Is Nothing Then
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionMessage = "No photo selected."
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Alert
                    .IngridDecisionSubtitle = String.Empty
                End With
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                If Not (CMDdar.View.IsLike(varDataProperties, DgnPhoto.CurrentRow.Cells("photo_id").Value.ToString, varDataProperties.EmployeeId)) Then
                    If (CMDdar.View.LikePhoto(varDataProperties, DgnPhoto.CurrentRow.Cells("photo_id").Value.ToString, varDataProperties.EmployeeId, DgnDARActivity.CurrentRow.Cells("employee_id").Value.ToString)) Then
                        UI.Canvas.FRMmainframe6.Ts_status.Text = DgnPhoto.CurrentRow.Cells("photo_employee_fullname").Value.ToString & " would like to say thank you for your appreciation."
                    Else
                        XOStatus.Items(0).Text = ""
                    End If
                End If
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMdarEditor_RecordSaved() Handles Frm_dar_Editor.EventRecordSaved
            Call GetData(True)
            Call FillEmployee()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMdarEditor_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Frm_dar_Editor.FormClosed
            Me.Focus()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventReportShow() Handles Com_mms_Menu.EventReportShow
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Delete
                .AllParameters.Remove(pCommand)
                .AllParameters.Add(pCommand, "DAR")
                .IngridDecisionMessage = "You are not authorized to : Generate Report"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                .IngridDecisionSubtitle = String.Empty

                If Not (varUserAccess.User(varDataProperties)) Then
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                Frm_dar_Reports = New FRMreportsDARfilter
                .IngridFormImage = ImageDb.Main.ImageLibrary.SEARCH_ICON
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridFormTitle = "Report Filter"
                .IngridFormSubtitle = ""
                .IngridFormIsDialog = True
                Display(Frm_dar_Reports,, varDataProperties)
            End With
        End Sub
    End Class
End Namespace