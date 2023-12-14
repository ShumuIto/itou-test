Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS031_02Logic

#Region "クラス内ローカル関数"
    'トランザクション
    Dim tran As SqlTransaction = Nothing
    'トランザクションタイムアウト値
    Private Const C_TRAN_TIMEOUT As Integer = 300 '単位=秒。0はタイムアウトしない
#End Region

    ''' <summary>
    ''' 工程のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>
    Public Function ReturnKouteiDt(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim query = Sc.CreateFS031_02KouteiQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As DataSet = New DataSet()

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS031_02KouteiDt")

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

        'データの先頭に空白を追加する。
        Dim InsertRow As DataRow = ds.Tables("FS031_02KouteiDt").NewRow
        ds.Tables("FS031_02KouteiDt").Rows.InsertAt(InsertRow, 0)

        Return ds

    End Function

    ''' <summary>
    ''' 商材のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>
    Public Function ReturnShouzaiDt(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim query = Sc.CreateFS031_02ShouzaiQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As DataSet = New DataSet()

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS031_02ShouzaiDt")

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

        'データの先頭に空白を追加する。
        Dim InsertRow As DataRow = ds.Tables("FS031_02ShouzaiDt").NewRow
        ds.Tables("FS031_02ShouzaiDt").Rows.InsertAt(InsertRow, 0)

        Return ds

    End Function

    ''' <summary>
    ''' 選択済み表示エリアのデータセット取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="FS031_02Ds"></param>
    ''' <param name="inputs"></param>
    Public Sub CreateFS031_02SentakuSumiDataset(ByVal connection As SqlConnection, ByRef FS031_02Ds As DataSet, ByVal inputs As FS031_02Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim sqlQuery = Sc.CreateFS031_02SentakuSumiQuery()

        'Where句の編集
        sqlQuery.Replace("@REPLACE01", inputs.cut_date)
        sqlQuery.Replace("@REPLACE02", inputs.cut_cycle)
        sqlQuery.Replace("@REPLACE03", inputs.nouhin_date)
        sqlQuery.Replace("@REPLACE04", inputs.nouhin_cycle)
        sqlQuery.Replace("@REPLACE05", inputs.shouzai_code)
        sqlQuery.Replace("@REPLACE06", inputs.koutei_id)
        sqlQuery.Replace("@REPLACE07", inputs.kinkyu_shukko_flag)
        If inputs.kinkyu_shukko_flag.Equals("=") Then
            sqlQuery.AppendLine("ORDER BY kinkyu_shukko_yusenjun ASC")
        End If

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
            sDataAdapter.Fill(FS031_02Ds, "FS031_021Dt")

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
    ''' 原板マスタエリアのデータセット取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="FS031_02Ds"></param>
    ''' <param name="inputs"></param>
    Public Sub CreateFS031_02GenbanMasterDataset(ByVal connection As SqlConnection, ByRef FS031_02Ds As DataSet, ByVal inputs As FS031_02Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim sqlQuery = Sc.CreateFS031_02GenbanMasterQuery()

        'Where句の編集
        sqlQuery.Replace("@REPLACE01", inputs.koutei_id)
        sqlQuery.Replace("@REPLACE02", inputs.genban_master_cond)
        sqlQuery.Replace("@REPLACE03", inputs.shouzai_code)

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
            sDataAdapter.Fill(FS031_02Ds, "FS031_022Dt")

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
    ''' 選択済み商材のデータセット取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="FS031_02Ds"></param>
    Public Sub CreateFS031_02SentakuShozaiDataset(ByVal connection As SqlConnection, ByRef FS031_02Ds As DataSet, ByVal inputs As FS031_02Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim sqlQuery = Sc.CreateFS031_02SentakuShozaiQuery()
        sqlQuery.Replace("@REPLACE01", inputs.cut_date)
        sqlQuery.Replace("@REPLACE02", inputs.cut_cycle)
        sqlQuery.Replace("@REPLACE03", inputs.nouhin_date)
        sqlQuery.Replace("@REPLACE04", inputs.nouhin_cycle)
        sqlQuery.Replace("@REPLACE05", inputs.koutei_id)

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
            sDataAdapter.Fill(FS031_02Ds, "FS031_023Dt")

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
    ''' 原板依頼ヘッダのデータ件数取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Function FS031_02GetGIHCount(ByVal connection As SqlConnection, ByVal inputs As FS031_02Inputs) As Integer
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim sqlQuery = Sc.CreateFS031_02GetGIHCountQuery()

        'Where句の編集
        sqlQuery.Replace("@REPLACE01", inputs.cut_date)
        sqlQuery.Replace("@REPLACE02", inputs.cut_cycle)

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        Dim ds As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Dim cnt As Integer = 0
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds)
            '結果(件数)を取得
            cnt = CType(ds.Tables(0).Rows(0).Item("cnt"), Integer)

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

        Return cnt

    End Function

    ''' <summary>
    ''' 原板依頼ヘッダの登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub InsertGenbanIraiHeader(ByVal connection As SqlConnection, ByVal inputs As FS031_02Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim query = Sc.CreateFS031_02InsertGIHQuery()
        query.Replace("@REPLACE01", inputs.cut_date)       'カット日
        query.Replace("@REPLACE02", inputs.cut_cycle)      'カット日サイクル
        query.Replace("@REPLACE03", inputs.nouhin_date)    '納品日
        query.Replace("@REPLACE04", inputs.nouhin_cycle)   '納品日サイクル
        query.Replace("@REPLACE05", DateTime.Now.ToString) '登録日時
        query.Replace("@REPLACE06", inputs.user_id)        '端末ID

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_genban_irai_headerのINSERT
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
    ''' 原板依頼明細の削除
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub DeleteGenbanIraiMeisai(ByVal connection As SqlConnection, ByVal inputs As FS031_02Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim query = Sc.CreateFS031_02DeleteGIMQuery()
        query.Replace("@REPLACE01", inputs.cut_date)       'カット日
        query.Replace("@REPLACE02", inputs.cut_cycle)      'カット日サイクル
        query.Replace("@REPLACE03", inputs.shouzai_code)   '商材コード
        query.Replace("@REPLACE04", inputs.koutei_id)      '工程ID
        query.Replace("@REPLACE05", inputs.kinkyu_shukko_flag) '緊急出庫フラグ

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_genban_irai_meisaiのDELETE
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
    ''' 原板依頼明細の登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub InsertGenbanIraiMeisai(ByVal connection As SqlConnection, ByVal inputs As FS031_02Inputs, ByVal inputs2 As FS031_02Inputs2)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_02Sql = New FS031_02Sql
        Dim query = Sc.CreateFS031_02InsertGIMQuery()
        query.Replace("@REPLACE01", inputs.cut_date)           'カット日
        query.Replace("@REPLACE02", inputs.cut_cycle)          'カット日サイクル
        query.Replace("@REPLACE03", inputs.shouzai_code)       '商材コード
        query.Replace("@REPLACE04", inputs.kinkyu_shukko_flag) '緊急出庫フラグ
        '緊急出庫優先順
        If inputs.kinkyu_shukko_flag.Equals("1") Then
            query.Replace("@REPLACE05", inputs2.kinkyu_yusenjun)
        Else
            query.Replace("@REPLACE05", "0")
        End If
        query.Replace("@REPLACE06", inputs2.yusenjun)      '優先順
        query.Replace("@REPLACE07", inputs.koutei_id)      '工程ID
        query.Replace("@REPLACE08", inputs.koutei_name)    '工程名称
        query.Replace("@REPLACE09", inputs2.item_no)       '品番
        query.Replace("@REPLACE10", inputs2.item_name)     '品名
        query.Replace("@REPLACE11", inputs2.qty)           '数量
        query.Replace("@REPLACE12", DateTime.Now.ToString) '登録日時
        query.Replace("@REPLACE13", inputs.user_id)        '端末ID

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_genban_irai_meisaiのINSERT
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
        tran.Rollback()
        tran.Dispose()
        connection.Close()
    End Sub

End Class

''' <summary>
''' 検索/登録用パラメータクラス
''' </summary>
Public Class FS031_02Inputs
    Public Sub New()
        cut_date = ""
        cut_cycle = ""
        nouhin_date = ""
        nouhin_cycle = ""
        shouzai_code = ""
        koutei_id = ""
        koutei_name = ""
        kinkyu_shukko_flag = ""
        genban_master_cond = ""
        user_id = ""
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
    ''' <summary>
    ''' 納品日
    ''' </summary>
    ''' <returns></returns>
    Public Property nouhin_date As String
    ''' <summary>
    ''' 納品日サイクル
    ''' </summary>
    ''' <returns></returns>
    Public Property nouhin_cycle As String
    ''' <summary>
    ''' 商材
    ''' </summary>
    ''' <returns></returns>
    Public Property shouzai_code As String
    ''' <summary>
    ''' 工程
    ''' </summary>
    ''' <returns></returns>
    Public Property koutei_id As String
    ''' <summary>
    ''' 工程名称
    ''' </summary>
    ''' <returns></returns>
    Public Property koutei_name As String
    ''' <summary>
    ''' 緊急出庫
    ''' </summary>
    ''' <returns></returns>
    Public Property kinkyu_shukko_flag As String
    ''' <summary>
    ''' 原板マスタの検索条件(disp_kbnの値)
    ''' </summary>
    ''' <returns></returns>
    Public Property genban_master_cond As String
    ''' <summary>
    ''' 端末ID
    ''' </summary>
    ''' <returns></returns>
    Public Property user_id As String
End Class

''' <summary>
''' 明細登録用パラメータクラス
''' </summary>
Public Class FS031_02Inputs2
    Public Sub New()
        item_no = ""
        item_name = ""
        qty = ""
        yusenjun = ""
        kinkyu_yusenjun = ""
    End Sub
    ''' <summary>
    ''' 品番
    ''' </summary>
    ''' <returns></returns>
    Public Property item_no As String
    ''' <summary>
    ''' 品名
    ''' </summary>
    ''' <returns></returns>
    Public Property item_name As String
    ''' <summary>
    ''' 数量
    ''' </summary>
    ''' <returns></returns>
    Public Property qty As String
    ''' <summary>
    ''' 優先順
    ''' </summary>
    ''' <returns></returns>
    Public Property yusenjun As String
    ''' <summary>
    ''' 緊急出庫優先順
    ''' </summary>
    ''' <returns></returns>
    Public Property kinkyu_yusenjun As String
End Class
