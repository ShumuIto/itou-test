Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS004_01Logic

    ''' <summary>
    ''' FS004_01出力用のDataSet実装(受注番号用)
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <param name="reserchFlg">再検索時はtrue,初回検索時はfalse</param>
    ''' <returns></returns>
    Public Function CreateFS004_01_1Dataset(ByVal connection As SqlConnection, ByVal inputs As FS004_01Inputs, ByVal reserchFlg As Boolean) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS004_01_1Query()

        '---サブクエリのWhere句を追加する---
        'SQL文のバインド変数箇所に値を設定する
        Dim paramSubQuery As New System.Text.StringBuilder()

        'Where句条件の有無・「AND」を付ける判定
        Dim subQuery As New System.Text.StringBuilder()
        Dim inputsSubFlg As Boolean = False

        If Not (inputs.order_status.Equals("")) Then
            'ｵｰﾀﾞｰ状況
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.order_status, "order_status LIKE '%{0}%'")
        End If
        If Not (inputs.ek_no.Equals("")) Then
            '規格外番号
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.ek_no, "ek_no LIKE '%{0}%'")
        End If
        If (reserchFlg) Then
            If Not (inputs.location_no.Equals("")) Then
                '一時置場
                AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.location_no, "location_no LIKE '%{0}%'")
            End If
        End If

        With subQuery
            If (inputsSubFlg) Then
                .AppendLine("WHERE")
                .AppendLine(paramSubQuery.ToString)
            End If
        End With

        sqlQuery.Replace("@REPLACE", subQuery.ToString)

        '---Where句を追加する---
        Dim paramQuery As New System.Text.StringBuilder()

        'Where句条件の有無・「AND」を付ける判定
        Dim inputsFlg As Boolean = False

        If Not (inputs.sales_order_no.Equals("")) Then
            '受注番号
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.sales_order_no, "soh.sales_order_no LIKE '%{0}%'")
        End If
        If (reserchFlg) Then
            If Not (inputs.tyuumon_no.Equals("")) Then
                '注文番号
                AddLineToParamQuery(paramQuery, inputsFlg, inputs.tyuumon_no, "soh.sf_order_no LIKE '%{0}%'")
            End If
        End If
        If Not (inputs.tenpo_code.Equals("")) Then
            '店舗ｺｰﾄﾞ
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.tenpo_code, "soh.tenpo_code LIKE '%{0}%'")
        End If
        If Not (inputs.tenpo_name.Equals("")) Then
            '店舗名
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.tenpo_name, "soh.tenpo_name LIKE '%{0}%'")
        End If
        If Not (inputs.order_date.Equals("")) Then
            '受注日
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.order_date, "soh.order_date = '{0}'")
        End If
        If Not (inputs.shukka_date.Equals("")) Then
            '出荷日
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.shukka_date, "soh.shukka_date = '{0}'")
        End If

        '※検索条件に「商品コード」「品番」「品名」のいずれかが入力されている場合のみ
        If Not (inputs.item_no.Equals("") And inputs.order_item_code.Equals("") And inputs.item_name.Equals("")) Then

            '---サブクエリのWhere句を追加する---
            'SQL文のバインド変数箇所に値を設定する
            Dim innerQuery As New System.Text.StringBuilder()
            Dim paramInnerQuery As New System.Text.StringBuilder()

            With innerQuery
                .AppendLine("soh.sales_order_no IN (")
                .AppendLine("  SELECT sales_order_no")
                .AppendLine("  FROM t_sales_order_meisai som")
                .AppendLine("  WHERE")
                .AppendLine("  {0}")
                .AppendLine("  )")
            End With

            'Where句条件の有無・「AND」を付ける判定
            Dim inputsInnerFlg As Boolean = False

            If Not (inputs.item_no.Equals("")) Then
                '商品ｺｰﾄﾞ
                AddLineToParamQuery(paramInnerQuery, inputsInnerFlg, inputs.item_no, "som.item_no LIKE '%{0}%'")
            End If
            If Not (inputs.order_item_code.Equals("")) Then
                '品番
                AddLineToParamQuery(paramInnerQuery, inputsInnerFlg, inputs.order_item_code, "som.order_item_code LIKE '%{0}%'")
            End If
            If Not (inputs.item_name.Equals("")) Then
                '品名
                AddLineToParamQuery(paramInnerQuery, inputsInnerFlg, inputs.item_name, "som.item_name LIKE '%{0}%'")
            End If

            AddLineToParamQuery(paramQuery, inputsFlg, paramInnerQuery.ToString, innerQuery.ToString)
        End If

        If Not (inputs.line_code.Equals("")) Then
            'ﾗｲﾝ
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.line_code, "soh.line_code LIKE '%{0}%'")
        End If
        If Not (inputs.line_color_name.Equals("")) Then
            'ﾗｲﾝｶﾗｰ名称
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.line_color_name, "lc.line_color_name LIKE '%{0}%'")
        End If
        If Not (inputs.order_subject.Equals("")) Then
            '物件名
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.order_subject, "soh.order_subject LIKE '%{0}%'")
        End If
        If Not (inputs.delivery_note.Equals("")) Then
            '出荷情報
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.delivery_note, "soh.delivery_note LIKE '%{0}%'")
        End If
        If Not (inputs.sales_tantou_code.Equals("")) Then
            '担当者コード
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.sales_tantou_code, "soh.sales_tantou_code LIKE '%{0}%'")
        End If
        If Not (inputs.sales_tantou_name.Equals("")) Then
            '担当者名
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.sales_tantou_name, "soh.sales_tantou_name LIKE '%{0}%'")
        End If
        If Not (inputs.cargo_no.Equals("")) Then
            'ｶｺﾞ車No
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.cargo_no, "soh.cargo_no LIKE '%{0}%'")
        End If

        '---Where句条件がある場合は文字列を追加する---
        With sqlQuery
            If (inputsFlg) Then
                .AppendLine("WHERE")
                .AppendLine(paramQuery.ToString)
            End If
            .Append("ORDER BY soh.sales_order_no")
        End With

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS004_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS004_01Dt")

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
    ''' FS004_01出力用のDataSet実装(注文番号用)
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <returns></returns>
    Public Function CreateFS004_01_2Dataset(ByVal connection As SqlConnection, ByVal inputs As FS004_01Inputs) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery = Sc.CreateFS004_01_2Query()

        '---サブクエリのWhere句を追加する---
        'SQL文のバインド変数箇所に値を設定する
        Dim paramSubQuery As New System.Text.StringBuilder()

        '---Where句条件の有無・「AND」を付ける判定---
        Dim subQuery As New System.Text.StringBuilder()
        Dim inputsSubFlg As Boolean = False

        If Not (inputs.order_status.Equals("")) Then
            'ｵｰﾀﾞｰ状況
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.order_status, "order_status LIKE '%{0}%'")
        End If
        If Not (inputs.ek_no.Equals("")) Then
            '規格外番号
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.ek_no, "ek_no LIKE '%{0}%'")
        End If
        If Not (inputs.location_no.Equals("")) Then
            '一時置場
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.location_no, "location_no LIKE '%{0}%'")
        End If

        With subQuery
            If (inputsSubFlg) Then
                .AppendLine("WHERE")
                .Append(paramSubQuery.ToString)
            End If
        End With

        sqlQuery.Replace("@REPLACE", subQuery.ToString)

        '---Where句を追加する---
        Dim paramQuery As New System.Text.StringBuilder()

        'Where句条件の有無・「AND」を付ける判定
        Dim inputsFlg As Boolean = False

        If Not (inputs.sales_order_no.Equals("")) Then
            '受注番号
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.sales_order_no, "soh.sales_order_no LIKE '%{0}%'")
        End If
        If Not (inputs.tyuumon_no.Equals("")) Then
            '注文番号
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.tyuumon_no, "soh.sf_order_no LIKE '%{0}%'")
        End If
        If Not (inputs.tenpo_code.Equals("")) Then
            '店舗ｺｰﾄﾞ
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.tenpo_code, "soh.tenpo_code LIKE '%{0}%'")
        End If
        If Not (inputs.tenpo_name.Equals("")) Then
            '店舗名
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.tenpo_name, "soh.tenpo_name LIKE '%{0}%'")
        End If
        If Not (inputs.order_date.Equals("")) Then
            '受注日
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.order_date, "soh.order_date = '{0}'")
        End If
        If Not (inputs.shukka_date.Equals("")) Then
            '出荷日
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.shukka_date, "soh.shukka_date = '{0}'")
        End If

        '※検索条件に「商品コード」「品番」「品名」のいずれかが入力されている場合のみ
        If Not (inputs.item_no.Equals("") And inputs.order_item_code.Equals("") And inputs.item_name.Equals("")) Then

            '---サブクエリのWhere句を追加する---
            'SQL文のバインド変数箇所に値を設定する
            Dim innerQuery As New System.Text.StringBuilder()
            Dim paramInnerQuery As New System.Text.StringBuilder()

            With innerQuery
                .AppendLine("soh.sales_order_no IN (")
                .AppendLine("  SELECT sales_order_no")
                .AppendLine("  FROM t_sales_order_meisai som")
                .AppendLine("  WHERE")
                .AppendLine("  {0}")
                .AppendLine("  )")
            End With

            'Where句条件の有無・「AND」を付ける判定
            Dim inputsInnerFlg As Boolean = False

            If Not (inputs.item_no.Equals("")) Then
                '商品ｺｰﾄﾞ
                AddLineToParamQuery(paramInnerQuery, inputsInnerFlg, inputs.item_no, "som.item_no LIKE '%{0}%'")
            End If
            If Not (inputs.order_item_code.Equals("")) Then
                '品番
                AddLineToParamQuery(paramInnerQuery, inputsInnerFlg, inputs.order_item_code, "som.order_item_code LIKE '%{0}%'")
            End If
            If Not (inputs.item_name.Equals("")) Then
                '品名
                AddLineToParamQuery(paramInnerQuery, inputsInnerFlg, inputs.item_name, "som.item_name LIKE '%{0}%'")
            End If

            AddLineToParamQuery(paramQuery, inputsFlg, paramInnerQuery.ToString, innerQuery.ToString)
        End If

        If Not (inputs.line_code.Equals("")) Then
            'ﾗｲﾝ
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.line_code, "soh.line_code LIKE '%{0}%'")
        End If
        If Not (inputs.line_color_name.Equals("")) Then
            'ﾗｲﾝｶﾗｰ名称
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.line_color_name, "lc.line_color_name LIKE '%{0}%'")
        End If
        If Not (inputs.order_subject.Equals("")) Then
            '物件名
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.order_subject, "soh.order_subject LIKE '%{0}%'")
        End If
        If Not (inputs.delivery_note.Equals("")) Then
            '出荷情報
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.delivery_note, "soh.delivery_note LIKE '%{0}%'")
        End If
        If Not (inputs.sales_tantou_code.Equals("")) Then
            '担当者コード
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.sales_tantou_code, "soh.sales_tantou_code LIKE '%{0}%'")
        End If
        If Not (inputs.sales_tantou_name.Equals("")) Then
            '担当者名
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.sales_tantou_name, "soh.sales_tantou_name LIKE '%{0}%'")
        End If
        If Not (inputs.cargo_no.Equals("")) Then
            'ｶｺﾞ車No
            AddLineToParamQuery(paramQuery, inputsFlg, inputs.cargo_no, "soh.cargo_no LIKE '%{0}%'")
        End If

        '---Where句条件がある場合は文字列を追加する---
        With sqlQuery
            If (inputsFlg) Then
                .AppendLine("WHERE")
                .Append(paramQuery.ToString)
            End If
            .AppendLine("GROUP BY")
            .AppendLine("  soh.sf_order_no,")
            .AppendLine("  soh.tenpo_name,")
            .AppendLine("  soh.order_subject")
            .AppendLine("ORDER BY")
            .AppendLine("  soh.sf_order_no")
        End With

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS004_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS004_01Dt")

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

