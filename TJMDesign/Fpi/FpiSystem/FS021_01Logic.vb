Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS021_01Logic

    ''' <summary>
    ''' FS021_01出力用のDataSet実装(受注残リスト)
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <param name="reserchFlg">再検索時はtrue,初回検索時はfalse</param>
    ''' <returns></returns>
    Public Function CreateFS021_01Dataset(ByVal connection As SqlConnection, ByVal inputs As FS021_01Inputs) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS021_01Sql = New FS021_01Sql
        Dim sqlQuery = Sc.CreateFS021_01Query()

        If inputs.input_status = 1 Then
            sqlQuery.Replace("@REPLACE1", "'済'")
            sqlQuery.Replace("@REPLACE2", "AND so1.order_status>='15'")
            sqlQuery.Replace("@REPLACE4", "")
        Else
            sqlQuery.Replace("@REPLACE1", "'未'")
            sqlQuery.Replace("@REPLACE2", "")
            sqlQuery.Replace("@REPLACE4", "H1.sf_order_no,H1.order_date,H1.shukka_date,")
        End If


        '---サブクエリのWhere句を追加する---
        'SQL文のバインド変数箇所に値を設定する
        Dim paramSubQuery As New System.Text.StringBuilder()

        'Where句条件の有無・「AND」を付ける判定
        Dim subQuery As New System.Text.StringBuilder()
        Dim inputsSubFlg As Boolean = False

        If Not (inputs.sales_order_no.Equals("")) Then
            '受注番号
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.sales_order_no, "H1.sales_order_no='{0}'")
        End If
        If Not (inputs.sf_order_no.Equals("")) Then
            '注文番号
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.sf_order_no, "H1.sf_order_no='{0}'")
        End If
        If Not (inputs.order_date.Equals("")) Then
            '受注日
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.order_date, "H1.order_date='{0}'")
        End If
        If Not (inputs.shukka_date.Equals("")) Then
            '出荷日
            AddLineToParamQuery(paramSubQuery, inputsSubFlg, inputs.shukka_date, "H1.shukka_date='{0}'")
        End If

        With subQuery
            If (inputsSubFlg) Then
                .Append(paramSubQuery.ToString)
                .Append("AND ")
            End If
            If inputs.input_status = 1 Then
                .AppendLine("EXISTS(")
                .AppendLine("SELECT wo.order_no")
                .AppendLine("FROM t_worktop_info_oya wo")
                .AppendLine("WHERE wo.order_no = OYA.order_no)")
                .AppendLine("AND EXISTS (SELECT wi.input_status FROM t_worktop_info_ko wi ")
                .Append("WHERE wi.order_no=KO.order_no)")
            Else
                .AppendLine("NOT EXISTS (SELECT wi.input_status FROM t_worktop_info_ko wi ")
                .Append("WHERE wi.order_no=KO.order_no)")
            End If
        End With
        sqlQuery.Replace("@REPLACE3", subQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        command.CommandTimeout = 300

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS021_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS021_01Dt")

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
Public Class FS021_01Inputs
    ''' <summary>
    ''' 受注番号
    ''' </summary>
    Public Property sales_order_no As String
    ''' <summary>
    ''' 注文番号
    ''' </summary>
    Public Property sf_order_no As String
    ''' <summary>
    ''' 受注日
    ''' </summary>
    Public Property order_date As String
    ''' <summary>
    ''' 出荷日
    ''' </summary>
    Public Property shukka_date As String
    ''' <summary>
    ''' 登録状況
    ''' </summary>
    Public Property input_status As String

End Class