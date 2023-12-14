Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS031_03Logic

#Region "クラス内ローカル関数"
    'トランザクション
    Dim tran As SqlTransaction = Nothing
    'トランザクションタイムアウト値
    Private Const C_TRAN_TIMEOUT As Integer = 300 '単位=秒。0はタイムアウトしない
#End Region

    ''' <summary>
    ''' CSV出力状況の取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Function FS031_03GetShutsuryokuJokyo(ByVal connection As SqlConnection, ByVal inputs As FS031_03Inputs) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim sqlQuery = Sc.CreateFS031_03ShutsuryokuKakuninQuery()

        'Where句の編集
        sqlQuery.Replace("@REPLACE01", inputs.cut_date)
        sqlQuery.Replace("@REPLACE02", inputs.cut_cycle)

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        Dim ds As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Dim jokyo As String = String.Empty
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds)
            '結果(件数)を取得
            If Not IsDBNull(ds.Tables(0)) AndAlso 0 < ds.Tables(0).Rows.Count Then
                Select Case CType(ds.Tables(0).Rows(0).Item("csv_output_flag"), String)
                    Case "0"
                        jokyo = "未出力"
                    Case "1"
                        jokyo = "出力済み"
                    Case Else
                        jokyo = "未定義の出力状況"
                End Select
            End If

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

        Return jokyo

    End Function

    ''' <summary>
    ''' 選択済み表示エリアのデータセット取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="FS031_03Ds"></param>
    ''' <param name="inputs"></param>
    Public Sub CreateFS031_03IchiranDataset(ByVal connection As SqlConnection, ByRef FS031_03Ds As DataSet, ByVal inputs As FS031_03Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim sqlQuery = Sc.CreateFS031_03IchiranQuery()

        'Where句の編集
        sqlQuery.Replace("@REPLACE01", inputs.cut_date)
        sqlQuery.Replace("@REPLACE02", inputs.cut_cycle)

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
            sDataAdapter.Fill(FS031_03Ds, "FS031_03Dt")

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

    End Sub

    ''' <summary>
    ''' 原板JIT対象工程のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>
    Public Function CreateFS031_03TaishoKouteiDataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim query = Sc.CreateFS031_03TaishoKouteiQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As New DataSet()

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS031_03KouteiDt")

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
    ''' t_genban_irai_csvのクリア
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="cutDate"></param>
    ''' <param name="cutCycle"></param>
    Public Sub DelGenbanIraiCsv(ByVal connection As SqlConnection, ByVal cutDate As String, ByVal cutCycle As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim query = Sc.CreateFS031_03DelGenbanIraiCsvQuery()
        query.Replace("@REPLACE01", cutDate.Replace("/", ""))              'カット日
        query.Replace("@REPLACE02", IIf(cutCycle.Equals("0"), "AM", "PM")) 'カット日サイクル

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_genban_irai_csvのDELETE
            command.ExecuteNonQuery()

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

        End Try

    End Sub

    ''' <summary>
    ''' 工程毎出力依頼のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="cutDate"></param>
    ''' <param name="cutCycle"></param>
    ''' <param name="kouteiId"></param>
    ''' <returns></returns>
    Public Function CreateFS031_03ShutsuryokuIraiDataset(ByVal connection As SqlConnection, ByVal cutDate As String, ByVal cutCycle As String, ByVal kouteiId As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim query = Sc.CreateFS031_03ShutsuryokuIraiQuery()
        query.Replace("@REPLACE01", cutDate)
        query.Replace("@REPLACE02", cutCycle)
        query.Replace("@REPLACE03", kouteiId)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As New DataSet()

        Try
            ''コネクションを開く
            'connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            command.Transaction = tran
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS031_03ShutsuryokuIraiDt")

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
            'connection.Close()

        End Try

        Return ds

    End Function

    ''' <summary>
    ''' 原板依頼CSVの登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <param name="userId"></param>
    Public Sub InsertGenbanIraiCsv(ByVal connection As SqlConnection, ByVal inputs As FS031_03TorokuData, ByVal userId As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim query = Sc.CreateFS031_03InsGenbanIraiCsvQuery()
        query.Replace("@REPLACE01", inputs.irai_id)                '依頼ID
        query.Replace("@REPLACE02", inputs.kinkyu_shukko_flag)     '緊急出庫フラグ
        query.Replace("@REPLACE03", inputs.kinkyu_shukko_yusenjun) '緊急出庫優先順
        query.Replace("@REPLACE04", inputs.yusenjun)               '優先順
        query.Replace("@REPLACE05", inputs.koutei_id)              '工程ID
        query.Replace("@REPLACE06", inputs.koutei_name)            '工程名
        query.Replace("@REPLACE07", inputs.item_no)                '品目コード
        query.Replace("@REPLACE08", inputs.item_name)              '品目名
        query.Replace("@REPLACE09", inputs.qty)                    '数量
        query.Replace("@REPLACE10", inputs.cut_date)               'カット日
        query.Replace("@REPLACE11", inputs.cut_cycle)              'カットサイクル
        query.Replace("@REPLACE12", inputs.nounyu_date)            '納入日
        query.Replace("@REPLACE13", inputs.nounyu_cycle)           '納入サイクル
        query.Replace("@REPLACE14", inputs.book_no)                'ブックNo
        query.Replace("@REPLACE15", inputs.gokei_book_qty)         'ブック数
        query.Replace("@REPLACE16", inputs.tsumikomi_jun)          '積み込み順
        query.Replace("@REPLACE17", inputs.cut_jun)                'カット順
        query.Replace("@REPLACE18", DateTime.Now.ToString)         '登録日時
        query.Replace("@REPLACE19", userId)                        '登録端末
        '田村追加
        query.Replace("@REPLACE20", inputs.syouzai_yusenjun)                        '商材優先順
        query.Replace("@REPLACE21", inputs.item_T)                        '原板厚さ

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_genban_irai_csvのINSERT
            command.ExecuteNonQuery()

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

        End Try

    End Sub

    ''' <summary>
    ''' CSV出力データのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="cutDate"></param>
    ''' <param name="cutCycle"></param>
    ''' <returns></returns>
    Public Function CreateFS031_03CsvDataset(ByVal connection As SqlConnection, ByVal cutDate As String, ByVal cutCycle As String, ByVal kubun As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim query = Sc.CreateFS031_03CsvDataQuery()
        query.Replace("@REPLACE01", cutDate.Replace("/", ""))
        query.Replace("@REPLACE02", IIf(cutCycle.Equals("0"), "AM", "PM"))
        query.Replace("@REPLACE03", kubun)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As New DataSet()

        Try
            'データアダプターにデータコマンドを格納（SQL）
            command.Transaction = tran
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS031_03CsvDt")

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

        End Try

        Return ds

    End Function

    ''' <summary>
    ''' CSV出力区分データのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="cutDate"></param>
    ''' <param name="cutCycle"></param>
    ''' <returns></returns>
    Public Function CreateFS031_03CsvKubunDataset(ByVal connection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim query = Sc.CreateFS031_03CsvKubunDataQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As New DataSet()

        Try
            'データアダプターにデータコマンドを格納（SQL）
            command.Transaction = tran
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS031_03CsvKubunDt")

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

        End Try

        Return ds

    End Function

    ''' <summary>
    ''' 原板依頼ヘッダ(完了フラグ)の更新
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub UpdGenbanIraiHeader(ByVal connection As SqlConnection, ByVal cutDate As String, ByVal cutCycle As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_03Sql = New FS031_03Sql
        Dim query = Sc.CreateFS031_03UpdGenbanIraiHeaderQuery()
        query.Replace("@REPLACE01", cutDate)  'カット日
        query.Replace("@REPLACE02", cutCycle) 'カット日サイクル

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_genban_irai_meisaiのUPDATE
            command.ExecuteNonQuery()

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

        End Try

    End Sub

    '''' <summary>
    '''' 原板マスタエリアのデータセット取得
    '''' </summary>
    '''' <param name="connection"></param>
    '''' <param name="FS031_03Ds"></param>
    '''' <param name="inputs"></param>
    'Public Sub CreateFS031_03GenbanMasterDataset(ByVal connection As SqlConnection, ByRef FS031_03Ds As DataSet, ByVal inputs As FS031_03Inputs)
    '    '共通処理を使用する
    '    Dim Lc As LogicCommon = New LogicCommon

    '    'SQL本文を取得する
    '    Dim Sc As FS031_03Sql = New FS031_03Sql
    '    Dim sqlQuery = Sc.CreateFS031_03GenbanMasterQuery()

    '    'Where句の編集
    '    sqlQuery.Replace("@REPLACE01", inputs.koutei_id)
    '    sqlQuery.Replace("@REPLACE02", inputs.genban_master_cond)

    '    'データコマンドを作成
    '    Dim command As New SqlCommand(sqlQuery.ToString, connection)

    '    'SQLデータアダプターを定義
    '    Dim sDataAdapter As New SqlDataAdapter
    '    Try
    '        'コネクションを開く
    '        connection.Open()
    '        'データアダプターにデータコマンドを格納（SQL）
    '        sDataAdapter.SelectCommand = command
    '        'データ読込（データセットに格納する）
    '        sDataAdapter.Fill(FS031_03Ds, "FS031_032Dt")

    '    Catch ex As Exception
    '        'エラー時SQL出力
    '        LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
    '                           ex,
    '                           Me.[GetType]().Name)
    '        '呼び出し元にexceptionを返す
    '        Throw ex

    '    Finally
    '        'リソース解放
    '        command.Dispose()
    '        sDataAdapter.Dispose()
    '        connection.Close()

    '    End Try

    'End Sub

    '''' <summary>
    '''' 選択済み商材のデータセット取得
    '''' </summary>
    '''' <param name="connection"></param>
    '''' <param name="FS031_03Ds"></param>
    'Public Sub CreateFS031_03SentakuShozaiDataset(ByVal connection As SqlConnection, ByRef FS031_03Ds As DataSet, ByVal inputs As FS031_03Inputs)
    '    '共通処理を使用する
    '    Dim Lc As LogicCommon = New LogicCommon

    '    'SQL本文を取得する
    '    Dim Sc As FS031_03Sql = New FS031_03Sql
    '    Dim sqlQuery = Sc.CreateFS031_03SentakuShozaiQuery()
    '    sqlQuery.Replace("@REPLACE01", inputs.cut_date)
    '    sqlQuery.Replace("@REPLACE02", inputs.cut_cycle)
    '    sqlQuery.Replace("@REPLACE03", inputs.nouhin_date)
    '    sqlQuery.Replace("@REPLACE04", inputs.nouhin_cycle)
    '    sqlQuery.Replace("@REPLACE05", inputs.koutei_id)

    '    'データコマンドを作成
    '    Dim command As New SqlCommand(sqlQuery.ToString, connection)

    '    'SQLデータアダプターを定義
    '    Dim sDataAdapter As New SqlDataAdapter
    '    Try
    '        'コネクションを開く
    '        connection.Open()
    '        'データアダプターにデータコマンドを格納（SQL）
    '        sDataAdapter.SelectCommand = command
    '        'データ読込（データセットに格納する）
    '        sDataAdapter.Fill(FS031_03Ds, "FS031_033Dt")

    '    Catch ex As Exception
    '        'エラー時SQL出力
    '        LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
    '                           ex,
    '                           Me.[GetType]().Name)
    '        '呼び出し元にexceptionを返す
    '        Throw ex

    '    Finally
    '        'リソース解放
    '        command.Dispose()
    '        sDataAdapter.Dispose()
    '        connection.Close()

    '    End Try

    'End Sub

    '''' <summary>
    '''' 原板依頼明細の登録
    '''' </summary>
    '''' <param name="connection"></param>
    '''' <param name="inputs"></param>
    'Public Sub InsertGenbanIraiMeisai(ByVal connection As SqlConnection, ByVal inputs As FS031_03Inputs, ByVal inputs2 As FS031_03Inputs2)
    '    '共通処理を使用する
    '    Dim Lc As LogicCommon = New LogicCommon

    '    'SQL本文を取得する
    '    Dim Sc As FS031_03Sql = New FS031_03Sql
    '    Dim query = Sc.CreateFS031_03InsertGIMQuery()
    '    query.Replace("@REPLACE01", inputs.cut_date)           'カット日
    '    query.Replace("@REPLACE02", inputs.cut_cycle)          'カット日サイクル
    '    query.Replace("@REPLACE03", inputs.shouzai_code)       '商材コード
    '    query.Replace("@REPLACE04", inputs.kinkyu_shukko_flag) '緊急出庫フラグ
    '    '緊急出庫優先順
    '    If inputs.kinkyu_shukko_flag.Equals("1") Then
    '        query.Replace("@REPLACE05", inputs2.kinkyu_yusenjun)
    '    Else
    '        query.Replace("@REPLACE05", "0")
    '    End If
    '    query.Replace("@REPLACE06", inputs2.yusenjun)      '優先順
    '    query.Replace("@REPLACE07", inputs.koutei_id)      '工程ID
    '    query.Replace("@REPLACE08", inputs.koutei_name)    '工程名称
    '    query.Replace("@REPLACE09", inputs2.item_no)       '品番
    '    query.Replace("@REPLACE10", inputs2.item_name)     '品名
    '    query.Replace("@REPLACE11", inputs2.qty)           '数量
    '    query.Replace("@REPLACE12", DateTime.Now.ToString) '登録日時
    '    query.Replace("@REPLACE13", inputs.user_id)        '端末ID

    '    'データコマンドを作成
    '    Dim command As New SqlCommand(query.ToString, connection)
    '    Try
    '        'トランザクションを設定
    '        command.Transaction = tran
    '        command.CommandTimeout = C_TRAN_TIMEOUT
    '        't_genban_irai_meisaiのINSERT
    '        command.ExecuteNonQuery()

    '    Catch ex As Exception
    '        'エラー時SQL出力
    '        LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
    '                           ex,
    '                           Me.[GetType]().Name)
    '        '呼び出し元にexceptionを返す
    '        Throw ex

    '    Finally
    '        'リソース解放
    '        command.Dispose()

    '    End Try

    'End Sub

    ''' <summary>
    ''' トランザクションを開始する
    ''' </summary>
    ''' <param name="connection"></param>
    Public Sub BeginTran(ByVal connection As SqlConnection)
        'コネクションを開く
        connection.Open()
        'トランザクションの開始
        tran = connection.BeginTransaction
    End Sub

    ''' <summary>
    ''' トランザクションをコミットする
    ''' </summary>
    Public Sub CommitTran(ByVal connection As SqlConnection)
        tran.Commit()
        tran.Dispose()
        connection.Close()
    End Sub

    ''' <summary>
    ''' トランザクションをロールバックする
    ''' </summary>
    Public Sub RollbackTran(ByVal connection As SqlConnection)
        If Not tran Is Nothing Then
            tran.Rollback()
            tran.Dispose()
        End If
        connection.Close()
    End Sub

End Class

''' <summary>
''' 検索/登録用パラメータクラス
''' </summary>
Public Class FS031_03Inputs
    Public Sub New()
        cut_date = ""
        cut_cycle = ""
    End Sub
    ''' <summary>
    ''' カット日
    ''' </summary>
    ''' <returns></returns>
    Public Property cut_date As String
    ''' <summary>
    ''' カット日サイクル
    ''' </summary>
    ''' <returns></returns>
    Public Property cut_cycle As String
End Class

Public Class FS031_03TorokuData
    Public Sub New()
        irai_id = ""
        kinkyu_shukko_flag = ""
        kinkyu_shukko_yusenjun = ""
        yusenjun = ""
        koutei_id = ""
        koutei_name = ""
        item_no = ""
        item_name = ""
        qty = ""
        cut_date = ""
        cut_cycle = ""
        nounyu_date = ""
        nounyu_cycle = ""
        book_no = ""
        gokei_book_qty = ""
        tsumikomi_jun = ""
        cut_jun = ""
        syouzai_yusenjun = ""
        item_T = ""
    End Sub
    ''' <summary>
    ''' 依頼ID
    ''' </summary>
    ''' <returns></returns>
    Public Property irai_id As String
    ''' <summary>
    ''' 緊急出庫フラグ
    ''' </summary>
    ''' <returns></returns>
    Public Property kinkyu_shukko_flag As String
    ''' <summary>
    ''' 緊急出庫優先順
    ''' </summary>
    ''' <returns></returns>
    Public Property kinkyu_shukko_yusenjun As String
    ''' <summary>
    ''' 優先順
    ''' </summary>
    ''' <returns></returns>
    Public Property yusenjun As String
    ''' <summary>
    ''' 工程ID
    ''' </summary>
    ''' <returns></returns>
    Public Property koutei_id As String
    ''' <summary>
    ''' 工程名
    ''' </summary>
    ''' <returns></returns>
    Public Property koutei_name As String
    ''' <summary>
    ''' 品目コード
    ''' </summary>
    ''' <returns></returns>
    Public Property item_no As String
    ''' <summary>
    ''' 品目名
    ''' </summary>
    ''' <returns></returns>
    Public Property item_name As String
    ''' <summary>
    ''' 数量
    ''' </summary>
    ''' <returns></returns>
    Public Property qty As String
    ''' <summary>
    ''' カット日
    ''' </summary>
    ''' <returns></returns>
    Public Property cut_date As String
    ''' <summary>
    ''' カットサイクル
    ''' </summary>
    ''' <returns></returns>
    Public Property cut_cycle As String
    ''' <summary>
    ''' 納入日
    ''' </summary>
    ''' <returns></returns>
    Public Property nounyu_date As String
    ''' <summary>
    ''' 納入サイクル
    ''' </summary>
    ''' <returns></returns>
    Public Property nounyu_cycle As String
    ''' <summary>
    ''' ブックNo
    ''' </summary>
    ''' <returns></returns>
    Public Property book_no As String
    ''' <summary>
    ''' ブック数
    ''' </summary>
    ''' <returns></returns>
    Public Property gokei_book_qty As String
    ''' <summary>
    ''' 積み込み順
    ''' </summary>
    ''' <returns></returns>
    Public Property tsumikomi_jun As String
    ''' <summary>
    ''' カット順
    ''' </summary>
    ''' <returns></returns>
    Public Property cut_jun As String

    ''' <summary>
    ''' 商材優先順
    ''' </summary>
    ''' <returns></returns>
    Public Property syouzai_yusenjun As String

    ''' <summary>
    ''' 現場厚さ
    ''' </summary>
    ''' <returns></returns>
    Public Property item_T As String

End Class