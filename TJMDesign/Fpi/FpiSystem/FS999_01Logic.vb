Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS999_01Logic


    ''' <summary>
    ''' FR016出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR016Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR016Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR016Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR016Dt")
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
    ''' FR017出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR017Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR017Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR017Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR017Dt")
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
    ''' FR018出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR018Dataset(ByVal connection As SqlConnection, ByVal Date1 As DateTime, ByVal Date2 As DateTime) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR018Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", Date1))
            .Add(New SqlParameter("@REPLACE1", Date2))
        End With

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
    ''' FR021出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR021Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR021Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR021Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR021Dt")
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
    ''' FR022出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR022Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR022Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR022Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR022Dt")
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
    ''' FR023出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR023Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR023Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR023Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR023Dt")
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
    ''' FR024出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR024Dataset(ByVal connection As SqlConnection, ByVal Date1 As DateTime, ByVal Date2 As DateTime) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR024Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", Date1))
            .Add(New SqlParameter("@REPLACE1", Date2))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR024Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR024Dt")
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

    Public Function CreateFR025Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR025Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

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


        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function



    ''' <summary>
    ''' FR026出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFR026Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFR026Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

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


    ''' <summary>
    ''' FL007出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFL007Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL007Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL007Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL007Dt")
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
    ''' FL008出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFL008Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon



        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL008Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL008Ds")


        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL008Dt")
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

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FL008Dt", "item_no", "item_no_cd")


        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function






    ''' <summary>
    ''' FL009出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFL009Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon



        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL009Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL009Ds")


        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL009Dt")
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
    ''' FL010出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFL010Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon



        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL010Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL010Ds")


        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL010Dt")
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
    ''' FL011出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFL011Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon



        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL011Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL011Ds")


        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL011Dt")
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
    ''' FL012出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <returns></returns>

    Public Function CreateFL012Dataset(ByVal connection As SqlConnection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon



        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL012Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL012Ds")


        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL012Dt")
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
