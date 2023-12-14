Imports System.Data.SqlClient

''' <summary>
''' FC003_一時置場採番クラス
''' </summary>
Public Class FC003
    ''' <summary>
    ''' 一時置場採番メイン処理
    ''' ・入力パラメータにより、次の処理を呼び出す
    ''' 　FC004_M番号自動採番
    ''' 　FC005_CM番号自動採番
    ''' 　FC006_カゴ番号自動採番
    ''' 　FC007_扉台車番号半自動採番
    ''' 　FC008_一時置場手動採番
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="tName">端末名</param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="role">採番ルール
    ''' 　"1"：FC004_M番号自動採番
    ''' 　"2"：FC005_CM番号自動採番
    ''' 　"3"：FC006_カゴ番号自動採番
    ''' 　"4"：FC007_扉台車番号半自動採番
    ''' 　"5"：FC008_一時置場手動採番
    ''' </param>
    ''' <param name="dNo">扉台車番号</param>
    ''' <param name="mNo">一時置場手動採番</param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "ZC00002"：パラメータ異常
    ''' "FE00003"：入力は親オーダー
    ''' "FE00004"：採番できませんでした
    ''' "FE00006"：手動採番番号は5桁以下の番号を入力してください。
    ''' "ZE00024"：データ無し
    ''' ）</returns>
    Public Function IchijiOkiba(
                     ByVal connection As SqlConnection,
                     ByVal tName As String,
                     ByVal orderNo As String,
                     ByVal role As String,
                     ByVal dNo As String,
                     ByVal mNo As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '戻り：処理結果
        Dim resultCode As String = "ZC00001"

        Select Case role
            Case "0"
                'resultCode = "ZC00002"

            Case "1"
                'FC004_M番号自動採番
                Dim FC004 As FC004 = New FC004
                Try
                    resultCode = FC004.UpdateMLocationNo(connection, tName, orderNo)
                Catch ex As Exception
                    Throw ex
                End Try

            Case "2"
                'FC005_CM番号自動採番
                Dim FC005 As FC005 = New FC005
                Try
                    resultCode = FC005.UpdateCMLocationNo(connection, tName, orderNo)
                Catch ex As Exception
                    Throw ex
                End Try

            Case "3"
                'FC006_カゴ番号自動採番
                Dim FC006 As FC006 = New FC006
                Try
                    resultCode = FC006.UpdateTOKLocationNo(connection, tName, orderNo)
                Catch ex As Exception
                    Throw ex
                End Try

            Case "4"
                'FC007_扉台車番号半自動採番
                Dim FC007 As FC007 = New FC007
                Try
                    resultCode = FC007.InsertDoorLocationNo(connection, tName, orderNo, dNo)
                Catch ex As Exception
                    Throw ex
                End Try

            Case "5"
                'FC008_一時置場手動採番
                Dim FC008 As FC008 = New FC008
                Try
                    resultCode = FC008.UpdateManualLocationNo(connection, tName, orderNo, mNo)
                Catch ex As Exception
                    Throw ex
                End Try

            Case Else
                'roleが、上記以外の場合の処理
                message = "採番ルールの設定値が無効です。管理者にお問い合わせください。[" + role + "]"
                LogCommon.LogError(message, e, Me.[GetType]().Name)
                resultCode = "ZC00002"

        End Select

        Return resultCode
    End Function


End Class
