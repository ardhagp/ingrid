Namespace UI.Canvas
    Public Class FRMconnEditor

        Private WithEvents ComponentMainframeMenu As New CMCv.UI.View.MenuStrip

        Public Event EventRecordSaved()

        Private varIsPasswordChange As Boolean
        Private varOldPassword As String
        Private varConnectionName As String

        Public Sub New()

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.

        End Sub
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub LoadData()
            Try
                CMDconn.Editor.GetRowValue(varDataProperties)

                With varDataProperties
                    If (.ConnectionIsMasked) Then
                        TxtAddress.UseSystemPasswordChar = True
                        TxtPort.UseSystemPasswordChar = True
                        TxtUsername.UseSystemPasswordChar = True
                        TxtDatabaseName.UseSystemPasswordChar = True
                    End If

                    TxtConnectionName.Text = .ConnectionName
                    CboDBEngine.Text = .ConnectionDatabaseEngine
                    TxtAddress.Text = .ConnectionServerAddress
                    TxtPort.Text = Convert.ToString(.ConnectionServerPort)
                    TxtUsername.Text = .ConnectionUsername
                    TxtPassword.Text = .ConnectionPassword
                    varOldPassword = .ConnectionPasswordOld
                    TxtDatabaseName.Text = .ConnectionDatabaseName
                    TxtClient.Text = .ConnectionClientCode
                    ChkDefault.Checked = .ConnectionIsDefault
                    ChkIsMasked.Checked = .ConnectionIsMasked
                End With
            Catch ex As Exception
                Dim clsLog As New Ladybug.Log.Events
                With proLog
                    .AppVersion = GetAppVersion()
                    .FromSender = "[LoadData] $\Ingrid\Apps\Components\Connect\030. Form\020. Commands\001. Connection\CONN_Editor.vb"
                    .InternalStackTrace = ex.StackTrace
                    .Message = ex.Message
                    .Number = ex.HResult
                    .ResumeNext = True
                    .SaveInBetterLog = True
                    .SaveLogInLocal = False
                    .ShowErrorReporting = True
                    .TypeOfFaulty = Ladybug.Log.Fields.TypeOfFaulties.ApplicationRunTime
                    .TypeOfLog = Ladybug.Log.Fields.TypeOfLogs.Error
                End With
                clsLog.ShowData(proLog)
                clsLog = Nothing
            End Try
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Function CheckInvalidInput() As Boolean
            Dim varInvalidScore As Integer = 0

            'TxtConnectionName.Focus()
            If TxtConnectionName.XOSqlText = String.Empty Then
                varInvalidScore += 1
            End If
            'TxtAddress.Focus()
            If TxtAddress.XOSqlText = String.Empty Then
                varInvalidScore += 1
            End If
            'TxtPort.Focus()
            If TxtPort.XOSqlText = String.Empty OrElse CInt(TxtPort.XOSqlText) <= 0 Then
                varInvalidScore += 1
            End If
            'TxtUsername.Focus()
            If TxtUsername.XOSqlText = String.Empty Then
                varInvalidScore += 1
            End If
            'TxtPassword.Focus()
            If TxtPassword.XOSqlText = String.Empty Then
                varInvalidScore += 1
            End If
            'TxtDatabaseName.Focus()
            If TxtDatabaseName.XOSqlText = String.Empty Then
                varInvalidScore += 1
            End If
            If varInvalidScore = 0 Then
                Return False
            Else
                Return True
            End If
        End Function

        Private Sub CheckPasswordChange()
            If TxtPassword.XOSqlText = varOldPassword Then
                varIsPasswordChange = False
            Else
                varIsPasswordChange = True
            End If
        End Sub

        ''' <summary>
        ''' Saves the connection record after validating input fields.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub Save()
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "Unable to save your record." & Environment.NewLine &
                                         "Make sure the Connection Name, Address, Port, Username, Password, and Database Name are filled in correctly."
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Alert
                .IngridDecisionSubtitle = String.Empty

                If CheckInvalidInput() Then
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                .ConnectionName = TxtConnectionName.Text.Trim
                .ConnectionDatabaseEngine = CboDBEngine.Text
                .ConnectionServerAddress = TxtAddress.Text.Trim
                .ConnectionServerPort = Convert.ToInt32(TxtPort.Text.Trim)
                .ConnectionUsername = TxtUsername.Text.Trim
                .ConnectionPassword = TxtPassword.Text
                .ConnectionDatabaseName = TxtDatabaseName.Text.Trim
                .ConnectionIsDefault = ChkDefault.Checked
                .ConnectionIsMasked = ChkIsMasked.Checked
                .ConnectionIsPasswordChanged = varIsPasswordChange
                .ConnectionClientCode = TxtClient.Text.Trim
                .ConnectionId = Convert.ToString(varDataProperties.ConnectionId)
            End With

            If (CMDconn.Editor.PushData(varDataProperties)) Then
                XOStatus.Text = "Success"
                RaiseEvent EventRecordSaved()
                Me.Close()
            Else
                XOStatus.Text = "Failed to save"
                Return
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Function ReadConnectionString(url As String, connectioncode As String) As String
            Try
                Dim varFullurl As String
                varFullurl = url & "conf/" & connectioncode.Trim & "/host.conn"

                Using client As New System.Net.Http.HttpClient()
                    Dim response = client.GetAsync(varFullurl).Result
                    response.EnsureSuccessStatusCode()
                    Dim content = response.Content.ReadAsStringAsync().Result
                    Return content.Trim()
                End Using

            Catch ex As Exception
                With proLog
                    .AppVersion = GetAppVersion()
                    .FromSender = "[ReadConnectionString] $\Ingrid\Apps\Components\Connect\030. Form\020. Commands\001. Connection\CONN_Editor.vb"
                    .InternalStackTrace = ex.StackTrace
                    .Message = ex.Message
                    .Number = ex.HResult
                    .ResumeNext = True
                    .SaveInBetterLog = True
                    .SaveLogInLocal = False
                    .ShowErrorReporting = True
                    .TypeOfFaulty = Ladybug.Log.Fields.TypeOfFaulties.ApplicationRunTime
                    .TypeOfLog = Ladybug.Log.Fields.TypeOfLogs.Error
                End With

                Dim clsLog As New Ladybug.Log.Events
                clsLog.ShowData(proLog)
                clsLog = Nothing

                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Loads existing connection data into the form fields based on the RowID.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMconnEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_EDIT, XOLogo,, 512, 512, True, "Module")

            ComponentMainframeMenu.LoadIn(Me, True)
            ComponentMainframeMenu.ShowMenuFile(CMCv.UI.View.MenuStrip.ShowItem.Yes)
            varIsPasswordChange = False

            CboDBEngine.DataSource = [Enum].GetValues(GetType(LibApp.Ingrid.Global.DatabaseEngine))

            If (varDataProperties.ConnectionIsNew) Then
                varDataProperties.ConnectionId = CMCv.Security.Encryption.MD5()
                ChkIsMasked.Visible = True
            Else
                ChkIsMasked.Visible = False
                Call LoadData()
            End If

        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
            Me.Close()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
            Call Save()
        End Sub

        Private Sub TxtPassword_LostFocus(sender As Object, e As EventArgs) Handles TxtPassword.LostFocus
            Call CheckPasswordChange()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub ComponentMainframeMenu_EventFileSave() Handles ComponentMainframeMenu.EventFileSave
            Call Save()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub ComponentMainframeMenu_EventFileCancel() Handles ComponentMainframeMenu.EventFileCancel
            Me.Close()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub ComponentMainframeMenu_EventFileUndoAll() Handles ComponentMainframeMenu.EventFileUndoAll
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "Do you want to undo all changes?"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.UndoChanges
                .IngridDecisionSubtitle = String.Empty
            End With

            If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = DialogResult.Yes Then
                If (varDataProperties.ConnectionIsNew) Then
                    TxtConnectionName.Clear()
                    TxtAddress.Clear()
                    TxtPort.Clear()
                    TxtUsername.Clear()
                    TxtPassword.Clear()
                    TxtDatabaseName.Clear()
                Else
                    Call LoadData()
                End If
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnGet_Click(sender As Object, e As EventArgs) Handles btnGet.Click
            Dim varDownloadCenter As String

            If txtImportCode.Text = String.Empty Then
                MessageBox.Show("Please enter the connection code to import.")
                Return
            End If

            varDownloadCenter = Bridge.Getkey.CloudStorageUrl

            Dim conn As String = ReadConnectionString(varDownloadCenter, txtImportCode.Text)
            txtImportContent.Text = conn
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnExport_Click(sender As Object, e As EventArgs) Handles btnExport.Click
            If CheckInvalidInput() Then
                Return
            End If

            Dim exportConn As String
            exportConn = $"{TxtConnectionName.Text.Trim}||{CboDBEngine.Text.Trim}||{CMCv.Security.Encryption.Aes(TxtAddress.Text.Trim)}||{CMCv.Security.Encryption.Aes(TxtPort.Text)}||{CMCv.Security.Encryption.Aes(TxtUsername.Text.Trim)}||{CMCv.Security.Encryption.Aes(TxtPassword.Text)}||{CMCv.Security.Encryption.Aes(TxtDatabaseName.Text.Trim)}||{Convert.ToString(ChkDefault.Checked)}||{Convert.ToString(ChkIsMasked.Checked)}||{TxtClient.Text.Trim}"

            txtImportContent.Text = CMCv.Security.Encryption.Aes(exportConn)
            varConnectionName = CMCv.Security.Encryption.CRC32(TxtConnectionName.Text.Trim)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnSaveAs_Click(sender As Object, e As EventArgs) Handles btnSaveAs.Click
            Dim varDialog As New FolderBrowserDialog With {
        .Description = "Select a folder to save the connection config"
        }

            If varConnectionName = String.Empty Then
                MessageBox.Show("Please export the connection first to generate the connection code.")
                Return
            End If

            If varDialog.ShowDialog() = DialogResult.OK Then
                Dim selectedPath As String = varDialog.SelectedPath

                ' Compute CRC (example)
                Dim crc As String = varConnectionName  ' replace with your CRC5 or CRC32 result

                ' Create CRC folder
                Dim crcFolder As String = System.IO.Path.Combine(selectedPath, crc)
                If Not System.IO.Directory.Exists(crcFolder) Then
                    System.IO.Directory.CreateDirectory(crcFolder)
                End If

                ' Encrypted content
                Dim encrypted As String
                encrypted = txtImportContent.Text.Trim

                ' Save as host.conn
                Dim filePath As String = System.IO.Path.Combine(crcFolder, "host.conn")
                System.IO.File.WriteAllText(filePath, encrypted)

                MessageBox.Show("Config saved to: " & filePath)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnImport_Click(sender As Object, e As EventArgs) Handles btnImport.Click
            If txtImportContent.Text = String.Empty Then
                MessageBox.Show("Please enter the connection content to import.")
                Return
            End If

            Dim decryptedConn As String
            decryptedConn = CMCv.Security.Decrypt.Aes(txtImportContent.Text.Trim)

            Dim varConnproperties() As String = decryptedConn.Split({"||"}, StringSplitOptions.None)

            If varConnproperties.Length <> 10 Then
                MessageBox.Show("The connection content is invalid.")
                Return
            End If

            TxtConnectionName.Text = varConnproperties(0)
            CboDBEngine.Text = varConnproperties(1)
            TxtAddress.Text = CMCv.Security.Decrypt.Aes(varConnproperties(2))
            TxtPort.Text = CMCv.Security.Decrypt.Aes(varConnproperties(3))
            TxtUsername.Text = CMCv.Security.Decrypt.Aes(varConnproperties(4))
            TxtPassword.Text = CMCv.Security.Decrypt.Aes(varConnproperties(5))
            TxtDatabaseName.Text = CMCv.Security.Decrypt.Aes(varConnproperties(6))
            ChkDefault.Checked = Convert.ToBoolean(varConnproperties(7))
            ChkIsMasked.Checked = Convert.ToBoolean(varConnproperties(8))
            TxtClient.Text = varConnproperties(9)
            Call ChangeIsMaskedState()
            If ChkIsMasked.Checked Then
                ChkIsMasked.Visible = False
            Else
                ChkIsMasked.Visible = True
            End If
            MessageBox.Show("Connection imported successfully.")
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub ChangeIsMaskedState()
            If (ChkIsMasked.Checked) Then
                TxtAddress.UseSystemPasswordChar = True
                TxtPort.UseSystemPasswordChar = True
                TxtUsername.UseSystemPasswordChar = True
                TxtDatabaseName.UseSystemPasswordChar = True
            Else
                TxtAddress.UseSystemPasswordChar = False
                TxtPort.UseSystemPasswordChar = False
                TxtUsername.UseSystemPasswordChar = False
                TxtDatabaseName.UseSystemPasswordChar = False
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnTest_Click(sender As Object, e As EventArgs) Handles Btn_Test.Click
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "Unable to test your connection." & Environment.NewLine & "Make sure the Connection Name, Address, Port, Username, Password, and Database Name are filled in correctly."
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Alert
                .IngridDecisionSubtitle = String.Empty
            End With

            If CheckInvalidInput() Then
                ' Run if invalid input is detected
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Return
            End If

            If String.Equals(CboDBEngine.Text, LibApp.Ingrid.Global.DatabaseEngine.MYSQL.ToString(), StringComparison.OrdinalIgnoreCase) Then
                Try
                    Dim varMysql As New CMCv.Database.Connect.MysqlConnection
                    Dim varConnection As MySql.Data.MySqlClient.MySqlConnection
                    varConnection = New MySql.Data.MySqlClient.MySqlConnection(varMysql.MysqlForceSsl(TxtAddress.XOSqlText, CInt(TxtPort.XOSqlText), TxtDatabaseName.XOSqlText, TxtUsername.XOSqlText, TxtPassword.XOSqlText))
                    varConnection.Open()
                    MessageBox.Show("Connection test successful.", "INGRID - CONNECTION SETTINGS", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    varConnection.Close()
                    varConnection.Dispose()
                Catch ex As Exception
                    MessageBox.Show("Connection test failed: " & ex.Message)
                End Try
            End If
        End Sub
    End Class
End Namespace