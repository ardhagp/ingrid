Namespace UI.Canvas
    Public Class FRMacgr

        Private WithEvents Frm_acgr_Editor As New FRMacgrEditor
        Private WithEvents Com_mms_Menu As New CMCv.UI.View.MenuStrip

        Private varSelectedGroup As String = String.Empty
        Private varIsFirstLoad As Boolean = True
        Private varIsClosing As Boolean = False

        Const msgRows As String = " Row(s)"

        ''' <summary>
        ''' Isikan data buku akuntansi ke CBO
        ''' </summary>
        ''' <remarks></remarks>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetData()
            CMDacgr.View.FillCompany(varDataProperties, CboCompany)
            CMDacgr.View.FillAccountingBook(varDataProperties, CboAccountingBook, CboCompany)
        End Sub

        ''' <summary>
        ''' Isikan data nama-nama akun ke dalam datagrid sesuai pilihan buku akuntasi pada CBO
        ''' </summary>
        ''' <param name="ForceRefresh">True / False</param>
        ''' <remarks>True akan memaksa data untuk direfresh tanpa filter apapun</remarks>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetDataGrid(Optional forcerefresh As Boolean = False)
            CMDacgr.View.GetAccountList(varDataProperties, DgnACGRAssets, DgnACGRLiabities, DgnACGREquity, DgnACGRRevenue, DgnACGRExpense, CboAccountingBook, TxtFind, forcerefresh)
        End Sub

        'Private _RowID As Integer

        ''' <summary>
        ''' Prosedur untuk mendapatkan Akun ID
        ''' </summary>
        ''' <param name="GridTable"></param>
        ''' <remarks></remarks>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Function GetAccountID(gridtable As CMCv.UI.Control.Dgn) As String
            With gridtable
                If .Rows.Count < 1 Then
                    varDataProperties.AccountGroupId = "-1"
                Else
                    varDataProperties.AccountGroupId = .CurrentRow.Cells(0).Value.ToString
                End If
                Return Convert.ToString(Convert.ToString(varDataProperties.AccountGroupId))
            End With
        End Function

        ''' <summary>
        ''' Prosedur untuk mendapatkan Tabel ID
        ''' </summary>
        ''' <remarks></remarks>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetRowID()
            Select Case varSelectedGroup
                Case "tpAssets"
                    GetAccountID(DgnACGRAssets)
                    XOStatus.Items(0).Text = DgnACGRAssets.RowCount & msgRows
                Case "tpLiabilities"
                    GetAccountID(DgnACGRLiabities)
                    XOStatus.Items(0).Text = DgnACGRLiabities.RowCount & msgRows
                Case "tpEquity"
                    GetAccountID(DgnACGREquity)
                    XOStatus.Items(0).Text = DgnACGREquity.RowCount & msgRows
                Case "tpRevenue"
                    GetAccountID(DgnACGRRevenue)
                    XOStatus.Items(0).Text = DgnACGRRevenue.RowCount & msgRows
                Case "tpExpense"
                    GetAccountID(DgnACGRExpense)
                    XOStatus.Items(0).Text = DgnACGRExpense.RowCount & msgRows
            End Select
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CommmmsMenu_EventDataAddNew() Handles Com_mms_Menu.EventDataAddNew
            With varDataProperties
                .AccountGroupId = "-1"
                .AccountGroupIsNew = True
            End With
            Frm_acgr_Editor = New FRMacgrEditor
            With varDataProperties
                .IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridFormTitle = "Add New Record"
                .IngridFormSubtitle = "Add new account for each accounting book and accounting group"
                .IngridFormIsDialog = True
            End With
            Display(Frm_acgr_Editor, , varDataProperties)
            Call GetRowID()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CommmmsMenu_EventDataEdit() Handles Com_mms_Menu.EventDataEdit
            Call GetRowID()
            varDataProperties.AccountGroupIsNew = False
            If Convert.ToString(Convert.ToString(varDataProperties.AccountGroupId)) = "-1" Then
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    .IngridDecisionSubtitle = String.Empty
                End With

                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                Frm_acgr_Editor = New FRMacgrEditor
                With varDataProperties
                    .IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridFormTitle = "Update Record"
                    .IngridFormSubtitle = "Update your account data"
                    .IngridFormIsDialog = True
                End With
                Display(Frm_acgr_Editor,, varDataProperties)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CommmmsMenu_EventDataDelete() Handles Com_mms_Menu.EventDataDelete
            Call GetRowID()

            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridDecisionSubtitle = String.Empty
            End With

            If Convert.ToString(Convert.ToString(varDataProperties.AccountGroupId)) = "-1" Then
                varDataProperties.IngridDecisionMessage = "No record selected"
                varDataProperties.IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                With varDataProperties
                    .AccountGroupIsNew = False
                    .IngridDecisionMessage = "Do you want to delete this record?"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Delete
                End With

                If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes Then
                    If (CMDacgr.View.DeleteData(varDataProperties, Convert.ToString(Convert.ToString(varDataProperties.AccountGroupId)))) Then
                        Call GetDataGrid(True)
                        UI.Canvas.FRMmainframe6.Ts_status.Text = "Success"
                    Else
                        UI.Canvas.FRMmainframe6.Ts_status.Text = "Delete failed"
                    End If
                End If
            End If
            Call GetRowID()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CommmmsMenu_EventToolsFind() Handles Com_mms_Menu.EventToolsFind
            TxtFind.Focus()
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub TxtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFind.KeyDown
            If e.KeyCode = Keys.Enter Then
                Call GetDataGrid()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
            TxtFind.Clear()
            Call GetData()
            Call GetDataGrid(True)
            TxtFind.ClearSearch()
        End Sub

#Disable Warning IDE1006 ' Naming Styles
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub frmAccountGroup_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing
#Enable Warning IDE1006 ' Naming Styles
            varIsClosing = True
        End Sub

#Disable Warning IDE1006 ' Naming Styles
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub frmAccountGroup_Load(sender As Object, e As EventArgs) Handles MyBase.Load
#Enable Warning IDE1006 ' Naming Styles
            Com_mms_Menu.LoadIn(Me)
            Com_mms_Menu.ShowMenuData(CMCv.UI.View.MenuStrip.ShowItem.Yes)

            Call GetData()
            Call GetDataGrid()
            varSelectedGroup = TbctlAccountGroup.SelectedTab.Name
            Call GetRowID()
            varIsFirstLoad = False
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub TbctlAccountGroup_Selected(sender As Object, e As TabControlEventArgs) Handles TbctlAccountGroup.Selected
            If Not (varIsClosing) Then
                varSelectedGroup = TbctlAccountGroup.SelectedTab.Name
                Call GetRowID()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CboAccountingBook_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboAccountingBook.SelectedIndexChanged
            If Not (varIsFirstLoad) Then
                Call GetDataGrid(True)
                Call GetRowID()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub CboPlant_SelectedIndexChanged(sender As Object, e As EventArgs) Handles CboCompany.SelectedIndexChanged
            If Not (varIsFirstLoad) Then
                CMDacgr.View.FillAccountingBook(varDataProperties, CboAccountingBook, CboCompany)
                Call GetDataGrid(True)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventRecordSaved() Handles Frm_acgr_Editor.EventRecordSaved
            Call GetDataGrid(True)
        End Sub
    End Class
End Namespace