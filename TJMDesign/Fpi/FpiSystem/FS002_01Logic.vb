Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

Public Class FS002_01Logic

    ''' <summary>
    ''' 工程IDより画面制御用PicListFlag取得
    ''' </summary>
    ''' <param name="connection">コネクション</param>
    ''' <param name="kouteiId">工程ID</param>
    ''' <returns></returns>
    Public Function GetPicListFlag(ByVal connection As SqlConnection, ByVal kouteiId As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.GetPicListFlagQuery()

        Dim picListFlag As String = String.Empty

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE1", kouteiId))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet()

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

        '工程なので取得できること前提
        picListFlag = dataset.Tables(0).Rows(0).Field(Of String)("pic_list_flag")

        '正常終了した場合は、picListFlagを返す
        Return picListFlag

    End Function

    ''' <summary>
    ''' FS002_01出力用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="terminalId">端末ID</param>
    ''' <returns></returns>
    Public Function CreateFS002_01Dataset(ByVal connection As SqlConnection,
                                          ByVal seisanDate As String,
                                          seisanCycle As String,
                                          terminalId As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS002_01Sql = New FS002_01Sql
        Dim query = Sc.CreateFS002_01Query()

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
    ''' FS002_01担当者データグリッドビューDGV用のDataSet実装
    ''' </summary>
    ''' <param name="connection">DB接続</param>
    ''' <returns></returns>
    Public Function CreateFS002_01TantoshaDataset(ByVal connection As SqlConnection) As DataSet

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
    ''' FS002_02 画面遷移時判断用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="seisanDate">生産日</param>
    ''' <param name="seisanCycle">サイクル　0：AM、1：PM</param>
    ''' <param name="kubun">区分:C1～C15</param>
    ''' <returns></returns>
    Public Function GetMikanryosuFS002(ByVal connection As SqlConnection,
                                       ByVal seisanDate As String,
                                       ByVal seisanCycle As String,
                                       ByVal kubun As EnumCommon.FS002KUBUN) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        'Dim query = Sc.CreateFS002_01GamenQuery()
        Dim query As Text.StringBuilder = Nothing
        Select Case kubun
            Case EnumCommon.FS002KUBUN.F1
                query = Sc.CreateFS002_01C1GamenQuery()
            Case EnumCommon.FS002KUBUN.F2
                query = Sc.CreateFS002_01C2GamenQuery()
            Case EnumCommon.FS002KUBUN.F3
                query = Sc.CreateFS002_01C3GamenQuery()
            Case EnumCommon.FS002KUBUN.F4
                query = Sc.CreateFS002_01C4GamenQuery()
            Case EnumCommon.FS002KUBUN.F5
                query = Sc.CreateFS002_01C5GamenQuery()
            Case EnumCommon.FS002KUBUN.F6
                query = Sc.CreateFS002_01C6GamenQuery()
            Case EnumCommon.FS002KUBUN.F7
                query = Sc.CreateFS002_01C7GamenQuery()
            Case EnumCommon.FS002KUBUN.F8
                query = Sc.CreateFS002_01C8GamenQuery()
            Case EnumCommon.FS002KUBUN.F9
                query = Sc.CreateFS002_01C9GamenQuery()
            Case EnumCommon.FS002KUBUN.F10
                query = Sc.CreateFS002_01C10GamenQuery()
            Case EnumCommon.FS002KUBUN.F11
                query = Sc.CreateFS002_01C11GamenQuery()
            Case EnumCommon.FS002KUBUN.F12
                query = Sc.CreateFS002_01C12GamenQuery()
            Case EnumCommon.FS002KUBUN.F13
                query = Sc.CreateFS002_01C13GamenQuery()
            Case EnumCommon.FS002KUBUN.F14
                query = Sc.CreateFS002_01C14GamenQuery()
            Case EnumCommon.FS002KUBUN.F15
                query = Sc.CreateFS002_01C15GamenQuery()
        End Select



        If seisanCycle = "0" Then
            query.Replace("@REPLACE1", "cd.seisan_date<'" & seisanDate & "'")
        Else
            query.Replace("@REPLACE1", "(cd.seisan_date<'" & seisanDate & "' OR (cd.seisan_date='" & seisanDate & "' AND cd.seisan_cycle='0'))")
        End If

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'データセットを定義
        Dim dataset As DataSet = New DataSet()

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

        Dim mikanryoSu As String '最大数が分からないので文字型で受けることにする
        mikanryoSu = CType(dataset.Tables(0).Rows(0)("CNT"), String)

        '正常終了した場合は、未完了数を返す
        Return mikanryoSu

    End Function
End Class

''' <summary>
''' FS002間情報引継用クラス
''' </summary>
Public Class FS002Info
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
    ''' 呼び出し先画面番号(FS002_02:"02" / FS002_03:"03")
    ''' </summary>
    Public Property nextWindowType As String

    ''' <summary>
    ''' 呼び出し先画面区分
    ''' </summary>
    Public Property nextWindowKubun As EnumCommon.FS002KUBUN

End Class