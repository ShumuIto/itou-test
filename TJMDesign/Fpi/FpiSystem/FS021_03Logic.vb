Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS021_03Logic
    ''' <summary>
    ''' FS021_03更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs">登録画面入力値</param>
    ''' <param name="oyaInfoExistsflg">親情報レコード有無</param>
    ''' <param name="koInfoExistsflg">子情報レコード有無</param>
    Public Sub UpdateFS021_03(ByVal connection As SqlConnection, ByVal inputs As FS021_03Inputs, ByVal oyaInfoExistsflg As Boolean, ByVal koInfoExistsflg As Boolean)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        ''Dim koInputst As Integer
        ''koInputst = GetKoInputst(connection, inputs.ko_order_no)

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql

        Dim sqlQuery1 As Text.StringBuilder
        Dim sqlQuery2 As Text.StringBuilder
        Dim sqlQuery3 As Text.StringBuilder
        Dim sqlQuery4 As Text.StringBuilder

        'データコマンド
        Dim command As New SqlCommand
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing
        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction
            'データコマンドを作成する
            command.Connection = connection
            command.Transaction = tran
            command.CommandTimeout = 300

            '親加工情報更新 oyaInfoExistsflg is true
            sqlQuery1 = Sc.CreateFS021_03UpdateOyaworktopNonQuery()
            ''sqlQuery1 = Sc.CreateFS021_03InsertOyaworktopNonQuery()
            sqlQuery1.Replace("@REPLACE01", "'" & inputs.oya_order_no & "'")      '親オーダー番号
            sqlQuery1.Replace("@REPLACE02", "'" & inputs.sink_1 & "'")
            sqlQuery1.Replace("@REPLACE03", inputs.sink_1_lw)
            sqlQuery1.Replace("@REPLACE04", inputs.sink_1_rw)
            sqlQuery1.Replace("@REPLACE05", inputs.sink_1_fd)
            sqlQuery1.Replace("@REPLACE06", "'" & inputs.sink_2 & "'")
            sqlQuery1.Replace("@REPLACE07", inputs.sink_2_lw)
            sqlQuery1.Replace("@REPLACE08", inputs.sink_2_rw)
            sqlQuery1.Replace("@REPLACE09", inputs.sink_2_fd)
            sqlQuery1.Replace("@REPLACE10", inputs.cooktop)
            sqlQuery1.Replace("@REPLACE11", inputs.j_osu)
            sqlQuery1.Replace("@REPLACE12", inputs.j_mesu)
            sqlQuery1.Replace("@REPLACE13", inputs.bj_osu)
            sqlQuery1.Replace("@REPLACE14", inputs.bj_mesu)
            sqlQuery1.Replace("@REPLACE15", inputs.sj)
            sqlQuery1.Replace("@REPLACE16", inputs.tome)
            sqlQuery1.Replace("@REPLACE17", inputs.kirikaki)
            sqlQuery1.Replace("@REPLACE18", inputs.hoka_ana)
            sqlQuery1.Replace("@REPLACE19", inputs.daen)
            sqlQuery1.Replace("@REPLACE20", inputs.tebari)
            sqlQuery1.Replace("@REPLACE21", inputs.cut_zokusei)
            sqlQuery1.Replace("@REPLACE22", "'" & inputs.update_time & "'")
            sqlQuery1.Replace("@REPLACE23", "'" & inputs.update_user_id & "'")

            '--更新SQLを実行---
            command.CommandText = sqlQuery1.ToString
            command.ExecuteNonQuery()

            '--子加工情報更新 koInfoExistsflg is true
            sqlQuery2 = Sc.CreateFS021_03UpdateKoworktopNonQuery()
            ''sqlQuery2 = Sc.CreateFS021_03InsertKoworktopNonQuery()
            sqlQuery2.Replace("@REPLACE01", "'" & inputs.ko_order_no & "'")      '子オーダー番号
            sqlQuery2.Replace("@REPLACE02", "'" & inputs.kizai_syu & "'")
            sqlQuery2.Replace("@REPLACE03", inputs.main_l) 'decimal
            sqlQuery2.Replace("@REPLACE04", inputs.main_d)
            sqlQuery2.Replace("@REPLACE05", inputs.main_t)
            sqlQuery2.Replace("@REPLACE06", "'" & inputs.omote_color & "'")
            sqlQuery2.Replace("@REPLACE07", "'" & inputs.ura_color & "'")
            sqlQuery2.Replace("@REPLACE08", inputs.front_backer)
            sqlQuery2.Replace("@REPLACE09", inputs.back_backer)
            sqlQuery2.Replace("@REPLACE10", inputs.left_backer)
            sqlQuery2.Replace("@REPLACE11", inputs.right_backer)
            sqlQuery2.Replace("@REPLACE12", "'" & inputs.front_color & "'")
            sqlQuery2.Replace("@REPLACE13", "'" & inputs.back_color & "'")
            sqlQuery2.Replace("@REPLACE14", "'" & inputs.left_color & "'")
            sqlQuery2.Replace("@REPLACE15", "'" & inputs.right_color & "'")
            sqlQuery2.Replace("@REPLACE16", inputs.mokume)
            sqlQuery2.Replace("@REPLACE17", inputs.calc_h)
            sqlQuery2.Replace("@REPLACE18", inputs.calc_w)
            sqlQuery2.Replace("@REPLACE19", "'" & inputs.update_time & "'")
            sqlQuery2.Replace("@REPLACE20", "'" & inputs.update_user_id & "'")
            '-- ABS属性
            sqlQuery2.Replace("@REPLACE21", "'" & inputs.abs_zokusei & "'")
            sqlQuery2.Replace("@REPLACE22", "'" & inputs.abs_front_color & "'")
            sqlQuery2.Replace("@REPLACE23", "'" & inputs.abs_back_color & "'")
            sqlQuery2.Replace("@REPLACE24", "'" & inputs.abs_left_color & "'")
            sqlQuery2.Replace("@REPLACE25", "'" & inputs.abs_right_color & "'")
            '--更新SQLを実行---
            command.CommandText = sqlQuery2.ToString
            command.ExecuteNonQuery()

            :If inputs.oya_order_status <= 15 Then
                '--t_seizo_order 更新
                sqlQuery3 = Sc.CreateFS021_03UpdateSeizoorderOyaNonQuery()
                sqlQuery3.Replace("@REPLACE1", "'" & inputs.update_time & "'")
                sqlQuery3.Replace("@REPLACE2", "'" & inputs.update_user_id & "'")
                sqlQuery3.Replace("@REPLACE3", "'" & inputs.oya_order_no & "'")   '親オーダー番号
                sqlQuery3.Replace("@REPLACE4", "order_status = '15'")      'オーダー状況
                sqlQuery3.Replace("@REPLACE5", ",cad_drawing_no = " & "'" & inputs.swzumenno & "'")      'SW図面番号(親)
                '--更新SQLを実行---
                command.CommandText = sqlQuery3.ToString
                command.ExecuteNonQuery()
            Else
                '--t_seizo_order 更新
                sqlQuery3 = Sc.CreateFS021_03UpdateSeizoorderOyaNonQuery()
                sqlQuery3.Replace("@REPLACE1", "'" & inputs.update_time & "'")
                sqlQuery3.Replace("@REPLACE2", "'" & inputs.update_user_id & "'")
                sqlQuery3.Replace("@REPLACE3", "'" & inputs.oya_order_no & "'")   '親オーダー番号
                sqlQuery3.Replace("@REPLACE4", "")      'オーダー状況
                sqlQuery3.Replace("@REPLACE5", "cad_drawing_no = " & "'" & inputs.swzumenno & "'")      'SW図面番号(親)

                '--更新SQLを実行---
                command.CommandText = sqlQuery3.ToString
                command.ExecuteNonQuery()
            End If

            If inputs.ko_order_status <= 15 Then
                '--t_seizo_order 更新
                sqlQuery4 = Sc.CreateFS021_03UpdateSeizoorderNonQuery()
                sqlQuery4.Replace("@REPLACE1", "'" & inputs.update_time & "'")
                sqlQuery4.Replace("@REPLACE2", "'" & inputs.update_user_id & "'")
                sqlQuery4.Replace("@REPLACE3", "'" & inputs.ko_order_no & "'")      '子オーダー番号
                sqlQuery4.Replace("@REPLACE4", "order_status = '15'")      'オーダー状況
                sqlQuery4.Replace("@REPLACE5", ",cad_drawing_no = " & "'" & inputs.ko_swzumenno & "'")      'SW図面番号(子)
                '--更新SQLを実行---
                command.CommandText = sqlQuery4.ToString
                command.ExecuteNonQuery()
            Else
                '--t_seizo_order 更新
                sqlQuery4 = Sc.CreateFS021_03UpdateSeizoorderNonQuery()
                sqlQuery4.Replace("@REPLACE1", "'" & inputs.update_time & "'")
                sqlQuery4.Replace("@REPLACE2", "'" & inputs.update_user_id & "'")
                sqlQuery4.Replace("@REPLACE3", "'" & inputs.ko_order_no & "'")      '子オーダー番号
                sqlQuery4.Replace("@REPLACE4", "")      'オーダー状況
                sqlQuery4.Replace("@REPLACE5", "cad_drawing_no = " & "'" & inputs.ko_swzumenno & "'")      'SW図面番号(子)
                '--更新SQLを実行---
                command.CommandText = sqlQuery4.ToString
                command.ExecuteNonQuery()
            End If

            'コミットする
            tran.Commit()

        Catch ex As Exception
            If Not tran.Equals(Nothing) Then
                'トランザクションをロールバックする。
                tran.Rollback()
            End If
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            tran.Dispose()
            command.Dispose()
            connection.Close()
        End Try

    End Sub

    ''' <summary>
    ''' オーダーステータスを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns>kizaisyu</returns>
    Public Function GetOrderStatus(ByVal connection As SqlConnection, ByVal orderNo As String) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'オーダーステータス
        Dim orderStatusStr As String = ""

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03OrderStatusQuery()

        sqlQuery.Replace("@REPLACE1", "'" & orderNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet()
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try
        If dataset.Tables(0).Rows.Count > 0 Then
            orderStatusStr = dataset.Tables(0).Rows(0).Field(Of String)("order_status")
        End If

        '正常終了した場合は、orderStatusStrを返す
        Return orderStatusStr

    End Function



    ''' <summary>
    ''' 基材種の文字列を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="itemNo">子品目コード</param>
    ''' <returns>kizaisyu</returns>
    Public Function GetKizaisyu(ByVal connection As SqlConnection, ByVal itemNo As String) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '基材種
        Dim kizaisyuStr As String = ""

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03KizaisyuQuery()

        sqlQuery.Replace("@REPLACE1", "'" & itemNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet()
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try
        If dataset.Tables(0).Rows.Count > 0 Then
            kizaisyuStr = dataset.Tables(0).Rows(0).Field(Of String)("kizai_syu")
        End If

        '正常終了した場合は、kizaisyuStrを返す
        Return kizaisyuStr

    End Function

    ''' <summary>
    ''' m_itemの情報を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="itemNo">子品目コード</param>
    ''' <returns>kizaisyu</returns>
    Public Function GetMiteminfoDt(ByVal connection As SqlConnection, ByVal itemNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '基材種
        Dim kizaisyuStr As String = ""

        'SQL本文を取得する
        Dim Sc As FS021_02Sql = New FS021_02Sql
        Dim sqlQuery = Sc.CreateFS021_02IteminfoQuery()

        sqlQuery.Replace("@REPLACE1", "'" & itemNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim wDataset As DataSet = New DataSet()
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(wDataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、データセットを返す
        Return wDataset

    End Function

    ''' <summary>
    ''' カット属性の文字列を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="itemNo">親品目コード</param>
    ''' <returns>cutzokusei</returns>
    Public Function GetCutzokusei(ByVal connection As SqlConnection, ByVal itemNo As String) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'カット属性
        Dim cutzokuseiStr As String = ""

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03CutzokuseiQuery()

        sqlQuery.Replace("@REPLACE1", "'" & itemNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet()
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try
        If dataset.Tables(0).Rows.Count > 0 Then
            cutzokuseiStr = dataset.Tables(0).Rows(0).Field(Of Byte)("cut_zokusei")
        End If

        '正常終了した場合は、cutzokuseiStrを返す
        Return cutzokuseiStr

    End Function

    ''' <summary>
    ''' シンクマスタのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>sinkDataset</returns>
    Public Function GetSinkmstdt(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03SinkmstQuery()
        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS021_03SinkDt")
            sDataAdapter.Fill(ds, "FS021_03Sink2Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return ds

    End Function

    ''' <summary>
    ''' 仕上げカラーマスタのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>shiageColorDataset</returns>
    Public Function GetShiagecolorDt(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03ShiageColorQuery()
        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS021_03ShiageColorDt")
            sDataAdapter.Fill(ds, "FS021_03ShiageColor2Dt")
            sDataAdapter.Fill(ds, "FS021_03ShiageColor3Dt")
            sDataAdapter.Fill(ds, "FS021_03ShiageColor4Dt")
            sDataAdapter.Fill(ds, "FS021_03ShiageColor5Dt")
            sDataAdapter.Fill(ds, "FS021_03ShiageColor6Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return ds

    End Function

    ''' <summary>
    ''' 基材種マスタのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>kizaisyuColorDataset</returns>
    Public Function GetKizaisyumDt(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03KizaisyumQuery()
        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS021_03KizaisyumDt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return ds

    End Function

    ''' <summary>
    ''' ABS属性マスタのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>FS021_02ABSZokuseiDt</returns>
    Public Function GetABSZokuseiDt(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03ABSZokuseiQuery()
        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS021_03ABSZokuseiDt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return ds

    End Function

    ''' <summary>
    ''' ABS属性マスタ情報のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>FS021_02ABSZokuseiDt</returns>
    Public Function GetABSZokuseiGetDt(ByVal connection As SqlConnection, ByVal ds As DataSet, ByVal value As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03ABSZokuseiGetQuery()

        sqlQuery.Replace("@REPLACE1", "'" & value & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS021_03ABSZokuseiGetDt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return ds

    End Function

    ''' <summary>
    ''' 親ワークトップ加工情報のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <param name="orderNo">親オーダー番号</param>
    ''' <returns>oyaDataset</returns>
    Public Function GetOyaworktopDt(ByVal connection As SqlConnection, ByVal ds As DataSet, ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03OyaWorktopQuery()

        sqlQuery.Replace("@REPLACE1", "'" & orderNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS021_03OyaworktopDt")

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return ds

    End Function

    ''' <summary>
    ''' 子ワークトップ加工情報のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <param name="orderNo">子オーダー番号</param>
    ''' <returns>koDataset</returns>
    Public Function GetKoworktopDt(ByVal connection As SqlConnection, ByVal ds As DataSet, ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03KoaWorktopQuery()

        sqlQuery.Replace("@REPLACE1", "'" & orderNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS021_03KoworktopDt")

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return ds

    End Function

    ''' <summary>
    ''' 縁の厚さを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="kizaiSyu">基材種</param>
    ''' <param name="shiageAno">仕上げカラーNo(前/左)</param>
    ''' <param name="shiageBno">仕上げカラーNo(後/右)</param>
    ''' <param name="shiageAno">バッカー値(フロント/レフト)</param>
    ''' <param name="shiageBno">バッカー値(バック/ライト)</param>
    ''' <returns>wFuchiatsu</returns>
    Public Function GetFuchiatsu(ByVal connection As SqlConnection, ByVal kizaiSyu As String, ByVal shiageAno As String, ByVal shiageBno As String, ByVal backAno As String, ByVal backBno As String, ByVal absA As String, ByVal absB As String) As Decimal
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '縁の厚さ
        Dim wFuchiatsu As Decimal = 0.0

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03FuchiatsuQuery()

        sqlQuery.Replace("@REPLACE1", "'" & kizaiSyu & "'")
        sqlQuery.Replace("@REPLACE2", "'" & shiageAno & "'")
        sqlQuery.Replace("@REPLACE3", "'" & backAno & "'")
        sqlQuery.Replace("@REPLACE4", "'" & shiageBno & "'")
        sqlQuery.Replace("@REPLACE5", "'" & backBno & "'")
        sqlQuery.Replace("@REPLACE6", "'" & absA & "'")
        sqlQuery.Replace("@REPLACE7", "'" & absB & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet()
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try
        If dataset.Tables(0).Rows.Count > 0 Then
            wFuchiatsu = dataset.Tables(0).Rows(0).Field(Of Decimal)("sumSashihiki")
        End If

        '正常終了した場合は、wFuchiatsuを返す
        Return wFuchiatsu

    End Function

    ''' <summary>
    ''' 縁の厚さABSの存在を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="kizaiSyu">基材種</param>
    ''' <param name="shiageAno">仕上げカラー</param>
    ''' <param name="backAno">バッカー値</param>
    ''' <returns>wFuchiatsu</returns>
    Public Function CheckFuchiatsuAbs(ByVal connection As SqlConnection, ByVal kizaiSyu As String, ByVal shiageAno As String, ByVal backAno As String, ByVal absA As String) As Boolean
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '縁の厚さ
        Dim absFuchiatsuExist As Boolean = True

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim sqlQuery = Sc.CreateFS021_03FuchiatsuAbsCheckQuery()

        sqlQuery.Replace("@REPLACE1", "'" & kizaiSyu & "'")
        sqlQuery.Replace("@REPLACE2", "'" & shiageAno & "'")
        sqlQuery.Replace("@REPLACE3", "'" & backAno & "'")
        sqlQuery.Replace("@REPLACE4", "'" & absA & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet()
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try
        If dataset.Tables(0).Rows.Count > 0 Then
            absFuchiatsuExist = False
        End If

        '正常終了した場合は、absFuchiatsuExistを返す
        Return absFuchiatsuExist

    End Function

    ''' <summary>
    ''' CSV出力用のDataSet実装（シンクCSV）
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="orderStatus">オーダーステータス</param>
    ''' <returns></returns>
    Public Function CreateSINK_CSVDataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String,
                                  ByVal orderStatus As String
                                  ) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim query = Sc.CreateFS021CSVQuery()


        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE1", orderNo))
            .Add(New SqlParameter("@REPLACE2", orderStatus))
        End With


        'データセットを定義
        Dim rpDataset As DataSet = New DataSet("FS021Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FS021_03CsvDt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset
    End Function

    ''' <summary>
    ''' CSV出力用のDataSet実装（縁張CSV）
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateHOMAG_CSVDataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderNo As String
                                  ) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_03Sql = New FS021_03Sql
        Dim query = Sc.CreateFS021HomagCSVQuery()


        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", orderNo))
        End With


        'データセットを定義
        Dim rpDataset As DataSet = New DataSet("FS021Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FS021_03HomagCsvDt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset
    End Function


End Class

''' <summary>
''' 入力フォーム用クラス
''' </summary>
Public Class FS021_03Inputs
    ''' <summary>
    ''' オーダー番号(親)
    ''' </summary>
    Public Property oya_order_no As String
    ''' <summary>
    ''' カット属性
    ''' </summary>
    Public Property cut_zokusei As String
    ''' <summary>
    ''' シンク1
    ''' </summary>
    Public Property sink_1 As String
    ''' <summary>
    ''' シンク1位置LW
    ''' </summary>
    Public Property sink_1_lw As String
    ''' <summary>
    ''' シンク1位置RW
    ''' </summary>
    Public Property sink_1_rw As String
    ''' <summary>
    ''' シンク1位置FD
    ''' </summary>
    Public Property sink_1_fd As String
    ''' <summary>
    ''' シンク2
    ''' </summary>
    Public Property sink_2 As String
    ''' <summary>
    ''' シンク2位置LW
    ''' </summary>
    Public Property sink_2_lw As String
    ''' <summary>
    ''' シンク2位置RW
    ''' </summary>
    Public Property sink_2_rw As String
    ''' <summary>
    ''' シンク2位置FD
    ''' </summary>
    Public Property sink_2_fd As String
    ''' <summary>
    ''' クックトップ
    ''' </summary>
    Public Property cooktop As String
    ''' <summary>
    ''' Jオス
    ''' </summary>
    Public Property j_osu As String
    ''' <summary>
    ''' Jメス
    ''' </summary>
    Public Property j_mesu As String
    ''' <summary>
    ''' BJオス
    ''' </summary>
    Public Property bj_osu As String
    ''' <summary>
    ''' BJメス
    ''' </summary>
    Public Property bj_mesu As String
    ''' <summary>
    ''' SJ
    ''' </summary>
    Public Property sj As String
    ''' <summary>
    ''' トメ
    ''' </summary>
    Public Property tome As String
    ''' <summary>
    ''' 切欠
    ''' </summary>
    Public Property kirikaki As String
    ''' <summary>
    ''' 他穴
    ''' </summary>
    Public Property hoka_ana As String
    ''' <summary>
    ''' 楕円
    ''' </summary>
    Public Property daen As String
    ''' <summary>
    ''' 手貼り
    ''' </summary>
    Public Property tebari As String
    ''' <summary>
    ''' SW図面番号(親)
    ''' </summary>
    Public Property swzumenno As String
    ''' <summary>
    ''' SW図面番号(子)
    ''' </summary>
    Public Property ko_swzumenno As String
    ''' <summary>
    ''' オーダー番号(子)
    ''' </summary>
    Public Property ko_order_no As String
    ''' <summary>
    ''' 基材種
    ''' </summary>
    Public Property kizai_syu As String
    ''' <summary>
    ''' メインL
    ''' </summary>
    Public Property main_l As String
    ''' <summary>
    ''' メインD
    ''' </summary>
    Public Property main_d As String
    ''' <summary>
    ''' メインT
    ''' </summary>
    Public Property main_t As String
    ''' <summary>
    ''' オモテ面
    ''' </summary>
    Public Property omote_color As String
    ''' <summary>
    ''' ウラ面
    ''' </summary>
    Public Property ura_color As String
    ''' <summary>
    ''' フロントバッカー
    ''' </summary>
    Public Property front_backer As String
    ''' <summary>
    ''' バックバッカー
    ''' </summary>
    Public Property back_backer As String
    ''' <summary>
    ''' レフトバッカー
    ''' </summary>
    Public Property left_backer As String
    ''' <summary>
    ''' ライトバッカー
    ''' </summary>
    Public Property right_backer As String
    ''' <summary>
    ''' 前仕上
    ''' </summary>
    Public Property front_color As String
    ''' <summary>
    ''' 後仕上
    ''' </summary>
    Public Property back_color As String
    ''' <summary>
    ''' 左仕上
    ''' </summary>
    Public Property left_color As String
    ''' <summary>
    ''' 右仕上
    ''' </summary>
    Public Property right_color As String
    ''' <summary>
    ''' モクメ
    ''' </summary>
    Public Property mokume As String
    ''' <summary>
    ''' 高さカット寸法
    ''' </summary>
    Public Property calc_h As String
    ''' <summary>
    ''' 幅カット寸法
    ''' </summary>
    Public Property calc_w As String
    ''' <summary>
    ''' 更新ユーザID
    ''' </summary>
    Public Property update_user_id As String
    ''' <summary>
    ''' 更新日時
    ''' </summary>
    Public Property update_time As String
    ''' <summary>
    ''' 親オーダーステータス
    ''' </summary>
    Public Property oya_order_status As String
    ''' <summary>
    ''' 子オーダーステータス
    ''' </summary>
    Public Property ko_order_status As String

    ''' <summary>
    ''' ABS属性
    ''' </summary>
    Public Property abs_zokusei As String

    ''' <summary>
    ''' ABS属性_前
    ''' </summary>
    Public Property abs_front_color As String

    ''' <summary>
    ''' ABS属性_後
    ''' </summary>
    Public Property abs_back_color As String

    ''' <summary>
    ''' ABS属性_左
    ''' </summary>
    Public Property abs_left_color As String

    ''' <summary>
    ''' ABS属性_右
    ''' </summary>
    Public Property abs_right_color As String



End Class