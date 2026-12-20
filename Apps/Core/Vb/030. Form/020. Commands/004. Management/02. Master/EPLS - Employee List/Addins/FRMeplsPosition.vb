Namespace UI.Canvas
    Public Class FRMeplsPosition
        Public Event EventRecordSelected()

        ' This Module Identifier
        Private varThisModuleId As Long = 0
        Private Const varThisModuleCode As String = "POST"

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New(Optional dataproperties As LibApp.Ingrid.Global.Properties = Nothing)

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            With dataproperties
                If dataproperties IsNot Nothing Then
                    BtnOk.Height = If(.IngridButtonHeight > 0, .IngridButtonHeight, BtnOk.Height)
                    BtnCancel.Height = If(.IngridButtonHeight > 0, .IngridButtonHeight, BtnCancel.Height)
                End If
            End With
        End Sub

        ''' <summary>
        ''' 
        ''' </summary>
        ''' <param name="forcerefresh"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetData()
            varDataProperties.EmployeePositionIsForceRefresh = True

            If TxtFind.XOSqlText <> String.Empty Then
                SetValue(varDataProperties.AllParameters, tPosition.P_PositionSearch, TxtFind.XOSqlText)
                varDataProperties.EmployeePositionIsForceRefresh = False
            End If

            CMDepls.Addins.Browse.Position.DisplayData(varDataProperties, DgnAddinPosition, XOStatus, Bnav)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnOk_Click(sender As Object, e As EventArgs) Handles BtnOk.Click
            Call SelectData()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub SelectData()
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionMessage = "No record selected"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                .IngridDecisionSubtitle = String.Empty
            End With

            If DgnAddinPosition.RowCount = 0 Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                With DgnAddinPosition.CurrentRow
                    SetValue(varDataProperties.AllParameters, tCompany.P_CompanyName, .Cells(tCompany.C_CompanyName).Value.ToString)
                    SetValue(varDataProperties.AllParameters, tDepartment.P_DepartmentName, .Cells(tDepartment.C_DepartmentName).Value.ToString)
                    SetValue(varDataProperties.AllParameters, tPosition.P_PositionId, CLng(.Cells(tPosition.C_PositionId).Value))
                    SetValue(varDataProperties.AllParameters, tPosition.P_PositionName, .Cells(tPosition.C_PositionName).Value.ToString)
                End With
                RaiseEvent EventRecordSelected()
                Me.Close()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMeplsPosition_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_FIND, XOLogo,, 512, 512, True, "Module")

            varDataProperties.EmployeePositionIsForceRefresh = True
            Call GetData()
            CMCv.UI.Components.Behavior.Datagrid.AdaptiveRowHeight(Me, DgnAddinPosition)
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
            varDataProperties.EmployeePositionIsForceRefresh = True
            Call GetData()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnAddinPosition_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnAddinPosition.CellContentDoubleClick
            Call SelectData()
        End Sub

        Private Sub DgnAddinPosition_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnAddinPosition.CellContentClick

        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnAddinPosition_DoubleClick(sender As Object, e As EventArgs) Handles DgnAddinPosition.DoubleClick
            Call SelectData()
        End Sub
    End Class
End Namespace