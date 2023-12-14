Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS012_01Logic
    ''' <summary>
    ''' FS012_01ダボオーダー数取得(高速)
    ''' </summary>
    ''' <returns></returns>
    Public Function GetDaboOrder(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetDaboOrderQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01ダボオーダー数取得(多品種)
    ''' </summary>
    ''' <returns></returns>
    Public Function GetDaboOrderTaHinsyu(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetDaboOrderTaHinsyuQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function GetHikidashiOrder(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetHikidashiOrderQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01⑦レグラ高速主材オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function GetRegraKousokuSyuzaiOrder(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetRegraKousokuSyuzaiOrderQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01⑧レグラ高速補助オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function GetRegraKousokuHojoOrder(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetRegraKousokuHojoOrderQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01⑨レグラ多工数補助オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function GetGftTakousuHojoOrder(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetGftTakousuHojoOrderQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01⑩レグラ多工数主材オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function GetRegraTakousuSyuzaiOrder(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetRegraTakousuSyuzaiOrderQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01⑩レグラ多工数主材オーダー数取得
    ''' </summary>
    ''' <returns></returns>
    Public Function GetRegraTakousuHojoOrder(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetRegraTakousuHojoOrderQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数（手組）取得
    ''' </summary>
    ''' <returns></returns>
    'Public Function GetHikidashiTekumiOrder(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
    '    '共通処理を使用する
    '    Dim Lc As LogicCommon = New LogicCommon

    '    'SQL本文を取得する
    '    Dim Sc As SqlCommon = New SqlCommon
    '    Dim query = Sc.CreateFS012_01GetHikidashiOrderTekumiQuery()

    '    '取得したSQL文にパラメータを追加する
    '    Dim paramQuery As New System.Text.StringBuilder()

    '    'データコマンドを作成
    '    Dim command As New SqlCommand(query.ToString, connection)

    '    With command.Parameters
    '        .Add(New SqlParameter("@REPLACE", kumitateDate))
    '    End With

    '    'クリレポ用にデータセットを定義
    '    Dim rpDataset As DataSet = New DataSet

    '    'SQLデータアダプターを定義
    '    Dim sDataAdapter As New SqlDataAdapter
    '    Try
    '        'コネクションを開く
    '        connection.Open()
    '        'データアダプターにデータコマンドを格納（SQL）
    '        sDataAdapter.SelectCommand = command
    '        'データ読込（データセットに格納する）
    '        sDataAdapter.Fill(rpDataset)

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

    '    Return rpDataset
    'End Function

    ''' <summary>
    ''' FS012_01引出オーダー数取得（高速・補助）
    ''' </summary>
    ''' <returns></returns>
    Public Function GetHikidashiOrderKosokuHojo(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetHikidashiOrderKosokuHojoQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数取得(高速)
    ''' </summary>
    ''' <returns></returns>
    Public Function GetHikidashiOrderKosoku(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetHikidashiOrderKosokuQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FS012_01引出オーダー数取得(多品種)
    ''' </summary>
    ''' <returns></returns>
    Public Function GetHikidashiOrderTaHinsyu(ByVal connection As SqlConnection, ByVal kumitateDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS012_01Sql = New FS012_01Sql
        Dim query = Sc.CreateFS012_01GetHikidashiOrderTaHinsyuQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", kumitateDate))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    Public Function GetCutData(ByVal connection As SqlConnection, ByVal cadZumenNo As EnumerableRowCollection) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS012_01GetCutDataQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'paramQuery = Lc.ReturnDBParam(cadZumenNo, "@cadZumenNo")

        'SQL文のバインド変数箇所に値を設定する
        'query.Replace("@REPLACE0", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        'command = Lc.ReturnDBParamValue(cadZumenNo, "@cadZumenNo", command, "cad_drawing_no")

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    Public Function GetDaboZumenData(ByVal connection As SqlConnection, ByVal cadZumenNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS012_01GetDaboZumenDataQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", cadZumenNo))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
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
            'リソース解放
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        Return rpDataset
    End Function

    ''' <summary>
    ''' FL003出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL003Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal orderList As EnumerableRowCollection,
                                  ByVal misyoriFlg As Boolean,
                                  ByVal reprintCheck As Int32) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL003QueryForFs012()


        'パラメータに渡す値を紐付ける
        Dim reprintStr As String = "''"
        If (reprintCheck = 1) Then
            reprintStr = "再"
        End If

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        paramQuery = Lc.ReturnDBParam(orderList, "@OrderNo")

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE0", paramQuery.ToString)
        query.Replace("@REPLACE1", reprintStr)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        command = Lc.ReturnDBParamValue(orderList, "@OrderNo", command, "order_no")

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL003Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL003Dt")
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
        Lc.AddCheckDigit(rpDataset, "FL003Dt", "order_no", "order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset
    End Function

    ''' <summary>
    ''' FS005_01扉番地リスト印刷日時の更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNoList"></param>
    Public Sub UpdateFS012_01UpdateOrderStatusFor15(ByVal connection As SqlConnection, ByVal orderNoList As EnumerableRowCollection, ByVal tName As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS012_01UpdateOrderStatusFor15Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            If orderNoList.Cast(Of DataRow).Count() > 0 Then
                '取得したSQL文にパラメータを追加する
                Dim paramQuery As New System.Text.StringBuilder()

                paramQuery = Lc.ReturnDBParam(orderNoList, "@OrderNo")

                'SQL文のバインド変数箇所に値を設定する
                query.Replace("@REPLACE0", paramQuery.ToString)
                '更新者設定
                Dim dTime As String = DateTime.Now.ToString         '現在日付時刻取得
                query.Replace("@REPLACE1", "'" & dTime & "'")   '更新日時
                query.Replace("@REPLACE2", "'" & tName & "'")   '更新ユーザID（入力：端末名）

                command.CommandText = query.ToString
                'パラメータに渡す値を紐付ける
                command = Lc.ReturnDBParamValue(orderNoList, "@OrderNo", command, "order_no")
                command.ExecuteNonQuery()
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
            connection.Close()
        End Try

    End Sub
End Class
