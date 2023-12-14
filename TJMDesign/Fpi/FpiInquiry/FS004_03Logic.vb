Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS004_03Logic
    ''' <summary>
    ''' FS004_03出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds"></param>
    ''' <param name="salesOrderNo"></param>
    ''' <param name="salesOrderGyo"></param>
    Public Function CreateFS004_03Dataset(ByVal connection As SqlConnection, ByRef ds As DataSet, ByVal salesOrderNo As String, ByVal salesOrderGyo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS004_03Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", salesOrderNo))
            .Add(New SqlParameter("@REPLACE1", salesOrderGyo))
        End With

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS004_03Dt")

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
    ''' FS004_03ピッキングデータ出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds"></param>
    ''' <param name="salesOrderNo"></param>
    ''' <param name="salesOrderGyo"></param>
    ''' <returns></returns>
    Public Function CreateFS004_03PikkingDataset(ByVal connection As SqlConnection, ByRef ds As DataSet, ByVal salesOrderNo As String, ByVal salesOrderGyo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS004_03PikkingQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", salesOrderNo))
            .Add(New SqlParameter("@REPLACE1", salesOrderGyo))
        End With

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS004_03pDt")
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
        Return ds

    End Function
End Class
