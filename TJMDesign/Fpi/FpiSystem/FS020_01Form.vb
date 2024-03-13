Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.IO
Imports System.Data.SqlClient
Imports System.Runtime.InteropServices


Public Class FS020_01Form
#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String
    Dim LabelPrinterName2 As String
    Dim LabelPrinterName3 As String
    Dim LabelPrinterName4 As String
    Dim LabelPrinterName5 As String

    'DataGridViewのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "ファイル名"

    '画面内で同じDataSetを使用する
    Dim FS02001Ds As DataSet = New DataSet("FS020_01Ds")

    Dim Mc As MessageCommon = New MessageCommon

    '外部DB用コネクション
    Dim connectionInfoForCamDB As New SqlClient.SqlConnection

    '図面待機秒数
    Dim ZumenWait As Integer = 0
    '天板図面PDFフォルダパス
    Dim TenbanZumenPDFPath As String = ""

    'FormActivate時にバッチ実行を行うか否か
    Dim FormActivateBat As Boolean = False

    'ログイン情報に紐づくマスタ情報
    Dim masterValue As FS001_01master = New FS001_01master

    '完了文言
    Dim completeMessage As String = String.Empty

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean = False

    ' 別画面呼び出し有無
    Public nextWindowFlg As Boolean = False

    'FS021_02画面から遷移してきた場合に渡されるオーダー番号
    Dim _in_orderNo As String = ""

    'メニューへボタン
    Dim MyOwner02 As TJMDesign.Fpi.FpiSystem.FS021_02Form

    Dim MyOwner03 As TJMDesign.Fpi.FpiSystem.FS021_03Form

