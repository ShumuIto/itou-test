Imports System.Data.SqlClient

''' <summary>
''' FC009_図面ファイル起動クラス
''' </summary>
Public Class FC009
    ''' <summary>
    ''' 図面ファイル起動メイン処理
    ''' ・入力パラメータにより、次の処理を呼び出す
    ''' 　FC010_部材図表示
    ''' 　FC011_組図表示
    ''' 　FC012_特注依頼書表示
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <param name="role">図面起動ルール
    ''' 　"1"：FC010_部材図表示
    ''' 　"2"：FC011_組図表示
    ''' 　"3"：FC012_特注依頼書表示
    ''' <param name="dirPDFPath">図面PDFフォルダパス（配列）</param>
    '''   "0"：標準
    '''   "1"：特注
    '''   "2"：DEF
    ''' </param>
    ''' <returns name="resultCode">処理結果(
    ''' "ZC00001"：正常
    ''' "ZC00002"：データがみつからない
    ''' ）</returns>
    Public Function ZumenKidou(
                        ByVal connection As SqlConnection,
                        ByVal orderNo As String,
                        ByVal role As String,
                        ByVal dirPDFPath() As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '戻り：処理結果
        Dim resultCode As String = ""

        Select Case role
            Case "0"
                resultCode = "ZC00002"

            Case "1"
                'FC010_部材図表示
                Dim FC010 As FC010 = New FC010
                Try
                    resultCode = FC010.DispBuzaizuPdf(connection, orderNo, dirPDFPath)
                Catch ex As Exception
                    Throw ex
                End Try

            Case "2"
                'FC011_組図表示
                Dim FC011 As FC011 = New FC011
                Try
                    resultCode = FC011.DispKumizuPdf(connection, orderNo, dirPDFPath)
                Catch ex As Exception
                    Throw ex
                End Try

            Case "3"
                'FC012_特注依頼書表示
                Dim FC012 As FC012 = New FC012
                Try
                    resultCode = FC012.DispTokuchuIraishoPdf(connection, orderNo, dirPDFPath)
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
