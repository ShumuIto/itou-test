Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS004_02Logic

    ''' <summary>
    ''' FS004_02ヘッダー出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="salesOrderNo"></param>
    Public Function CreateFS004_02HeaderDataset(ByVal connection As SqlConnection, ByVal salesOrderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS004_02HeaderQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            .Append(String.Concat("@SalesOrderNo"))
        End With

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@SalesOrderNo", salesOrderNo))
        End With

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

        Return dataset
    End Function


    ''' <summary>
    ''' FS004_02明細出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="salesOrderNo"></param>
    ''' <returns></returns>
    Public Function CreateFS004_02MeisaiDataset(ByVal connection As SqlConnection, ByVal salesOrderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS004_02MeisaiQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            .Append(String.Concat("@SalesOrderNo"))
        End With

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@SalesOrderNo", salesOrderNo))
        End With

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS004_02Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS004_02Dt")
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

End Class
