Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS014_03Logic

    ''' <summary>
    ''' FS014_03明細出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="kubun">区分</param>
    ''' <returns></returns>
    Public Function CreateFS014_03Dataset(ByVal connection As SqlConnection,
                                          ByVal seisanDate As String,
                                          ByVal seisanCycle As String,
                                          ByVal kubun As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS014_03Sql = New FS014_03Sql
        Dim query = Sc.CreateFS014_03MeisaiQuery()

        Dim ec As EnumCommon = New EnumCommon
        Select Case kubun
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F1)
                query.Replace("@REPLACE2", "AND fs014_kubun = '1'")
                query.Replace("@REPLACE3", "AND s.order_status > '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F2)
                query.Replace("@REPLACE2", "AND fs014_kubun = '2'")
                query.Replace("@REPLACE3", "AND s.order_status > '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F3)
                query.Replace("@REPLACE2", "AND fs014_kubun = '3'")
                query.Replace("@REPLACE3", "AND s.order_status > '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F4)
                query.Replace("@REPLACE2", "AND (fs014_kubun = '4' AND NOT (fs014_kubun3 = '9' AND s.parts_group_code = 'PSEH'))")
                query.Replace("@REPLACE3", "AND s.order_status > '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F5)
                query.Replace("@REPLACE2", "AND fs014_kubun = '5'")
                query.Replace("@REPLACE3", "AND s.order_status > '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F6)
                query.Replace("@REPLACE2", "AND fs014_kubun = '6'")
                query.Replace("@REPLACE3", "AND s.order_status > '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F7)
                query.Replace("@REPLACE2", "AND (fs014_kubun = '7'  AND NOT(fs014_kubun3 = '10' AND s.parts_group_code = 'PSEH')) AND (ko_bumon_code IN ('1819','0210') OR (NOT(ko_bumon_code IN('1819','0210')) AND RIGHT(s.sunpou_shiyou,3)<>'X16'))")
                query.Replace("@REPLACE3", "AND s.order_status > '10'  ")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F8)
                query.Replace("@REPLACE2", "AND (fs014_kubun2 = '8' AND fs014_kubun3 <> '10') AND RIGHT(s.sunpou_shiyou,3)='X16'")
                query.Replace("@REPLACE3", "AND s.order_status > '10'")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F9)
                query.Replace("@REPLACE2", "AND (fs014_kubun = '4' AND fs014_kubun3 = '9')")
                query.Replace("@REPLACE3", "AND s.order_status > '10' AND s.parts_group_code = 'PSEH' ")
            Case ec.returnFS014KubunToName(EnumCommon.FS014KUBUN.F10)
                query.Replace("@REPLACE2", "AND (fs014_kubun = '7' AND fs014_kubun2 = '8' AND fs014_kubun3 = '10')")
                query.Replace("@REPLACE3", "AND s.order_status > '10' AND s.parts_group_code = 'PSEH' ")

        End Select

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", seisanDate))
            .Add(New SqlParameter("@REPLACE1", seisanCycle))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet("FS014_03Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset, "FS014_03Dt")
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

        '正常終了した場合は、データセットを返す
        Return dataset

    End Function
End Class

