Imports System.Runtime.Versioning
Imports CMCv

Namespace CMDpost
    Public Class View
        Private Shared varQuery As String = String.Empty
        Private Shared ReadOnly consTableName As String = "CheckRelation"

        <SupportedOSPlatform("windows")>
        Public Shared Sub DisplayData(dataproperties As LibApp.Ingrid.Global.Properties, grid As CMCv.UI.Control.Dgn, status As CMCv.UI.Control.Stt, find As CMCv.UI.Control.Txt, Optional recordnavigator As CMCv.UI.Control.Bnav = Nothing)
            'ReDim varDatabaseRequestMssql2008(2)
            Dim varWhere As String = $"where ({tPosition.S}.{tPosition.C_PositionClient} = {tIngrid.P_ClientId}) "

            If (find.XOSqlText = String.Empty) AndAlso (dataproperties.EmployeePositionIsForceRefresh) Then
                varWhere += $""
            Else
                varWhere += $" and ({tCompany.S}.{tCompany.C_CompanyCode} Like '%{find.XOSqlText}%') or ({tDepartment.S}.{tDepartment.C_DepartmentCode} like '%{find.XOSqlText}%') or ({tPosition.S}.{tPosition.C_PositionCode} like '%{find.XOSqlText}%') or ({tPosition.S}.{tPosition.C_PositionName} like '%{find.XOSqlText}%')"
            End If

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(0).Query = String.Format("select c.company_code, d.department_code, ps.position_id, ps.position_code,ps.position_name, ps.position_description from dbo.man_position ps " &
                                                    "inner join dbo.man_department d on d.department_id = ps.position_department inner join dbo.man_company c on c.company_id = d.department_company {0} " &
                                                    "order by c.company_code, d.department_code, ps.position_code", varWhere)

                varDatabaseRequestMssql2008(0).DataGrid = grid
                varDatabaseRequestMssql2008(0).StatusBar = status
                varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(0), "TPositions")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(0).Query = $"select {tCompany.S}.{tCompany.C_CompanyCode}, " &
                                                   $"{tCompany.S}.{tCompany.C_CompanyName}, " &
                                                   $"{tDepartment.S}.{tDepartment.C_DepartmentCode}, " &
                                                   $"{tDepartment.S}.{tDepartment.C_DepartmentName}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionId}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionCode}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionName}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionDescription} " &
                                                   $"from {tPosition.TableName} {tPosition.S} " &
                                                   $"inner join {tDepartment.TableName} {tDepartment.S} " &
                                                   $"on {tDepartment.S}.{tDepartment.C_DepartmentId} = {tPosition.S}.{tPosition.C_PositionDepartment} " &
                                                   $"inner join {tCompany.TableName} {tCompany.S} " &
                                                   $"on {tCompany.S}.{tCompany.C_CompanyId} = {tDepartment.S}.{tDepartment.C_DepartmentCompany} " &
                                                   $"{varWhere} " &
                                                   $"order by {tCompany.S}.{tCompany.C_CompanyCode}, {tDepartment.S}.{tDepartment.C_DepartmentCode}, {tPosition.S}.{tPosition.C_PositionCode}"

                varDatabaseRequestMysql(0).DataGrid = grid
                varDatabaseRequestMysql(0).StatusBar = status
                If recordnavigator IsNot Nothing Then
                    varDatabaseRequestMysql(0).RecordNavigator = recordnavigator
                End If
                varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(0), "TPositions", dataproperties.AllParameters)
            End If
        End Sub

        <SupportedOSPlatform("windows")>
        Public Shared Function CheckGranularity(dataproperties As LibApp.Ingrid.Global.Properties, datasetname As System.Data.DataSet) As Boolean
            Dim varHasChild As Boolean = True
            Try
                With dataproperties
                    If .ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                        varQuery = $"SELECT now() as `timestamp`, (select count(*) from v_post_granularity_epls where employee_position = {tPosition.P_PositionId} limit 0,1) as `relation1`;"
                        datasetname = varDatabaseEngineMysql.FillDataSet(dataproperties, .ConnectionDatabaseName, varQuery, datasetname, consTableName, .AllParameters)
                    End If

                    If datasetname.Tables(consTableName).Rows.Count > 0 Then
                        If Convert.ToInt32(datasetname.Tables(consTableName).Rows(0).Item("relation1")) > 0 Then
                            .IngridWindowName = My.Application.Info.AssemblyName.ToUpper
                            .IngridDecisionMessage = $"The position has {Convert.ToInt32(datasetname.Tables(consTableName).Rows(0).Item("relation1"))} related record(s) in [EPLS] Employee module."
                            .IngridDecisionTitle = LibApp.Ingrid.Global.PopupType.Error
                            .IngridDecisionSubtitle = String.Empty
                            Decision(dataproperties, CMCv.UI.Canvas.FRMdialogBox.MessageIcon.Error, CMCv.UI.Canvas.FRMdialogBox.MessageTypes.OkOnly)
                            varHasChild = True
                        Else
                            varHasChild = False
                        End If
                    End If
                End With
                Return varHasChild
            Catch ex As Exception
                Return True
            End Try
        End Function

        <SupportedOSPlatform("windows")>
        Public Shared Function DeleteData(dataproperties As LibApp.Ingrid.Global.Properties, datasetname As System.Data.DataSet) As Boolean
            Dim varSuccess As Boolean

            If CheckGranularity(dataproperties, datasetname) Then
                Return False
            End If

            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    varDatabaseRequestMssql2008(1).Query = $"delete from dbo.man_position where position_id = @PositionId"
                    varDatabaseEngineMssql2008.PushData(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    varDatabaseRequestMysql(1).Query = $"delete from {tPosition.TableName} where {tPosition.C_PositionId} = {tPosition.P_PositionId}"
                    varDatabaseEngineMysql.PushData(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query, dataproperties.AllParameters)
                End If
                varSuccess = True
            Catch ex As Exception
                varSuccess = False
            End Try
            Return varSuccess
        End Function
    End Class

    Public Class Editor
        Private Shared ReadOnly tManPosition As String = "man_position"

        <SupportedOSPlatform("windows")>
        Public Shared Sub FillCompany(dataproperties As LibApp.Ingrid.Global.Properties, company As CMCv.UI.Control.Cbo)
            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = "select c.company_id, (c.company_code+ ' - ' + c.company_name) as [company_name] from dbo.man_company c order by c.company_code"
                varDatabaseRequestMssql2008(1).Dropdown = company
                varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1), "TCompany")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select {tCompany.S}.{tCompany.C_CompanyId}, " &
                                                   $"concat({tCompany.S}.{tCompany.C_CompanyCode}, ' - ', {tCompany.S}.{tCompany.C_CompanyName}) as `{tCompany.C_CompanyName}` " &
                                                   $"from {tCompany.TableName} {tCompany.S} " &
                                                   $"order by {tCompany.S}.{tCompany.C_CompanyCode}"
                varDatabaseRequestMysql(1).Dropdown = company
                varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1), "TCompany")
            End If
            company.ValueMember = $"{tCompany.C_CompanyId}"
            company.DisplayMember = $"{tCompany.C_CompanyName}"
        End Sub

        <SupportedOSPlatform("windows")>
        Public Shared Sub FillDepartement(dataproperties As LibApp.Ingrid.Global.Properties, department As CMCv.UI.Control.Cbo, company As CMCv.UI.Control.Cbo)
            Dim varDepartment As String = String.Empty

            If company.Items.Count <> 0 Then
                SetValue(dataproperties.AllParameters, tDepartment.P_DepartmentCompany, company.SelectedValue)
                'varDepartment = company.SelectedValue.ToString
            End If

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = $"select d.department_id, (d.department_code + ' - ' + d.department_name) as [departement_code] from dbo.man_department d where d.department_company = '{varDepartment}' " &
                                                       $"order by d.department_code"
                varDatabaseRequestMssql2008(1).Dropdown = department
                varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1), "Departement")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select {tDepartment.S}.{tDepartment.C_DepartmentId}, " &
                                                   $"concat({tDepartment.S}.{tDepartment.C_DepartmentCode}, " &
                                                   $"' - ', {tDepartment.S}.{tDepartment.C_DepartmentName}) as `{tDepartment.C_DepartmentCode}` " &
                                                   $"from {tDepartment.TableName} {tDepartment.S} " &
                                                   $"where ({tDepartment.S}.{tDepartment.C_DepartmentClient} = {tIngrid.P_ClientId}) and " &
                                                   $"({tDepartment.S}.{tDepartment.C_DepartmentCompany} = {tDepartment.P_DepartmentCompany})" &
                                                   $"order by {tDepartment.S}.{tDepartment.C_DepartmentCode}"
                varDatabaseRequestMysql(1).Dropdown = department
                varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1), "Departement", dataproperties.AllParameters)
            End If
            department.ValueMember = $"{tDepartment.C_DepartmentId}"
            department.DisplayMember = $"{tDepartment.C_DepartmentCode}"
        End Sub

        <SupportedOSPlatform("Windows")>
        Public Shared Sub GetPositionProperties(dataproperties As LibApp.Ingrid.Global.Properties, datasetname As System.Data.DataSet)
            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(0).Query = $"SELECT ps.position_id, d.department_company, ps.position_department, ps.position_code, ps.position_name, ps.position_description, ps.position_parent " &
                           $"FROM dbo.man_position ps inner join dbo.man_department d on d.department_id = ps.position_department " &
                           $"WHERE ps.position_id = @PositionId;"
                datasetname = varDatabaseEngineMssql2008.FillDataset(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(0).Query, datasetname, tPosition.TableName)
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(0).Query = $"select {tPosition.S}.{tPosition.C_PositionId}, " &
                                                   $"{tDepartment.S}.{tDepartment.C_DepartmentCompany}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionDepartment}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionCode}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionName}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionDescription}, " &
                                                   $"{tPosition.S}.{tPosition.C_PositionParent} " &
                                                   $"from {tPosition.TableName} {tPosition.S} " &
                                                   $"inner join {tDepartment.TableName} {tDepartment.S} " &
                                                   $"on {tDepartment.S}.{tDepartment.C_DepartmentId} = {tPosition.S}.{tPosition.C_PositionDepartment} " &
                                                   $"where {tPosition.S}.{tPosition.C_PositionId} = {tPosition.P_PositionId};"
                datasetname = varDatabaseEngineMysql.FillDataSet(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(0).Query, datasetname, tPosition.TableName, dataproperties.AllParameters)
            End If
        End Sub

        <SupportedOSPlatform("windows")>
        Public Shared Function IsDuplicate(dataproperties As LibApp.Ingrid.Global.Properties) As Boolean
            Dim varIsDuplicate As Integer = 0
            Dim varWhere As String = "WHERE "

            If dataproperties.EmployeePositionIsNew Then
                varWhere += $"(ps.position_department = @DepartmentId) and (ps.position_code = @PositionCode)"
            Else
                varWhere += $"(ps.position_department = @DepartmentId) and (ps.position_code = @PositionCode and ps.position_id <> @PositionId)"
            End If

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = $"select (ps.position_id) as [rows] from dbo.man_position ps {varWhere}"
                varIsDuplicate = CType(varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query), Integer)
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select (ps.position_id) as `rows` from man_position ps {varWhere}"
                varIsDuplicate = CType(varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query, dataproperties.AllParameters), Integer)
            End If

            If varIsDuplicate = 0 Then
                Return False
            Else
                Return True
            End If
        End Function

        <SupportedOSPlatform("windows")>
        Public Shared Function PushData(dataproperties As LibApp.Ingrid.Global.Properties) As Boolean
            Dim varSuccess As Boolean

            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    If dataproperties.EmployeePositionIsNew Then
                        varDatabaseRequestMssql2008(1).Query = $"insert into dbo.man_position(position_department, position_code, position_name, position_description) " &
                                                               $"values (@DepartmentId, @PositionCode, @PositionName, @PositionDescription)"
                    Else
                        varDatabaseRequestMssql2008(1).Query = $"update dbo.man_position set position_department = @DepartmentId, position_code = @PositionCode, position_name = @PositionName, position_description = @PositionDescription " &
                                                               $"where position_id = @PositionId"
                    End If
                    varDatabaseEngineMssql2008.PushData(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    If dataproperties.EmployeePositionIsNew Then
                        varDatabaseRequestMysql(1).Query = $"insert into man_position(position_department, position_code, position_name, position_description) " &
                                                           $"values (@DepartmentId, @PositionCode, @PositionName, @PositionDescription)"
                    Else
                        varDatabaseRequestMysql(1).Query = $"update man_position set position_department = @DepartmentId, position_code = @PositionCode, position_name = @PositionName, position_description = @PositionDescription, position_datelastmodified = now() " &
                                                           $"where position_id = @PositionId"
                    End If
                    varDatabaseEngineMysql.PushData(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query, dataproperties.AllParameters)
                End If
                varSuccess = True
            Catch ex As Exception
                varSuccess = False
            End Try
            Return varSuccess
        End Function
    End Class
End Namespace
