Namespace UI.Canvas
    <System.Runtime.Versioning.SupportedOSPlatform("windows")>
    Public Class FRMconn
        Inherits CMCv.UI.Canvas.FRMstandardFindFooter

        Private WithEvents FRMconn_editor As FRMconnEditor
        Private WithEvents COMmainframemenu As New CMCv.UI.View.MenuStrip

        Public Event ConnectFrameOpen()
        Public Event ConnectFrameClose()

        Private varDataset As New Connect.UI.ADSglobal
        Private varIsProduction As Boolean = True
        Private varIsExtension As Boolean = False

        Public Sub New()

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            varIsProduction = True
        End Sub

        Public Sub New(Optional isproduction As Boolean = False, Optional isextension As Boolean = True)

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            varIsProduction = isproduction
            varIsExtension = isextension
        End Sub

#Region "Sub Collections"
        ''' <summary>
        ''' Get data from database
        ''' </summary>
        ''' <param name="forcerefresh"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetData(Optional forcerefresh As Boolean = False)
            DblBuffer(DgnConnection) ' Enable double buffering to reduce flickering
            CMDconn.View.DisplayData(DgnConnection, XOStatus, TxtFind, varDataset, forcerefresh, Bnav)
        End Sub

        ''' <summary>
        ''' Get row ID on record clicked
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetRowID()
            varDataProperties.ConnectionId = "-1"

            If DgnConnection.RowCount > 0 Then
                varDataProperties.ConnectionId = DgnConnection.CurrentRow.Cells("ID").Value.ToString
            End If
        End Sub
#End Region

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMconn_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_CONN, XOLogo,, 512, 512, True, "Module")

            ' Notify that the connection settings form is opened
            RaiseEvent ConnectFrameOpen()

            ' Log the event
            Bridge.Writelog.Sendlog("""message"" : ""Connection Settings is opened."",", "Information")

            ' Open database connection
            varDatabaseEngineSqlite.Open("catalog.db")

            ' Load mainframe menu
            Call LoadMenu()

            ' Apply custom color scheme
            DgnConnection.XOGetNewColor()

            ' Load data into the grid
            Call GetData(True)

            CMCv.UI.Components.Behavior.Datagrid.AdaptiveRowHeight(Me, DgnConnection)
        End Sub

        Private Sub LoadMenu()
            ' Load menu into the form
            COMmainframemenu.LoadIn(Me, True)

            ' Show data-related menu items
            COMmainframemenu.ShowMenuData(CMCv.UI.View.MenuStrip.ShowItem.Yes)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMconn_Closed(sender As Object, e As EventArgs) Handles MyBase.Closed
            varDatabaseEngineSqlite.Close()
            Bridge.Writelog.Sendlog("""Connection Settings is closed."",", "Information")

            RaiseEvent ConnectFrameClose()
        End Sub

        Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
            Call ClearFind()
        End Sub

        ''' <summary>
        ''' Add new data
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataAddNew() Handles COMmainframemenu.EventDataAddNew
            varDataProperties.ConnectionIsNew = True
            varDataProperties.ConnectionId = "-1"
            FRMconn_editor = New FRMconnEditor
            Display(FRMconn_editor, UI.Resource.ImageLibrary.EDIT_ICON, "INGRID - CONNECTION SETTINGS", "Add New Record", "Add new connection", True)
            XOStatus.Text = String.Empty
        End Sub

        ''' <summary>
        ''' Edit existing data
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub EventDataEdit() Handles COMmainframemenu.EventDataEdit
            Call GetRowID()

            With varDataProperties
                .ConnectionIsNew = False
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "No record selected"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                .IngridDecisionSubtitle = String.Empty

                If .ConnectionId Is "-1" Then
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    FRMconn_editor = New FRMconnEditor
                    Display(FRMconn_editor, UI.Resource.ImageLibrary.EDIT_ICON, "INGRID - CONNECTION SETTINGS", "Update Record", "Update connection", True)
                End If
                XOStatus.Text = String.Empty
            End With

        End Sub

        ''' <summary>
        ''' Delete selected data
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataDelete() Handles COMmainframemenu.EventDataDelete
            Call GetRowID()

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "No record selected"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                .IngridDecisionSubtitle = String.Empty
            End With

            If varDataProperties.ConnectionId Is "-1" Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                varDataProperties.ConnectionIsNew = False

                With DgnConnection.CurrentRow
                    Dim varMessage As New System.Text.StringBuilder()
                    varMessage.AppendLine("Do you want to delete this record?")

                    Dim varLine As New String("─"c, 80)
                    varMessage.AppendLine(varLine)

                    varMessage.AppendLine("Connection ID : " & .Cells("id").Value.ToString & Environment.NewLine &
                        "Connection Name : " & .Cells("connectionname").Value.ToString & Environment.NewLine &
                        "DB Engine : " & .Cells("databaseengine").Value.ToString & Environment.NewLine &
                        "Server Address : " & .Cells("serveraddress").Value.ToString & Environment.NewLine &
                        "Server Port : " & .Cells("serverport").Value.ToString)

                    varMessage.AppendLine(varLine)

                    varDataProperties.IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    varDataProperties.IngridDecisionMessage = Convert.ToString(varMessage)
                    varDataProperties.IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Delete
                    varDataProperties.IngridDecisionSubtitle = String.Empty

                    If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes Then
                        If (CMDconn.View.DeleteData(Convert.ToString(varDataProperties.ConnectionId))) Then
                            Call GetData(True)
                            XOStatus.Text = "Success"
                        Else
                            XOStatus.Text = "Delete failed"
                        End If
                    End If
                End With
            End If
        End Sub

        Private Sub FindToolStripMenuItem_Click(sender As Object, e As EventArgs)
            ' Load data with filter applied
            Call GetData(False)
        End Sub

        Private Sub TxtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFind.KeyDown
            If e.KeyCode = Keys.Enter Then
                ' Load data with filter applied
                Call GetData(False)
            End If
        End Sub

        ''' <summary>
        ''' Search mode
        ''' </summary>
        Private Sub EventToolsFind() Handles COMmainframemenu.EventToolsFind
            TxtFind.Focus()
        End Sub

        ''' <summary>
        ''' Load data with filter applied
        ''' </summary>
        Private Sub EventDataRefresh() Handles COMmainframemenu.EventDataRefresh
            Call SavedOrRefresh()
        End Sub

        ''' <summary>
        ''' Close form
        ''' </summary>
        Private Sub EventDataClose() Handles COMmainframemenu.EventDataClose
            Me.Close()
        End Sub

        ''' <summary>
        ''' Clear search filter
        ''' </summary>
        Private Sub ClearFind()
            TxtFind.Clear()
            TxtFind.ClearSearch()
            Call GetData(True)
        End Sub

        Private Sub SavedOrRefresh()
            TxtFind.Clear()
            Call GetData(True)
        End Sub

        Private Sub FRMconnEditorSaved() Handles FRMconn_editor.EventRecordSaved
            Call SavedOrRefresh()
        End Sub

        Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles Btn_Close.Click
            varDatabaseEngineSqlite.Close()
            Me.Close()
        End Sub
    End Class
End Namespace