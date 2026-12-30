Namespace UI.Canvas
    Public Class FRMerrorreporting
        Inherits UI.Canvas.FRMstandardFooter

        ' Private Catcher As New Ladybug.Log.Fields
        Private ResumeNext As Boolean

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New(proLog As Ladybug.Log.Fields, Optional dbengine As Database.Engine.SqliteV3 = Nothing)
            InitializeComponent()
            Component.Properties.varBetterstack.SendFailure(Bridge.Getkey.Betterstack_heartbeats)
            Me.Text = "INGRID - Error Reporting"
            XOFormTitle.Text = "Error Reporting"
            XOSubtitle.Text = "A simple diagnostic tool for logging exceptions"

            TxtErrorType.Text = proLog.TypeOfFaulty.ToString()
            TxtErrorMessage.Text = proLog.Message & System.Environment.NewLine & System.Environment.NewLine & "Sender: " & proLog.FromSender
            If proLog.Query <> String.Empty AndAlso proLog.AppVersion = "0.0.0.0" Then
                TxtErrorMessage.AppendText(System.Environment.NewLine & System.Environment.NewLine & "Query: " & proLog.Query)
            End If
            TxtErrorNumber.Text = CStr(proLog.Number)
            TxtAppBuild.Text = proLog.AppVersion
            ChkErrorReporting.Enabled = proLog.ShowErrorReporting
            ResumeNext = proLog.ResumeNext

            Dim varMessage As String

            ' Send Error to Ingrid Log Center
            If (proLog.SaveInBetterLog) Then
                varMessage = """message"" : """ & proLog.Message & """," & Environment.NewLine & """sender"" : """ & proLog.FromSender & """," & Environment.NewLine & """error_number"" : " & proLog.Number & "," & Environment.NewLine & """error_type"" : """ & proLog.TypeOfFaulty.ToString() & """," & Environment.NewLine & """log_type"" : """ & proLog.TypeOfLog.ToString() & """," & Environment.NewLine & """version"" : """ & proLog.AppVersion & ""","
                Bridge.Writelog.Sendlog(varMessage, proLog.TypeOfLog.ToString())
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles BtnClose.Click
            Me.Close()
            Me.Dispose()
            If Not (ResumeNext) Then
                Process.GetCurrentProcess.Kill()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMerrorreporting_Load(sender As Object, e As EventArgs) Handles Me.Load
            ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_ERROR, XOLogo,, 512, 512, True, "Module")
        End Sub
    End Class
End Namespace