Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS023_02Logic

    ''' <summary>
    ''' FS023_02ヘッダー出力用のDataSet
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <returns></returns>
    Public Function CreateFS023_02HeaderDataset(ByVal connection As SqlConnection, ByVal haishaNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS023_02Sql = New FS023_02Sql
        Dim query = Sc.CreateFS023_02HeaderQuery()
        query.Replace("@REPLACE01", haishaNo)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset, "FL007Dt")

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

        Return dataset

    End Function

    ''' <summary>
    ''' FS023_02一覧出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <returns></returns>
    Public Function CreateFS023_02MeisaiDataset(ByVal connection As SqlConnection, ByVal haishaNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS023_02Sql = New FS023_02Sql
        Dim query = Sc.CreateFS023_02MeisaiQuery()
        query.Replace("@REPLACE01", haishaNo)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@haishaNo", haishaNo))
        End With

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS023_02Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS023_02Dt")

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
        Return fmDataset

    End Function

    ''' <summary>
    ''' 読み込み済みオーダーチェック用
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="haishaNo"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetLoadedOrderCount(ByVal connection As SqlConnection, ByVal haishaNo As String, ByVal orderNo As String) As Integer
        Dim cnt As Integer = 0

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS023_02Sql = New FS023_02Sql
        Dim query = Sc.CreateFS023_02_GetKanryoRecQuery()
        query.Replace("@REPLACE01", haishaNo) '配車No
        query.Replace("@REPLACE02", orderNo)  'オーダーNo

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim ds As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds)
            cnt = ds.Tables(0).Rows.Count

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
    ''' 積込完了フラグ更新処理
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName"></param>
    ''' <param name="haishaNo"></param>
    ''' <param name="haishaGyoNo"></param>
    ''' <param name="orderNo"></param>
    Public Sub UpdateTsumikomiKanryoFlag(ByVal connection As SqlConnection, ByVal tName As String, ByVal haishaNo As String, ByVal haishaGyoNo As String, ByVal orderNo As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        Dim dTime As String = DateTime.Now.ToString '現在日付時刻取得

        'SQL本文を取得する
        Dim Sc As FS023_02Sql = New FS023_02Sql
        Dim query = Sc.CreateFS023_02_UpdateTsumikomiKanryoFlagQuery()
        query.Replace("@REPLACE1", haishaNo)    '配車No
        query.Replace("@REPLACE2", haishaGyoNo) '配車行No
        query.Replace("@REPLACE3", orderNo)     'オーダーNo
        query.Replace("@REPLACE4", dTime)       '更新日時
        query.Replace("@REPLACE5", tName)       '更新ユーザID（入力：端末名） 

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing

        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction
            command.Transaction = tran
            '---積込完了フラグ更新SQLを実行---
            command.ExecuteNonQuery()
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

    Public Function CreateFR018Dataset(ByVal connection As SqlConnection, ByVal haishaNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS023_02Sql = New FS023_02Sql()
        Dim query = Sc.CreateFR018Query()
        query.Replace("@REPLACE01", haishaNo)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR018Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR018Dt")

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
