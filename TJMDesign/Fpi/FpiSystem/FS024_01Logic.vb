Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS024_01Logic

    ''' <summary>
    ''' FR028出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="shukkaDate"></param>
    ''' <param name="kouteiLabel"></param>
    ''' <returns></returns>
    Public Function CreateFR028Dataset(ByVal connection As SqlConnection, ByVal seisanDate As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS024_01Sql = New FS024_01Sql
        Dim query = Sc.CreateFR028Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE", seisanDate))
        End With


        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR028Ds")
        Dim rpDataset2 As DataSet = New DataSet("FR028Ds")
        Dim rpDataset2List As EnumerableRowCollection

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR028Dt")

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
        Lc.AddCheckDigit(rpDataset, "FR028Dt", "order_no", "order_no_cd")
        Lc.AddCheckDigit(rpDataset, "FR028Dt", "sink_order_no", "sink_order_no_cd")

        'データセット構造コピー
        rpDataset2 = rpDataset.Clone

        ' 重複オーダーを削除
        For Each row As DataRow In rpDataset.Tables("FR028Dt").Rows
            '存在確認
            rpDataset2List = From en In rpDataset2.Tables("FR028Dt").AsEnumerable() Select en
            '既に同じオーダーNoデータがある場合、追加しない
            If Not rpDataset2List.Cast(Of DataRow).Any(Function(x) x.Field(Of String)("order_no") = row("order_no").ToString) Then
                rpDataset2.Tables("FR028Dt").ImportRow(row)
            End If
        Next

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset2

    End Function



End Class
