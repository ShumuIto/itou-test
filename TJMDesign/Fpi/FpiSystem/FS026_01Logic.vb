Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS026_01Logic

    ''' <summary>
    ''' FS026_01出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="inputs"></param>
    ''' <returns></returns>
    Public Function CreateFS026_01Dataset(ByVal connection As SqlConnection, ByVal Shiiresaki As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_01Sql = New FS026_01Sql
        Dim sqlQuery = Sc.CreateFS026_01_Query()

        'WHERE句を設定する
        Dim sWhere As String = String.Empty
        If Not Shiiresaki.Equals("") Then
            sWhere = "WHERE k.shiiresaki_code = '" & Shiiresaki & "'"
        End If
        sqlQuery.Replace("@REPLACE", sWhere)

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim fmDataset As DataSet = New DataSet("FS026_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(fmDataset, "FS026_01Dt")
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
    ''' 仕入先のデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns>bumonDataset</returns>
    Public Function ReturnShiiresakiDt(ByVal connection As SqlConnection, ByVal ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS026_01Sql = New FS026_01Sql
        Dim query = Sc.CreateFS026_01ShiiresakiQuery()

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
            sDataAdapter.Fill(ds, "FS026_01ShiiresakiDt")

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
        Dim InsertRow As DataRow = ds.Tables("FS026_01ShiiresakiDt").NewRow
        ds.Tables("FS026_01ShiiresakiDt").Rows.InsertAt(InsertRow, 0)

        Return ds

    End Function
End Class
