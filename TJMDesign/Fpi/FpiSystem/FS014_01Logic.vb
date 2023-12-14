Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS014_01Logic

    ''' <summary>
    ''' FS014_01出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="terminalId">端末ID</param>
    ''' <returns></returns>
    Public Function CreateFS014_01Dataset(ByVal connection As SqlConnection,
                                          ByVal seisanDate As String,
                                          seisanCycle As String,
                                          terminalId As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS014_01Sql = New FS014_01Sql
        Dim query = Sc.CreateFS014_01Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", seisanDate))
            .Add(New SqlParameter("@REPLACE1", seisanCycle))
            .Add(New SqlParameter("@REPLACE2", seisanDate))
            .Add(New SqlParameter("@REPLACE3", seisanCycle))
            .Add(New SqlParameter("@REPLACE4", terminalId))
            .Add(New SqlParameter("@REPLACE5", terminalId))
            .Add(New SqlParameter("@REPLACE6", terminalId))
            .Add(New SqlParameter("@REPLACE7", terminalId))
            .Add(New SqlParameter("@REPLACE8", terminalId))
            .Add(New SqlParameter("@REPLACE9", terminalId))
            .Add(New SqlParameter("@REPLACE10", terminalId))
            .Add(New SqlParameter("@REPLACE11", terminalId))
            .Add(New SqlParameter("@REPLACE12", terminalId))
            .Add(New SqlParameter("@REPLACE13", seisanDate))
            .Add(New SqlParameter("@REPLACE14", seisanCycle))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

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

        '正常終了した場合は、データセットを返す
        Return dataset

    End Function

    ''' <summary>
    ''' FS014_01担当者データグリッドビューDGV用のDataSet実装
    ''' </summary>
    ''' <param name="connection">DB接続</param>
    ''' <returns></returns>
    Public Function CreateFS014_01TantoshaDataset(ByVal connection As SqlConnection) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFS002_01TantoshaQuery()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet("FS002_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(dataset, "TantoshaDGV")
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
    ''' <summary>
    ''' FS014_01 画面遷移時判断用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="kubun">区分:C1～C8</param>
    ''' <returns></returns>
    Public Function GetMikanryosuFS014(ByVal connection As SqlConnection,
                                       ByVal seisanDate As String,
                                       ByVal seisanCycle As String,
                                       ByVal kubun As EnumCommon.FS002KUBUN) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS014_01Sql = New FS014_01Sql

        Dim query As Text.StringBuilder = Nothing
        query = Sc.CreateFS014_01GamenQuery()

        If seisanCycle = "0" Then
            query.Replace("@REPLACE0", "cd.seisan_date<'" & seisanDate & "'")
        Else
            query.Replace("@REPLACE0", "(cd.seisan_date<'" & seisanDate & "' OR (cd.seisan_date='" & seisanDate & "' AND cd.seisan_cycle='0'))")
        End If

        Select Case kubun
            Case EnumCommon.FS014KUBUN.F1
                query.Replace("@REPLACE1", "  AND mb.FS014_kubun = '1'")
            Case EnumCommon.FS014KUBUN.F2
                query.Replace("@REPLACE1", "  AND mb.FS014_kubun = '2'")
            Case EnumCommon.FS014KUBUN.F3
                query.Replace("@REPLACE1", "  AND mb.FS014_kubun = '3'")
            Case EnumCommon.FS014KUBUN.F4
                query.Replace("@REPLACE1", "  AND (mb.FS014_kubun = '4' AND NOT (fs014_kubun3 = '9' AND s.parts_group_code = 'PSEH') ) ")
            Case EnumCommon.FS014KUBUN.F5
                query.Replace("@REPLACE1", "  AND mb.FS014_kubun = '5'")
            Case EnumCommon.FS014KUBUN.F6
                query.Replace("@REPLACE1", "  AND mb.FS014_kubun = '6'")
            Case EnumCommon.FS014KUBUN.F7
                query.Replace("@REPLACE1", "  AND (((mb.FS014_kubun = '7' AND NOT(fs014_kubun3 = '10' AND s.parts_group_code = 'PSEH')) AND mb.ko_bumon_code IN ('1819','0210')) OR (mb.FS014_kubun = '7' AND mb.ko_bumon_code NOT IN ('1819','0210') AND RIGHT(s.sunpou_shiyou,3) <> 'X16')) ")
            Case EnumCommon.FS014KUBUN.F8
                query.Replace("@REPLACE1", "  AND ((mb.FS014_kubun2 = '8' AND FS014_kubun3 <> '10') AND RIGHT(s.sunpou_shiyou,3) = 'X16' )")
            Case EnumCommon.FS014KUBUN.F9
                query.Replace("@REPLACE1", "  AND (mb.FS014_kubun = '4' AND FS014_kubun3 = '9' ) AND s.parts_group_code = 'PSEH' ")
            Case EnumCommon.FS014KUBUN.F10
                query.Replace("@REPLACE1", "  AND (mb.FS014_kubun = '7' AND mb.FS014_kubun2 = '8' AND FS014_kubun3 = '10' ) AND s.parts_group_code = 'PSEH' ")
        End Select



        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            command.CommandTimeout = 300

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

        Dim mikanryoSu As String '最大数が分からないので文字型で受けることにする
        mikanryoSu = CType(dataset.Tables(0).Rows(0)("CNT"), String)

        '正常終了した場合は、未完了数を返す
        Return mikanryoSu

    End Function

End Class

''' <summary>
''' FS014間情報引継用クラス
''' </summary>
Public Class FS014Info
    ''' <summary>
    ''' 生産日
    ''' </summary>
    Public Property seisanDate As Date

    ''' <summary>
    ''' サイクル("0":AM / "1":PM)
    ''' </summary>
    Public Property seisanCycle As String

    ''' <summary>
    ''' 別画面呼び出し有無(呼び出し有り:True 呼び出し無し:False)無しの場合はFS002_01を表示
    ''' </summary>
    Public Property nextWindowFlg As Boolean

    ''' <summary>
    ''' 呼び出し先画面番号(FS014_02:"02" / FS014_03:"03")
    ''' </summary>
    Public Property nextWindowType As String

    ''' <summary>
    ''' 呼び出し先画面区分
    ''' </summary>
    Public Property nextWindowKubun As EnumCommon.FS002KUBUN

End Class