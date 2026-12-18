Imports System.Runtime.Versioning

Namespace UI.Canvas
    Public Class FRMuac
#Region "Declaration"
        Private WithEvents Frm_uac_Editor As FRMuacEditor
        Private WithEvents Com_mms_Menu As New CMCv.UI.View.MenuStrip

        Private Const pCommand As String = "@Command"
        Private Const pUserId As String = "@UserId"
#End Region

#Region "Subs Collections"

        <SupportedOSPlatform("windows")>
        Private Sub GetData(Optional forcerefresh As Boolean = False)
            CMDuac.View.DisplayData(varDataProperties, DgnUAC, XOStatus, TxtFind, forcerefresh)
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub GetRowID()
            If DgnUAC.RowCount = 0 Then
                varDataProperties.UserAccessIsNew = True
            Else
                varDataProperties.UserAccessIsNew = False
                varDataProperties.AllParameters.Remove(pUserId)
                varDataProperties.AllParameters.Add(pUserId, CLng(DgnUAC.CurrentRow.Cells("user_id").Value))
            End If
        End Sub
#End Region

#Region "Menu Strip Functions"

        <SupportedOSPlatform("windows")>
        Private Sub EventDataAddNew() Handles Com_mms_Menu.EventDataAddNew
            With varDataProperties
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Add
                .AllParameters.Remove(pCommand)
                .AllParameters.Add(pCommand, "UAC")
                .IngridDecisionMessage = "You are not authorized to : Add new record"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized

                If Not (varUserAccess.User(varDataProperties)) Then
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                .UserAccessIsChangePasswordForm = False

                .UserAccessIsNew = True
                Frm_uac_Editor = New FRMuacEditor
                .IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridFormTitle = "Add New Record"
                .IngridFormSubtitle = "Add new credential data"
                .IngridFormIsDialog = True
                Display(Frm_uac_Editor,, varDataProperties)
            End With
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub EventDataEdit() Handles Com_mms_Menu.EventDataEdit
            With varDataProperties
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Edit
                .AllParameters.Remove(pCommand)
                .AllParameters.Add(pCommand, "UAC")
                .IngridDecisionMessage = "You are not authorized to : Modify existing record"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                .IngridDecisionSubtitle = String.Empty

                If Not (varUserAccess.User(varDataProperties)) Then
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                Call GetRowID()

                .UserAccessIsChangePasswordForm = False

                .IngridDecisionMessage = "No record selected"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error

                If .UserAccessIsNew Then
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    Frm_uac_Editor = New FRMuacEditor
                    .IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridFormTitle = "Update Record"
                    .IngridFormSubtitle = "Update your employee data"
                    .IngridFormIsDialog = True
                    Display(Frm_uac_Editor,, varDataProperties)
                End If
            End With
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub EventDataDelete() Handles Com_mms_Menu.EventDataDelete
            With varDataProperties
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Delete
                .AllParameters.Remove(pCommand)
                .AllParameters.Add(pCommand, "UAC")
                .IngridDecisionSubtitle = String.Empty

                If Not (varUserAccess.User(varDataProperties)) Then
                    .IngridDecisionMessage = "You are not authorized to : Delete record"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                Call GetRowID()

                If varDataProperties.UserAccessIsNew Then
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    .IngridDecisionMessage = "Do you want to delete this record?"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Delete
                    If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes Then
                        If (CMDuac.View.DeleteData(varDataProperties, Convert.ToString(varDataProperties.UserAccessId))) Then
                            Call GetData(True)
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Success"
                        Else
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Delete failed"
                        End If
                    End If
                End If
            End With
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub EventDataRefresh() Handles Com_mms_Menu.EventDataRefresh
            TxtFind.Clear()
            Call GetData(True)
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub EventDataClose() Handles Com_mms_Menu.EventDataClose
            Me.Close()
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub EventToolsFind() Handles Com_mms_Menu.EventToolsFind
            TxtFind.Focus()
        End Sub
#End Region

        <SupportedOSPlatform("windows")>
        Private Sub FRMuac_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Com_mms_Menu.LoadIn(Me)
            Com_mms_Menu.ShowMenuData(CMCv.UI.View.MenuStrip.ShowItem.Yes)
            DgnUAC.XOGetNewColor()
            Call GetData()
            TxtFind.ClearSearch()
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub TxtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFind.KeyDown
            If e.KeyCode = Keys.Enter Then
                Call GetData()
            End If
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
            TxtFind.Clear()
            Call GetData(True)
            TxtFind.ClearSearch()
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub FRMuacEditor_RecordSaved() Handles Frm_uac_Editor.EventRecordSaved
            Call GetData()
        End Sub
    End Class
End Namespace