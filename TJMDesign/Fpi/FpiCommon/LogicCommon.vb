Imports System.Data.SqlClient
Imports System.Windows.Forms
Imports Microsoft.Office.Interop

Public Class LogicCommon

    ''' <summary>
    ''' SQL本文の特定箇所(IN句)に追加するバインド変数を作成する
    ''' </summary>
    ''' <param name="rowCollection">DataTableの配列</param>
    ''' <param name="paramName">バインド変数名</param>
    ''' <returns>System.Text.StringBuilder</returns>
    Public Function ReturnDBParam(ByVal rowCollection As EnumerableRowCollection,
                                  ByVal paramName As String) As System.Text.StringBuilder
        Dim paramCount As Integer
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            '動的にパラメータを増やす
            paramCount = 0
            For Each row As DataRow In rowCollection
                '2つ目以降のパラメータがある場合、変数の前に「,」をつける
                If paramCount <> 0 Then
                    .Append(",")
                End If
                .Append(String.Concat(paramName & paramCount.ToString))
                paramCount += 1
            Next
        End With
        Return paramQuery
    End Function

    ''' <summary>
    ''' SQL(IN句)のパラメータに渡す値を設定する
    ''' </summary>
    ''' <param name="rowCollection">DataTableの配列</param>
    ''' <param name="paramName">バインド変数名</param>
    ''' <param name="command">設定し返すSqlCommand</param>
    ''' <param name="columName">バインド変数に対し設定する配列のカラム名</param>
    ''' <returns>SqlCommand</returns>
    Public Function ReturnDBParamValue(ByVal rowCollection As EnumerableRowCollection, ByVal paramName As String,
                                       ByVal command As SqlCommand, ByVal columName As String) As SqlCommand
        Dim paramCount As Integer

        With command.Parameters
            '※カラムの型、桁数指定までは一旦省く
            paramCount = 0
            For Each row As DataRow In rowCollection
                .Add(New SqlParameter(String.Concat(paramName & paramCount.ToString), row(columName)))
                paramCount += 1
            Next
        End With

        Return command
    End Function

    ''' <summary>
    ''' DBから取得したDataSet内DataTableの列Bに対し、列Aの値を元に生成したチェックデジットを追加する
    ''' </summary>
    ''' <param name="ds">SQL実行結果を含むDataSet</param>
    ''' <param name="tableName">DataSet内の処理対象DataTable</param>
    ''' <param name="baseColumName">チェックデジット算出元のカラム名</param>
    ''' <param name="setColumName">チェックデジット格納先のカラム名</param>
    ''' <returns>DataSet</returns>
    Public Function AddCheckDigit(ByVal ds As DataSet, ByVal tableName As String, ByVal baseColumName As String,
                                  ByVal setColumName As String) As DataSet
        For Each row As DataRow In ds.Tables(tableName).Rows
            'チェックデジット実装クラスを使用する
            Dim fc016 As FC016 = New FC016
            'チェックデジット元の値が空で無い場合、変換を実施する
            If row(baseColumName).ToString.Length > 0 Then
                'オブジェクトの編集開始
                row.BeginEdit()
                row(setColumName) = fc016.BcrEdit(row(baseColumName).ToString)
                'オブジェクトの編集終了
                row.EndEdit()
            End If
        Next
        '反映
        ds.Tables(tableName).AcceptChanges()

        Return ds
    End Function

    ''' <summary>
    ''' SQLエラー時のエラーログ出力文字列（SQL文）を生成する
    ''' </summary>
    ''' <param name="command">SqlCommand</param>
    ''' <returns></returns>
    Public Function createSqlErrorString(ByVal command As SqlCommand) As System.Text.StringBuilder
        Dim result As New System.Text.StringBuilder()
        result.AppendLine("【SQL本文出力】")
        'SQL本文を格納
        result.AppendLine(command.CommandText)
        'SQLパラメータを格納
        result.AppendLine("【SQL文引数出力】")
        For Each sqlParam As SqlParameter In command.Parameters
            If Not TypeOf sqlParam.[Value] Is String Then
                If TypeOf sqlParam.[Value] Is DataTable Then
                    result.AppendLine(sqlParam.ParameterName & ": テーブル値")
                End If
            Else
                result.AppendLine(sqlParam.ParameterName & ":" & sqlParam.[Value])
            End If

        Next
        Return result
    End Function

    ''' <summary>
    ''' 半角英数字チェック
    ''' </summary>
    ''' <param name="str">チェック対象文字列</param>
    ''' <returns></returns>
    Public Function IsHalfWidthAlphanumeric(ByVal str As String) As Boolean
        Dim byteLength As Integer
        byteLength = System.Text.Encoding.GetEncoding("Shift_JIS").GetByteCount(str)
        Return Len(str) = byteLength

    End Function



    ''' <summary>
    ''' 保存先ファイルダイアログ（CSV出力）のインスタンスを生成する
    ''' </summary>
    ''' <returns></returns>
    Public Function createSaveFileDialog() As SaveFileDialog
        Dim saveFileDialog As New SaveFileDialog()
        '「ファイル名」で表示される文字列を指定する
        saveFileDialog.FileName = "*.csv"
        '表示されるフォルダを指定する
        'saveFileDialog.InitialDirectory = "C:\"
        '[ファイルの種類]に表示される選択肢を指定する
        saveFileDialog.Filter = "CSVファイル|*.csv"
        'カレントディレクトリが移らないように制御する
        saveFileDialog.RestoreDirectory = True
        Return saveFileDialog
    End Function


    ''' <summary>
    ''' xlsファイルを印刷する
    ''' </summary>
    ''' <param name="filePass"></param>
    ''' <param name="printerName"></param>
    Public Sub PrintExcelFile(ByVal filePass As String, ByVal printerName As String)

        '異常発生・想定外の事象により、アプリケーション終了後にExcel.exeプロセスが残留する可能性がある点に留意

        Dim xlApp As Excel.Application = Nothing
        Dim xlBook As Excel.Workbook = Nothing
        Dim xlSheet As Excel.Worksheet = Nothing

        Try
            xlApp = New Excel.Application()
            xlBook = xlApp.Workbooks.Open(filePass)

            xlApp.Application.DisplayAlerts = False

            For Each xlSheet In xlBook.Worksheets
                'プリンタに出力する
                xlSheet.PrintOut(ActivePrinter:=printerName)
            Next

            xlApp.Application.DisplayAlerts = True

        Catch ex As Exception
            '呼び出し元にexceptionを返す
            Throw ex
        Finally
            'COMオブジェクトを開放する
            If Not (xlSheet Is Nothing) Then
                System.Runtime.InteropServices.Marshal.ReleaseComObject(xlSheet)
            End If

            If Not (xlBook Is Nothing) Then
                '開いたBookを閉じる
                xlBook.Close()
                System.Runtime.InteropServices.Marshal.ReleaseComObject(xlBook)
            End If

            If Not (xlApp Is Nothing) Then
                'Excelを終了する
                xlApp.Quit()
                System.Runtime.InteropServices.Marshal.ReleaseComObject(xlApp)
            End If

            xlApp = Nothing
            xlBook = Nothing
            xlSheet = Nothing
        End Try

    End Sub

    ''' <summary>
    ''' 設定値マスタ結果を返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="id"></param>
    ''' <returns></returns>
    Public Function GetSettingsValue(ByVal connection As SqlConnection, ByVal id As String) As String
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateM_SettingsQuery()

        '取得したSQL文にパラメータを追加する
        Dim paramQuery As New System.Text.StringBuilder()

        With paramQuery
            .Append(String.Concat("@Id"))
        End With

        'SQL文のバインド変数箇所に値を設定する
        query.Replace("@REPLACE", paramQuery.ToString)

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける
        With command.Parameters
            .Add(New SqlParameter("@Id", id))
        End With

        'データセットを定義
        Dim dataset As DataSet = New DataSet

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

        Dim result As String = ""
        For Each dr As DataRow In dataset.Tables(0).Rows
            '戻り値がある場合は空文字以外を設定する
            result = dr("settings_value")
        Next

        Return result

    End Function

    ''' <summary>
    ''' PDF-XChange Viewerを使用してPDFを表示する
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="filePass"></param>
    Public Sub ExecShowPDFViewer(ByVal connection As SqlConnection, ByVal filePass As String)
        Try
            '設定値マスタからビューワのパスを取得する
            Dim viewerPass As String = GetSettingsValue(connection, 2).Replace("""", "")

            'exe実行
            Dim p As System.Diagnostics.Process =
                        System.Diagnostics.Process.Start(
                        viewerPass,
                        " /A " & """" & filePass & """")
        Catch ex As Exception
            Throw
        End Try
    End Sub

    ''' <summary>
    ''' DataTableの内容をCSVファイルに保存する
    ''' </summary>
    ''' <param name="dt">CSVに変換するDataTable</param>
    ''' <param name="csvPath">保存先のCSVファイルのパス</param>
    ''' <param name="headerNameStr">CSV先頭行文字列</param>
    ''' <param name="excludedList">出力対象外とする列番号の配列（1列目=0,2列目=1...）</param>
    ''' <param name="writeHeader">ヘッダを書き込む時はtrue。</param>
    ''' <param name="doubleQuotesAllFlg">全てダブルクォーテーションで囲むときはtrue。</param>
    Public Sub ConvertDataTableToCsv(
            dt As DataTable, csvPath As String, headerNameStr As String, excludedList As Integer(), writeHeader As Boolean, Optional ByVal doubleQuotesAllFlg As Boolean = False)
        'CSVファイルに書き込むときに使うEncoding
        Dim enc As System.Text.Encoding =
        System.Text.Encoding.GetEncoding("Shift_JIS")

        '書き込むファイルを開く
        Dim sr As New System.IO.StreamWriter(csvPath, False, enc)

        Dim colCount As Integer = dt.Columns.Count
        Dim lastColIndex As Integer = colCount - 1
        Dim i As Integer

        If writeHeader Then
            'ヘッダを書き込む（DataTable物理名になる為、文字列指定とする）
            sr.WriteLine(headerNameStr)
        End If
        'レコードを書き込む
        Dim row As DataRow
        For Each row In dt.Rows
            For i = 0 To colCount - 1
                '出力対象外の列の場合、次列の書き込みに映る
                If (Array.IndexOf(excludedList, i) > -1) Then
                    Continue For
                End If
                'フィールドの取得
                Dim field As String = row(i).ToString()
                '"で囲む
                field = EncloseDoubleQuotesIfNeed(field, doubleQuotesAllFlg)
                'フィールドを書き込む
                sr.Write(field)
                'カンマを書き込む
                If lastColIndex > i Then
                    sr.Write(","c)
                End If
            Next
            '改行する
            sr.Write(vbCrLf)
        Next

        '閉じる
        sr.Close()
    End Sub

    ''' <summary>
    ''' 必要に応じて文字列をダブルクォートで囲む
    ''' </summary>
    Private Function EncloseDoubleQuotesIfNeed(field As String, doubleQuotesAllFlg As Boolean) As String
        If doubleQuotesAllFlg Or IsEncloseDoubleQuotes(field) Then
            Return EncloseDoubleQuotes(field)
        End If
        Return field
    End Function

    ''' <summary>
    ''' 文字列をダブルクォートで囲む
    ''' </summary>
    Private Function EncloseDoubleQuotes(field As String) As String
        If field.IndexOf(""""c) > -1 Then
            '"を""とする
            field = field.Replace("""", """""")
        End If
        Return """" & field & """"
    End Function

    ''' <summary>
    ''' 文字列をダブルクォートで囲む必要があるか調べる
    ''' </summary>
    Private Function IsEncloseDoubleQuotes(field As String) As Boolean
        Return field.IndexOf(""""c) > -1 OrElse
            field.IndexOf(","c) > -1 OrElse
            field.IndexOf(ControlChars.Cr) > -1 OrElse
            field.IndexOf(ControlChars.Lf) > -1 OrElse
            field.StartsWith(" ") OrElse
            field.StartsWith(vbTab) OrElse
            field.EndsWith(" ") OrElse
            field.EndsWith(vbTab)
        '文字検索「""」
        '文字検索「,」
        '改行コードCR,LFが含まれている場合
        '先頭半角カナ、タブ
        '末尾半角カナ、タブ
        '★先頭0の場合は考慮しなくてよいのか？あと数値型カラム

    End Function

    Public Sub GetFL001WaterMark(ByVal Command As SqlCommand, ByRef dataSet As DataSet, ByVal connection As SqlConnection)
        'コマンド初期化
        Command = New SqlCommand With {
                .Connection = connection,
                .CommandType = CommandType.StoredProcedure,
                .CommandText = "usp_as_fs001_water_mark_get"
            }

        For Each row As DataRow In dataSet.Tables("FL001Dt").Rows
            'パラメータを設定
            'パラメータを初期化する
            Command.Parameters.Clear()

            'テーブルパラメータに渡す値を紐付ける
            Command.CommandTimeout = 300

            'INPUTパラメータセット
            Command.Parameters.Add("@order_no", System.Data.SqlDbType.VarChar, 10).Value = row("order_no")

            'OUTPUTパラメーターセット
            Dim SqlParameter = New SqlParameter("@cargo_no", System.Data.SqlDbType.VarChar, 6)
            SqlParameter.Direction = System.Data.ParameterDirection.Output
            Command.Parameters.Add(SqlParameter)

            SqlParameter = New SqlParameter("@delivery_type_mark", System.Data.SqlDbType.VarChar, 1)
            SqlParameter.Direction = System.Data.ParameterDirection.Output
            Command.Parameters.Add(SqlParameter)

            SqlParameter = New SqlParameter("@invoice_no", System.Data.SqlDbType.VarChar, 10)
            SqlParameter.Direction = System.Data.ParameterDirection.Output
            Command.Parameters.Add(SqlParameter)

            SqlParameter = New SqlParameter("@gate_no_123", System.Data.SqlDbType.VarChar, 50)
            SqlParameter.Direction = System.Data.ParameterDirection.Output
            Command.Parameters.Add(SqlParameter)

            SqlParameter = New SqlParameter("@gate_no_1", System.Data.SqlDbType.VarChar, 9)
            SqlParameter.Direction = System.Data.ParameterDirection.Output
            Command.Parameters.Add(SqlParameter)

            SqlParameter = New SqlParameter("@gate_no_2", System.Data.SqlDbType.VarChar, 8)
            SqlParameter.Direction = System.Data.ParameterDirection.Output
            Command.Parameters.Add(SqlParameter)

            SqlParameter = New SqlParameter("@gate_no_3", System.Data.SqlDbType.VarChar, 8)
            SqlParameter.Direction = System.Data.ParameterDirection.Output
            Command.Parameters.Add(SqlParameter)

            Command.ExecuteNonQuery()
            row("cargo_no") = Command.Parameters("@cargo_no").Value.ToString()
            row("delivery_type") = Command.Parameters("@delivery_type_mark").Value.ToString()
            row("sales_order_gyo") = Command.Parameters("@invoice_no").Value.ToString()
            row("gateNo_123") = Command.Parameters("@gate_no_123").Value.ToString()
            row("gateNo_1") = Command.Parameters("@gate_no_1").Value.ToString()
            row("gateNo_2") = Command.Parameters("@gate_no_2").Value.ToString()
            row("gateNo_3") = Command.Parameters("@gate_no_3").Value.ToString()

        Next

    End Sub

    ''' <summary>
    ''' 端末IDのデータセットを返す
    ''' </summary>
    ''' <param name="connection"></param>
    ''' <param name="ds">戻り値を格納するDataSet</param>
    ''' <returns></returns>
    Public Function ReturnTerminalId(ByVal connection As SqlConnection, ByRef ds As DataSet) As DataSet
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFpiLoginTerminalIdQuery()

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

        'データの先頭に空白を追加する。
        Dim InsertRow As DataRow = ds.Tables(0).NewRow
        ds.Tables(0).Rows.InsertAt(InsertRow, 0)

        Return ds

    End Function

    ''' <summary>
    ''' 原板出庫ブック単位通知メールを送信する
    ''' </summary>
    Public Shared Async Sub SendMail(ByVal maileinfo As LogicCommon.MailMessageInfo)

        Try
            'メールタイトルa
            Dim Subject As String = maileinfo.Subject
            'メール本文
            Dim BodyText As String = maileinfo.BodyText

            '送信者の名前
            Dim From_Name As String = "FPIシステム"
            '送信者のメールアドレス
            Dim From_Address As String = "fsqladmin@tjmdesign.com"
            '宛先の名前
            Dim To_Name As String = "担当者"
            '宛先のメールアドレス
            'Dim To_Address As String = ermlTo_Address
            'SMTP サーバー
            Dim SmtpServer As String = "172.16.134.230"
            'ポート
            Dim Port As Integer = 25
            'サーバー認証ユーザー名
            Dim Auth_Username As String = ""
            'サーバー認証パスワード
            Dim Auth_Password As String = ""

            Dim oMsg = New MimeKit.MimeMessage
            '送信者
            oMsg.From.Add(New MimeKit.MailboxAddress(From_Name, From_Address))
            '宛先
            ''oMsg.To.Add(New MimeKit.MailboxAddress(To_Name, To_Address))

            '宛先とCC アドレスの設定があればAddする
            For Each fromAddress As String In maileinfo.ToAddressList
                oMsg.To.Add(New MimeKit.MailboxAddress(To_Name, fromAddress))
            Next
            For Each ccAddress As String In maileinfo.CcAddressList
                oMsg.Cc.Add(New MimeKit.MailboxAddress("", ccAddress))
            Next
            'oMsg.To.Add(New MimeKit.MailboxAddress(To_Name, "kitagawah@tjmdesign.com"))
            'oMsg.Cc.Add(New MimeKit.MailboxAddress("", "tamurak@tjmdesign.com"))
            'oMsg.Cc.Add(New MimeKit.MailboxAddress("", "kitagawah@tjmdesign.com"))

            'タイトル
            oMsg.Subject = Subject
            '本文
            Dim multipart = New MimeKit.Multipart("mixed")
            Dim oTextPart = New MimeKit.TextPart(MimeKit.Text.TextFormat.Text)
            multipart.Add(oTextPart)
            For Each filePath As String In maileinfo.PdfFilePathList
                Dim attachment = New MimeKit.MimePart("application", "pdf")
                attachment.Content = New MimeKit.MimeContent(System.IO.File.OpenRead(filePath))
                attachment.ContentDisposition = New MimeKit.ContentDisposition()
                attachment.ContentTransferEncoding = MimeKit.ContentEncoding.Base64
                attachment.FileName = System.IO.Path.GetFileName(filePath)

                multipart.Add(attachment)
            Next

            oTextPart.Text = BodyText
            oMsg.Body = multipart

            Using oClient = New MailKit.Net.Smtp.SmtpClient()
                Try
                    Await oClient.ConnectAsync(SmtpServer, Port, MailKit.Security.SecureSocketOptions.None) '接続
                    If Auth_Username <> "" And Auth_Password <> "" Then
                        Await oClient.AuthenticateAsync(Auth_Username, Auth_Password) '認証
                    End If

                    Await oClient.SendAsync(oMsg) '送信
                    Await oClient.DisconnectAsync(True) '切断
                Catch ex As Exception
                    Throw New Exception(ex.Message & vbCrLf & vbCrLf & "メールの送信が失敗しました。")
                End Try
            End Using

        Catch ex As Exception
            Throw ex
        End Try
    End Sub

    Public Class MailMessageInfo
        ''' <summary>
        ''' 件名
        ''' </summary>
        Public Subject As String

        ''' <summary>
        ''' メール本文
        ''' </summary>
        Public BodyText As String

        ''' <summary>
        ''' TO
        ''' </summary>
        Public ToAddressList As List(Of String)

        ''' <summary>
        ''' CC
        ''' </summary>
        Public CcAddressList As List(Of String)

        ''' <summary>
        ''' PDFファイルパス
        ''' </summary>
        Public PdfFilePathList As List(Of String)

    End Class

End Class
