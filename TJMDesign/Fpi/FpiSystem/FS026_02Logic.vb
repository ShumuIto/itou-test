Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS026_02Logic
#Region "クラス内ローカル関数"
    'トランザクション
    Dim tran As SqlTransaction = Nothing
    'トランザクションタイムアウト値
    Private Const C_TRAN_TIMEOUT As Integer = 300 '単位=秒。0はタイムアウトしない
#End Region

    ''' <summary>
    ''' FS026_02出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <returns></returns>
    Public Function CreateFS026_02Dataset(ByVal connection As SqlConnection, ByVal salesOrderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_02Sql = New FS026_02Sql
        Dim sqlQuery = Sc.CreateFS026_02_Query()

        'WHERE句を設定する
        Dim sWhere As String = String.Empty
        If Not salesOrderNo.Equals("") Then
            sWhere = "WHERE k.sales_order_no = '" & salesOrderNo & "'"
        End If
        sqlQuery.Replace("@REPLACE", sWhere)

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS026_02Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS026_02Dt")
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

        '正常終了した場合は、Form処理にデータセットを返す
        Return fmDataset

    End Function

    ''' <summary>
    ''' 受注残データ明細(t_sales_order_meisai)に指定の受注番号･行番号のデータが存在するか？
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="salesOrderNo"></param>
    ''' <param name="salesOrderGyo"></param>
    ''' <returns></returns>
    Public Function IsExistSalesOrderMeisaiData(ByVal connection As SqlConnection, ByVal salesOrderNo As String, ByVal salesOrderGyo As String) As Boolean
        Dim ret As Boolean

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_02Sql = New FS026_02Sql
        Dim query = Sc.CreateFS026_02_SalesOrderMeisaiQuery()
        'WHERE句(受注番号･行番号)の指定
        query.Replace("@REPLACE1", salesOrderNo)
        query.Replace("@REPLACE2", salesOrderGyo)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'トランザクションを設定
            command.Transaction = tran
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

            'データ行数の判定
            If 0 < CType(GetValueFromDt(dataset.Tables(0).Rows(0), "rec_num"), Integer) Then
                ret = True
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
        End Try

        Return ret

    End Function

    ''' <summary>
    ''' 指定された品目の情報を取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="itemNo"></param>
    ''' <param name="itemName"></param>
    ''' <param name="sunpouShiyou"></param>
    ''' <returns>0 : m_itemに存在する購入品、1 : m_itemに存在するが購入品でない、2 : m_itemに存在しない</returns>
    Public Function GetItemInfo(ByVal connection As SqlConnection, ByVal itemNo As String, ByRef itemName As String, ByRef sunpouShiyou As String) As Integer
        Dim ret As Integer

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_02Sql = New FS026_02Sql
        Dim query = Sc.CreateFS026_02_ItemQuery()
        'WHERE句(item_no)の指定
        query.Replace("@REPLACE1", itemNo)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'トランザクションを設定
            command.Transaction = tran
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

            'データ行数の判定
            If 0 < dataset.Tables(0).Rows.Count Then
                If dataset.Tables(0).Rows(0).Item("item_type").Equals("P") Then
                    ret = 0
                    '呼び出し元へ返す情報(品名､寸法･仕様)をセット
                    itemName = dataset.Tables(0).Rows(0).Item("item_name").ToString()
                    sunpouShiyou = dataset.Tables(0).Rows(0).Item("sunpou_shiyou").ToString()
                Else
                    ret = 1
                End If
            Else
                ret = 2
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
        End Try

        Return ret

    End Function

    ''' <summary>
    ''' 新規行用のコメント･EK番号を取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="salesOrderNo"></param>
    ''' <param name="salesOrderGyo"></param>
    ''' <param name="comment"></param>
    ''' <param name="ekNo"></param>
    Public Sub GetComment(ByVal connection As SqlConnection, ByVal salesOrderNo As String, ByVal salesOrderGyo As String, ByRef comment As String, ByRef ekNo As String)

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_02Sql = New FS026_02Sql
        Dim query = Sc.CreateFS026_02_CommentQuery()
        'WHERE句(受注番号･行番号)の指定
        query.Replace("@REPLACE1", salesOrderNo)
        query.Replace("@REPLACE2", salesOrderGyo)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'トランザクションを設定
            command.Transaction = tran
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

            'データ行数の判定
            If 0 < dataset.Tables(0).Rows.Count Then
                '呼び出し元へ返す情報(品名､寸法･仕様)をセット
                comment = dataset.Tables(0).Rows(0).Item("comment").ToString()
                ekNo = dataset.Tables(0).Rows(0).Item("ek_no").ToString()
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
        End Try

    End Sub

    ''' <summary>
    ''' 最期のINSERTで作成された購買オーダー修正レコードのseqを取得する
    ''' </summary>
    ''' <returns></returns>
    Public Function GetLastIdentity(ByVal connection As SqlConnection) As Integer
        Dim lastIdentity As Integer = 0

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_02Sql = New FS026_02Sql
        Dim query = Sc.CreateFS026_02_LastIdentityQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'トランザクションを設定
            command.Transaction = tran
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset)

            'seqの取得
            lastIdentity = CType(GetValueFromDt(dataset.Tables(0).Rows(0), "last_identity"), Integer)

        Catch ex As Exception
            lastIdentity = -1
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

        Return lastIdentity

    End Function

    ''' <summary>
    ''' 購買オーダー修正データの作成
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub InsertKoubaiOrderModify(ByVal connection As SqlConnection, ByVal inputs As FS026_02Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_02Sql = New FS026_02Sql
        Dim query = Sc.CreateFS026_02_InsKoubaiOrderModifyQuery()
        query.Replace("@REPLACE01", inputs.order_no)           '購買オーダーNo
        query.Replace("@REPLACE02", inputs.sales_order_no)     '受注番号
        query.Replace("@REPLACE03", inputs.sales_order_gyo)    '行番号
        query.Replace("@REPLACE04", inputs.item_no)            '品目コード
        query.Replace("@REPLACE05", inputs.item_name)          '品名
        query.Replace("@REPLACE06", inputs.sunpou_shiyou)      '寸法･仕様
        Dim colName As String = IIf(inputs.status, ",   status", "")
        query.Replace("@REPLACE07_1", colName)                 '状況
        Dim colValue As String = IIf(inputs.status, ",   1", "")
        query.Replace("@REPLACE07_2", colValue)                '状況
        query.Replace("@REPLACE08", inputs.shiiresaki_code)    '仕入先コード
        query.Replace("@REPLACE09", inputs.order_qty)          '発注数量
        query.Replace("@REPLACE10", inputs.nounyu_date)        '納期
        query.Replace("@REPLACE11", inputs.unit_price)         '単価
        query.Replace("@REPLACE12", inputs.meisai_bikou)       '明細備考
        query.Replace("@REPLACE13", inputs.header_bikou)       'ヘッダー備考
        query.Replace("@REPLACE14", inputs.koutei_bunrui_code) '工程分類コード
        query.Replace("@REPLACE15", DateTime.Now.ToString)     '作成日時
        query.Replace("@REPLACE16", inputs.user_id)            '作成ユーザーID(デバイス名)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            '購買オーダー修正ータのINSERT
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
    ''' 購買オーダー修正データの更新
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    Public Sub UpdateKoubaiOrderModify(ByVal connection As SqlConnection, ByVal inputs As FS026_02Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        Dim dTime As String = DateTime.Now.ToString '現在日付時刻取得

        'SQL本文を取得する
        Dim Sc As FS026_02Sql = New FS026_02Sql
        Dim query = Sc.CreateFS026_02_UpdKoubaiOrderModifyQuery()
        query.Replace("@REPLACE01", inputs.col_name)       '対象カラム名
        query.Replace("@REPLACE02", inputs.col_value)      '更新値
        query.Replace("@REPLACE03", DateTime.Now.ToString) '作成日時
        query.Replace("@REPLACE04", inputs.user_id)        '作成ユーザーID(デバイス名)
        query.Replace("@REPLACE00", inputs.seq)            '順序番号(更新Key)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            '購買オーダー修正ータのUPDATE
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
    ''' 購買オーダー修正データの削除
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seq"></param>
    Public Sub DeleteKoubaiOrderModify(ByVal connection As SqlConnection, ByVal seq As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_02Sql = New FS026_02Sql
        Dim query = Sc.CreateFS026_02_DelKoubaiOrderModifyQuery()
        query.Replace("@REPLACE0", seq)    '行番号

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'トランザクションを設定
            command.Transaction = tran
            command.CommandTimeout = C_TRAN_TIMEOUT
            '購買オーダー修正データのDELETE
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
    ''' トランザクションをコミットする
    ''' </summary>
    Public Sub CommitTran()
        tran.Commit()
        tran.Dispose()
    End Sub

    ''' <summary>
    ''' トランザクションをロールバックする
    ''' </summary>
    Public Sub RollbackTran()
        tran.Rollback()
        tran.Dispose()
    End Sub

    ''' <summary>
    ''' DBNullを考慮しつつDataRowから指定列の値を取り出す
    ''' </summary>
    ''' <param name="dr"></param>
    ''' <param name="colName"></param>
    ''' <param name="sFormat"></param>
    ''' <param name="DDefVal"></param>
    ''' <returns></returns>
    Public Function GetValueFromDt(ByVal dr As DataRow, ByVal colName As String, Optional ByVal sFormat As String = "", Optional ByVal DefVal As String = "") As String
        Dim ret As String = DefVal
        If Not DBNull.Value.Equals(dr(colName)) Then
            If TypeOf dr(colName) Is Date Then
                ret = CDate(dr(colName)).ToString(sFormat)
            Else
                ret = dr(colName).ToString()
            End If
        End If
        Return ret
    End Function

End Class

''' <summary>
''' 入力フォーム用クラス
''' </summary>
Public Class FS026_02Inputs

    ''' <summary>
    ''' 順序番号(t_koubai_order_modifyのPK)
    ''' </summary>
    ''' <returns></returns>
    Public Property seq As String

    ''' <summary>
    ''' 購買オーダーNo
    ''' </summary>
    ''' <returns></returns>
    Public Property order_no As String

    ''' <summary>
    ''' 受注番号
    ''' </summary>
    ''' <returns></returns>
    Public Property sales_order_no As String

    ''' <summary>
    ''' 行番号
    ''' </summary>
    ''' <returns></returns>
    Public Property sales_order_gyo As String

    ''' <summary>
    ''' 品目コード
    ''' </summary>
    ''' <returns></returns>
    Public Property item_no As String

    ''' <summary>
    ''' 品名
    ''' </summary>
    ''' <returns></returns>
    Public Property item_name As String

    ''' <summary>
    ''' 寸法･仕様
    ''' </summary>
    ''' <returns></returns>
    Public Property sunpou_shiyou As String

    ''' <summary>
    ''' 状況
    ''' </summary>
    ''' <returns></returns>
    Public Property status As Boolean

    ''' <summary>
    ''' 仕入先コード
    ''' </summary>
    ''' <returns></returns>
    Public Property shiiresaki_code As String

    ''' <summary>
    ''' 発注数量
    ''' </summary>
    ''' <returns></returns>
    Public Property order_qty As String

    ''' <summary>
    ''' 納期
    ''' </summary>
    ''' <returns></returns>
    Public Property nounyu_date As String

    ''' <summary>
    ''' 単価
    ''' </summary>
    ''' <returns></returns>
    Public Property unit_price As String

    ''' <summary>
    ''' 明細備考
    ''' </summary>
    ''' <returns></returns>
    Public Property meisai_bikou As String

    ''' <summary>
    ''' ヘッダー備考
    ''' </summary>
    ''' <returns></returns>
    Public Property header_bikou As String

    ''' <summary>
    ''' 工程分類
    ''' </summary>
    ''' <returns></returns>
    Public Property koutei_bunrui_code As String

    ''' <summary>
    ''' 作成･更新ユーザーID
    ''' </summary>
    ''' <returns></returns>
    Public Property user_id As String

    ''' <summary>
    ''' カラム名(UPDATE用)
    ''' </summary>
    ''' <returns></returns>
    Public Property col_name As String

    ''' <summary>
    ''' カラムの値(UPDATE用)
    ''' </summary>
    ''' <returns></returns>
    Public Property col_value As String

End Class
