Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS023_01Logic

    ''' <summary>
    ''' FS023_01出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <returns></returns>
    Public Function CreateFS023_01Dataset(ByVal connection As SqlConnection, ByVal inputs As FS023_01Inputs) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS023_01Sql = New FS023_01Sql
        Dim sqlQuery = Sc.CreateFS023_01_Query()

        '入力情報に応じてSQL・バインド変数、及びパラメータを設定する

        'Where句を追加する
        Dim paramQuery As New System.Text.StringBuilder()

        'Where句条件の有無・「AND」を付ける判定
        Dim inputsFlg As Boolean = False
        '受注日
        AddLineToParamQuery(paramQuery, inputsFlg, True, inputs.shukka_date, "SOH.shukka_date = '{0}'")

        'Where句条件がある場合は文字列を追加する
        With sqlQuery
            If (inputsFlg) Then
                .AppendLine("WHERE")
                .AppendLine(paramQuery.ToString)
            End If
            .Append("ORDER BY H.haisha_no ")
        End With

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS023_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS023_01Dt")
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
    ''' <param name="repValue">変数の埋め込みを行うか？</param>
    ''' <param name="inputValue">行の変数値</param>
    ''' <param name="lineString">行全体の固定値</param>
    Private Sub AddLineToParamQuery(ByRef query As System.Text.StringBuilder,
                               ByRef inputsFlg As Boolean,
                               ByVal repValue As Boolean,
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
            If repValue Then
                .AppendLine(String.Format(lineString, inputValue))
            Else
                .AppendLine(lineString)
            End If
        End With

    End Sub
End Class

''' <summary>
''' 入力フォーム用クラス
''' </summary>
Public Class FS023_01Inputs
    ''' <summary>
    ''' 出荷日
    ''' </summary>
    Public Property shukka_date As String
End Class