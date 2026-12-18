Imports System.Runtime.Versioning

Namespace UI.Canvas
    Public Class FRMmodsEditor
#Region "Declaration"
        Public Event EventRecordSaved()
#End Region

#Region "Subs Collection"
        <SupportedOSPlatform("windows")>
        Private Sub FillGroup(modulegroup As CMCv.UI.Control.Cbo)
            CMDmods.Editor.FillModuleGroup(varDataProperties, modulegroup)
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub CheckAllInput()
            TxtID.Focus()
            TxtCode.Focus()
            TxtName.Focus()
            TxtDescription.Focus()
            BtnSave.Focus()
        End Sub
#End Region

        <SupportedOSPlatform("windows")>
        Private Sub FRMmodsEditor_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            DgnUserRoles.XOGetNewColor()

            Call FillGroup(CboGroup)
            If (varDataProperties.SystemModuleIsNew) Then
                ChkAddNew.Enabled = True
                ChkAddNew.Visible = True
                CboGroup.Focus()
            Else
                ChkAddNew.Enabled = False
                ChkAddNew.Visible = False
                TxtID.Text = Convert.ToString(varDataProperties.SystemModuleId)
                CboGroup.SelectedValue = CMDmods.Editor.GetMODgroupid(varDataProperties, Convert.ToString(varDataProperties.SystemModuleId))
                TxtCode.Text = CMDmods.Editor.GetMODcode(varDataProperties, Convert.ToString(varDataProperties.SystemModuleId))
                TxtName.Text = CMDmods.Editor.GetMODname(varDataProperties, Convert.ToString(varDataProperties.SystemModuleId))
                TxtDescription.Text = CMDmods.Editor.GetMODdescription(varDataProperties, Convert.ToString(varDataProperties.SystemModuleId))
                ChkSystem.Checked = CMDmods.Editor.GetMODsystem(varDataProperties, Convert.ToString(varDataProperties.SystemModuleId))
                ChkLocked.Checked = CMDmods.Editor.GetMODlocked(varDataProperties, Convert.ToString(varDataProperties.SystemModuleId))

                TxtCode.ReadOnly = True
            End If
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub BtnSave_Click(sender As Object, e As EventArgs) Handles BtnSave.Click
            Call CheckAllInput()

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Alert
                .IngridDecisionSubtitle = String.Empty

                If (CboGroup.Items.Count = 0) OrElse (TxtCode.XOSqlText = String.Empty) OrElse (TxtName.XOSqlText = String.Empty) Then
                    .IngridDecisionMessage = "Cannot save your record." & Environment.NewLine &
                                             "Make sure you have Module Group selected, Module Code and Module Name are properly filled."
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                ElseIf (varDataProperties.SystemModuleIsNew) AndAlso (CMDmods.Editor.IsDuplicate(varDataProperties, TxtCode.XOSqlText)) Then
                    .IngridDecisionMessage = "Cannot save your record." & Environment.NewLine &
                                             "This Departement Code already registered."
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                ElseIf Not (varDataProperties.SystemModuleIsNew) AndAlso (CMDmods.Editor.IsDuplicate(varDataProperties, TxtCode.XOSqlText, Convert.ToString(varDataProperties.SystemModuleId))) Then
                    .IngridDecisionMessage = "Cannot save your record." & Environment.NewLine &
                                             "This Departement Code already used by another departement."
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If
            End With


            If (CMDmods.Editor.PushData(varDataProperties, TxtID.XOSqlText, CboGroup.SelectedValue.ToString, TxtCode.XOSqlText, TxtName.XOSqlText, TxtDescription.XOSqlText, ChkSystem.Checked, ChkLocked.Checked, Convert.ToString(varDataProperties.SystemModuleId))) Then
                RaiseEvent EventRecordSaved()
                UI.Canvas.FRMmainframe6.Ts_status.Text = "Success"
            Else
                UI.Canvas.FRMmainframe6.Ts_status.Text = "Failed to save"
                Return
            End If

            If (ChkAddNew.Checked) Then
                TxtID.Clear()
                TxtCode.Clear()
                TxtName.Clear()
                TxtDescription.Clear()
                ChkLocked.Checked = False
                TxtCode.ReadOnly = False
                TxtCode.Focus()
            Else
                Me.Close()
            End If

            RaiseEvent EventRecordSaved()
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
            Me.Close()
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub TxtCode_TextChanged(sender As Object, e As EventArgs) Handles TxtCode.TextChanged
            If (varDataProperties.SystemModuleIsNew) Then
                TxtID.Text = CMCv.Security.Encryption.MD5(TxtCode.XOSqlText.ToUpper)
            End If
        End Sub
    End Class
End Namespace