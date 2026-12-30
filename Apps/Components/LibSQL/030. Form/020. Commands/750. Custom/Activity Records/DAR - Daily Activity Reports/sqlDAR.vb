Namespace CMDdar
    Public Class View
        Private Shared varIsEmpFilter As Boolean
        Private Shared varEmployeeID As String
        'Private Shared varContentID As String

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function CheckSettings(dataproperties As LibApp.Ingrid.Global.Properties, attribute As String) As Boolean
            Dim varIsExist As Integer
            Dim varAttribute(1) As String

            varAttribute(0) = "ViewPhotoTab"

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                For varRow = 0 To 0
                    varDatabaseRequestMssql2008(0).Query = $"select count(mods.modulesettings_id) from dbo.[[sys]]modulesettings] mods inner join " &
                                                           $"dbo.sys_module mo on mo.module_id = mods.modulesettings_module where (mo.module_code = 'DAR') " &
                                                           $"and (mods.modulesettings_user = @UserId) and (mods.modulesettings_attribute = '{varAttribute(varRow)}')"
                    varIsExist = CType(varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(0).Query), Integer)

                    If varIsExist = 0 Then
                        varDatabaseRequestMssql2008(1).Query = $"insert into dbo.[[sys]]modulesettings](modulesettings_id, modulesettings_module," &
                                                               $"modulesettings_user, modulesettings_attribute, modulesettings_value) values('{CMCv.Security.Encryption.MD5()}', " &
                                                               $"(select mo.module_id from dbo.sys_module mo where mo.module_code = 'DAR'),@UserId,'{varAttribute(varRow)}'," &
                                                               $"'False')"
                        varDatabaseEngineMssql2008.PushData(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
                    End If
                Next
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                For varRow = 0 To 0
                    varDatabaseRequestMysql(0).Query = $"select count(mods.modulesettings_id) from sys_modulesettings mods inner join " &
                                                       $"sys_module mo on mo.module_id = mods.modulesettings_module where (mo.module_code = 'DAR') " &
                                                       $"and (mods.modulesettings_user = @UserId) and (mods.modulesettings_attribute = '{varAttribute(varRow)}')"
                    varIsExist = CInt(varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(0).Query, dataproperties.AllParameters))

                    If varIsExist = 0 Then
                        varDatabaseRequestMysql(1).Query = $"insert into sys_modulesettings(modulesettings_module," &
                                                           $"modulesettings_user, modulesettings_attribute, modulesettings_value) values(" &
                                                           $"(select mo.module_id from sys_module mo where mo.module_code = 'DAR'), @UserId, '{varAttribute(varRow)}'," &
                                                           $"'False')"
                        varDatabaseEngineMysql.PushData(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query, dataproperties.AllParameters)
                    End If
                Next
            End If

            Dim varValue As Boolean = False

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(0).Query = String.Format("select mods.modulesettings_value from dbo.[[sys]]modulesettings] mods inner join dbo.sys_module " &
                                                    "mo on mo.module_id = mods.modulesettings_module where (mo.module_code = 'DAR') and " &
                                                    "(mods.modulesettings_user = @UserId) and (mods.modulesettings_attribute = 'ViewPhotoTab')")
                varValue = CType(varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(0).Query), Boolean)
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(0).Query = $"select mods.modulesettings_value from sys_modulesettings mods inner join sys_module " &
                                                   $"mo on mo.module_id = mods.modulesettings_module where (mo.module_code = 'DAR') and " &
                                                   $"(mods.modulesettings_user = @UserId) and (mods.modulesettings_attribute = 'ViewPhotoTab')"
                varValue = CBool(varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(0).Query, dataproperties.AllParameters))
            End If
            Return varValue
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function SaveSettings(dataproperties As LibApp.Ingrid.Global.Properties, attribute As String, values As String) As Boolean
            Dim varIsSuccess As Boolean

            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    varDatabaseRequestMssql2008(1).Query = $"update dbo.[[sys]]modulesettings] set modulesettings_value = '{values}' where (modulesettings_module = " &
                                                           $"(select mo.module_id from dbo.sys_module mo where mo.module_code = 'DAR')) and " &
                                                           $"(modulesettings_user = @UserId) and (modulesettings_attribute = '{attribute}')"
                    varDatabaseEngineMssql2008.PushData(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    varDatabaseRequestMysql(1).Query = $"update sys_modulesettings set modulesettings_value = '{values}' where (modulesettings_module = " &
                                                       $"(select mo.module_id from sys_module mo where mo.module_code = 'DAR')) and " &
                                                       $"(modulesettings_user = @UserId) and (modulesettings_attribute = '{attribute}')"
                    varDatabaseEngineMysql.PushData(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query, dataproperties.AllParameters)
                End If
                varIsSuccess = True
            Catch ex As Exception
                varIsSuccess = False
            End Try
            Return varIsSuccess
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub FillEmployee(dataproperties As LibApp.Ingrid.Global.Properties, employee As CMCv.UI.Control.Cbo)
            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = String.Format("select em.employee_id, em.employee_fullname from dbo.man_employee em where em.employee_id in " &
                                                    "(select ea.employeeactivity_employee from dbo.doc_employeeactivity ea group by " &
                                                    "ea.employeeactivity_employee) order by em.employee_fullname;")
                varDatabaseRequestMssql2008(1).Dropdown = employee
                varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1), "TEmployee")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select {tEmployee.S}.{tEmployee.C_EmployeeId}, " &
                                                   $"{tEmployee.S}.{tEmployee.C_EmployeeFullName} " &
                                                   $"from {tEmployee.TableName} {tEmployee.S} " &
                                                   $"where {tEmployee.S}.{tEmployee.C_EmployeeId} in " &
                                                   $"(select {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityEmployee} " &
                                                   $"from {tEmployeeActivity.TableName} {tEmployeeActivity.S} " &
                                                   $"group by {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityEmployee}) " &
                                                   $"order by {tEmployee.S}.{tEmployee.C_EmployeeFullName};"
                varDatabaseRequestMysql(1).Dropdown = employee
                varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1), "TEmployee")
            End If

            employee.DisplayMember = $"{tEmployee.C_EmployeeFullName}"
            employee.ValueMember = $"{tEmployee.C_EmployeeId}"
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub DisplayMainGrid(dataproperties As LibApp.Ingrid.Global.Properties, find As CMCv.UI.Control.Txt, dategrid As CMCv.UI.Control.Dgn, datestatusbar As CMCv.UI.Control.Stt, contentstatusbar As CMCv.UI.Control.Stt, chkdatefilter As CMCv.UI.Control.Chk, dtpdatefilter As CMCv.UI.Control.Dtp, chkbyfilter As CMCv.UI.Control.Chk, cbobyfilter As CMCv.UI.Control.Cbo, Optional forcerefresh As Boolean = False)
            Try
                Dim varWhere As New System.Text.StringBuilder()
                varWhere.Append("where ")

                If cbobyfilter.Items.Count = 0 Then
                    varEmployeeID = "-1"
                Else
                    varEmployeeID = cbobyfilter.SelectedValue().ToString
                End If

                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    If (find.XOSqlText = String.Empty) AndAlso (forcerefresh) Then
                        If Not (chkdatefilter.Checked) Then
                            varWhere.Append(String.Format("(year(ea.employeeactivity_datetime) = year(getdate())) And (month(ea.employeeactivity_datetime) = " &
                                                "month(getdate()))"))
                        Else
                            varWhere.Append(String.Format("(year(ea.employeeactivity_datetime) = {0} And month(ea.employeeactivity_datetime) = {1})", dtpdatefilter.Value.Year, dtpdatefilter.Value.Month))
                        End If

                        If (chkbyfilter.Checked) Then
                            varWhere.Append(String.Format(" And (ea.employeeactivity_employee = '{0}')", varEmployeeID))
                        End If
                    Else
                        If Not (find.XOSqlText.Trim.Contains("||")) Then
                            varWhere.Append($"(ea.employeeactivity_description like '%{find.XOSqlText}%')")
                        Else
                            Dim varContainText As String() = find.XOSqlText.Split("||")
                            Dim varRepeater As Integer = 0

                            varWhere.Append($"(")

                            For Each varText As String In varContainText
                                If (varText <> "") Then
                                    If varRepeater = 0 Then
                                        varWhere.Append($"ea.employeeactivity_description like '%{varText}%'")
                                    Else
                                        varWhere.Append($" and ea.employeeactivity_description like '%{varText}%'")
                                    End If
                                End If

                                varRepeater += 1
                            Next

                            varWhere.Append($")")
                        End If

                        If (chkdatefilter.Checked) Then
                            varWhere.Append($" and (year(ea.employeeactivity_datetime) = {dtpdatefilter.Value.Year} and month(ea.employeeactivity_datetime) = {dtpdatefilter.Value.Month})")
                        End If

                        If (chkbyfilter.Checked) Then
                            varWhere.Append($" and (ea.employeeactivity_employee = '{varEmployeeID}')")
                        End If
                    End If

                    varDatabaseRequestMssql2008(0).Query = $"select ea.employeeactivity_datetime, (convert(varchar,ea.employeeactivity_datetime,106) + '' + " &
                                                           $"char(13) + char(10) + '' + left(datename(dw,ea.employeeactivity_datetime),3)) as [employeeactivity_longdate] " &
                                                           $"from dbo.doc_employeeactivity ea {varWhere} group by ea.employeeactivity_datetime " &
                                                           $"order by ea.employeeactivity_datetime desc"

                    varDatabaseRequestMssql2008(0).DataGrid = dategrid
                    varDatabaseRequestMssql2008(0).StatusBar = datestatusbar
                    varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(0), "TDailyReportsDate")

                    varIsEmpFilter = chkbyfilter.Checked
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    If (find.XOSqlText = String.Empty) AndAlso (forcerefresh) Then
                        If Not (chkdatefilter.Checked) Then
                            varWhere.Append($"(year({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) = year(now())) And " &
                                            $"(month({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) = month(now()))")
                        Else
                            varWhere.Append($"(year({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) = {dtpdatefilter.Value.Year} And month({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) = {dtpdatefilter.Value.Month})")
                        End If

                        If (chkbyfilter.Checked) Then
                            varWhere.Append($" and ({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityEmployee} = '{varEmployeeID}')")
                        End If
                    Else
                        If Not (find.XOSqlText.Trim.Contains("||")) Then
                            varWhere.Append($"({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDescription} like '%{find.XOSqlText}%')")
                        Else
                            Dim varContainText As String() = find.XOSqlText.Split("||")
                            Dim varRepeater As Integer = 0

                            varWhere.Append($"(")

                            For Each varText As String In varContainText
                                If (varText <> "") Then
                                    If varRepeater = 0 Then
                                        varWhere.Append(CChar($"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDescription} like '%{varText}%'"))
                                    Else
                                        varWhere.Append(CChar($" and {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDescription} like '%{varText}%'"))
                                    End If
                                End If

                                varRepeater += 1
                            Next
                            varWhere.Append(String.Format(")"))
                        End If

                        If (chkdatefilter.Checked) Then
                            varWhere.Append($" and (year({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) = {dtpdatefilter.Value.Year} and month({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) = {dtpdatefilter.Value.Month})")
                        End If

                        If (chkbyfilter.Checked) Then
                            varWhere.Append($" and ({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityEmployee} = '{varEmployeeID}')")
                        End If
                    End If

                    varDatabaseRequestMysql(0).Query = $"select distinct {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}, " &
                                                       $"concat(date_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart},'%d %b %Y'), " &
                                                       $"char(13, 10 using utf8mb4), " &
                                                       $"date_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart},'%a')) as `employeeactivity_longdate` " &
                                                       $"from {tEmployeeActivity.TableName} {tEmployeeActivity.S} " &
                                                       $"{varWhere} " &
                                                       $"group by {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart} " &
                                                       $"order by {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart} desc"

                    varDatabaseRequestMysql(0).DataGrid = dategrid
                    varDatabaseRequestMysql(0).StatusBar = datestatusbar
                    varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(0), "TDailyReportsDate")

                    varIsEmpFilter = chkbyfilter.Checked
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub DisplaySecondGrid(dataproperties As LibApp.Ingrid.Global.Properties, dategrid As String, contentgrid As CMCv.UI.Control.Dgn, contentstatusbar As CMCv.UI.Control.Stt, find As CMCv.UI.Control.Txt, Optional showattachment As Boolean = False, Optional photogrid As CMCv.UI.Control.Dgn = Nothing, Optional filegrid As CMCv.UI.Control.Dgn = Nothing)
            Try
                'Dim _CONTENTDATE As Date
                Dim varContentDateAsString As String = String.Empty
                Dim varWhere As New System.Text.StringBuilder()

                varWhere.Append($"where ")

                varContentDateAsString = dategrid

                'add date query-cut
                'varWhere.Append($" (ea.employeeactivity_datetime = '{varContentDateAsString}')")
                varWhere.Append($" ({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart} = '{varContentDateAsString}')")

                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    ReDim varDatabaseRequestMssql2008(3)

                    'add text query-cut
                    If (find.XOSqlText IsNot String.Empty) Then
                        varWhere.Append(" and ")

                        'multiple keywords execution
                        If Not (find.XOSqlText.Trim.Contains("||")) Then
                            varWhere.Append($"(ea.employeeactivity_description like '%{find.XOSqlText}%') ")
                        Else
                            Dim varContainText As String() = find.XOSqlText.Split("||")
                            Dim varRepeater As Integer = 0

                            varWhere.Append($"(")

                            For Each varText As String In varContainText
                                If varText <> "" Then

                                    varText.Trim()

                                    If varRepeater = 0 Then
                                        varWhere.Append($"ea.employeeactivity_description like '%{varText}%'")
                                    Else
                                        varWhere.Append($" and ea.employeeactivity_description like '%{varText}%'")
                                    End If
                                End If

                                varRepeater += 1
                            Next

                            varWhere.Append($")")
                        End If
                    End If

                    'add employee filter query-cut
                    If (varIsEmpFilter) Then
                        varWhere.Append($" and (ea.employeeactivity_employee = '{varEmployeeID}') ")
                    End If

                    Dim varTimeFormat(2) As String

                    'same day with different time
                    varTimeFormat(1) = String.Format("(cast(ea.employeeactivity_time as varchar(8)) + ' - ' + cast(ea.employeeactivity_time_end as varchar(8))) " &
                                                   "as [employeeactivity_time]")

                    'same day with time range format & different day format
                    varTimeFormat(2) = String.Format("(case when ((ea.employeeactivity_datetime_end = ea.employeeactivity_datetime) And " &
                                                   "(ea.employeeactivity_time_end = ea.employeeactivity_time)) then (cast(ea.employeeactivity_datetime " &
                                                   "as varchar(10))) + char(13) + char(10) + cast(ea.employeeactivity_time as varchar(8)) when " &
                                                   "((ea.employeeactivity_datetime_end = ea.employeeactivity_datetime) And " &
                                                   "(ea.employeeactivity_time_end > ea.employeeactivity_time)) then " &
                                                   "(cast(ea.employeeactivity_datetime as varchar(10))) + char(13) + char(10) + " &
                                                   "(cast(ea.employeeactivity_time as varchar(8)) + ' - ' + cast(ea.employeeactivity_time_end as varchar(8))) " &
                                                   "when (ea.employeeactivity_datetime_end > ea.employeeactivity_datetime) then " &
                                                   "(cast(ea.employeeactivity_datetime as varchar(10))) + ' ' + (cast(ea.employeeactivity_time as varchar(8))) " &
                                                   "+ char(13) + char(10) + ' to ' + char(13) + char(10) + (cast(ea.employeeactivity_datetime_end as varchar(10))) " &
                                                   "+ ' ' + cast(ea.employeeactivity_time_end as varchar(8)) end) as [employeeactivity_time]")

                    Dim varDescription As String = "case when (ea.employeeactivity_feedback is null) or (convert(varchar(max),ea.employeeactivity_feedback) = '') " &
                        "then employeeactivity_description else convert(varchar(max),employeeactivity_description) + char(13) + char(10) + char(13) + char(10) " &
                    "+ '--- Feedback Note : ---' + char(13) + char(10) + convert(varchar(max),ea.employeeactivity_feedback) end as [employeeactivity_description]"

                    varDatabaseRequestMssql2008(2).Query = String.Format("select aa.areaaffected_name, {1}, {2}, case when (ea.employeeactivity_lastupdate is not null) and " &
                                                            "(ea.employeeactivity_employee <> ea.employeeactivity_lastupdate) then " &
                                                            "(convert(varchar(max), e.employee_nickname) + ' / ' + convert(varchar(max), " &
                                                            "(select em.employee_nickname from dbo.man_employee em where " &
                                                            "em.employee_id = ea.employeeactivity_lastupdate))) else e.employee_nickname end as [employee_nickname], " &
                                                            "e.employee_id, ea.employeeactivity_id from dbo.doc_employeeactivity ea " &
                                                            "inner join dbo.doc_areaaffected aa on ea.employeeactivity_areaaffected = aa.areaaffected_id " &
                                                            "inner join dbo.man_employee e on ea.employeeactivity_employee = e.employee_id {0} order by " &
                                                            "aa.areaaffected_order, ea.employeeactivity_time", varWhere, varTimeFormat(2), varDescription)

                    varDatabaseRequestMssql2008(2).DataGrid = contentgrid
                    varDatabaseRequestMssql2008(2).StatusBar = contentstatusbar
                    varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(2), "TDailyActivity")

                    If varDatabaseRequestMssql2008(2).DataGrid Is Nothing Then
                        varDatabaseRequestMssql2008(2).DataGrid = contentgrid
                        varDatabaseRequestMssql2008(2).StatusBar = contentstatusbar
                    End If

                    If (photogrid Is Nothing) AndAlso (filegrid Is Nothing) Then
                        Return
                    End If

                    If (showattachment) Then
                        With varDataProperties
                            Call DisplayPhotoGrid(dataproperties, photogrid)
                            Call DisplayFileGrid(dataproperties, filegrid)
                        End With
                        'If varDatabaseRequestMssql2008(2).DataGrid.RowCount = 0 Then
                        '    varContentID = "-1"
                        'Else
                        '    varContentID = varDatabaseRequestMssql2008(2).DataGrid.CurrentRow.Cells("employeeactivity_id").Value.ToString
                        'End If
                    End If
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    ReDim varDatabaseRequestMysql(3)

                    ' Add text query-cut
                    If (find.XOSqlText <> String.Empty) Then
                        varWhere.Append(" and ")

                        ' Multiple keywords execution
                        If Not (find.XOSqlText.Trim.Contains("||")) Then
                            varWhere.Append($"({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDescription} like '%{find.XOSqlText}%') ")
                        Else
                            Dim varContainText As String() = find.XOSqlText.Split("||")
                            Dim varRepeater As Integer = 0

                            varWhere.Append($"(")

                            For Each varText As String In varContainText
                                If varText <> "" Then

                                    varText = varText.Trim()

                                    If varRepeater = 0 Then
                                        varWhere.Append($"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDescription} like '%{varText}%'")
                                    Else
                                        varWhere.Append($" and {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDescription} like '%{varText}%'")
                                    End If
                                End If
                                varRepeater += 1
                            Next
                            varWhere.Append($")")
                        End If
                    End If

                    ' Add employee filter query-cut
                    If (varIsEmpFilter) Then
                        varWhere.Append($" and ({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityEmployee} = '{varEmployeeID}') ")
                    End If

                    Dim varTimeFormat(2) As String

                    ' Same day with different time
                    varTimeFormat(1) = $"concat(time_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeStart}, '%H:%i:%s'), ' - ', time_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeEnd}, '%H:%i:%s')) " &
                                       $"as `{tEmployeeActivity.C_EmployeeActivityTimeStart}` "

                    ' Same day with time range format & different day format
                    varTimeFormat(2) = $"(case when (({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateEnd} = {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) And " &
                                       $"({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeEnd} = {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeStart})) then " &
                                       $"concat(time_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeStart}, '%H:%i:%s'), char(13, 10 using utf8mb4)) " &
                                       $"" &
                                       $"when (({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateEnd} = {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) And " &
                                       $"({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeEnd} > {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeStart})) then " &
                                       $"concat(date_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}, '%Y-%m-%d'), char(13, 10 using utf8mb4), " &
                                       $"time_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeStart}, '%H:%i:%s'), ' - ', time_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeEnd}, '%H:%i:%s')) " &
                                       $"" &
                                       $"when ({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateEnd} > {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}) then " &
                                       $"concat(date_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}, '%Y-%m-%d'), ' ', time_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeStart}, '%H:%i:%s'), " &
                                       $"char(13, 10 using utf8mb4), ' to ', char(13, 10 using utf8mb4), date_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateEnd}, '%Y-%m-%d'), ' ', " &
                                       $"time_format({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeEnd}, '%H:%i:%s')) end) as `{tEmployeeActivity.C_EmployeeActivityTimeStart}`"

                    Dim varDescription As String = $"case when ({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityFeedback} is null) or (length({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityFeedback}) = 0) " &
                                                   $"then {tEmployeeActivity.C_EmployeeActivityDescription} " &
                                                   $"else concat({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDescription}, char(13, 10, 13, 10 using utf8mb4), " &
                                                   $"'--- Feedback Note : ---', char(13, 10), {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityFeedback}) end as `{tEmployeeActivity.C_EmployeeActivityDescription}`"

                    varDatabaseRequestMysql(2).Query = $"select {tAreaAffected.S}.{tAreaAffected.C_AreaAffectedName}, " &
                                                       $"{varTimeFormat(2)}, " &
                                                       $"{varDescription}, " &
                                                       $"Case When ({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityModifiedBy} Is Not Null) And " &
                                                       $"({tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityEmployee} <> {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityModifiedBy}) Then " &
                                                       $"concat({tEmployee.S}.{tEmployee.C_EmployeeNickname}, ' / ', " &
                                                       $"(select temp1.{tEmployee.C_EmployeeNickname} from {tEmployee.TableName} temp1 " &
                                                       $"where temp1.{tEmployee.C_EmployeeId} = {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityModifiedBy})) " &
                                                       $"else {tEmployee.S}.{tEmployee.C_EmployeeNickname} end as `{tEmployee.C_EmployeeNickname}`, " &
                                                       $"{tEmployee.S}.{tEmployee.C_EmployeeId}, " &
                                                       $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityId} " &
                                                       $"from {tEmployeeActivity.TableName} {tEmployeeActivity.S} " &
                                                       $"inner join {tAreaAffected.TableName} {tAreaAffected.S} " &
                                                       $"on {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityAreaAffected} = {tAreaAffected.S}.{tAreaAffected.C_AreaAffectedId} " &
                                                       $"inner join {tEmployee.TableName} {tEmployee.S} " &
                                                       $"on {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityEmployee} = {tEmployee.S}.{tEmployee.C_EmployeeId} {varWhere} " &
                                                       $"order by " &
                                                       $"{tAreaAffected.S}.{tAreaAffected.C_AreaAffectedOrder}, " &
                                                       $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeStart}"

                    varDatabaseRequestMysql(2).DataGrid = contentgrid
                    varDatabaseRequestMysql(2).StatusBar = contentstatusbar
                    varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(2), "TDailyActivity", dataproperties.AllParameters)

                    If varDatabaseRequestMysql(2).DataGrid Is Nothing Then
                        varDatabaseRequestMysql(2).DataGrid = contentgrid
                        varDatabaseRequestMysql(2).StatusBar = contentstatusbar
                    End If

                    If (photogrid Is Nothing) AndAlso (filegrid Is Nothing) Then
                        Return
                    End If

                    If (showattachment) Then
                        Call DisplayPhotoGrid(dataproperties, photogrid)
                        Call DisplayFileGrid(dataproperties, filegrid)
                    End If
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
            End Try
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub DisplayPhotoGrid(dataproperties As LibApp.Ingrid.Global.Properties, filegrid As CMCv.UI.Control.Dgn, Optional recordyear As String = "")
            ReDim varDatabaseRequestMssql2008(5)

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(4).Query = String.Format("select fi.file_id, fi.file_filename, fi.file_content, (convert(varchar(25),fi.file_content_size) + ' KB') " &
                                                    "as [file_content_size], (convert(varchar(3),fi.file_score) + ' like(s)') as [file_score], " &
                                                    "fi.file_datetime, fi.file_uploader, (select em.employee_fullname from dbo.man_employee em where " &
                                                    "em.employee_id = fi.file_uploader) as [employee_fullname], (select em.employee_nickname " &
                                                    "from dbo.man_employee em where em.employee_id = fi.file_uploader) as [employee_nickname], " &
                                                    "'' as [file_view] from db_universe_erp_file.dbo.sto_file fi where (fi.file_parent = '{0}' " &
                                                    "and fi.file_filetype = 'jpg') order by fi.file_score desc, fi.file_datetime;", "")
                varDatabaseRequestMssql2008(4).DataGrid = filegrid
                varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(4), "TPhotoFile")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(4).Query = $"select {tAttachment.S}.{tAttachment.C_AttachmentId}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentFileNameOriginal}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentUrl}, " &
                                                   $"(concat({tAttachment.S}.{tAttachment.C_AttachmentScore}, ' like(s)') as `file_score`, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentDateCreated}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentUploader}, " &
                                                   $"({tEmployee.S}.{tEmployee.C_EmployeeFullName}) as `employee_fullname`, " &
                                                   $"({tEmployee.S}.{tEmployee.C_EmployeeNickname}) as `employee_nickname`, " &
                                                   $"'' as `file_view` " &
                                                   $"from {tAttachment.TableName} {tAttachment.S} " &
                                                   $"inner join {tEmployee.TableName} {tEmployee.S} " &
                                                   $"on {tEmployee.S}.{tEmployee.C_EmployeeId} = {tAttachment.S}.{tAttachment.C_AttachmentUploader} " &
                                                   $"where ({tAttachment.S}.{tAttachment.C_AttachmentParentId} = {tEmployeeActivity.P_EmployeeActivityId} " &
                                                   $"and {tAttachment.S}.{tAttachment.C_AttachmentExtension} not in ('pdf')) " &
                                                   $"order by {tAttachment.S}.{tAttachment.C_AttachmentScore} desc, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentDateCreated}"
                varDatabaseRequestMysql(4).DataGrid = filegrid
                varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(4), tAttachment.TableName, dataproperties.AllParameters)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub DisplayFileGrid(dataproperties As LibApp.Ingrid.Global.Properties, filegrid As CMCv.UI.Control.Dgn, Optional recordyear As String = "")
            ReDim varDatabaseRequestMssql2008(6)

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(5).Query = String.Format("select fi.file_id, fi.file_filename, fi.file_tag, '' as [file_content], " &
                                                    "(convert(varchar(25),fi.file_content_size) + ' KB') as [file_content_size], " &
                                                    "(convert(varchar(3),fi.file_score) + ' like(s)') as [file_score], fi.file_datetime, " &
                                                    "fi.file_uploader, (select em.employee_fullname from dbo.man_employee em where " &
                                                    "em.employee_id = fi.file_uploader) as [employee_fullname], (select em.employee_nickname " &
                                                    "from dbo.man_employee em where em.employee_id = fi.file_uploader) as [employee_nickname], " &
                                                    "'' as [file_view] from db_universe_erp_file.dbo.sto_file fi where (fi.file_parent = '{0}' and " &
                                                    "fi.file_filetype = 'pdf') order by fi.file_datetime;", tEmployeeActivity.C_EmployeeActivityId)
                varDatabaseRequestMssql2008(5).DataGrid = filegrid
                varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(5), "TFile")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(5).Query = $"select fi.file_id, fi.file_filename, fi.file_tag, '' as `file_content`, " &
                                                   $"(convert(varchar(25),fi.file_content_size) + ' KB') as `file_content_size`, " &
                                                   $"(convert(varchar(3),fi.file_score) + ' like(s)') as [file_score], fi.file_datetime, " &
                                                   $"fi.file_uploader, (select em.employee_fullname from dbo.man_employee em where " &
                                                   $"em.employee_id = fi.file_uploader) as [employee_fullname], (select em.employee_nickname " &
                                                   $"from dbo.man_employee em where em.employee_id = fi.file_uploader) as `employee_nickname`, " &
                                                   $"'' as `file_view` from db_universe_erp_file.dbo.sto_file fi where (fi.file_parent = {tEmployeeActivity.P_EmployeeActivityId} and " &
                                                   $"fi.file_filetype = 'pdf') order by fi.file_datetime;"
                varDatabaseRequestMysql(5).DataGrid = filegrid
                varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(5), "TFile", dataproperties.AllParameters)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function GetPdfFile(dataproperties As LibApp.Ingrid.Global.Properties, rowid As String, Optional recordyear As String = "") As Object
            Dim varFile As Object = Nothing

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = String.Format("select fi.file_content from db_universe_erp_file.dbo.sto_file fi where fi.file_id = '{0}'", rowid)
                varFile = varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select fi.file_content from sto_file fi where fi.file_id = '{rowid}'"
                varFile = varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query)
            End If
            Return varFile
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function DeleteData(dataproperties As LibApp.Ingrid.Global.Properties, rowid As String) As Boolean
            Dim varSuccess As Boolean
            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    varDatabaseRequestMssql2008(1).Query = String.Format("delete from dbo.doc_employeeactivity where employeeactivity_id = '{0}';delete " &
                                                        "from db_universe_erp_file.dbo.sto_file where file_parent = '{0}';", rowid)
                    varDatabaseEngineMssql2008.PushData(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    varDatabaseRequestMysql(1).Query = $"delete from doc_employeeactivity where employeeactivity_id = '{rowid}';delete " &
                                                       $"from sto_file where file_parent = '{rowid}';"
                    varDatabaseEngineMysql.PushData(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query)
                End If
                varSuccess = True
            Catch ex As Exception
                varSuccess = False
            End Try
            Return varSuccess
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function IsLike(dataproperties As LibApp.Ingrid.Global.Properties, fileid As String, eid As Long) As Boolean
            Dim varResult As Integer = 0
            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    varDatabaseRequestMssql2008(1).Query = String.Format("select count(ff.filefeedback_id) as [islike] from db_universe_erp_file.dbo.sto_filefeedback ff " &
                                                        "where ff.filefeedback_file = '{0}' and ff.filefeedback_employee = '{1}';", fileid, eid)
                    varResult = CType(varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query), Integer)
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    varDatabaseRequestMysql(1).Query = $"select count(ff.filefeedback_id) as `islike` from sto_filefeedback ff " &
                                                       $"where ff.filefeedback_file = '{fileid}' and ff.filefeedback_employee = '{eid}';"
                    varResult = CType(varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query), Integer)
                End If
            Catch ex As Exception
                varResult = 0
            End Try

            If varResult = 0 Then
                Return False
            Else
                Return True
            End If
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function LikePhoto(dataproperties As LibApp.Ingrid.Global.Properties, fileid As String, eid As Long, fileowner As String) As Boolean
            Dim varSuccess As Boolean

            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    varDatabaseRequestMssql2008(1).Query = String.Format("insert into db_universe_erp_file.dbo.sto_filefeedback(filefeedback_datetime, filefeedback_file, " &
                                                        "filefeedback_employee, filefeedback_type, filefeedback_value, filefeedback_text) values(GETDATE(), " &
                                                        "'{0}', '{1}', 'Like', 1, 'N/A'); insert into dbo.[[sys]]notification](notification_datetime, " &
                                                        "notification_employee, notification_message, notification_isread) values(GETDATE(), '{2}', " &
                                                        "(select em.employee_fullname from dbo.man_employee em where em.employee_id = '{1}') " &
                                                        "+ ' like one of your photo.', 0);update db_universe_erp_file.dbo.sto_file " &
                                                        "set file_score = (select count(ff.filefeedback_value) " &
                                                        "from db_universe_erp_file.dbo.sto_filefeedback ff where (ff.filefeedback_file = '{0}') and " &
                                                        "(ff.filefeedback_type = 'Like')) where (file_id = '{0}');", fileid, eid, fileowner)
                    varDatabaseEngineMssql2008.PushData(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    varDatabaseRequestMysql(1).Query = $"insert into db_universe_erp_file.dbo.sto_filefeedback(filefeedback_datetime, filefeedback_file, " &
                                                       $"filefeedback_employee, filefeedback_type, filefeedback_value, filefeedback_text) values(GETDATE(), " &
                                                       $"'{fileid}', '{eid}', 'Like', 1, 'N/A'); insert into dbo.[[sys]]notification](notification_datetime, " &
                                                       $"notification_employee, notification_message, notification_isread) values(GETDATE(), '{fileowner}', " &
                                                       $"(select em.employee_fullname from dbo.man_employee em where em.employee_id = '{eid}') " &
                                                       $"+ ' like one of your photo.', 0);update db_universe_erp_file.dbo.sto_file " &
                                                       $"set file_score = (select count(ff.filefeedback_value) " &
                                                       $"from db_universe_erp_file.dbo.sto_filefeedback ff where (ff.filefeedback_file = '{fileid}') and " &
                                                       $"(ff.filefeedback_type = 'Like')) where (file_id = '{fileid}');"
                    varDatabaseEngineMysql.PushData(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query)
                End If
                varSuccess = True
            Catch ex As Exception
                varSuccess = False
            End Try
            Return varSuccess
        End Function
    End Class

    Public Class Editor
        Private Shared varDataSet As System.Data.DataSet

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub GetAffectedArea(dataproperties As LibApp.Ingrid.Global.Properties, listofaffectedarea As CMCv.UI.Control.Cbo)
            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = "select aa.areaaffected_id, aa.areaaffected_name from dbo.doc_areaaffected aa order by aa.areaaffected_order"
                varDatabaseRequestMssql2008(1).Dropdown = listofaffectedarea
                varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1), "TAffectedArea")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select {tAreaAffected.S}.{tAreaAffected.C_AreaAffectedId}, " &
                                                   $"{tAreaAffected.S}.{tAreaAffected.C_AreaAffectedName} " &
                                                   $"from {tAreaAffected.TableName} {tAreaAffected.S} " &
                                                   $"where {tAreaAffected.S}.{tAreaAffected.C_AreaAffectedClient} = {tIngrid.P_ClientId} " &
                                                   $"order by {tAreaAffected.S}.{tAreaAffected.C_AreaAffectedOrder}"
                varDatabaseRequestMysql(1).Dropdown = listofaffectedarea
                varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1), "TAffectedArea", dataproperties.AllParameters)
            End If
            listofaffectedarea.DisplayMember = $"{tAreaAffected.C_AreaAffectedName}"
            listofaffectedarea.ValueMember = $"{tAreaAffected.C_AreaAffectedId}"
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub GetTemplateTitle(dataproperties As LibApp.Ingrid.Global.Properties, listoftemplate As CMCv.UI.Control.Cbo)
            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = "select tp.template_id, tp.template_title from dbo.doc_template tp inner join dbo.sys_module mo on " &
                "mo.module_id = tp.template_module where mo.module_code = 'DAR' order by tp.template_title"
                varDatabaseRequestMssql2008(1).Dropdown = listoftemplate
                varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1), "TTemplate")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select {tTemplate.S}.{tTemplate.C_TemplateId}, " &
                                                   $"{tTemplate.S}.{tTemplate.C_TemplateTitle} " &
                                                   $"from {tTemplate.TableName} {tTemplate.S} " &
                                                   $"inner join {tModule.TableName} {tModule.S} " &
                                                   $"on {tModule.S}.{tModule.C_ModuleId} = {tTemplate.S}.{tTemplate.C_TemplateModule} " &
                                                   $"where {tModule.S}.{tModule.C_ModuleCode} = 'DAR' " &
                                                   $"order by {tTemplate.S}.{tTemplate.C_TemplateTitle}"
                varDatabaseRequestMysql(1).Dropdown = listoftemplate
                varDatabaseEngineMysql.GetDataTable(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1), "TTemplate", dataproperties.AllParameters)
            End If
            listoftemplate.DisplayMember = $"{tTemplate.C_TemplateTitle}"
            listoftemplate.ValueMember = $"{tTemplate.C_TemplateId}"
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function GetTemplateContent(dataproperties As LibApp.Ingrid.Global.Properties, listoftemplate As CMCv.UI.Control.Cbo) As String
            Dim varTemplateContent As String = String.Empty
            SetValue(dataproperties.AllParameters, tTemplate.P_TemplateId, listoftemplate.SelectedValue)

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = String.Format("select tp.template_text1 from dbo.doc_template tp where tp.template_id = '{0}'", listoftemplate.SelectedValue)
                varTemplateContent = varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query).ToString
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select {tTemplate.S}.{tTemplate.C_TemplateText1} " &
                                                   $"from {tTemplate.TableName} {tTemplate.S} " &
                                                   $"where {tTemplate.S}.{tTemplate.C_TemplateId} = {tTemplate.P_TemplateId}"
                varTemplateContent = varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query, dataproperties.AllParameters).ToString
            End If
            Return varTemplateContent
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub GetEmployeeActivityProperties(dataproperties As LibApp.Ingrid.Global.Properties, datasetname As System.Data.DataSet)
            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(0).Query = $"select ea.employeeactivity_id, ea.employeeactivity_datetime, ea.employeeactivity_time, " &
                                                       $"ea.employeeactivity_datetime_end, ea.employeeactivity_time_end, ea.employeeactivity_areaaffected, " &
                                                       $"ea.employeeactivity_template, ea.employeeactivity_description, ea.employeeactivity_feedback, " &
                                                       $"ea.employeeactivity_employee from dbo.doc_employeeactivity ea"
                'varDataSet = varDatabaseEngineMssql2008.GetDataTable(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1), "")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(0).Query = $"select {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityId}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateStart}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeStart}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDateEnd}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTimeEnd}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityAreaAffected}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityTemplate}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityDescription}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityFeedback}, " &
                                                   $"{tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityEmployee} " &
                                                   $"from {tEmployeeActivity.TableName} {tEmployeeActivity.S} " &
                                                   $"where {tEmployeeActivity.S}.{tEmployeeActivity.C_EmployeeActivityId} = {tEmployeeActivity.P_EmployeeActivityId}"
                varDatabaseEngineMysql.FillDataSet(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(0).Query, datasetname, tEmployeeActivity.TableName, dataproperties.AllParameters)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub GetRowValue(dataproperties As LibApp.Ingrid.Global.Properties, rowid As String, datepart As CMCv.UI.Control.Dtp, timepart As CMCv.UI.Control.Meb, datepartend As CMCv.UI.Control.Dtp, timepartend As CMCv.UI.Control.Meb, listofaffectedarea As CMCv.UI.Control.Cbo, listoftemplate As CMCv.UI.Control.Cbo, templatecontent As CMCv.UI.Control.Txt, feedBack As CMCv.UI.Control.Txt)
            Dim varDatePart(3) As String
            Dim varTimeParts(1) As TimeSpan
            Dim varTimePart(3) As String

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(1).Query = String.Format("select ea.employeeactivity_datetime from dbo.doc_employeeactivity ea " &
                                                    "where ea.employeeactivity_id = '{0}'", rowid)
                varDatePart(0) = varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query).ToString

                varDatabaseRequestMssql2008(1).Query = String.Format("select ea.employeeactivity_time from dbo.doc_employeeactivity ea " &
                                                    "where ea.employeeactivity_id = '{0}'", rowid)
                varTimeParts(0) = CType(varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query), TimeSpan)

                varDatePart(2) = Convert.ToString(varTimeParts(0))
                varTimePart = varDatePart(2).Split(":")
                varDatePart(1) = varTimePart(0) & ":" & varTimePart(1)

                datepart.Value = CType(varDatePart(0), Date)
                timepart.Text = varDatePart(1)

                varDatabaseRequestMssql2008(1).Query = String.Format("select ea.employeeactivity_datetime_end from dbo.doc_employeeactivity ea " &
                                                    "where ea.employeeactivity_id = '{0}'", rowid)
                varDatePart(0) = varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query).ToString

                varDatabaseRequestMssql2008(1).Query = String.Format("select ea.employeeactivity_time_end from dbo.doc_employeeactivity ea " &
                                                    "where ea.employeeactivity_id = '{0}'", rowid)
                varTimeParts(0) = CType(varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query), TimeSpan)

                varDatePart(2) = Convert.ToString(varTimeParts(0))
                varTimePart = varDatePart(2).Split(":")
                varDatePart(1) = varTimePart(0) & ":" & varTimePart(1)

                datepartend.Value = CType(varDatePart(0), Date)
                timepartend.Text = varDatePart(1)

                varDatabaseRequestMssql2008(1).Query = $"select ea.employeeactivity_areaaffected from dbo.doc_employeeactivity ea " &
                                                    "where ea.employeeactivity_id = '{rowid}'"
                listofaffectedarea.SelectedValue = varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)

                varDatabaseRequestMssql2008(1).Query = String.Format("select ea.employeeactivity_template from dbo.doc_employeeactivity ea " &
                                                    "where ea.employeeactivity_id = '{0}'", rowid)
                listoftemplate.SelectedValue = varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)

                varDatabaseRequestMssql2008(1).Query = String.Format("select ea.employeeactivity_description from dbo.doc_employeeactivity ea " &
                                                    "where ea.employeeactivity_id = '{0}'", rowid)
                templatecontent.Text = varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query).ToString

                Dim varFeedback As Object
                varDatabaseRequestMssql2008(1).Query = String.Format("select ea.employeeactivity_feedback from dbo.doc_employeeactivity ea " &
                                                    "where ea.employeeactivity_id = '{0}'", rowid)
                varFeedback = varDatabaseEngineMssql2008.GetValue(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
                feedBack.Text = IIf(IsDBNull(varFeedback), "", varFeedback).ToString
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(1).Query = $"select ea.employeeactivity_datetime from doc_employeeactivity ea " &
                                                   $"where ea.employeeactivity_id = '{rowid}'"
                varDatePart(0) = varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query).ToString

                varDatabaseRequestMysql(1).Query = $"select ea.employeeactivity_time from doc_employeeactivity ea " &
                                                   $"where ea.employeeactivity_id = '{rowid}'"
                varTimeParts(0) = CType(varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query), TimeSpan)

                varDatePart(2) = Convert.ToString(varTimeParts(0))
                varTimePart = varDatePart(2).Split(":")
                varDatePart(1) = varTimePart(0) & ":" & varTimePart(1)

                datepart.Value = CType(varDatePart(0), Date)
                timepart.Text = varDatePart(1)

                varDatabaseRequestMysql(1).Query = $"select ea.employeeactivity_datetime_end from doc_employeeactivity ea " &
                                                   $"where ea.employeeactivity_id = '{rowid}'"
                varDatePart(0) = varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query).ToString

                varDatabaseRequestMysql(1).Query = $"select ea.employeeactivity_time_end from doc_employeeactivity ea " &
                                                   $"where ea.employeeactivity_id = '{rowid}'"
                varTimeParts(0) = CType(varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query), TimeSpan)

                varDatePart(2) = Convert.ToString(varTimeParts(0))
                varTimePart = varDatePart(2).Split(":")
                varDatePart(1) = varTimePart(0) & ":" & varTimePart(1)

                datepartend.Value = CType(varDatePart(0), Date)
                timepartend.Text = varDatePart(1)

                varDatabaseRequestMysql(1).Query = $"select ea.employeeactivity_areaaffected from doc_employeeactivity ea " &
                                                   $"where ea.employeeactivity_id = '{rowid}'"
                listofaffectedarea.SelectedValue = varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query)

                varDatabaseRequestMysql(1).Query = $"select ea.employeeactivity_template from doc_employeeactivity ea " &
                                                   $"where ea.employeeactivity_id = '{rowid}'"
                listoftemplate.SelectedValue = varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query)
                varDatabaseRequestMysql(1).Query = $"select ea.employeeactivity_description from doc_employeeactivity ea " &
                                                   $"where ea.employeeactivity_id = '{rowid}'"
                templatecontent.Text = varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query).ToString

                Dim varFeedback As Object
                varDatabaseRequestMysql(1).Query = $"select ea.employeeactivity_feedback from doc_employeeactivity ea " &
                                                   $"where ea.employeeactivity_id = '{rowid}'"
                varFeedback = varDatabaseEngineMysql.GetValue(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query)

                feedBack.Text = IIf(IsDBNull(varFeedback), "", varFeedback).ToString
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function DisplayAttachmentGrid(dataproperties As LibApp.Ingrid.Global.Properties, rowid As ULong) As System.Data.DataSet
            varDataSet = New System.Data.DataSet

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(2).Query = String.Format("select fi.file_id, fi.file_filename, fi.file_content, fi.file_datetime, fi.file_uploader " &
                                                    "from db_universe_erp_file.dbo.sto_file fi where (fi.file_parent = '{0}' and " &
                                                    "fi.file_filetype = 'jpg') order by fi.file_datetime;", rowid)

                varDataSet = varDatabaseEngineMssql2008.GetDataSet(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(2), "TPhotoFileEditor")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(2).Query = $"select {tAttachment.S}.{tAttachment.C_AttachmentId}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentFileNameOriginal}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentFileNameStandard}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentTag}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentExtension}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentUrl}, " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentUploader} " &
                                                   $"from {tAttachment.TableName} {tAttachment.S} " &
                                                   $"inner join {tEmployee.TableName} {tEmployee.S} " &
                                                   $"on {tAttachment.S}.{tAttachment.C_AttachmentUploader} = {tEmployee.S}.{tEmployee.C_EmployeeId} " &
                                                   $"inner join {tModule.TableName} {tModule.S} " &
                                                   $"on {tAttachment.S}.{tAttachment.C_AttachmentModule} = {tModule.S}.{tModule.C_ModuleId} " &
                                                   $"where ( " &
                                                   $"{tModule.C_ModuleCode} = 'DAR' and " &
                                                   $"{tAttachment.S}.{tAttachment.C_AttachmentParentId} = {tEmployeeActivity.P_EmployeeActivityId} " &
                                                   $") " &
                                                   $"order by {tAttachment.S}.{tAttachment.C_AttachmentDateCreated};"

                varDataSet = varDatabaseEngineMysql.GetDataSet(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(2), tAttachment.TableName, dataproperties.AllParameters)
            End If
            Return varDataSet
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function DisplayFileGrid(dataproperties As LibApp.Ingrid.Global.Properties, rowid As ULong) As System.Data.DataSet
            varDataSet = New System.Data.DataSet
            'ReDim varDatabaseRequestMssql2008(3)

            If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                varDatabaseRequestMssql2008(2).Query = String.Format("select fi.file_id, fi.file_filename, fi.file_tag, fi.file_content, fi.file_datetime, fi.file_uploader " &
                                                    "from db_universe_erp_file.dbo.sto_file fi where (fi.file_parent = '{0}' and " &
                                                    "fi.file_filetype = 'pdf') order by fi.file_datetime;", rowid)
                varDataSet = varDatabaseEngineMssql2008.GetDataSet(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(2), "TFileEditor")
            ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                varDatabaseRequestMysql(2).Query = $"select fi.file_id, fi.file_filename, fi.file_tag, fi.file_content, fi.file_datetime, fi.file_uploader " &
                                                   $"from sto_file fi where (fi.file_parent = '{rowid}' and " &
                                                   $"fi.file_filetype = 'pdf') order by fi.file_datetime;"
                varDataSet = varDatabaseEngineMysql.GetDataSet(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(2), "TFileEditor")
            End If
            Return varDataSet
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function PushData(dataproperties As LibApp.Ingrid.Global.Properties, Optional extendedquery As String = "") As Boolean
            Dim varSuccess As Boolean

            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    If dataproperties.CustomDailyActivityIsNew Then
                        varDatabaseRequestMssql2008(1).Query = $"insert into dbo.doc_employeeactivity(employeeactivity_id, employeeactivity_areaaffected, " &
                                                            "employeeactivity_template, employeeactivity_datetime, employeeactivity_time, " &
                                                            "employeeactivity_datetime_end, employeeactivity_time_end, employeeactivity_description, " &
                                                            "employeeactivity_employee,employeeactivity_feedback,employeeactivity_createon) values " &
                                                            "('{0}','{1}','{2}','{3}','{4}','{5}','{6}','{7}',(select usr.user_employee " &
                                                            "from dbo.sys_user usr where usr.user_id = '{8}'),'{9}', " &
                                                            "(select getdate()));" ', rowid, areaaffected, activitytemplate, DatePart, timepart, datepartend, timepartend, content, userid, feedback)
                    Else
                        varDatabaseRequestMssql2008(1).Query = $"update dbo.doc_employeeactivity set employeeactivity_datetime = '{0}', " &
                                                            "employeeactivity_time = '{1}', employeeactivity_datetime_end = '{2}', " &
                                                            "employeeactivity_time_end = '{3}', employeeactivity_areaaffected = '{4}', " &
                                                            "employeeactivity_template = '{5}', employeeactivity_description = '{6}', " &
                                                            "employeeactivity_lastupdate = (select usr.user_employee from dbo.sys_user usr " &
                                                            "where usr.user_id = '{7}'), employeeactivity_feedback = '{9}', " &
                                                            "employeeactivity_updateon = (select getdate()) where employeeactivity_id = '{8}';" ', DatePart, timepart, datepartend, timepartend, areaaffected, activitytemplate, content, userid, rowid, feedback)

                        varDatabaseRequestMssql2008(1).Query += $"update db_universe_erp_file.dbo.sto_file set file_parentdate = '{0}' " &
                                                             "where file_parent = '{1}';" ', DatePart, rowid)
                    End If

                    If extendedquery IsNot String.Empty Then
                        varDatabaseRequestMssql2008(1).Query += extendedquery
                    End If

                    varDatabaseEngineMssql2008.PushData(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(1).Query)
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    If dataproperties.CustomDailyActivityIsNew Then
                        varDatabaseRequestMysql(1).Query = $"insert into {tEmployeeActivity.TableName}( " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityAreaAffected}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityTemplate}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityDateStart}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityTimeStart}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityDateEnd}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityTimeEnd}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityDescription}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityEmployee}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityFeedback}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityDateCreated} " &
                                                           $") values ( " &
                                                           $"{tEmployeeActivity.P_EmployeeActivityAreaAffected}, " &
                                                           $"{tEmployeeActivity.P_EmployeeActivityTemplate}, " &
                                                           $"{tEmployeeActivity.P_EmployeeActivityDateStart}, " &
                                                           $"{tEmployeeActivity.P_EmployeeActivityTimeStart}, " &
                                                           $"{tEmployeeActivity.P_EmployeeActivityDateEnd}, " &
                                                           $"{tEmployeeActivity.P_EmployeeActivityTimeEnd}, " &
                                                           $"{tEmployeeActivity.P_EmployeeActivityDescription}, " &
                                                           $"{tIngrid.P_EmployeeId}, " &
                                                           $"{tEmployeeActivity.P_EmployeeActivityFeedback}, " &
                                                           $"now() " &
                                                           $");"
                    Else
                        varDatabaseRequestMysql(1).Query = $"update {tEmployeeActivity.TableName} set " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityDateStart} = {tEmployeeActivity.P_EmployeeActivityDateStart}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityTimeStart} = {tEmployeeActivity.P_EmployeeActivityTimeStart}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityDateEnd} = {tEmployeeActivity.P_EmployeeActivityDateEnd}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityTimeEnd} = {tEmployeeActivity.P_EmployeeActivityTimeEnd}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityAreaAffected} = {tEmployeeActivity.P_EmployeeActivityAreaAffected}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityTemplate} = {tEmployeeActivity.P_EmployeeActivityTemplate}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityDescription} = {tEmployeeActivity.P_EmployeeActivityDescription}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityModifiedBy} = {tIngrid.P_EmployeeId}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityFeedback} = {tEmployeeActivity.P_EmployeeActivityFeedback}, " &
                                                           $"{tEmployeeActivity.C_EmployeeActivityLastModified} = now() " &
                                                           $"where {tEmployeeActivity.C_EmployeeActivityId} = {tEmployeeActivity.P_EmployeeActivityId}"

                        'varDatabaseRequestMysql(1).Query += $"update sto_file set file_parentdate = '{DatePart()}' " &
                        '                                     "where file_parent = '{rowid}';"
                    End If

                    If extendedquery IsNot String.Empty Then
                        varDatabaseRequestMysql(1).Query += extendedquery
                    End If

                    varDatabaseEngineMysql.PushData(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(1).Query, dataproperties.AllParameters)
                End If
                varSuccess = True
            Catch ex As Exception
                varSuccess = False
            End Try
            Return varSuccess
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function PushPhoto(dataproperties As LibApp.Ingrid.Global.Properties, filegrid As CMCv.UI.Control.Dgn, isnew As Boolean, parentdate As Date) As Boolean
            Dim varSuccess As Boolean = False
            Dim parentid As ULong = CULng(dataproperties.AllParameters(tEmployeeActivity.P_EmployeeActivityId))

            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    Dim varCommand As Microsoft.Data.SqlClient.SqlCommand
                    For Each eachRow As System.Windows.Forms.DataGridViewRow In filegrid.Rows
                        If eachRow.Cells("photo_status").Value Is "Add" Then

                            Dim varQuery As String = String.Empty

                            varCommand = New Microsoft.Data.SqlClient.SqlCommand
                            varQuery = "insert into db_universe_erp_file.dbo.sto_file([file_id], file_parent, file_filename, file_filetype, file_content, file_tag, " &
                            "file_datetime, file_attribute, file_uploader, file_parentdate) values(@ID, @ParentID, @FileName, 'jpg', @FileContent, '', @DateNow, " &
                            "'module=DAR;', @Uploader,@ParentDate);"

                            With varCommand
                                .CommandText = String.Format("RETRY: BEGIN TRANSACTION BEGIN TRY {0} COMMIT TRANSACTION END TRY " &
                                                         "BEGIN CATCH ROLLBACK TRANSACTION	IF ERROR_NUMBER() = 1205 " &
                                                         "BEGIN WAITFOR DELAY '00:00:00.05' GOTO RETRY END END CATCH", varQuery)

                                .Parameters.AddWithValue("@ID", eachRow.Cells("photo_id").Value)
                                .Parameters.AddWithValue("@ParentID", parentid)
                                .Parameters.AddWithValue("@FileName", eachRow.Cells("photo_filename").Value)
                                .Parameters.AddWithValue("@Uploader", eachRow.Cells("photo_uploader").Value)
                                .Parameters.AddWithValue("@ParentDate", parentdate)
                            End With

                            Dim varMemoryStream = New System.IO.MemoryStream()
                            Dim varImage As System.Drawing.Image = CType(eachRow.Cells("photo_content").Value, System.Drawing.Image)
                            Dim varPhotoByte As Byte() = Nothing

                            varImage.Save(varMemoryStream, System.Drawing.Imaging.ImageFormat.Jpeg) ', Row.Cells("file_content").Value)
                            varPhotoByte = varMemoryStream.ToArray

                            Dim varImageParam As New Microsoft.Data.SqlClient.SqlParameter("@FileContent", System.Data.SqlDbType.Image)
                            varImageParam.Value = varPhotoByte
                            varCommand.Parameters.Add(varImageParam)

                            varCommand.Parameters.AddWithValue("@DateNow", eachRow.Cells("photo_datetime").Value)

                            varSuccess = varDatabaseEngineMssql2008.PushImage(varCommand)
                        End If
                    Next
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    Dim varCommand As MySql.Data.MySqlClient.MySqlCommand
                    For Each eachRow As System.Windows.Forms.DataGridViewRow In filegrid.Rows
                        If eachRow.Cells("photo_status").Value Is "Add" Then

                            Dim varQuery As String = String.Empty

                            varCommand = New MySql.Data.MySqlClient.MySqlCommand
                            varQuery = $"insert into {tAttachment.TableName}( " &
                                       $"[file_id], " &
                                       $"file_parent, " &
                                       $"file_filename, " &
                                       $"file_filetype, " &
                                       $"file_content, " &
                                       $"file_tag, " &
                                       $"file_datetime, " &
                                       $"file_attribute, " &
                                       $"file_uploader, " &
                                       $"file_parentdate " &
                                       $") values ( " &
                                       $"@ID, @ParentID, @FileName, 'jpg', @FileContent, '', @DateNow, " &
                                       $"'module=DAR;', @Uploader, @ParentDate);"

                            With varCommand
                                .CommandText = $"RETRY: BEGIN TRANSACTION BEGIN TRY {varQuery} COMMIT TRANSACTION END TRY " &
                                               $"BEGIN CATCH ROLLBACK TRANSACTION	IF ERROR_NUMBER() = 1205 " &
                                               $"BEGIN WAITFOR DELAY '00:00:00.05' GOTO RETRY END END CATCH"

                                .Parameters.AddWithValue("@ID", eachRow.Cells("photo_id").Value)
                                .Parameters.AddWithValue("@ParentID", parentid)
                                .Parameters.AddWithValue("@FileName", eachRow.Cells("photo_filename").Value)
                                .Parameters.AddWithValue("@Uploader", eachRow.Cells("photo_uploader").Value)
                                .Parameters.AddWithValue("@ParentDate", parentdate)
                            End With

                            Dim varMemoryStream = New System.IO.MemoryStream()
                            Dim varImage As System.Drawing.Image = CType(eachRow.Cells("photo_content").Value, System.Drawing.Image)
                            Dim varPhotoByte As Byte() = Nothing

                            varImage.Save(varMemoryStream, System.Drawing.Imaging.ImageFormat.Jpeg) ', Row.Cells("file_content").Value)
                            varPhotoByte = varMemoryStream.ToArray

                            Dim varImageParam As New Microsoft.Data.SqlClient.SqlParameter("@FileContent", System.Data.SqlDbType.Image)
                            varImageParam.Value = varPhotoByte
                            varCommand.Parameters.Add(varImageParam)

                            varCommand.Parameters.AddWithValue("@DateNow", eachRow.Cells("photo_datetime").Value)

                            varSuccess = varDatabaseEngineMysql.PushImage(dataproperties, varCommand)
                        End If
                    Next
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
                varSuccess = False
            End Try

            Return varSuccess
        End Function

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Function PushFile(dataproperties As LibApp.Ingrid.Global.Properties, filegrid As CMCv.UI.Control.Dgn, rowid As String, isnew As Boolean, parentdate As Date) As Boolean
            Dim varSuccess As Boolean = False

            Try
                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    Dim varCommand As Microsoft.Data.SqlClient.SqlCommand

                    For Each eachRow As System.Windows.Forms.DataGridViewRow In filegrid.Rows
                        If eachRow.Cells("file_status").Value Is "Add" Then

                            Dim varQuery As String = String.Empty

                            varCommand = New Microsoft.Data.SqlClient.SqlCommand
                            varQuery = "insert into db_universe_erp_file.dbo.sto_file([file_id], file_parent, file_filename, file_filetype, file_content, file_tag, " &
                            "file_datetime, file_attribute, file_uploader,file_parentdate) values(@ID, @ParentID, @FileName, 'pdf', @FileContent, @Tag, @DateNow, " &
                            "'module=DAR;', @Uploader, @ParentDate);"

                            With varCommand
                                .CommandText = "RETRY: BEGIN TRANSACTION BEGIN TRY " & varQuery & " COMMIT TRANSACTION END TRY " &
                            "BEGIN CATCH ROLLBACK TRANSACTION	IF ERROR_NUMBER() = 1205 BEGIN WAITFOR DELAY '00:00:00.05' GOTO RETRY END END CATCH"

                                .Parameters.AddWithValue("@ID", eachRow.Cells("file_id").Value)
                                .Parameters.AddWithValue("@ParentID", rowid)
                                .Parameters.AddWithValue("@FileName", eachRow.Cells("file_filename").Value)
                                .Parameters.AddWithValue("@Uploader", eachRow.Cells("file_uploader").Value)
                                .Parameters.AddWithValue("@Tag", eachRow.Cells("file_tag").Value)
                                .Parameters.AddWithValue("@ParentDate", parentdate)
                            End With

                            Dim varFileStream As System.IO.FileStream = Nothing
                            varFileStream = New System.IO.FileStream(eachRow.Cells("file_content").Value.ToString, System.IO.FileMode.Open, System.IO.FileAccess.Read)

                            Dim varMemoryStream = New System.IO.MemoryStream()
                            varFileStream.CopyTo(varMemoryStream)

                            Dim varFileByte As Byte() = Nothing
                            varFileByte = varMemoryStream.ToArray

                            Dim varFileParam As New Microsoft.Data.SqlClient.SqlParameter("@FileContent", System.Data.SqlDbType.Image)
                            varFileParam.Value = varFileByte
                            varCommand.Parameters.Add(varFileParam)

                            varCommand.Parameters.AddWithValue("@DateNow", eachRow.Cells("file_datetime").Value)

                            varSuccess = varDatabaseEngineMssql2008.PushImage(varCommand)
                        End If
                    Next
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    Dim varCommand As MySql.Data.MySqlClient.MySqlCommand

                    For Each eachRow As System.Windows.Forms.DataGridViewRow In filegrid.Rows
                        If eachRow.Cells("file_status").Value Is "Add" Then

                            Dim varQuery As String = String.Empty

                            varCommand = New MySql.Data.MySqlClient.MySqlCommand
                            varQuery = "insert into sto_file([file_id], file_parent, file_filename, file_filetype, file_content, file_tag, " &
                            "file_datetime, file_attribute, file_uploader,file_parentdate) values(@ID, @ParentID, @FileName, 'pdf', @FileContent, @Tag, @DateNow, " &
                            "'module=DAR;', @Uploader, @ParentDate);"

                            With varCommand
                                .CommandText = "RETRY: BEGIN TRANSACTION BEGIN TRY " & varQuery & " COMMIT TRANSACTION END TRY " &
                            "BEGIN CATCH ROLLBACK TRANSACTION	IF ERROR_NUMBER() = 1205 BEGIN WAITFOR DELAY '00:00:00.05' GOTO RETRY END END CATCH"

                                .Parameters.AddWithValue("@ID", eachRow.Cells("file_id").Value)
                                .Parameters.AddWithValue("@ParentID", rowid)
                                .Parameters.AddWithValue("@FileName", eachRow.Cells("file_filename").Value)
                                .Parameters.AddWithValue("@Uploader", eachRow.Cells("file_uploader").Value)
                                .Parameters.AddWithValue("@Tag", eachRow.Cells("file_tag").Value)
                                .Parameters.AddWithValue("@ParentDate", parentdate)
                            End With

                            Dim varFileStream As System.IO.FileStream = Nothing
                            varFileStream = New System.IO.FileStream(eachRow.Cells("file_content").Value.ToString, System.IO.FileMode.Open, System.IO.FileAccess.Read)

                            Dim varMemoryStream = New System.IO.MemoryStream()
                            varFileStream.CopyTo(varMemoryStream)

                            Dim varFileByte As Byte() = Nothing
                            varFileByte = varMemoryStream.ToArray

                            Dim varFileParam As New Microsoft.Data.SqlClient.SqlParameter("@FileContent", System.Data.SqlDbType.Image)
                            varFileParam.Value = varFileByte
                            varCommand.Parameters.Add(varFileParam)

                            varCommand.Parameters.AddWithValue("@DateNow", eachRow.Cells("file_datetime").Value)

                            varSuccess = varDatabaseEngineMysql.PushImage(dataproperties, varCommand)
                        End If
                    Next
                End If
            Catch ex As Exception
                MsgBox(ex.ToString)
                varSuccess = False
            End Try
            Return varSuccess
        End Function
    End Class

    Public Class Reports
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Shared Sub Display(dataproperties As LibApp.Ingrid.Global.Properties, chkfrom As CMCv.UI.Control.Chk, chkto As CMCv.UI.Control.Chk, chkarea As CMCv.UI.Control.Chk, chkactivity As CMCv.UI.Control.Chk, chkby As CMCv.UI.Control.Chk, dtpfrom As CMCv.UI.Control.Dtp, dtpto As CMCv.UI.Control.Dtp, cboarea As CMCv.UI.Control.Cbo, cboactivity As CMCv.UI.Control.Cbo, cboby As CMCv.UI.Control.Cbo, txtdescription As CMCv.UI.Control.Txt, datasetname As System.Data.DataSet)

            Dim varWhere As String
            Dim varDTPfrom As String = dtpfrom.Value.Year & "-" & dtpfrom.Value.Month & "-" & dtpfrom.Value.Day
            Dim varDTPto As String = dtpto.Value.Year & "-" & dtpto.Value.Month & "-" & dtpto.Value.Day

            Try
                varWhere = "Where "

                If (chkfrom.Checked) Then
                    If (chkto.Checked) Then
                        varWhere += String.Format("(ea.employeeactivity_datetime >= '{0}' and ea.employeeactivity_datetime <= '{1}')", varDTPfrom, varDTPto)
                    Else
                        varWhere += String.Format("(ea.employeeactivity_datetime = '{0}')", varDTPfrom)
                    End If
                End If

                If (chkarea.Checked) Then
                    If varWhere = "Where " Then
                        varWhere += String.Format("(aa.areaaffected_id = '{0}')", cboarea.SelectedValue)
                    Else
                        varWhere += String.Format(" and (aa.areaaffected_id = '{0}')", cboarea.SelectedValue)
                    End If
                End If

                If (chkactivity.Checked) Then
                    If varWhere = "Where " Then
                        varWhere += String.Format("(ea.employeeactivity_template = '{0}')", cboactivity.SelectedValue)
                    Else
                        varWhere += String.Format(" and (ea.employeeactivity_template = '{0}')", cboactivity.SelectedValue)
                    End If
                End If

                If (chkby.Checked) Then
                    If varWhere = "Where " Then
                        varWhere += String.Format("(ea.employeeactivity_employee = '{0}')", cboby.SelectedValue)
                    Else
                        varWhere += String.Format(" and (ea.employeeactivity_employee = '{0}')", cboby.SelectedValue)
                    End If
                End If

                If txtdescription.XOSqlText.Trim <> String.Empty Then

                    If varWhere <> "Where " Then
                        varWhere += String.Format(" and ")
                    End If

                    'multiple keywords execution
                    If Not (txtdescription.XOSqlText.Trim.Contains("||")) Then
                        varWhere += String.Format("(ea.employeeactivity_description like '%{0}%') ", txtdescription.XOSqlText)
                    Else
                        Dim varContainText As String() = txtdescription.XOSqlText.Split("||")
                        Dim varRepeater As Integer = 0

                        varWhere += String.Format("(")

                        For Each eachText As String In varContainText
                            If eachText <> "" Then

                                eachText.Trim()

                                If varRepeater = 0 Then
                                    varWhere.Append(CChar($"ea.employeeactivity_description like '%{eachText}%'"))
                                Else
                                    varWhere.Append(CChar($" and ea.employeeactivity_description like '%{eachText}%'"))
                                End If
                            End If

                            varRepeater += 1
                        Next

                        varWhere += String.Format(")")
                    End If
                End If

                If varWhere = "Where " Then
                    varWhere = String.Empty
                End If

                datasetname.Clear()

                Dim varTimeFormat(2) As String

                If dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MSSQL Then
                    'same day with different time
                    varTimeFormat(1) = String.Format("(cast(ea.employeeactivity_time as varchar(8)) + ' - ' + " &
                                           "cast(ea.employeeactivity_time_end as varchar(8))) as [employeeactivity_time]")

                    'same day with time range format & different day format
                    varTimeFormat(2) = String.Format("(case when ((ea.employeeactivity_datetime_end = ea.employeeactivity_datetime) and " &
                                           "(ea.employeeactivity_time_end = ea.employeeactivity_time)) then " &
                                           "(cast(ea.employeeactivity_datetime as varchar(10))) + char(13) + char(10) " &
                                           "+ cast(ea.employeeactivity_time as varchar(8)) when " &
                                           "((ea.employeeactivity_datetime_end = ea.employeeactivity_datetime) and " &
                                           "(ea.employeeactivity_time_end > ea.employeeactivity_time)) then " &
                                           "(cast(ea.employeeactivity_datetime as varchar(10))) + char(13) + char(10) + " &
                                           "(cast(ea.employeeactivity_time as varchar(8)) + ' - ' + cast(ea.employeeactivity_time_end as varchar(8))) " &
                                           "when (ea.employeeactivity_datetime_end > ea.employeeactivity_datetime) then " &
                                           "(cast(ea.employeeactivity_datetime as varchar(10))) + ' ' + " &
                                           "(cast(ea.employeeactivity_time as varchar(8))) + char(13) + char(10) + ' to ' + char(13) + char(10) + " &
                                           "(cast(ea.employeeactivity_datetime_end as varchar(10))) + ' ' + " &
                                           "cast(ea.employeeactivity_time_end as varchar(8)) end) as [employeeactivity_time]")

                    Dim varDescription As String = "case when (ea.employeeactivity_feedback is null) or " &
                "(convert(varchar(max),ea.employeeactivity_feedback) = '') then employeeactivity_description else " &
                "convert(varchar(max),employeeactivity_description) + char(13) + char(10) + char(13) + char(10) + '--- Feedback Note : ---' " &
                "+ char(13) + char(10) + convert(varchar(max),ea.employeeactivity_feedback) end as [employeeactivity_description]"

                    varDatabaseRequestMssql2008(0).Query = String.Format("select aa.areaaffected_name, {1}, {2}, case when (ea.employeeactivity_lastupdate is not null) " &
                                                    "and (ea.employeeactivity_employee <> ea.employeeactivity_lastupdate) then " &
                                                    "(convert(varchar(max),e.employee_nickname) + ' / ' + " &
                                                    "convert(varchar(max),(select em.employee_nickname from dbo.man_employee em " &
                                                    "where em.employee_id = ea.employeeactivity_lastupdate))) else " &
                                                    "e.employee_nickname end as [employee_nickname], aa.areaaffected_order " &
                                                    "from dbo.doc_employeeactivity ea " &
                                                    "inner join dbo.doc_areaaffected aa on ea.employeeactivity_areaaffected = aa.areaaffected_id " &
                                                    "inner join dbo.man_employee e on ea.employeeactivity_employee = e.employee_id {0} " &
                                                    "order by aa.areaaffected_order", varWhere, varTimeFormat(2), varDescription)

                    datasetname = varDatabaseEngineMssql2008.FillDataset(dataproperties.ConnectionDatabaseName, varDatabaseRequestMssql2008(0).Query, datasetname, "employeeactivity")
                ElseIf dataproperties.ConnectionDatabaseEngineE = LibApp.Ingrid.Global.DatabaseEngine.MYSQL Then
                    'same day with different time
                    varTimeFormat(1) = $"(cast(ea.employeeactivity_time as varchar(8)) + ' - ' + " &
                                   $"cast(ea.employeeactivity_time_end as varchar(8))) as `employeeactivity_time`"

                    'same day with time range format & different day format
                    varTimeFormat(2) = $"(case when ((ea.employeeactivity_datetime_end = ea.employeeactivity_datetime) and " &
                                   $"(ea.employeeactivity_time_end = ea.employeeactivity_time)) then " &
                                   $"(cast(ea.employeeactivity_datetime as varchar(10))) + char(13) + char(10) " &
                                   $"+ cast(ea.employeeactivity_time as varchar(8)) when " &
                                   $"((ea.employeeactivity_datetime_end = ea.employeeactivity_datetime) and " &
                                   $"(ea.employeeactivity_time_end > ea.employeeactivity_time)) then " &
                                   $"(cast(ea.employeeactivity_datetime as varchar(10))) + char(13) + char(10) + " &
                                   $"(cast(ea.employeeactivity_time as varchar(8)) + ' - ' + cast(ea.employeeactivity_time_end as varchar(8))) " &
                                   $"when (ea.employeeactivity_datetime_end > ea.employeeactivity_datetime) then " &
                                   $"(cast(ea.employeeactivity_datetime as varchar(10))) + ' ' + " &
                                   $"(cast(ea.employeeactivity_time as varchar(8))) + char(13) + char(10) + ' to ' + char(13) + char(10) + " &
                                   $"(cast(ea.employeeactivity_datetime_end as varchar(10))) + ' ' + " &
                                   $"cast(ea.employeeactivity_time_end as varchar(8)) end) as `employeeactivity_time`"

                    Dim varDescription As String = "case when (ea.employeeactivity_feedback is null) or " &
                "(convert(varchar(max),ea.employeeactivity_feedback) = '') then employeeactivity_description else " &
                "convert(varchar(max),employeeactivity_description) + char(13) + char(10) + char(13) + char(10) + '--- Feedback Note : ---' " &
                "+ char(13) + char(10) + convert(varchar(max),ea.employeeactivity_feedback) end as [employeeactivity_description]"

                    varDatabaseRequestMysql(0).Query = $"select aa.areaaffected_name, {varTimeFormat(2)}, {varDescription}, case when (ea.employeeactivity_lastupdate is not null) " &
                                                   $"and (ea.employeeactivity_employee <> ea.employeeactivity_lastupdate) then " &
                                                   $"(convert(varchar(max),e.employee_nickname) + ' / ' + " &
                                                   $"convert(varchar(max),(select em.employee_nickname from dbo.man_employee em " &
                                                   $"where em.employee_id = ea.employeeactivity_lastupdate))) else " &
                                                   $"e.employee_nickname end as [employee_nickname], aa.areaaffected_order " &
                                                   $"from doc_employeeactivity ea " &
                                                   $"inner join doc_areaaffected aa on ea.employeeactivity_areaaffected = aa.areaaffected_id " &
                                                   $"inner join man_employee e on ea.employeeactivity_employee = e.employee_id {varWhere} " &
                                                   $"order by aa.areaaffected_order"

                    datasetname = varDatabaseEngineMysql.FillDataSet(dataproperties, dataproperties.ConnectionDatabaseName, varDatabaseRequestMysql(0).Query, datasetname, "employeeactivity")
                End If
            Catch ex As Exception
                datasetname = Nothing
            End Try
        End Sub
    End Class
End Namespace
