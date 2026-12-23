Namespace UI.Canvas
    Public Class FRMuacEmployee
        Public Event EventRecordSelected()

        'Private Const pEmployeeId As String = "@EmployeeId"
        Private Const pEmployeeNumber As String = "@EmployeeNumber"
        Private Const pEmployeeFullName As String = "@EmployeeFullName"

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetRowID()
            varDataProperties.EmployeeId = 0
            If DgnAddinEmployee.RowCount > 0 Then
                varDataProperties.EmployeeId = CLng(DgnAddinEmployee.CurrentRow.Cells(tEmployee.C_EmployeeId).Value)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetData(Optional forcerefresh As Boolean = False)
            CMDuac.Addins.Browse.Employee.DisplayData(varDataProperties, DgnAddinEmployee, XOStatus, TxtFind, forcerefresh)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMuacEmployee_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            Call GetData()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnOk_Click(sender As Object, e As EventArgs) Handles BtnOk.Click
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "No record selected"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                .IngridDecisionSubtitle = String.Empty
            End With

            If DgnAddinEmployee.RowCount = 0 Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                With DgnAddinEmployee.CurrentRow
                    SetValue(varDataProperties.AllParameters, tEmployee.P_EmployeeId, CLng(.Cells(tEmployee.C_EmployeeId).Value))
                    SetValue(varDataProperties.AllParameters, tEmployee.P_EmployeeNumber, .Cells(tEmployee.C_EmployeeNumber).Value)
                    SetValue(varDataProperties.AllParameters, tEmployee.P_EmployeeFullName, .Cells(tEmployee.C_EmployeeFullName).Value)
                End With
                RaiseEvent EventRecordSelected()
                Me.Close()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnCancel_Click(sender As Object, e As EventArgs) Handles BtnCancel.Click
            Me.Close()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub TxtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFind.KeyDown
            If e.KeyCode = Keys.Enter Then
                Call GetData()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
            TxtFind.Clear()
            Call GetData(True)
            TxtFind.ClearSearch()
        End Sub
    End Class
End Namespace