End Class

''' <summary>
''' 入力フォーム用クラス
''' </summary>
Public Class FS004_01Inputs
    ''' <summary>
    ''' 受注番号
    ''' </summary>
    Public Property sales_order_no As String
    ''' <summary>
    ''' 注文番号
    ''' </summary>
    Public Property tyuumon_no As String
    ''' <summary>
    ''' 店舗コード
    ''' </summary>
    Public Property tenpo_code As String
    ''' <summary>
    ''' 店舗名
    ''' </summary>
    Public Property tenpo_name As String
    ''' <summary>
    ''' オーダー状況
    ''' </summary>
    Public Property order_status As String
    ''' <summary>
    ''' 受注日
    ''' </summary>
    Public Property order_date As String
    ''' <summary>
    ''' 出荷日
    ''' </summary>
    Public Property shukka_date As String
    ''' <summary>
    ''' 商品コード
    ''' </summary>
    Public Property item_no As String
    ''' <summary>
    ''' 品番
    ''' </summary>
    Public Property order_item_code As String
    ''' <summary>
    ''' 品名
    ''' </summary>
    Public Property item_name As String
    ''' <summary>
    ''' ライン
    ''' </summary>
    Public Property line_code As String
    ''' <summary>
    ''' ラインカラー名称
    ''' </summary>
    Public Property line_color_name As String
    ''' <summary>
    ''' 規格外番号
    ''' </summary>
    Public Property ek_no As String
    ''' <summary>
    ''' 一時置場
    ''' </summary>
    Public Property location_no As String
    ''' <summary>
    ''' 物件名
    ''' </summary>
    Public Property order_subject As String
    ''' <summary>
    ''' 出荷情報
    ''' </summary>
    Public Property delivery_note As String
    ''' <summary>
    ''' 担当者コード
    ''' </summary>
    Public Property sales_tantou_code As String
    ''' <summary>
    ''' 担当者名
    ''' </summary>
    Public Property sales_tantou_name As String
    ''' <summary>
    ''' ｶｺﾞ車No
    ''' </summary>
    Public Property cargo_no As String
End Class