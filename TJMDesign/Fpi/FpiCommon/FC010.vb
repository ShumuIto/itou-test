Imports System.Data.SqlClient

''' <summary>
''' FC010_部材図表示クラス
''' </summary>
Public Class FC010
    ''' <summary>
    ''' 部材図表示メイン処理
    ''' ・入力されたオーダーNoからCAD図面番号を取得し、一部の情報に一致するPDFファイルを検索する
    ''' 　その後、該当するPDFファイルを表示させる。（１ファイル）
    ''' ・エラーが発生した場合は、エラー時PDFファイル表示処理（FC902）を呼び出し、
    ''' 　エラーPDFファイルを表示させる
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns name="resultCode">処理結果(
    '''   "ZC00001"：正常
    '''   "ZC00002"：データがみつからない
    ''' <param name="dirPDFPath">図面PDFフォルダパス（配列）</param>
    '''   "0"：標準
    '''   "1"：特注
    '''   "2"：DEF
    ''' ）</returns>
    Public Function DispBuzaizuPdf(
                        ByVal connection As SqlConnection,
                        ByVal orderNo As String,
                        ByVal dirPDFPath() As String) As String

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Fc902 As FC902 = New FC902

        '戻り：処理結果
        Dim resultCode As String = "ZC00001"
        Dim ds As DataSet = New DataSet("FC010")
        Dim dtRow As DataRow
        Dim dirPath As String = ""      '設定値マスタから取得したディレクトリパス

        'エラー時のメッセージ
        Dim message As String = ""
        Dim e As Exception = New Exception

        '---オーダーNo情報取得---
        Try
            '入力：オーダーNo、戻り：データセット
            ds = GetSeizoOrder(connection, orderNo)
        Catch ex As Exception
            Throw ex
        End Try

        '---取得レコード件数をチェック---
        If ds.Tables("FC010").Rows.Count = 0 Then
            '取得レコードがない場合はエラー
            message = "対象オーダーNoのレコードが見つかりません[" + orderNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Try
                'エラーファイル表示部品を呼び出し、エラーPDFファイルを表示
                resultCode = Fc902.ErrorFileDisplay(connection, "1")
            Catch ex As Exception
                Throw ex
            End Try
            Return "ZC00002"    '終了復帰する
        End If

        '---取得カラム(CAD図面番号)の内容をチェック---
        dtRow = ds.Tables("FC010").Rows(0)
        Dim cadDraingNo = dtRow("cad_drawing_no")   'CAD図面番号
        If String.IsNullOrEmpty(cadDraingNo) Then
            '取得カラムが空の場合はエラー
            message = "取得した対象オーダーNoのCAD図面番号が空です[" + orderNo + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Try
                'エラーファイル表示部品を呼び出し、エラーPDFファイルを表示
                resultCode = Fc902.ErrorFileDisplay(connection, "1")
            Catch ex As Exception
                Throw ex
            End Try
            Return "ZC00002"    '終了復帰する
        End If

        '---ファイル抽出情報の取得と判定---
        'CAD図面番号からファイル抽出情報の取得（7桁～12桁の6文字を取得する）
        Dim fileKey As String = cadDraingNo.Substring(6, 6)

        '標準品/特注品の判定
        Dim typeId As String
        If fileKey.Equals("000000") Then
            typeId = "5"    '標準品
            '---App.configより取得、図面PDFフォルダパス（標準）---
            dirPath = dirPDFPath(0)
        Else
            typeId = "6"    '特注品
            '---App.configより取得、図面PDFフォルダパス（特注）---
            dirPath = dirPDFPath(1)
        End If

        ''---設定値マスタより、対象ディレクトリパスを取得する---
        'Try
        '    dirPath = Lc.GetSettingsValue(connection, typeId)
        'Catch ex As Exception
        '    Throw ex
        'End Try

        '取得したディレクトリパスをチェック
        If String.IsNullOrEmpty(dirPath) Then
            '取得情報が空の場合はエラーとする。
            message = "設定値マスタで部材図ディレクトリパスが見つかりません。 設定値マスタID[" + typeId + "]"
            LogCommon.LogError(message, e, Me.[GetType]().Name)
            Try
                'エラーファイル表示部品を呼び出し、エラーPDFファイルを表示
                resultCode = Fc902.ErrorFileDisplay(connection, "1")
            Catch ex As Exception
                Throw ex
            End Try
            Return "ZC00002"    '終了復帰する
        End If

        '---パス内のPDFファイルを取得---
        Dim dir As New System.IO.DirectoryInfo(dirPath)
        Dim fileList As IEnumerable(Of System.IO.FileInfo) =
                    dir.EnumerateFiles(cadDraingNo & "*.pdf", System.IO.SearchOption.TopDirectoryOnly)

        'PDFファイル検索数をチェック
        If fileList.Count = 0 Then
            LogCommon.LogInfo(message, Me.[GetType]().Name)
            Try
                'エラーファイル表示部品を呼び出し、エラーPDFファイルを表示
                resultCode = Fc902.ErrorFileDisplay(connection, "1")
            Catch ex As Exception
                Throw ex
            End Try
            Return "ZC00001"    '終了復帰する
        End If

        'PDFファイルパスのファイルリストを最新更新日付順でソートしなおす。
        Dim sortListFile = From en In fileList.AsEnumerable()
                           Order By en.LastWriteTime Descending
                           Select en

        '---PDFファイル(フルパス)を取得しPDF表示---
        For Each f As System.IO.FileInfo In sortListFile
            Select Case System.IO.Path.GetExtension(f.FullName)
                Case ".pdf", ".PDF"
                    '---拡張子がPDFの場合---
                    Try
                        'PDFファイル表示の実行（exe実行）
                        Lc.ExecShowPDFViewer(connection, f.FullName)
                    Catch ex As Exception
                        Throw ex
                    End Try
                    '最初のファイルのみ表示後、ループを抜ける
                    Exit For
                Case Else
                    'PDFファイル以外
            End Select
        Next

        Return resultCode   '正常終了復帰
    End Function

    ''' <summary>
    ''' オーダーNo情報取得処理
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="orderNo">オーダーNo</param>
    ''' <returns name="aDataset">取得したデータセット</returns>
    Private Function GetSeizoOrder(
                        ByVal connection As SqlConnection,
                        ByVal orderNo As String) As DataSet

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        'SQL本文を取得する
        Dim ScFC As SqlCommonFC = New SqlCommonFC
        Dim sqlQuery = ScFC.CreateFC010_SeizoOrderQuery()
        sqlQuery.Replace("@REPLACE0", "'" & orderNo & "'")      'オーダーNo

        'データコマンドを作成
        Dim command As New SqlCommand(sqlQuery.ToString, connection)
        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        'データセットを定義
        Dim aDataset As DataSet = New DataSet("FC010")
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(aDataset, "FC010")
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
        Return aDataset
    End Function

End Class
