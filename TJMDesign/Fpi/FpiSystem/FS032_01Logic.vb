Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon
Imports System.Configuration
Imports System.IO
Imports System.Text

Public Class FS032_01Logic
    Dim Mc As MessageCommon = New MessageCommon
    '固定値
    Dim connection As New SqlClient.SqlConnection
    Dim ds As DataSet = New DataSet("FpiLoginDs")

    '天板図面PDFフォルダパス
    Dim wtChakkoujunCSVFolderPath As String = ""
    Dim wtChakkoujunCSVFolderPathBK As String = ""


    Function InportWTchakkoujun() As Boolean

        Dim terminal_id As String = Environment.MachineName
        Dim command As SqlCommand
        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        Try
            '着工順ファイルパス
            wtChakkoujunCSVFolderPath = ConfigurationManager.AppSettings("FS032_WT_Chakkoujun_CSV_FolderPath")
            wtChakkoujunCSVFolderPathBK = ConfigurationManager.AppSettings("FS032_WT_Chakkoujun_CSV_FolderPath_BK")
            Dim dir As New System.IO.DirectoryInfo(wtChakkoujunCSVFolderPath)

            Dim LC As New LogicCommon
            ds = LC.ReturnTerminalId(connection, ds)

            Dim tRow = From en In ds.Tables(0).AsEnumerable()
                       Where en.Field(Of String)("terminal_id") = terminal_id
                       Select en

            Dim rowCount As Integer = 0
            Dim firstRow As Boolean = True '先頭行
            Dim fileName As String
            Dim RLine As String
            Dim cdNo As String
            Dim orderNo As String
            Dim terminalId As String = tRow(0)("terminal_id")
            Dim str(2) As String
            Dim fileListA As IEnumerable(Of System.IO.FileInfo) = Nothing
            Dim fs032_01Sql As New FS032_01Sql

            '実行ログ
            Dim sb As New System.Text.StringBuilder()
            With sb
                .AppendLine("FS032　WT着工順登録バッチを起動しました")
                .AppendLine("----------------------")
                .AppendLine("【FS032　WT着工順登録バッチ】")
                .AppendLine("端末ID　　　　　　：" & tRow(0)("terminal_id"))
                .AppendLine("権限コード　　　　：" & tRow(0)("authority_code"))
                .AppendLine("帳票プリンタ名　　：" & tRow(0)("list_printer_name"))
                .AppendLine("ラベルプリンタ名1 ：" & tRow(0)("label_printer_name_1"))
                .AppendLine("ラベルプリンタ名2 ：" & tRow(0)("label_printer_name_2"))
                .AppendLine("ラベルプリンタ名3 ：" & tRow(0)("label_printer_name_3"))
                .AppendLine("ラベルプリンタ名4 ：" & tRow(0)("label_printer_name_4"))
                .AppendLine("ラベルプリンタ名5 ：" & tRow(0)("label_printer_name_5"))
                .Append("----------------------")
            End With

            LogCommon.LogInfo(sb.ToString,
                          Me.[GetType]().Name)

            'CSVファイル取得
            '取得したディレクトリパスをチェック
            If String.IsNullOrEmpty(wtChakkoujunCSVFolderPath) Then
                '取得情報が空の場合はエラーとする。
                LogCommon.LogInfo("WT着工順CSVファイルを開く際にエラーが発生しました。",
                          Me.[GetType]().Name)

                Return False
            End If

            For Each row As DataRow In ds.Tables(0).Rows

                If rowCount = 0 Then
                    '---'sf_order_no'のPDFファイルを取得---
                    fileListA = dir.EnumerateFiles("*.csv", System.IO.SearchOption.TopDirectoryOnly)
                    'PDFファイル検索数をチェック
                    If fileListA.Count = 0 Then
                        '対象ファイルなし
                        LogCommon.LogInfo("WT着工順CSVファイルがありませんでした",
                          Me.[GetType]().Name)

                        Return False
                        Exit For
                    End If

                End If
                rowCount = rowCount + 1

            Next

            Dim i = 0

            'コネクションを開く
            connection.Open()

            For Each f As System.IO.FileInfo In fileListA
                fileName = f.FullName

                If InStr(fileName, "csv") > 0 Then

                    Using sr As New StreamReader(fileName, Encoding.GetEncoding("Shift_JIS"))

                        RLine = sr.ReadLine()

                        Do While RLine IsNot Nothing

                            Dim intCdNo As Int16

                            str = RLine.Split(",")
                            If Int16.TryParse(str(0), intCdNo) Then
                                cdNo = intCdNo.ToString("000")
                                orderNo = str(1)
                                Dim sqlQuery = fs032_01Sql.CreateWTUpdateFS032Query()
                                Dim dTime As String = DateTime.Now.ToString
                                sqlQuery.Replace("@REPLACE0", cdNo)
                                sqlQuery.Replace("@REPLACE1", dTime)
                                sqlQuery.Replace("@REPLACE2", terminalId)
                                sqlQuery.Replace("@REPLACE3", orderNo)

                                'データコマンドを作成
                                command = New SqlCommand(sqlQuery.ToString, connection)


                                command.CommandTimeout = 300

                                command.ExecuteNonQuery()
                                command.Dispose()
                            End If

                            RLine = sr.ReadLine()
                        Loop

                    End Using

                End If

                '読み取ったファイルを移動
                '移動前に同じファイル削除

                'System.IO.File.Move(fileName, wtChakkoujunCSVFolderPathBK & f.Name)
                System.IO.File.Copy(fileName, wtChakkoujunCSVFolderPathBK & f.Name, True)
                System.IO.File.Delete(fileName)

                i = i + 1
            Next
            'リソース解放

            connection.Close()

        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            'エラーメッセージをログに出力する
            LogCommon.LogInfo(Mc.Messages("ZE00056"),
                          Me.[GetType]().Name)

            Return False
        End Try

        Return True

    End Function

End Class
