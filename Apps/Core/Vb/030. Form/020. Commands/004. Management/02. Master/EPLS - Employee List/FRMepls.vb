Namespace UI.Canvas
    ''' <summary>
    ''' This is the main form for the Employee List module. It provides functionalities to view, add, edit, delete, and refresh employee records. The form interacts with the underlying data properties and handles user access permissions for various operations. It also includes a search feature to filter employee records based on user input.
    ''' </summary>
    Public Class FRMepls
        ' ----------------------------------------------------------
        '  Variables
        ' ----------------------------------------------------------
        Private WithEvents Frm_epls_Editor As FRMeplsEditor
        Private WithEvents Com_mms_Menu As New CMCv.UI.View.MenuStrip

        ' This Module Identifier
        Private varThisModuleId As Long = 0
        Private Const varThisModuleCode As String = "EPLS"


        ' ----------------------------------------------------------
        ' Form Events Handlers
        ' ----------------------------------------------------------
        ''' <summary>
        ''' This event handler is triggered when the form is activated. It sets the active module identifier to ensure that the application recognizes the current context as the Employee List module. This is important for managing user permissions and interactions within the application.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMepls_Activated(sender As Object, e As EventArgs) Handles Me.Activated
            ' Set active module to UserParameters
            SetModuleIdentifier(varDataProperties.AllParameters, varThisModuleCode, varThisModuleId)
        End Sub

        ''' <summary>
        ''' This event handler is triggered when the FRMepls form is loaded. It performs several initialization tasks, including loading the logo image from a specified URL, setting the active module to UserParameters, loading the menu strip, displaying menu data, applying color settings to the DataGridView, and retrieving initial data to populate the DataGridView. It also clears any existing search text in the TxtFind control and adjusts the row height of the DataGridView for better display.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMepls_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            CMCv.ImageEditor.File.GetImage.GetSvgImageFromUrlAsync(My.Settings.URL_Logo_EPLS, XOLogo,, 512, 512, True, "Module")

            ' Set active module to UserParameters
            With varDataProperties
                SetValue(.AllParameters, tIngrid.P_ModuleCode, varThisModuleCode)
                varThisModuleId = CMDmods.View.GetModuleIdByCode(varDataProperties, varDataProperties.AllParameters)
                SetModuleIdentifier(varDataProperties.AllParameters, varThisModuleCode, varThisModuleId)
            End With

            ' Continue to Load anything for this module
            Com_mms_Menu.LoadIn(Me)
            Com_mms_Menu.ShowMenuData(CMCv.UI.View.MenuStrip.ShowItem.Yes)

            ' Apply color settings to the DataGridView and retrieve initial data
            DgnEPLS.XOGetNewColor()

            ' Retrieve and display employee data in the DataGridView
            Call GetData()

            TxtFind.ClearSearch()
            CMCv.UI.Components.Behavior.Datagrid.AdaptiveRowHeight(Me, DgnEPLS)
        End Sub

        ''' <summary>
        ''' This event handler is triggered when the form gains focus. It maximizes the window state of the form, ensuring that the Employee List module is displayed in full screen for better visibility and user experience.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMepls_GotFocus(sender As Object, e As EventArgs) Handles Me.GotFocus
            Me.WindowState = FormWindowState.Maximized
        End Sub

        ''' <summary>
        ''' This event handler is triggered when the form is closed. It can be used to perform any necessary cleanup or resource disposal related to the Employee List module. Currently, it does not contain any specific logic.
        ''' </summary>
        ''' <param name="sender"></param>
        ''' <param name="e"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMepls_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
            Com_mms_Menu.Dispose()
        End Sub


        ' ---------------------------------------------------------
        ' Functions and Subroutines
        ' ---------------------------------------------------------
        ''' <summary>
        ''' This method retrieves employee data and displays it in the DataGridView. It can optionally force a refresh of the data, ensuring that the latest information is shown to the user. The method uses double buffering for smoother rendering of the DataGridView and updates the status label accordingly.
        ''' </summary>
        ''' <param name="forcerefresh"></param>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetData(Optional forcerefresh As Boolean = False)
            DblBuffer(DgnEPLS)
            varDataProperties.EmployeeIsForceRefresh = forcerefresh
            CMDepls.View.DisplayData(varDataProperties, DgnEPLS, XOStatus, TxtFind, Bnav)
        End Sub

        ''' <summary>
        ''' This method retrieves the ID of the currently selected employee in the DataGridView. If no employee is selected, it sets the EmployeeIsNew property to True, indicating that a new employee record is being added. If an employee is selected, it retrieves the EmployeeId from the current row and stores it in the AllParameters collection for further processing.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub GetRowID()
            With varDataProperties
                If DgnEPLS.RowCount = 0 Then
                    .EmployeeIsNew = True
                Else
                    .EmployeeIsNew = False
                    SetValue(.AllParameters, tEmployee.P_EmployeeId, CLng(DgnEPLS.CurrentRow.Cells(tEmployee.C_EmployeeId).Value))
                End If
            End With
        End Sub


        ' ---------------------------------------------------------
        ' Components Handlers
        ' ---------------------------------------------------------
        ''' <summary>
        ''' This event handler is triggered when the "Add New" option is selected from the menu. It checks if the user has the necessary permissions to add a new employee record. If authorized, it initializes a new instance of the FRMeplsEditor form for adding employee data and displays it to the user. If not authorized, it shows an error message indicating that the user does not have permission to perform this action.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataAddNew() Handles Com_mms_Menu.EventDataAddNew
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Add
                .IngridDecisionMessage = "You are not authorized to : Add new record"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                .IngridDecisionSubtitle = String.Empty

                If Not (varUserAccess.User(varDataProperties)) Then
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                .EmployeeIsNew = True
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .IngridFormTitle = "Add New Record"
                .IngridFormSubtitle = "Add new employee data"
                .IngridFormIsDialog = True
                .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 800)
                .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 700)
                .IngridButtonHeight = CMCv.DpiHelper.PixelScale(Me, 52)
                Frm_epls_Editor = New FRMeplsEditor(varDataProperties)
                Display(Frm_epls_Editor,, varDataProperties)
            End With
        End Sub

        ''' <summary>
        ''' This event handler is triggered when the "Edit" option is selected from the menu. It checks if the user has the necessary permissions to edit an existing employee record. If authorized, it retrieves the ID of the currently selected employee and initializes a new instance of the FRMeplsEditor form for editing employee data. If no employee is selected or if the user is not authorized, it shows an appropriate error message.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataEdit() Handles Com_mms_Menu.EventDataEdit
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Edit
                .IngridDecisionMessage = "You are not authorized to : Modify existing record"
                .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized

                If Not (varUserAccess.User(varDataProperties)) Then
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                ' Get the ID of the currently selected employee in the DataGridView
                Call GetRowID()

                If .EmployeeIsNew Then
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    Frm_epls_Editor = New FRMeplsEditor
                    .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                    .IngridFormTitle = "Update Record"
                    .IngridFormSubtitle = "Update your employee data"
                    .IngridFormIsDialog = True
                    .IngridFormWidth = CMCv.DpiHelper.PixelScale(Me, 800)
                    .IngridFormHeight = CMCv.DpiHelper.PixelScale(Me, 700)
                    .IngridButtonHeight = CMCv.DpiHelper.PixelScale(Me, 52)
                    Display(Frm_epls_Editor,, varDataProperties)
                End If

                ClearMainFrameFooterText()
            End With
        End Sub

        ''' <summary>
        ''' This event handler is triggered when the "Delete" option is selected from the menu. It checks if the user has the necessary permissions to delete an existing employee record. If authorized, it retrieves the ID of the currently selected employee and prompts the user for confirmation before proceeding with the deletion. If no employee is selected or if the user is not authorized, it shows an appropriate error message.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataDelete() Handles Com_mms_Menu.EventDataDelete
            With varDataProperties
                .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                .SystemTypeOfAccess = LibApp.Ingrid.Global.TypeOfAccess.Delete
                .IngridDecisionSubtitle = String.Empty

                If Not (varUserAccess.User(varDataProperties)) Then
                    .IngridDecisionMessage = "You are not authorized to : Delete record"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.NotAuthorized
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                    Return
                End If

                ' Get the ID of the currently selected employee in the DataGridView
                Call GetRowID()

                If .EmployeeIsNew Then
                    .IngridDecisionMessage = "No record selected"
                    .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                    Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                Else
                    With DgnEPLS.CurrentRow
                        Dim varMessage As New System.Text.StringBuilder()
                        varMessage.AppendLine("Do you want to delete this record?")

                        Dim varLine As New String("─"c, 80)
                        varMessage.AppendLine(varLine)

                        varMessage.AppendLine("Employee ID : " & .Cells("employee_number").Value.ToString & Environment.NewLine &
                                "Employee Name : " & .Cells("employee_fullname").Value.ToString & Environment.NewLine &
                                "Position : " & .Cells("position_name").Value.ToString & Environment.NewLine &
                                "Department : " & .Cells("department_name").Value.ToString & Environment.NewLine &
                                "Company : " & .Cells("company_name").Value.ToString & Environment.NewLine
                                )
                        varMessage.AppendLine(varLine)
                        varDataProperties.IngridDecisionMessage = Convert.ToString(varMessage)
                        varDataProperties.IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Delete
                        If Decision(varDataProperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Question, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.YesNo) = System.Windows.Forms.DialogResult.Yes AndAlso (LibSQL.CMDepls.View.DeleteData(varDataProperties, varDatasetIngrid)) Then
                            Call GetData(True)
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Success"
                        Else
                            UI.Canvas.FRMmainframe6.Ts_status.Text = "Delete failed"
                        End If
                    End With
                End If
            End With
        End Sub

        ''' <summary>
        ''' This event handler is triggered when the "Refresh" option is selected from the menu. It clears the search text box and refreshes the employee data displayed in the DataGridView, ensuring that the latest information is shown to the user.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataRefresh() Handles Com_mms_Menu.EventDataRefresh
            TxtFind.Clear()

            ' Refresh the data in the DataGridView to show the latest employee records
            Call GetData(True)
        End Sub

        ''' <summary>
        ''' This event handler is triggered when the "Close" option is selected from the menu. It closes the current form, effectively exiting the Employee List module.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventDataClose() Handles Com_mms_Menu.EventDataClose
            Me.Close()
        End Sub

        ''' <summary>
        ''' This event handler is triggered when the "Find" option is selected from the menu. It sets the focus to the TxtFind text box, allowing the user to quickly start typing their search query.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub EventToolsFind() Handles Com_mms_Menu.EventToolsFind
            TxtFind.Focus()
        End Sub


        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub TxtFind_KeyDown(sender As Object, e As KeyEventArgs) Handles TxtFind.KeyDown
            If e.KeyCode = Keys.Enter Then
                ' Refresh the data in the DataGridView based on the search query
                Call GetData()
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub BtnClear_Click(sender As Object, e As EventArgs) Handles BtnClear.Click
            TxtFind.Clear()

            ' Refresh the data in the DataGridView to show all employee records after clearing the search query
            Call GetData(True)
            TxtFind.ClearSearch()
        End Sub


        ' ---------------------------------------------------------
        ' Addins or External Forms Events Handlers
        ' ---------------------------------------------------------
        ''' <summary>
        ''' This event handler is triggered when a record is saved in the FRMeplsEditor form. It calls the GetData method to refresh the employee data displayed in the DataGridView, ensuring that any changes made in the editor are reflected in the main form.
        ''' </summary>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub FRMeplsEditor_RecordSaved() Handles Frm_epls_Editor.EventRecordSaved
            ' Refresh the data in the DataGridView after a record is saved in the editor form
            Call GetData()
        End Sub

    End Class
End Namespace