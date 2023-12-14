Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS031_04Logic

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
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFS031_04KouteiQuery()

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
            sDataAdapter.Fill(ds, "FS031_04KouteiDt")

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
        Dim InsertRow As DataRow = ds.Tables("FS031_04KouteiDt").NewRow
        ds.Tables("FS031_04KouteiDt").Rows.InsertAt(InsertRow, 0)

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
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFS031_04ShouzaiQuery()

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
            sDataAdapter.Fill(ds, "FS031_04ShouzaiDt")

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
        Dim InsertRow As DataRow = ds.Tables("FS031_04ShouzaiDt").NewRow
        ds.Tables("FS031_04ShouzaiDt").Rows.InsertAt(InsertRow, 0)

        Return ds

    End Function

    ''' <summary>
    ''' 選択済み表示エリアのデータセット取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="FS031_04Ds"></param>
    ''' <param name="inputs"></param>
    Public Sub CreateFS031_04SentakuSumiDataset(ByVal connection As SqlConnection, ByRef FS031_04Ds As DataSet, ByVal inputs As FS031_04Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim sqlQuery = Sc.CreateFS031_04SentakuSumiQuery()

        'Where句の編集
        sqlQuery.Replace("@REPLACE01", inputs.nouhin_date)
        sqlQuery.Replace("@REPLACE02", inputs.nouhin_cycle)
        sqlQuery.Replace("@REPLACE03", inputs.shouzai_code)
        sqlQuery.Replace("@REPLACE04", inputs.koutei_id)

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
            sDataAdapter.Fill(FS031_04Ds, "FS031_041Dt")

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
    ''' <param name="FS031_04Ds"></param>
    ''' <param name="inputs"></param>
    Public Sub CreateFS031_04GenbanMasterDataset(ByVal connection As SqlConnection, ByRef FS031_04Ds As DataSet, ByVal inputs As FS031_04Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim sqlQuery = Sc.CreateFS031_04GenbanMasterQuery()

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
            sDataAdapter.Fill(FS031_04Ds, "FS031_042Dt")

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
    ''' <param name="FS031_04Ds"></param>
    Public Sub CreateFS031_04SentakuShozaiDataset(ByVal connection As SqlConnection, ByRef FS031_04Ds As DataSet, ByVal inputs As FS031_04Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim sqlQuery = Sc.CreateFS031_04SentakuShozaiQuery()
        sqlQuery.Replace("@REPLACE01", inputs.nouhin_date)
        sqlQuery.Replace("@REPLACE02", inputs.nouhin_cycle)
        sqlQuery.Replace("@REPLACE03", inputs.koutei_id)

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
            sDataAdapter.Fill(FS031_04Ds, "FS031_043Dt")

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
    ''' 原板ブック依頼ヘッダのデータ件数取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Function FS031_04GetGBIHCount(ByVal connection As SqlConnection, ByVal inputs As FS031_04Inputs) As Integer
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim sqlQuery = Sc.CreateFS031_04GetGBIHCountQuery()

        'Where句の編集
        sqlQuery.Replace("@REPLACE01", inputs.nouhin_date)
        sqlQuery.Replace("@REPLACE02", inputs.nouhin_cycle)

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
    ''' 原板ブック依頼ヘッダの登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub InsertGenbanBookIraiHeader(ByVal connection As SqlConnection, ByVal inputs As FS031_04Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFS031_04InsertGBIHQuery()
        query.Replace("@REPLACE01", inputs.nouhin_date)    '納品日
        query.Replace("@REPLACE02", inputs.nouhin_cycle)   '納品日サイクル
        query.Replace("@REPLACE03", DateTime.Now.ToString) '登録日時
        query.Replace("@REPLACE04", inputs.user_id)        '端末ID

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_genban_book_irai_headerのINSERT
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
    ''' 原板ブック依頼明細の削除
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub DeleteGenbanBookIraiMeisai(ByVal connection As SqlConnection, ByVal inputs As FS031_04Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFS031_04DeleteGBIMQuery()
        query.Replace("@REPLACE01", inputs.nouhin_date)  '納品日
        query.Replace("@REPLACE02", inputs.nouhin_cycle) '納品日サイクル
        query.Replace("@REPLACE03", inputs.shouzai_code) '商材コード
        query.Replace("@REPLACE04", inputs.koutei_id)    '工程ID

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_book_genban_irai_meisaiのDELETE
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
    ''' 原板ブック依頼明細の登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub InsertGenbanBookIraiMeisai(ByVal connection As SqlConnection, ByVal inputs As FS031_04Inputs, ByVal inputs2 As FS031_04Inputs2)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFS031_04InsertGBIMQuery()
        query.Replace("@REPLACE01", inputs.nouhin_date)    '納品日
        query.Replace("@REPLACE02", inputs.nouhin_cycle)   '納品日サイクル
        query.Replace("@REPLACE03", inputs.shouzai_code)   '商材コード
        query.Replace("@REPLACE04", inputs.koutei_id)      '工程ID
        query.Replace("@REPLACE05", inputs.koutei_name)    '工程名称
        query.Replace("@REPLACE06", inputs2.item_no)       '品番
        query.Replace("@REPLACE07", inputs2.item_name)     '品名
        query.Replace("@REPLACE08", inputs2.qty)           '数量
        query.Replace("@REPLACE09", DateTime.Now.ToString) '登録日時
        query.Replace("@REPLACE10", inputs.user_id)        '端末ID

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            't_genban_book_irai_meisaiのINSERT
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
    ''' 出庫依頼データ(原板依頼CSV登録用)を取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>
    Public Function GetIraiDataDt(ByVal connection As SqlConnection, ByVal nouhinDate As String, ByVal nouhinCycle As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFS031_04ShukkoDataQuery()
        query.Replace("@REPLACE01", nouhinDate)  '納品日
        query.Replace("@REPLACE02", nouhinCycle) '納品サイクル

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
            sDataAdapter.Fill(ds, "FS031_04ShukkoDt")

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
    ''' 原板依頼CSVの登録
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs3"></param>
    Public Sub InsertGenbanIraiCsv(ByVal connection As SqlConnection, ByVal inputs3 As FS031_04Inputs3)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFS031_04InsertGenbanIraiCSVQuery()
        query.Replace("@REPLACE01", inputs3.irai_id)        '依頼ID
        query.Replace("@REPLACE02", inputs3.koutei_id)      '取得したSQL工程ID
        query.Replace("@REPLACE03", inputs3.koutei_name)    '取得したSQL工程名
        query.Replace("@REPLACE04", inputs3.item_no)        '取得したSQL品目コード
        query.Replace("@REPLACE05", inputs3.item_name)      '取得したSQL品目名
        query.Replace("@REPLACE06", inputs3.qty)            '取得したSQL数量
        query.Replace("@REPLACE07", inputs3.nounyu_date)    '取得したSQL 納入日
        query.Replace("@REPLACE08", inputs3.nounyu_cycle)   '取得したSQL 納入サイクル
        query.Replace("@REPLACE09", inputs3.book_no)        '整形したブックNo
        query.Replace("@REPLACE10", inputs3.gokei_book_qty) '整形したブック数
        query.Replace("@REPLACE11", inputs3.user_id)        '端末ID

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
    ''' 出庫依頼書用
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="nouhinDate"></param>
    ''' <param name="nouhinCycle"></param>
    ''' <returns></returns>
    Public Function CreateFR031Dataset(ByVal connection As SqlConnection, ByVal nouhinDate As String, ByVal nouhinCycle As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFR031Query()
        query.Replace("@REPLACE01", nouhinDate)  '納品日
        query.Replace("@REPLACE02", nouhinCycle) '納品サイクル

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As FR031Ds = New FR031Ds()

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FR031Dt")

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
    ''' 現品票帳票仕様書用
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="nouhinDate"></param>
    ''' <param name="nouhinCycle"></param>
    ''' <returns></returns>
    Public Function CreateFR032Dataset(ByVal connection As SqlConnection, ByVal nouhinDate As String, ByVal nouhinCycle As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS031_04Sql = New FS031_04Sql
        Dim query = Sc.CreateFR032Query()
        query.Replace("@REPLACE01", nouhinDate)  '納品日
        query.Replace("@REPLACE02", nouhinCycle) '納品サイクル

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim ds As FR032Ds = New FR032Ds()

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FR032Dt")
            'バーコード用チェックデジット更新
            Lc.AddCheckDigit(ds, "FR032Dt", "item_no", "item_no_BC")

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
        If Not IsNothing(tran.Connection) Then
            tran.Rollback()
            tran.Dispose()
        End If
        connection.Close()
    End Sub

End Class

''' <summary>
''' 検索/登録用パラメータクラス
''' </summary>
Public Class FS031_04Inputs
    Public Sub New()
        nouhin_date = ""
        nouhin_cycle = ""
        shouzai_code = ""
        koutei_id = ""
        koutei_name = ""
        genban_master_cond = ""
        user_id = ""
    End Sub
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
Public Class FS031_04Inputs2
    Public Sub New()
        item_no = ""
        item_name = ""
        qty = ""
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
End Class

Public Class FS031_04Inputs3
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
        creation_time = ""
        user_id = ""
    End Sub
    ''' <summary>
    ''' 依頼D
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
    ''' 積込順
    ''' </summary>
    ''' <returns></returns>
    Public Property tsumikomi_jun As String
    ''' <summary>
    ''' カット運
    ''' </summary>
    ''' <returns></returns>
    Public Property cut_jun As String
    ''' <summary>
    ''' 作成日時
    ''' </summary>
    ''' <returns></returns>
    Public Property creation_time As String
    ''' <summary>
    ''' 作成者ID
    ''' </summary>
    ''' <returns></returns>
    Public Property user_id As String
End Class