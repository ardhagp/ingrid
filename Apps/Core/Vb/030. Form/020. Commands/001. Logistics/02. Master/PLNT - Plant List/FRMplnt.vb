Imports System.Runtime.Versioning

Namespace UI.Canvas
    Public Class FRMplnt
        'Private V_SQL As New CMDplnt.View
        Private WithEvents Frm_plnt_Editor As New FRMplntEditor
        Private WithEvents Com_mms_Menu As New CMCv.UI.View.MenuStrip

        Private Const pCommand As String = "@Command"
        Private Const pPlantId As String = "@PlantId"

        <SupportedOSPlatform("windows")>
        Private Sub GetData(Optional forcerefresh As Boolean = False)
            DblBuffer(DgnPLNT)
            varDataProperties.PlantIsForceRefresh = forcerefresh
            CMDplnt.View.DisplayData(varDataProperties, DgnPLNT, XOStatus, TxtFind)
        End Sub

        ''' <summary>
        ''' Get row ID on record clicked
        ''' </summary>
        <SupportedOSPlatform("windows")>
        Private Sub GetRowID()
            If DgnPLNT.RowCount = 0 Then
                varDataProperties.PlantIsNew = True
            Else
                varDataProperties.PlantIsNew = False
                varDataProperties.AllParameters.Remove(pPlantId)
                varDataProperties.AllParameters.Add(pPlantId, CLng(DgnPLNT.CurrentRow.Cells("plant_id").Value))
            End If
        End Sub

        ''' <summary>
        ''' Add new data
        ''' </summary>
        <SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventDataAddNew() Handles Com_mms_Menu.EventDataAddNew
            varDataProperties.SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Add
            varDataProperties.AllParameters.Remove(pCommand)
            varDataProperties.AllParameters.Add(pCommand, "PLNT")
            If Not varUserAccess.User(varDataProperties) Then
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionMessage = "You are not authorized to : Add new record"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                    .IngridDecisionSubtitle = String.Empty
                End With

                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Return
            End If

            varDataProperties.PlantIsNew = True
            Frm_plnt_Editor = New FRMplntEditor
            varDataProperties.IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
            varDataProperties.IngridWindowName = My.Application.Info.AssemblyName.ToUpper
            varDataProperties.IngridFormTitle = "Add New Record"
            varDataProperties.IngridFormSubtitle = "Add new plant"
            varDataProperties.IngridFormIsDialog = True
            Display(Frm_plnt_Editor,, varDataProperties)
            UI.Canvas.FRMmainframe6.Ts_status.Text = String.Empty
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventDataEdit() Handles Com_mms_Menu.EventDataEdit
            varDataProperties.SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Edit
            varDataProperties.AllParameters.Remove(pCommand)
            varDataProperties.AllParameters.Add(pCommand, "PLNT")
            If Not varUserAccess.User(varDataProperties) Then
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionMessage = "You are not authorized to : Modify existing record"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                    .IngridDecisionSubtitle = String.Empty
                End With

                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Return
            End If

            Call GetRowID()

            If varDataProperties.PlantIsNew Then
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    .IngridDecisionSubtitle = String.Empty
                End With

                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                Frm_plnt_Editor = New FRMplntEditor
                varDataProperties.IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                varDataProperties.IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                varDataProperties.IngridFormTitle = "Update Record"
                varDataProperties.IngridFormSubtitle = "Update plant data"
                varDataProperties.IngridFormIsDialog = True
                Display(Frm_plnt_Editor,, varDataProperties)
            End If
            UI.Canvas.FRMmainframe6.Ts_status.Text = String.Empty
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventDataDelete() Handles Com_mms_Menu.EventDataDelete
            With varDataProperties
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Delete
                .AllParameters.Remove(pCommand)
                .AllParameters.Add(pCommand, "PLNT")
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "You are not authorized to : Delete record"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                .IngridDecisionSubtitle = String.Empty

            End With

            If Not (varUserAccess.User(varDataProperties)) Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Return
            End If

            Call GetRowID()

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionSubtitle = String.Empty
            End With

            If varDataProperties.PlantIsNew Then
                varDataProperties.IngridDecisionMessage = "No record selected"
                varDataProperties.IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                varDataProperties.IngridDecisionMessage = "Do you want to delete this record?"
                varDataProperties.IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Delete
                If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes Then
                    If CMDplnt.View.DeleteData(varDataProperties) Then
                        Call GetData(True)
                        UI.Canvas.FRMmainframe6.Ts_status.Text = "Success"
                    Else
                        UI.Canvas.FRMmainframe6.Ts_status.Text = "Delete failed"
                    End If
                End If
            End If
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventDataRefresh() Handles Com_mms_Menu.EventDataRefresh
            TxtFind.Clear()
            Call GetData(True)
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub CommmsMenu_EventDataClose() Handles Com_mms_Menu.EventDataClose
            Me.Close()
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub FRMplnt_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Com_mms_Menu.LoadIn(Me)
            Com_mms_Menu.ShowMenuData(CMCv.UI.View.MenuStrip.ShowItem.Yes)
            DgnPLNT.XOGetNewColor()
            Call GetData(True)
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
            'Call SavedOrRefresh()'
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub FRMplntEditor_RecordSaved() Handles Frm_plnt_Editor.EventRecordSaved
            'Call SavedOrRefresh()'
        End Sub
    End Class
End Namespace