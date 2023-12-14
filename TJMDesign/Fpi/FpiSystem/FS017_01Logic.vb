Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS017_01Logic

    Public Function CreateFR030Dataset(ByVal connection As SqlConnection, ByVal dateBegin As DateTime, ByVal dateEnd As DateTime) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS017_01Sql = New FS017_01Sql
        Dim query = Sc.CreateFR030Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)
        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", dateBegin))
            .Add(New SqlParameter("@REPLACE1", dateEnd))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FR030Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FR030Dt")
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
        Lc.AddCheckDigit(rpDataset, "FR030Dt", "haisha_no", "qr_haisha_no")                       '配送NO
        Lc.AddCheckDigit(rpDataset, "FR030Dt", "aspapanets_haisha_no", "qr_papanets_haisha_no")   'パパネッツ

        '正常終了した場合は、Form処理にデータセットを返す
        Return rpDataset

    End Function


End Class
