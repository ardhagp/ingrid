Imports System.Drawing.Text

Namespace UI.Canvas
    <System.Runtime.Versioning.SupportedOSPlatform("windows")>
    Public Class FRMcdin
        Private WithEvents Frm_cdin_Editor As FRMcdinEditor
        Private WithEvents Com_mms_Menu As New CMCv.UI.View.MenuStrip

        ' This Module Identifier
        Private varThisModuleId As Long = 0
        Private Const varThisModuleCode As String = "CDIN"

        ''' <summary>
        ''' Retrieves the data for the current department.
        ''' </summary>
        ''' <param name="forcerefresh">Indicates whether to force a refresh of the data.</param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetData(Optional forcerefresh As Boolean = False)
            DblBuffer(DgnCDIN)
            varDataProperties.DepartmentIsForceRefresh = forcerefresh
            LibSQL.CMDcdin.View.DisplayData(varDataProperties, DgnCDIN, XOStatus, TxtFind, Bnav)
        End Sub

        ''' <summary>
        ''' Retrieves the ID of the currently selected row in the DgnCDIN DataGridView and updates the varDataProperties accordingly.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetRowID()
            With varDataProperties
                If DgnCDIN.RowCount = 0 Then
                    .DepartmentIsNew = True
                Else
                    .DepartmentIsNew = False
                    SetValue(.AllParameters, tDepartment.P_DepartmentId, CLng(DgnCDIN.CurrentRow.Cells(tDepartment.C_DepartmentId).Value))
                End If
            End With
        End Sub

        ''' <summary>
        ''' Handles the event when a new department record is added. It sets the DepartmentIsNew property to True and opens the FRMcdinEditor form for adding a new record.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataAddNew() Handles Com_mms_Menu.EventDataAddNew
            With varDataProperties
                .DepartmentIsNew = True
                .IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridFormTitle = "Add New Record"
                .IngridFormSubtitle = "Add new departement data"
                .IngridFormIsDialog = True
                .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 580)
                .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 680)
                .IngridButtonHeight = CMCv.DpiHelper.PixelScale(Me, 52)
            End With
            Frm_cdin_Editor = New FRMcdinEditor(varDataProperties)
            Display(Frm_cdin_Editor,, varDataProperties)
        End Sub

        ''' <summary>
        ''' Handles the event when an existing department record is edited. It retrieves the ID of the selected row and opens the FRMcdinEditor form for updating the record. If no record is selected, it displays an error message.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataEdit() Handles Com_mms_Menu.EventDataEdit
            Call GetRowID()
            With varDataProperties
                If .DepartmentIsNew Then
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    .IngridDecisionSubtitle = String.Empty
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    .IngridFormImage = ImageDb.Main.ImageLibrary.EDIT_ICON
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridFormTitle = "Update Record"
                    .IngridFormSubtitle = "Update your departement data"
                    .IngridFormIsDialog = True
                    .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 580)
                    .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 680)
                    .IngridButtonHeight = CMCv.DpiHelper.PixelScale(Me, 52)
                    Frm_cdin_Editor = New FRMcdinEditor(varDataProperties)
                    Display(Frm_cdin_Editor,, varDataProperties)
                End If
            End With

            UI.Canvas.FRMmainframe6.Ts_status.Text = String.Empty
        End Sub

        ''' <summary>
        ''' Handles the event when a department record is deleted. It retrieves the ID of the selected row and prompts the user for confirmation before deleting the record. If no record is selected, it displays an error message.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataDelete() Handles Com_mms_Menu.EventDataDelete
            Call GetRowID()
            If varDataProperties.DepartmentIsNew Then
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    .IngridDecisionSubtitle = String.Empty
                End With

                Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
            Else
                With varDataProperties
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Delete
                    .IngridDecisionSubtitle = String.Empty
                End With

                With DgnCDIN.CurrentRow
                    Dim varMessage As New System.Text.StringBuilder()
                    varMessage.AppendLine("Do you want to delete this record?")

                    Dim varLine As New String("─"c, 80)
                    varMessage.AppendLine(varLine)

                    varMessage.AppendLine("Department Code : " & .Cells("department_code").Value.ToString & Environment.NewLine &
                        "Company Name : " & .Cells("company_name").Value.ToString & Environment.NewLine &
                        "Department Name : " & .Cells("department_name").Value.ToString & Environment.NewLine &
                        "Description : " & .Cells("department_description").Value.ToString)

                    varMessage.AppendLine(varLine)
                    varDataProperties.IngridDecisionMessage = Convert.ToString(varMessage)

                    If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes AndAlso (LibSQL.CMDcdin.View.DeleteData(varDataProperties, varDatasetIngrid)) Then
                        Call GetData(True)
                        UI.Canvas.FRMmainframe6.Ts_status.Text = "Success"
                    Else
                        UI.Canvas.FRMmainframe6.Ts_status.Text = "Delete failed"
                    End If
                End With
            End If
        End Sub

        ''' <summary>
        ''' Handles the event when the data is refreshed. It clears the search textbox and retrieves the latest data for the current department.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataRefresh() Handles Com_mms_Menu.EventDataRefresh
            TxtFind.Clear()
            Call GetData(True)
        End Sub

        ''' <summary>
        ''' Handles the event when the data view is closed. It closes the current form.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataClose() Handles Com_mms_Menu.EventDataClose
            Me.Close()
        End Sub

        ''' <summary>
        ''' Handles the event when the find tool is activated. It sets the focus to the TxtFind textbox for searching.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventToolsFind() Handles Com_mms_Menu.EventToolsFind
            TxtFind.Focus()
        End Sub

        ''' <summary>
        ''' Handles the Load event of the FRMcdin form. It sets the active module to UserParameters, retrieves the module ID, and initializes the menu and data grid. It also clears the search textbox and retrieves the initial data for the current department.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMcdin_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_CDIN, XOLogo,, 512, 512, True, "Module")

            ' Set active module to UserParameters
            With varDataProperties
                SetValue(.AllParameters, tIngrid.P_ModuleCode, varThisModuleCode)
                varThisModuleId = CMDmods.View.GetModuleIdByCode(varDataProperties, varDataProperties.AllParameters)
                SetModuleIdentifier(varDataProperties.AllParameters, varThisModuleCode, varThisModuleId)
            End With

            ' Continue to Load anything for this module
            Com_mms_Menu.LoadIn(Me)
            Com_mms_Menu.ShowMenuData(CMCv.UI.View.MenuStrip.ShowItem.Yes)
            DgnCDIN.XOGetNewColor()
            Call GetData(True)
            TxtFind.ClearSearch()
            CMCv.UI.Components.Behavior.Datagrid.AdaptiveRowHeight(Me, DgnCDIN)
        End Sub

        ''' <summary>
        ''' Handles the KeyDown event of the TxtFind textbox. If the Enter key is pressed, it retrieves the data for the current department based on the search criteria entered in the TxtFind textbox.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub TxtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFind.KeyDown
            If e.KeyCode = Keys.Enter Then
                Call GetData()
            End If
        End Sub

        ''' <summary>
        ''' Handles the Click event of the BtnClear button. It clears the TxtFind textbox, retrieves the data for the current department, and clears the search criteria in the TxtFind textbox.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
            TxtFind.Clear()
            Call GetData(True)
            TxtFind.ClearSearch()
        End Sub

        ''' <summary>
        ''' Handles the event when a record is saved in the FRMcdinEditor form. It retrieves the latest data for the current department after a record is saved.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMcdinEditor_RecordSaved() Handles Frm_cdin_Editor.EventRecordSaved
            Call GetData()
        End Sub

        ''' <summary>
        ''' Handles the GotFocus event of the FRMcdin form. It maximizes the window state of the form when it receives focus.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMcdin_GotFocus(sender As Object, e As EventArgs) Handles Me.GotFocus
            Me.WindowState = FormWindowState.Maximized
        End Sub

        ''' <summary>
        ''' Handles the Activated event of the FRMcdin form. It sets the active module to UserParameters when the form is activated.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMcdin_Activated(sender As Object, e As EventArgs) Handles Me.Activated
            ' Set active module to UserParameters
            SetModuleIdentifier(varDataProperties.AllParameters, varThisModuleCode, varThisModuleId)
        End Sub
    End Class
End Namespace