#End Region

    ''' <summary>
    ''' FS021_02画面から起動される際の表示処理
    ''' </summary>
    ''' <param name="owner">FS021_02画面</param>
    ''' <param name="inOrderno">FS021_02画面の子オーダー番号</param>
    Public Overloads Function ShowDialog(owner As IWin32Window, ByVal inOrderno As String, ByVal formType As String) As DialogResult
        _in_orderNo = inOrderno
        If formType = 1 Then
            MyOwner02 = CType(owner, TJMDesign.Fpi.FpiSystem.FS021_02Form)
        Else
            MyOwner03 = CType(owner, TJMDesign.Fpi.FpiSystem.FS021_03Form)
        End If

        Return Me.ShowDialog()
    End Function

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS020_01Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'タイトルバーの設定
        Me.WindowName.Text = "FPI    ver." & My.Application.Info.Version.ToString() & "    " & "FS020_01"
        '画面名の設定
        Me.Text = "天板図面検索画面"

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を起動しました。",
                          Me.[GetType]().Name)


        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
        connectionInfoForCamDB = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfoForCAMDatabase").ConnectionString)


        '【App.Config】から図面PDFフォルダパスを取得する。
        'FS001 図面待機秒数 x 1000
        ZumenWait = ConfigurationManager.AppSettings("Zumen_Wait") * 1000
        'FS020 天板図面PDFフォルダパス
        TenbanZumenPDFPath = ConfigurationManager.AppSettings("TenbanZumen_PDF_FolderPass")


        '初期状態
        'マスターテーブル情報取得
        Dim Lg As FS001_01Logic = New FS001_01Logic
        Try
            masterValue = Lg.SelTerminalId(connection, Me.TerminalIdLabel.Text, Me.KouteiIdLabel.Text)
        Catch ex As Exception
            LogCommon.LogError("マスターテーブル情報検索時にエラーが発生しました。検索処理を中断します。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                "マスターテーブル情報検索時にエラーが発生しました。検索処理を中断します。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = "マスターテーブル情報検索時にエラーが発生しました。検索処理を中断します。"

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try


        '---入力桁数制限---

        '---IMEモードを禁止する---
        'オーダーNo.
        Me.OrderNoTextBox.ImeMode = ImeMode.Disable

        '---DataGridViewの設定を変更---
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i
        'DataGridViewの横幅を自動調整（処理が重くなる要因）
        'Me.DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
        '行ヘッダ（左端）を非表示
        Me.DataGridView1.RowHeadersVisible = False
        '行追加・削除・編集不可
        Me.DataGridView1.AllowUserToAddRows = False
        Me.DataGridView1.AllowUserToDeleteRows = False
        Me.DataGridView1.ReadOnly = True
        '列の幅の変更不可
        Me.DataGridView1.AllowUserToResizeColumns = False
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False

        '空のデータテーブルを追加
        FS02001Ds.Tables.Add("FS020_01Dt")

        'メニューからFS020_01画面を開いた場合は閉じるボタンが見えないようにする
        If _in_orderNo = "" Then
            Me.CloseButton.Visible = False
        End If

        Me.OrderNoTextBoxPre.Text = _in_orderNo

        'フォーカスを移動する
        Me.Activate()
        Me.OrderNoTextBoxPre.Focus()


    End Sub

    ''' <summary>
    ''' 初期化処理（正常終了時に実行）
    ''' </summary>
    Private Sub execRefresh()
        '画面は初期状態に戻す
        Me.OrderNoTextBox.Text = ""
        'フォーカスを移動する
        Me.OrderNoTextBox.Focus()
    End Sub

    ''' テキストボックスのフォントサイズ対応
    Private Sub OrderNoTextBoxPre_TextChanged(sender As Object, e As EventArgs) Handles OrderNoTextBoxPre.TextChanged
        OrderNoTextBox.Text = OrderNoTextBoxPre.Text
    End Sub

    ''' <summary>
    ''' オーダーNoテキストボックスENTER時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OrderNoTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles OrderNoTextBox.KeyPress
        'エンターキー押下時
        If (e.KeyChar = Chr(13)) Then
            ExecEnterProccess()
        End If
    End Sub

    ''' <summary>
    ''' オーダーNoテキストボックステキストチェンジ処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>

    Private Sub OrderNoTextBox_TextChanged(sender As Object, e As EventArgs) Handles OrderNoTextBox.TextChanged
        If Me.OrderNoTextBox.Text.Length = 10 Then
            '入力が１０の場合エンターイベント発生
            LogCommon.LogDebug(Now() + "ExecEnterProccess Start")
            Me.ExecEnterProccess()
            LogCommon.LogDebug(Now() + "ExecEnterProccess End")
        End If
    End Sub


    ''' <summary>
    ''' オーダー番号入力時処理
    ''' </summary>
    ''' <param></param>
    ''' <returns></returns>
    Private Sub ExecEnterProccess()
        '事前チェック

        '入力値ログ出力
        Dim sb As New System.Text.StringBuilder()
        sb.AppendLine("実行されました")
        sb.AppendLine("【入力値】")
        sb.AppendFormat("オーダーNo：{0}", Me.OrderNoTextBox.Text)
        LogCommon.LogInfo(sb.ToString(),
                          Me.[GetType]().Name)

        Dim Lg As FS020_01Logic = New FS020_01Logic
        Dim rowCount As Integer = 0
        Dim firstRow As Boolean = True '先頭行
        Dim dir As New System.IO.DirectoryInfo(TenbanZumenPDFPath)
        Dim dir_ek As New System.IO.DirectoryInfo(TenbanZumenPDFPath & "使い回しEK\")
        Dim fileListA As IEnumerable(Of System.IO.FileInfo) = Nothing
        Dim fileListWork As IEnumerable(Of System.IO.FileInfo) = Nothing
        Dim fileListB As IEnumerable(Of System.IO.FileInfo) = Nothing
        Dim fileListEK As IEnumerable(Of System.IO.FileInfo) = Nothing
        Dim tmpCursor As Cursor
        tmpCursor = Cursor.Current
        Cursor.Current = Cursors.WaitCursor

        '一覧削除
        Me.DataGridView1.Rows.Clear()
        Me.MessageLabel.Text = Nothing


        '取得したディレクトリパスをチェック
        If String.IsNullOrEmpty(TenbanZumenPDFPath) Then
            '取得情報が空の場合はエラーとする。
            'メッセージを画面に出力する
            Me.MessageLabel.Text = "天板図形PDFディレクトリが存在しません。"
            Cursor.Current = tmpCursor
            Exit Sub
        End If

        '対象のsf_order_no取得
        Dim ds As DataSet = Lg.GetSfOrderNo(connection, Me.OrderNoTextBox.Text)

        For Each row As DataRow In ds.Tables(0).Rows

            If rowCount = 0 Then
                '---'sf_order_no'のPDFファイルを取得---
                fileListA = dir.EnumerateFiles(row("sf_order_no") & "*.pdf", System.IO.SearchOption.TopDirectoryOnly)
                'PDFファイル検索数をチェック
                If fileListA.Count = 0 Then
                    '対象ファイルなし
                    Exit For
                End If

            End If

            '---'sf_order_no'+'order_item_code'のPDFファイルを取得---
            If rowCount = 0 Then
                fileListB = dir.EnumerateFiles(row("sf_order_no") & "_" & row("order_item_code") & "*.pdf", System.IO.SearchOption.TopDirectoryOnly)
            Else
                fileListWork = dir.EnumerateFiles(row("sf_order_no") & "_" & row("order_item_code") & "*.pdf", System.IO.SearchOption.TopDirectoryOnly)
                For Each f As System.IO.FileInfo In fileListWork
                    fileListB = fileListB.Append(f).ToList()
                Next
            End If

            '---'EKのPDFファイルを取得---
            If rowCount = 0 Then
                fileListEK = dir_ek.EnumerateFiles(row("ek_no") & "*.pdf", System.IO.SearchOption.TopDirectoryOnly)
            Else
                fileListWork = dir_ek.EnumerateFiles(row("ek_no") & "*.pdf", System.IO.SearchOption.TopDirectoryOnly)
                For Each f As System.IO.FileInfo In fileListWork
                    fileListEK = fileListEK.Append(f).ToList()
                Next
            End If

            rowCount = rowCount + 1

        Next

        'PDFファイル検索数をチェック
        If fileListA Is Nothing And fileListB Is Nothing Then
            'fileListAもfileListBも無い場合EK検索何もしない
            If fileListEK.Count = 0 Then
                'メッセージを画面に出力する
                Me.MessageLabel.Text = "入力したオーダーの対象ファイルが存在しません。"
            ElseIf fileListEK.Count = 1 Then
                'fileListBが1件の場合、PDF出力する
                'PDF出力
                viewPdf(fileListEK(0).FullName)

                DataGridView1.Rows.Add()
                Me.DataGridView1.Rows(0).Cells(0).Value = fileListEK(0).FullName
            Else
                'fileListBが複数件存在する場合、fileListBをDataGridViewに設定
                Dim i = 0
                For Each f As System.IO.FileInfo In fileListEK
                    DataGridView1.Rows.Add()
                    Me.DataGridView1.Rows(i).Cells(0).Value = f.FullName
                    i = i + 1
                Next

            End If

        Else

            If fileListA.Count = 0 Then
                'fileListAが0件の場合
                'メッセージを画面に出力する
                Me.MessageLabel.Text = "入力したオーダーの対象ファイルが存在しません。"
            Else

                If fileListB Is Nothing Then
                    'fileListBが0件の場合、fileListAをDataGridViewに設定
                    Dim i = 0
                    For Each f As System.IO.FileInfo In fileListA
                        DataGridView1.Rows.Add()
                        Me.DataGridView1.Rows(i).Cells(0).Value = f.FullName
                        i = i + 1
                    Next
                ElseIf fileListB.Count = 0 Then
                    'fileListBが0件の場合、fileListAをDataGridViewに設定
                    Dim i = 0
                    For Each f As System.IO.FileInfo In fileListA
                        DataGridView1.Rows.Add()
                        Me.DataGridView1.Rows(i).Cells(0).Value = f.FullName
                        i = i + 1
                    Next

                ElseIf fileListB.Count = 1 Then
                    'fileListBが1件の場合、PDF出力する
                    'PDF出力
                    viewPdf(fileListB(0).FullName)

                    DataGridView1.Rows.Add()
                    Me.DataGridView1.Rows(0).Cells(0).Value = fileListB(0).FullName
                Else
                    'fileListBが複数件存在する場合、fileListBをDataGridViewに設定
                    Dim i = 0
                    For Each f As System.IO.FileInfo In fileListB
                        DataGridView1.Rows.Add()
                        Me.DataGridView1.Rows(i).Cells(0).Value = f.FullName
                        i = i + 1
                    Next
                End If

            End If

        End If

        Cursor.Current = tmpCursor
        'クリア処理
        execRefresh()
    End Sub


    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS020_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        '【App.Config】からのコネクションを閉じる
        'connection.Dispose()
        If Not backMenuFlg And Not nextWindowFlg Then
            'メニューへ戻る場合はアプリケーションを終了しない
            Application.Exit()
        End If

        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    ''' <summary>
    ''' 「メニューへ戻る」ボタン押下時処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MenuButton_Click(sender As Object, e As EventArgs) Handles MenuButton.Click
        'フラグをオン
        backMenuFlg = True
        If MyOwner02 IsNot Nothing Then
            MyOwner02.backMenuFlg = True
        ElseIf MyOwner03 IsNot Nothing Then
            MyOwner03.backMenuFlg = True
        End If
        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
            Me.[GetType]().Name)
    End Sub

    Declare Auto Function GetForegroundWindow Lib "user32.dll" () As IntPtr
    Declare Auto Function GetWindowThreadProcessId Lib "user32.dll" (hWnd As IntPtr, lpdwProcessId As Int32) As IntPtr
    Declare Auto Function AttachThreadInput Lib "user32.dll" (idAttach As Int32, idAttachTo As Int32, fAttach As Boolean) As Boolean
    Declare Auto Function SetForegroundWindow Lib "user32.dll" (hWnd As IntPtr) As Boolean
    Declare Auto Function SetWindowPos Lib "user32.dll" (hWnd As IntPtr, hWndInsertAfter As Integer, x As Integer, y As Integer, cx As Integer, cy As Integer, uFlags As Integer) As Boolean
    Declare Auto Function BringWindowToTop Lib "user32.dll" (hWnd As IntPtr) As Boolean
    Declare Auto Function SetFocus Lib "user32.dll" (hWnd As IntPtr) As IntPtr
    Declare Auto Function ShowWindowAsync Lib "user32.dll" (hWnd As IntPtr, nCmdShow As Integer) As Boolean

    <DllImport("user32.dll", EntryPoint:="SystemParametersInfo", SetLastError:=True)>
    Private Shared Function SystemParametersInfoGet(action As UInteger, param As UInteger, ByRef vparam As UInteger, init As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    <DllImport("user32.dll", EntryPoint:="SystemParametersInfo", SetLastError:=True)>
    Private Shared Function SystemParametersInfoSet(action As UInteger, param As UInteger, vparam As UInteger, init As UInteger) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

    Private Const SWP_NOSIZE As Integer = &H1
    Private Const SWP_NOMOVE As Integer = &H2
    Private Const SWP_SHOWWINDOW As Integer = &H40
    Private Const SWP_ASYNCWINDOWPOS As Integer = &H4000
    Private Const HWND_TOP As Integer = 0
    Private Const SW_SHOW As Integer = 5
    Private Const SPI_GETFOREGROUNDLOCKTIMEOUT As UInteger = &H2000
    Private Const SPI_SETFOREGROUNDLOCKTIMEOUT As UInteger = &H2001
    Private Const HWND_TOPMOST As Integer = -1
    Private Const HWND_NOTOPMOST As Integer = -2


    ''' <summary>
    ''' Windowフォームアクティブ化処理
    ''' </summary>
    Private Sub ForceActiveWindow()
        If FormActivateBat Then
            '実行しているファイルのパス を取得する。ファイル名は固定
            Dim executionAsm As Reflection.Assembly = Reflection.Assembly.GetExecutingAssembly
            Dim executingPath As String = IO.Path.GetDirectoryName(New Uri(executionAsm.CodeBase).LocalPath)
            'バッチファイルを実行する。終了を待たない
            Shell(executingPath & "\ActivateMe.bat """ & Me.Text & """", AppWinStyle.Hide)
        Else
            AppActivate(Me.Text) 'Me.Activate()ではなく、batchに合わせた
            'フォアグラウンドウィンドウを作成したスレッドのIDを取得
            Dim forePid As Int32 = GetWindowThreadProcessId(GetForegroundWindow(), IntPtr.Zero.ToInt32)
            '目的のウィンドウを作成したスレッドのIDを取得
            Dim targetPid As Int32 = GetWindowThreadProcessId(Me.Handle, 0&)
            If forePid = targetPid Then Exit Sub
            Dim timeout As UInteger = 200000
            'ForegroundLockTimeoutの現在の設定を取得
            SystemParametersInfoGet(SPI_GETFOREGROUNDLOCKTIMEOUT, 0, timeout, 0)
            'ForegroundLockTimeoutの値を0にする
            SystemParametersInfoSet(SPI_SETFOREGROUNDLOCKTIMEOUT, 0, 0, 0)
            '入力処理機構にアタッチする
            AttachThreadInput(targetPid, forePid, True)
            'ウィンドウをフォアグラウンドに持ってくる
            SetForegroundWindow(Me.Handle)
            SetWindowPos(Me.Handle, HWND_TOP, 0, 0, 0, 0, SWP_NOMOVE Or SWP_NOSIZE Or SWP_SHOWWINDOW Or SWP_ASYNCWINDOWPOS)
            BringWindowToTop(Me.Handle)
            ShowWindowAsync(Me.Handle, SW_SHOW)
            SetFocus(Me.Handle)
            'ForegroundLockTimeoutの値を元に戻す
            SystemParametersInfoSet(SPI_SETFOREGROUNDLOCKTIMEOUT, 0, timeout, 0)
            'デタッチ
            AttachThreadInput(targetPid, forePid, False)
        End If
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
        viewPdf(Me.DataGridView1.CurrentCell.Value.ToString)
    End Sub

    ''' <summary>
    ''' pdfファイルを開く
    ''' </summary>
    Private Sub viewPdf(pdfFlname As String)
        Dim oProcInfo As New ProcessStartInfo
        Dim oProc As New Process

        With oProcInfo
            .FileName = pdfFlname
            .CreateNoWindow = False
            .WindowStyle = ProcessWindowStyle.Normal
        End With
        oProc.StartInfo = oProcInfo
        If oProc.Start() = True Then
            '処理後、プログラムからプロセスを終了させる場合にはKill
            'oProc.Kill()
            'ユーザがAcrobat Reader等を終了させるまで待つ場合は、WaitForExit
            'oProc.WaitForExit()
        Else
            MessageBox.Show(
                        "天板図面pdfファイルを開く際にエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)
        End If

    End Sub

    ''' <summary>
    ''' 閉じるボタン押下
    ''' </summary>
    Private Sub CloseButton_Click(sender As Object, e As EventArgs) Handles CloseButton.Click
        backMenuFlg = False
        nextWindowFlg = True
        If MyOwner02 IsNot Nothing Then
            MyOwner02.nextWindowFlg = True
        ElseIf MyOwner03 IsNot Nothing Then
            MyOwner03.nextWindowFlg = True
        End If

        Me.Close()
    End Sub
End Class


