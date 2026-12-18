Imports System.Runtime.Versioning

Namespace UI.Canvas
    Public Class FRMreset

#Region "Declaration"

#End Region

        <SupportedOSPlatform("windows")>
        Private Sub BtnRun_Click(sender As Object, e As EventArgs) Handles BtnRun.Click
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper

                If Txt_Confirmation.Text.Trim = "Confirm" Then
                    ' Reset db settings
                    .IngridDecisionMessage = "Last Warning, do you want to reset application settings?"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.ConfirmationBeforeReset
                    If (Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Alert, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = DialogResult.Yes) AndAlso (CMDreset.Editor.PushData(varDataProperties)) Then
                        .IngridDecisionMessage = "You have successfully resetting application settings"
                        .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Information
                        Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Information, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                        Me.Close()
                    End If
                Else
                    ' Display warning
                    .IngridDecisionMessage = "Confirmation text is different from instruction."
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.WrongInstructionSet
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                End If
            End With
        End Sub

        <SupportedOSPlatform("windows")>
        Private Sub BtnClose_Click(sender As Object, e As EventArgs) Handles BtnClose.Click
            Me.Close()
        End Sub
    End Class
End Namespace