Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS035_01Logic

    ''' <summary>
    ''' 数字ハイフン抽出処理
    ''' </summary>
    ''' <param name="str">抽出元文字列</param>
    ''' <returns></returns>
    Private Function ExtractionString(ByVal str As String) As String
        Dim resultStr As System.Text.StringBuilder = New System.Text.StringBuilder()

        '抽出対象の文字
        Dim ckeckStr As String = "01234567890-"

        Dim i As Integer = 0
        '抽出元文字列の文字数分ループし、文字が一致した場合、戻り値の文字列に追加する
        While (i < str.Length)
            If (ckeckStr.IndexOf(str.Substring(i, 1)) >= 0) Then
                resultStr.Append(str.Substring(i, 1))
            End If
            i = i + 1
        End While
        Return resultStr.ToString()
    End Function

    ''' <summary>
    ''' FL015出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns></returns>
    Public Function CreateFL015Dataset(
                                  ByVal connection As SqlConnection,
                                  ByVal HaishaNo As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS035_01Sql = New FS035_01Sql
        Dim query = Sc.CreateFL015Query()
        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", "'" & HaishaNo & "'")      '配車No

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL015Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL015Dt")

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


        '---取得したデータをチェック---
        If rpDataset.Tables("FL015Dt").Rows.Count = 0 Then
            Return rpDataset
        End If

        '---FL015帳票用のデータセット作成---
        'FL015帳票用のデータセット・データテーブルを定義
        Dim ds As DataSet = New DataSet("FL015Ds")
        Dim dt As DataTable = New FL015Ds.FL015DtDataTable

        For Each row As DataRow In rpDataset.Tables("FL015Dt").Rows

            If row("koguchi_su") > 0 Then
                For i As Integer = 1 To row("koguchi_su")
                    Dim dtRow As DataRow
                    dtRow = dt.NewRow
                    'オブジェクトの編集開始
                    dtRow.BeginEdit()
                    dtRow("account_name") = row("account_name")
                    dtRow("name") = row("name")
                    dtRow("koguchi_no") = i
                    dtRow("koguchi_su") = row("koguchi_su")
                    'オブジェクトの編集終了
                    dtRow.EndEdit()
                    'Datatableに追加
                    dt.Rows.Add(dtRow)
                Next
            End If
        Next

        '--DatatableをDetaSetに追加--
        ds.Tables.Add(dt)

        '正常終了した場合は、Form処理にデータセットを返す
        Return ds

    End Function


    ''' <summary>
    ''' 端末ID・工程IDに紐づくマスターテーブル情報を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="terminalId">端末ID</param>
    ''' <param name="kouteiId">工程ID</param>
    ''' <returns></returns>
    Public Function SelTerminalId(ByVal connection As SqlConnection, ByVal terminalId As String, ByVal kouteiId As String) As FS035_01master
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS035_01Sql = New FS035_01Sql
        Dim query = Sc.CreateFS035_01SelTerminalIdQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", terminalId))
            .Add(New SqlParameter("@REPLACE1", kouteiId))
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

        Dim result As FS035_01master = New FS035_01master
        If (dataset.Tables(0).Rows.Count > 0) Then
            '戻り値がある場合は空文字以外を設定する
            result.list_printer_name = dataset.Tables(0).Rows(0).Field(Of String)("list_printer_name")
            result.label_printer_name_1 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_1")
            result.label_printer_name_2 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_2")
            result.label_printer_name_3 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_3")
            result.label_printer_name_4 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_4")
            result.label_printer_name_5 = dataset.Tables(0).Rows(0).Field(Of String)("label_printer_name_5")
            result.order_status = dataset.Tables(0).Rows(0).Field(Of String)("order_status")
            result.oya_order_status = dataset.Tables(0).Rows(0).Field(Of String)("oya_order_status")
            result.location_no_type = dataset.Tables(0).Rows(0).Field(Of String)("location_no_type")
            result.drawing_file_type = dataset.Tables(0).Rows(0).Field(Of String)("drawing_file_type")
            result.print_report_type = dataset.Tables(0).Rows(0).Field(Of String)("print_report_type")
            result.parts_no_label_flag = dataset.Tables(0).Rows(0).Field(Of String)("parts_no_label_flag")
            result.print_order_type = dataset.Tables(0).Rows(0).Field(Of String)("print_order_type")
            result.koutei_name = dataset.Tables(0).Rows(0).Field(Of String)("koutei_name")
            result.door_sign_flag = dataset.Tables(0).Rows(0).Field(Of Boolean)("door_sign_flag")
            result.count_reset_time = dataset.Tables(0).Rows(0).Field(Of String)("count_reset_time")
        End If

        Return result

    End Function


    ''' <summary>
    ''' 詳細明細に関する情報を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo"></param>
    ''' <returns></returns>
    Public Function GetOrderNoMeisai(ByVal connection As SqlConnection, ByVal HaishaNo As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS035_01Sql = New FS035_01Sql
        Dim query = Sc.CreateFS035_01GetOrderNoMeisaiQuery()
        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", "'" & HaishaNo & "'")      '配車No

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet("FS035_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter

        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset, "FS035_01Dt")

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

End Class


''' <summary>
''' 入力情報用クラス
''' </summary>
Public Class FS035_01Inputs
    ''' <summary>
    ''' オーダーNo
    ''' </summary>
    Public Property order_no As String
    ''' <summary>
    ''' 参照番号
    ''' </summary>
    Public Property oya_order_no As String
    ''' <summary>
    ''' オーダー状態
    ''' </summary>
    Public Property order_status As String
    ''' 更新日時
    ''' </summary>
    Public Property last_update_time As String
    ''' 更新ユーザー
    ''' </summary>
    Public Property last_update_user_id As String
    ''' <summary>
    ''' 受注番号
    ''' </summary>
    Public Property sales_order_no As String
    ''' <summary>
    ''' EK番号
    ''' </summary>
    Public Property ek_no As String

End Class


''' <summary>
''' 端末・工程マスタ情報用クラス
''' </summary>
Public Class FS035_01master
    ''' <summary>
    ''' 帳票プリンタ名
    ''' </summary>
    Public Property list_printer_name As String
    ''' <summary>
    ''' ラベルプリンタ名1
    ''' </summary>
    Public Property label_printer_name_1 As String
    ''' <summary>
    ''' ラベルプリンタ名2
    ''' </summary>
    Public Property label_printer_name_2 As String
    ''' <summary>
    ''' ラベルプリンタ名3
    ''' </summary>
    Public Property label_printer_name_3 As String
    ''' <summary>
    ''' ラベルプリンタ名4
    ''' </summary>
    Public Property label_printer_name_4 As String
    ''' <summary>
    ''' ラベルプリンタ名5
    ''' </summary>
    Public Property label_printer_name_5 As String
    ''' <summary>
    ''' オーダー状況（ステータス）
    ''' </summary>
    Public Property order_status As String
    ''' 親オーダー状況（ステータス）
    ''' </summary>
    Public Property oya_order_status As String
    ''' <summary>
    ''' 一時置場採番
    ''' </summary>
    Public Property location_no_type As String
    ''' <summary>
    ''' 図面ファイル起動
    ''' </summary>
    Public Property drawing_file_type As String
    ''' <summary>
    ''' 出力帳票
    ''' </summary>
    Public Property print_report_type As String
    ''' <summary>
    ''' 部材番号ラベル出力フラグ
    ''' </summary>
    ''' <returns></returns>
    Public Property parts_no_label_flag As String
    ''' <summary>
    ''' 出力対象オーダー
    ''' </summary>
    Public Property print_order_type As String
    ''' <summary>
    ''' 工程名（koutei_name）
    ''' </summary>
    Public Property koutei_name As String
    ''' <summary>
    ''' （door_sign_flag）
    ''' </summary>
    Public Property door_sign_flag As String
    ''' <summary>
    ''' （count_reset_time）
    ''' </summary>
    Public Property count_reset_time As String


End Class