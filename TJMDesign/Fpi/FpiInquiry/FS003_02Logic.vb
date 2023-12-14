Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS003_02Logic

    ''' <summary>
    ''' FS003_02初期出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function CreateFS003_02Dataset(ByVal connection As SqlConnection, ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS003_02Query()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            .Append(String.Concat("@OrderNo"))
        End With

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@OrderNo", orderNo))
        End With

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS003_02Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS003_02Dt")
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
    ''' FS003_02更新用の処理実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs">明細画面入力値</param>
    ''' <param name="orderNo">更新対象のオーダーNo</param>
    Public Sub UpdateFS003_02(ByVal connection As SqlConnection, ByVal inputs As FS003_02Inputs, ByVal orderNo As String)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS003_02UpdateQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", inputs.item_name))
            .Add(New SqlParameter("@REPLACE1", inputs.bumon_code))
            .Add(New SqlParameter("@REPLACE2", inputs.ek_no))
            .Add(New SqlParameter("@REPLACE3", inputs.ek_no_2))
            .Add(New SqlParameter("@REPLACE4", inputs.location_no))
            .Add(New SqlParameter("@REPLACE5", inputs.menzai_color_code))
            .Add(New SqlParameter("@REPLACE6", inputs.order_memo_1))
            .Add(New SqlParameter("@REPLACE7", inputs.sunpou_shiyou))
            .Add(New SqlParameter("@REPLACE8", inputs.tani))
            .Add(New SqlParameter("@REPLACE9", inputs.parts_group_code))
            .Add(New SqlParameter("@REPLACE10", inputs.cad_drawing_no))
            .Add(New SqlParameter("@REPLACE11", inputs.cad_drawing_no_sub))
            .Add(New SqlParameter("@REPLACE12", inputs.cut_no))
            .Add(New SqlParameter("@REPLACE13", inputs.door_kako_code))
            .Add(New SqlParameter("@REPLACE14", inputs.hosoku_sunpou))
            .Add(New SqlParameter("@REPLACE15", inputs.mokume_houkou))
            .Add(New SqlParameter("@REPLACE16", inputs.koguchi_color_code))
            .Add(New SqlParameter("@REPLACE17", inputs.order_memo_2))
            .Add(New SqlParameter("@REPLACE18", DateTime.Now))
            .Add(New SqlParameter("@REPLACE19", inputs.last_update_user_id))
            .Add(New SqlParameter("@REPLACE20", orderNo))
        End With

        Try
            'コネクションを開く
            connection.Open()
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
            connection.Close()
        End Try

    End Sub


    ''' <summary>
    ''' 部門コードのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>bumonDataset</returns>
    Public Function ReturnBumonCode(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS003_02BumonCodeQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS003_02BumonDt")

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
    ''' カーケースカラーのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>bumonDataset</returns>
    Public Function ReturnMenzaiColorCode(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS003_02MenzaiColorCodeQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS003_02MenzaiColorDt")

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
    ''' 木口カラーのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>bumonDataset</returns>
    Public Function ReturnKoguchiColorCode(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS003_02KoguchiColorCodeQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command

            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS003_02KoguchiColorDt")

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


End Class

''' <summary>
''' 入力フォーム用クラス
''' </summary>
Public Class FS003_02Inputs
    ''' <summary>
    ''' 品名
    ''' </summary>
    Public Property item_name As String
    ''' <summary>
    ''' 部門コード
    ''' </summary>
    Public Property bumon_code As String
    ''' <summary>
    ''' 規格外番号
    ''' </summary>
    Public Property ek_no As String
    ''' <summary>
    ''' 規格外番号2
    ''' </summary>
    Public Property ek_no_2 As String
    ''' <summary>
    ''' 一時置場
    ''' </summary>
    Public Property location_no As String
    ''' <summary>
    ''' カーケースカラー
    ''' </summary>
    Public Property menzai_color_code As String
    ''' <summary>
    ''' 注記1
    ''' </summary>
    Public Property order_memo_1 As String
    ''' <summary>
    ''' 寸法・仕様
    ''' </summary>
    Public Property sunpou_shiyou As String
    ''' <summary>
    ''' 単位
    ''' </summary>
    Public Property tani As String
    ''' <summary>
    ''' 分類コード
    ''' </summary>
    Public Property parts_group_code As String
    ''' <summary>
    ''' CAD図面番号
    ''' </summary>
    Public Property cad_drawing_no As String
    ''' <summary>
    ''' CAD図面番号Sub
    ''' </summary>
    Public Property cad_drawing_no_sub As String
    ''' <summary>
    ''' カット番号
    ''' </summary>
    Public Property cut_no As String
    ''' <summary>
    ''' 扉加工コード
    ''' </summary>
    Public Property door_kako_code As String
    ''' <summary>
    ''' 補足寸法
    ''' </summary>
    Public Property hosoku_sunpou As String
    ''' <summary>
    ''' 木目方向
    ''' </summary>
    Public Property mokume_houkou As String
    ''' <summary>
    ''' 木口カラー
    ''' </summary>
    Public Property koguchi_color_code As String
    ''' <summary>
    ''' 注記2
    ''' </summary>
    Public Property order_memo_2 As String
    ''' <summary>
    ''' 更新ユーザーID
    ''' </summary>
    Public Property last_update_user_id As String

End Class