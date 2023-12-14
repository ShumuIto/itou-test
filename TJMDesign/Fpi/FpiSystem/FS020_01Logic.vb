Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon


Public Class FS020_01Logic

    ''' <summary>
    ''' 入力されたオーダーNoから、sf_order_noを取得する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetSfOrderNo(ByVal connection As SqlConnection, ByVal orderNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS020_01Sql = New FS020_01Sql
        Dim sqlquery = Sc.CreateFS020_01GetOrderNo()

        '入力オーダー番号
        sqlquery.Replace("@REPLACE", "'" & orderNo & "'")

        'データコマンドを作成
        Dim command As New SqlCommand(sqlquery.ToString, connection)

        'データセットを定義
        Dim lpdataset As DataSet = New DataSet

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(lpdataset)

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

        Return lpdataset

    End Function


    ''' <summary>
    ''' 入力されたオーダーNo.に関する情報を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetOrderNoInfo(ByVal connection As SqlConnection, ByVal orderNo As String) As FS001_01Inputs
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS001_01Sql = New FS001_01Sql
        Dim query = Sc.CreateFS001_01GetOrderNoQuery()


        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", "'" & orderNo & "'")     'オーダーNo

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

        Dim result As FS001_01Inputs = New FS001_01Inputs
        If (dataset.Tables(0).Rows.Count > 0) Then
            '戻り値がある場合は空文字以外を設定する
            result.order_no = dataset.Tables(0).Rows(0).Field(Of String)("order_no")
            result.oya_order_no = dataset.Tables(0).Rows(0).Field(Of String)("oya_order_no")
            result.order_status = dataset.Tables(0).Rows(0).Field(Of String)("order_status")
            result.last_update_time = dataset.Tables(0).Rows(0).Field(Of DateTime)("last_update_time")
            result.last_update_user_id = dataset.Tables(0).Rows(0).Field(Of String)("last_update_user_id")
            result.sales_order_no = dataset.Tables(0).Rows(0).Field(Of String)("sales_order_no")
        End If

        Return result

    End Function



End Class
