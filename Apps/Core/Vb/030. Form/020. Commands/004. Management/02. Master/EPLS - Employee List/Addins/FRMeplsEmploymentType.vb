Namespace UI.Canvas
    Public Class FRMeplsEmploymentType
        ' ----------------------------------------------------------
        ' Variables
        ' ----------------------------------------------------------
        Public Event EventRecordSelected()

        ' This Module Identifier
        Private varThisModuleId As Long = 0
        Private Const varThisModuleCode As String = "EPLT"


        ' ----------------------------------------------------------
        ' Forms Events Handlers
        ' ----------------------------------------------------------
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New(Optional dataproperties As LibApp.Ingrid.Global.Properties = Nothing)
            InitializeComponent()

            With dataproperties
                If dataproperties IsNot Nothing Then
                    BtnOk.Height = If(.IngridButtonHeight > 0, .IngridButtonHeight, BtnOk.Height)
                    BtnCancel.Height = If(.IngridButtonHeight > 0, .IngridButtonHeight, BtnCancel.Height)
                End If
            End With
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMeplsPosition_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_FIND, XOLogo,, 512, 512, True, "Module")

            varDataProperties.EmploymentTypeIsForceRefresh = True
            Call GetData()
            CMCv.UI.Components.Behavior.Datagrid.AdaptiveRowHeight(Me, DgnAddinEmploymentType)
        End Sub


        ' ----------------------------------------------------------
        ' Controls Events Handlers
        ' ----------------------------------------------------------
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

            If DgnAddinEmploymentType.RowCount = 0 Then
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                With DgnAddinEmploymentType.CurrentRow
                    SetValue(varDataProperties.AllParameters, tEmploymentType.P_EmploymentTypeId, CLng(.Cells(tEmploymentType.C_EmploymentTypeId).Value))
                    SetValue(varDataProperties.AllParameters, tEmploymentType.P_EmploymentTypeCode, .Cells(tEmploymentType.C_EmploymentTypeCode).Value.ToString)
                    SetValue(varDataProperties.AllParameters, tEmploymentType.P_EmploymentTypeName, .Cells(tEmploymentType.C_EmploymentTypeName).Value.ToString)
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
            varDataProperties.EmploymentTypeIsForceRefresh = True
            Call GetData()
        End Sub


        ' ----------------------------------------------------------
        ' Functions and Subroutines
        ' ----------------------------------------------------------
        ''' <summary>
        ''' This function is used to get the data from the database and display it in the datagridview.
        ''' </summary>
        ''' <param name="forcerefresh"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetData()
            varDataProperties.EmploymentTypeIsForceRefresh = True

            If TxtFind.XOSqlText <> String.Empty Then
                SetValue(varDataProperties.AllParameters, tEmploymentType.P_EmploymentTypeSearch, TxtFind.XOSqlText)
                varDataProperties.EmploymentTypeIsForceRefresh = False
            End If

            CMDepls.Addins.Browse.EmploymentType.DisplayData(varDataProperties, DgnAddinEmploymentType, XOStatus, Bnav)
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnAddinEmploymentType_CellContentDoubleClick(sender As Object, e As DataGridViewCellEventArgs) Handles DgnAddinEmploymentType.CellContentDoubleClick
            Call SelectData()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub DgnAddinEmploymentType_DoubleClick(sender As Object, e As EventArgs) Handles DgnAddinEmploymentType.DoubleClick
            Call SelectData()
        End Sub
    End Class
End Namespace