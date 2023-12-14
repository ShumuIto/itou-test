Imports System.Data.SqlClient

''' <summary>
''' FC902_エラー時PDFファイル表示クラス
''' </summary>
Public Class FC902
    ''' <summary>
    ''' エラー時PDFファイル表示メイン処理
    ''' ・FC010_部材図表示、FC011_組立図表示、FC012特注依頼書表示で、
    ''' 　エラーが発生した場合、本処理がよばれ、該当するエラーPDFファイルを表示させる
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="typeId">処理番号 "1":部材図表示、"2"：組立図表示、"3"：特注依頼書</param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "ZC00002"：設定マスタ情報なし
    ''' ）</returns>
    Public Function ErrorFileDisplay(
                        ByVal connection As SqlConnection,
                        ByVal typeId As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim id As String = ""

        '戻り：処理結果
        Dim resultCode As String = "ZC00001"
        Dim filePath As String = ""

        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        Select Case typeId
            Case "1"
                id = "7"            '部材図DEFパス
            Case "2"
                id = "10"           '組立図DEFパス
            Case "3"
                id = "12"           '特注依頼書パス
            Case Else
                Return "ZC00002"
        End Select

        '---処理タイプに応じたファイルパスを設定値マスタから取得--
        Try
            filePath = Lc.GetSettingsValue(connection, id)
        Catch ex As Exception
            Throw ex
        End Try

        '---ファイルパスがあればエラーPDFファイルを表示--
        If Not String.IsNullOrEmpty(filePath) Then
            '--エラーPDFファイルを表示---
            Try
                '共通処理のPDF-XChangeViewerPDFを表示処理を呼び出す
                Lc.ExecShowPDFViewer(connection, filePath)
            Catch ex As Exception
                Throw ex
            End Try
        Else
            message = "エラーPDFファイルパスが見つかりません。設定値マスタID[" + id + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            resultCode = "ZC00002"
        End If

        Return resultCode
    End Function

End Class
