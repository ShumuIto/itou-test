Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Public Class FS029_01Logic

    ''' <summary>
    ''' FS029_01製品外注検討用のDataSet実装
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="Gaichusaki"></param>
    ''' <param name="shoriKbn"></param>
    ''' <returns></returns>
    Public Function CreateFS029_01Dataset(ByVal connection As SqlConnection, ByVal Gaichusaki As String, ByVal shoriKbn As String) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS029_01Sql = New FS029_01Sql
        Dim sqlQuery = Sc.CreateFS029_01Query()
        Dim sCond As String = String.Empty
        '外注先の指定
        If Not Gaichusaki.Equals("999") Then
            sCond = "AND   SOM.gaichu_kubun = " & Gaichusaki '画面で指定した外注先
        Else
            sCond = "AND   SOM.gaichu_kubun != 0"            '内製以外
        End If
        sqlQuery.Replace("@REPLACE01", sCond)
        '処理区分(未/済)の指定
        If shoriKbn.Equals("9") Then
            sCond = "AND   SOM.gaichu_houshin = 9"           '未処理
        Else
            sCond = "AND   SOM.gaichu_houshin != 9"          '処理済み
        End If
        sqlQuery.Replace("@REPLACE02", sCond)

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim ds As DataSet = New DataSet("FS029_01Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds, "FS029_01Dt")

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
        Return ds

    End Function

    ''' <summary>
    ''' 処理･未処理件数の取得
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="flg"></param>
    ''' <param name="gaichuKubun"></param>
    ''' <returns></returns>
    Public Function SelectFS029_01ShoriNum(ByVal connection As SqlConnection, ByVal flg As String, ByVal gaichuKubun As String) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS029_01Sql = New FS029_01Sql
        Dim sqlQuery As Text.StringBuilder
        sqlQuery = IIf(flg = "済", Sc.SelectFS029_01ShorisumiQuery(), Sc.SelectFS029_01MishoriQuery())
        Select Case gaichuKubun
            Case "1"
                sqlQuery.Replace("@REPLACE01", "WHERE SOM.gaichu_kubun = 1")
            Case "2"
                sqlQuery.Replace("@REPLACE01", "WHERE SOM.gaichu_kubun = 2")
            Case Else
                sqlQuery.Replace("@REPLACE01", "WHERE SOM.gaichu_kubun In (1,2)")
        End Select

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)

        'データセットを定義
        Dim ds As DataSet = New DataSet()

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(ds)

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
        Return CType(ds.Tables(0).Rows(0).Item("suryo"), Integer).ToString("#,0")

    End Function

    ''' <summary>
    ''' 受注残明細.外注方針の更新
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="salesOrderNo"></param>
    ''' <param name="gaichuHoshin"></param>
    ''' <param name="tname"></param>
    Public Sub UpdateGaichuHoshin(ByVal connection As SqlConnection, ByVal inputs As FS029_01Inputs)
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As FS029_01Sql = New FS029_01Sql
        Dim query As Text.StringBuilder

        'データコマンドを作成
        Dim command As SqlCommand
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing

        Try
            'コネクションを開く
            connection.Open()
            'トランザクションの開始
            tran = connection.BeginTransaction

            For i As Integer = 0 To inputs.Count
                Dim dTime As String = DateTime.Now.ToString
                query = Sc.UpdateFS029_01GaichuHoshinQuery()
                query.Replace("@REPLACE01", inputs.GaichuHoshin(i)) '外注方針
                query.Replace("@REPLACE02", dTime)                  '更新日時
                query.Replace("@REPLACE03", inputs.UpdateUid)       '更新ユーザID（入力：端末名） 
                query.Replace("@REPLACE00", inputs.SalesOrderNo(i)) '受注番号 
                'データコマンドを作成
                command = New SqlCommand(query.ToString, connection)
                command.Transaction = tran
                '外注方針の更新SQLを実行
                command.ExecuteNonQuery()
                command.Dispose()
            Next

            'コミットする
            tran.Commit()

        Catch ex As Exception
            If Not tran.Equals(Nothing) Then
                'トランザクションをロールバックする。
                tran.Rollback()
            End If
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'リソース解放
            tran.Dispose()
            command.Dispose()
            connection.Close()

        End Try

    End Sub

End Class
''' <summary>
''' 入力フォーム用クラス
''' </summary>
Public Class FS029_01Inputs
    Private elementsNum As Integer
    Private arrSalesOrderNo() As String = Nothing
    Private arrGaichuHoshin() As String = Nothing
    Private userId As String = String.Empty

    Public Sub New(ByVal tname As String)
        elementsNum = -1
        userId = tname
    End Sub

    Public Sub Add(ByVal pSalesOrderNo As String, ByVal pGaichuHoshin As String)
        elementsNum = elementsNum + 1
        ReDim Preserve arrSalesOrderNo(0 To elementsNum)
        ReDim Preserve arrGaichuHoshin(0 To elementsNum)
        arrSalesOrderNo(elementsNum) = pSalesOrderNo
        arrGaichuHoshin(elementsNum) = pGaichuHoshin
        arrGaichuHoshin(elementsNum) = pGaichuHoshin
    End Sub

    Public ReadOnly Property Count() As Integer
        Get
            Return elementsNum
        End Get
    End Property

    Public ReadOnly Property SalesOrderNo(ByVal i As Integer) As String
        Get
            Return arrSalesOrderNo(i)
        End Get
    End Property

    Public ReadOnly Property GaichuHoshin(ByVal i As Integer) As String
        Get
            Return arrGaichuHoshin(i)
        End Get
    End Property

    Public ReadOnly Property UpdateUid() As String
        Get
            Return userId
        End Get
    End Property

End Class
