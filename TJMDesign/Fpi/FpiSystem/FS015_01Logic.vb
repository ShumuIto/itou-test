Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS015_01Logic
    Public Function GetOrderNo(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS007_01GetOrderNoQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開くs
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function



    ''' <summary>
    ''' FR019出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR019Dataset(ByVal connection As SqlConnection, ByVal dateBegin As DateTime, ByVal dateEnd As DateTime) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR019Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", dateBegin))
            .Add(New SqlParameter("@REPLACE1", dateEnd))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR019Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR019Dt")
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
    ''' FR020出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>
    Public Function CreateFR020Dataset(ByVal connection As SqlConnection, ByVal dateBeign As DateTime, ByVal dateEnd As DateTime) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon


        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR020Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", dateBeign))
            .Add(New SqlParameter("@REPLACE1", dateEnd))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR020Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR020Dt")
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
    ''' FR020sub出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR020subDataset(ByVal connection As SqlConnection, ByVal dateBeign As DateTime, ByVal dateEnd As DateTime) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR020subQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", dateBeign))
            .Add(New SqlParameter("@REPLACE1", dateEnd))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR020subDs")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR020subDt")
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
    ''' FR025出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR025Dataset(ByVal connection As SqlConnection, ByVal dateBegin As DateTime, ByVal dateEnd As DateTime) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS015_01Sql = New FS015_01Sql
        Dim query = Sc.CreateFR025Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", dateBegin))
            .Add(New SqlParameter("@REPLACE1", dateEnd))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR025Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR025Dt")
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
        Return rpDataset

    End Function


    ''' <summary>
    ''' FR026出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR026Dataset(ByVal connection As SqlConnection, ByVal dateBegin As DateTime, ByVal dateEnd As DateTime) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR026Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", dateBegin))
            .Add(New SqlParameter("@REPLACE1", dateEnd))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR026Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR026Dt")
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
