Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS003_01Logic

    ''' <summary>
    ''' FS003_01出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <returns></returns>
    Public Function CreateFS003_01Dataset(ByVal connection As SqlConnection, ByVal inputs As FS003_01Inputs) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS003_01Query()

        '入力情報に応じてSQL・バインド変数、及びパラメータを設定する

        'Where句を追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'Where句条件の有無・「AND」を付ける判定
        Dim inputsFlg As Boolean = False

        If Not (inputs.order_no.Equals("")) Then
            'オーダーNo
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.order_no, "S.order_no = '{0}'")
        End If
        If Not (inputs.tyuumon_no.Equals("")) Then
            '注文番号
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.tyuumon_no, "J.sf_order_no = '{0}'")
        End If
        If Not (inputs.shukka_date.Equals("")) Then
            '出荷日
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.shukka_date, "J.shukka_date = '{0}'")
        End If
        If Not (inputs.sales_order_no.Equals("")) Then
            '受注番号
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.sales_order_no, "S.sales_order_no = '{0}'")
        End If
        If Not (inputs.item_no.Equals("")) Then
            '品目番号
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.item_no, "S.item_no = '{0}'")
        End If
        If Not (inputs.item_name.Equals("")) Then
            '品名
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.item_name, "S.item_name LIKE '%{0}%'")
        End If
        If Not (inputs.location_no.Equals("")) Then
            '一時置場
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.location_no, "S.location_no = '{0}'")
        End If
        If Not (inputs.order_status.Equals("")) Then
            'オーダー状態
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.order_status, "S.order_status = '{0}'")
        End If
        If Not (inputs.bumon_code.Equals("")) Then
            '部門コード
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.bumon_code, "S.bumon_code = '{0}'")
        End If
        If Not (inputs.oya_order_no.Equals("")) Then
            '参照番号
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.oya_order_no, "S.oya_order_no = '{0}'")
        End If
        If Not (inputs.ek_no.Equals("")) Then
            '規格外番号
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.ek_no, "S.ek_no = '{0}'")
        End If
        If Not (inputs.LineCode.Equals("")) Then
            'ラインコード
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.LineCode, "J.line_code = '{0}'")
        End If
        If Not (inputs.LineColorNo.Equals("")) Then
            'ラインカラーNo
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.LineColorNo, "J.line_color_no = '{0}'")
        End If

        'Where句条件がある場合は文字列を追加する
        With sqlQuery
            If (inputsFlg) Then
                .AppendLine("WHERE")
                .AppendLine(paramQuery.ToString)
            End If
            .Append("ORDER BY S.order_no")
        End With

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS003_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS003_01Dt")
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
    ''' SQL文のWhere句条件行の生成処理
    ''' lineStringは変数を埋め込む為、変数部分を「{0}」と置き換えること
    ''' </summary>
    ''' <param name="query">全行格納用StringBuilder(参照渡し)</param>
    ''' <param name="inputsFlg">Where句条件の有無・「AND」を付ける判定(参照渡し)</param>
    ''' <param name="inputValue">行の変数値</param>
    ''' <param name="lineString">行全体の固定値</param>
    Private Sub AddLineToParamQuery(ByRef query As System.Text.StringBuilder,
                               ByRef inputsFlg As Boolean,
                               ByVal inputValue As String,
                               ByVal lineString As String)
        With query
            'Where句条件が既にある場合は、行先頭にANDを付ける
            If (inputsFlg) Then
                .Append("AND ")
            Else
                inputsFlg = True
            End If
            '参照渡しのStringBuilderに行を追加する
            .AppendLine(String.Format(lineString, inputValue))
        End With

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
        Dim query = Sc.CreateFS003_01BumonCodeQuery()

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
            sDataAdapter.Fill(ds, "FS003_01BumonDt")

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

        'データの先頭に空白を追加する。
        Dim InsertRow As DataRow = ds.Tables("FS003_01BumonDt").NewRow
        ds.Tables("FS003_01BumonDt").Rows.InsertAt(InsertRow, 0)

        Return ds

    End Function

    ''' <summary>
    ''' ライン情報のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>lineDataset</returns>
    Public Function ReturnLineColor(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS003_01LineQuery()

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
            sDataAdapter.Fill(ds, "FS003_01LineDt")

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

        'データの先頭に空白を追加する。
        Dim InsertRow As DataRow = ds.Tables("FS003_01LineDt").NewRow
        ds.Tables("FS003_01LineDt").Rows.InsertAt(InsertRow, 0)

        Return ds

    End Function
End Class

''' <summary>
''' 入力フォーム用クラス
''' </summary>
Public Class FS003_01Inputs
    ''' <summary>
    ''' オーダーNo
    ''' </summary>
    Public Property order_no As String
    ''' <summary>
    ''' 注文番号
    ''' </summary>
    Public Property tyuumon_no As String
    ''' <summary>
    ''' 出荷日
    ''' </summary>
    Public Property shukka_date As String
    ''' <summary>
    ''' 受注番号
    ''' </summary>
    Public Property sales_order_no As String
    ''' <summary>
    ''' 品目番号
    ''' </summary>
    Public Property item_no As String
    ''' <summary>
    ''' 品名
    ''' </summary>
    Public Property item_name As String
    ''' <summary>
    ''' 一時置場
    ''' </summary>
    Public Property location_no As String
    ''' <summary>
    ''' オーダー状態
    ''' </summary>
    Public Property order_status As String
    ''' <summary>
    ''' 部門コード
    ''' </summary>
    Public Property bumon_code As String
    ''' <summary>
    ''' 参照番号
    ''' </summary>
    Public Property oya_order_no As String
    ''' <summary>
    ''' 規格外番号
    ''' </summary>
    Public Property ek_no As String
    ''' <summary>
    ''' ラインコード
    ''' </summary>
    Public Property LineCode As String
    ''' <summary>
    ''' ラインカラーNo
    ''' </summary>
    Public Property LineColorNo As String

End Class