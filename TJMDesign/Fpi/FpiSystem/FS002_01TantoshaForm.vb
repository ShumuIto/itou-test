Imports System.Configuration
Imports System.Data.SqlClient
Imports TJMDesign.Fpi.FpiCommon

''' <summary>
''' メインベースフォームクラス
''' </summary>
Public Class FS002_01TantoshaForm
    Inherits MetroFramework.Forms.MetroForm

#Region "固定値、クラス内ローカル関数"
    Dim connection As New SqlClient.SqlConnection

    'DataGridViewのヘッダーに用いる列名（カンマ区切り）
    Const HEADERNAMESTR = "担当者名"

    '複数のメソッドで同じDataSetを使用する
    Dim FS00201Ds As DataSet = New DataSet("FS002_01Ds")

#End Region

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS002_01TantoshaForm_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'タイトルバーの設定
        'Me.Text = "FPI Ver." & My.Application.Info.Version.ToString() <--通常の画面
        Me.Text = "ピッキング担当者"

        'フォーム最大化
        'WindowState = FormWindowState.Maximized <-- FS002_01、02、03は最大化している


        '情報ログ出力
        LogCommon.LogInfo("担当者変更画面を起動しました。",
                          Me.[GetType]().Name)

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        '---DataGridViewの設定を変更---
        'DataGridViewの見出し行をDataTable物理名から日本語に上書きする
        Dim headerNameArr As String() = HEADERNAMESTR.Split(","c)
        For i = 0 To DataGridView1.Columns.Count - 1
            DataGridView1.Columns(i).HeaderCell.Value = headerNameArr.GetValue(i)
        Next i

        'フォームロード時に明細部検索実行
        Try
            '初期表示
            ExecSearch()

        Catch ex As Exception
            MessageBox.Show(
            "ピッキング担当者一覧取得処理でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'Me.MessageLabel.Text = "ピッキング担当者一覧取得処理でエラーが発生しました。"　<-- MessageLabelを設けていない

        End Try

        '列の幅の変更不可
        Me.DataGridView1.AllowUserToResizeColumns = False
        '行の幅の変更不可
        Me.DataGridView1.AllowUserToResizeRows = False

        'フォーム全体でキー入力をキャッチできるよう設定
        Me.KeyPreview = True

    End Sub

    ''' <summary>
    ''' 検索実行
    ''' </summary>
    Private Sub ExecSearch()

        Try
            Dim Lg As FS002_01Logic = New FS002_01Logic
            '---検索処理---
            '予定数・実績数・端末完了数計更新

            '明細部更新
            FS00201Ds = Lg.CreateFS002_01TantoshaDataset(connection)

            '結果をDataGridViewに設定
            Me.DataGridView1.DataSource = FS00201Ds.Tables("TantoshaDGV")

            Me.DataGridView1.CurrentCell = Nothing 'まずは選択行なしに

            Me.FocusMe()
        Catch ex As Exception
            Throw ex
        End Try

    End Sub

    ''' <summary>
    ''' 「登録ボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub TorokuButton_Click(sender As Object, e As EventArgs) Handles TorokuButton.Click


        If MsgBox("登録しますか？", vbYesNo + vbDefaultButton2, "確認") = vbNo Then 'はい、いいえで、いいえをデフォルトに。
            Exit Sub
        End If

        'データコマンドを定義
        Dim command As SqlCommand
        'トランザクションを定義
        Dim tran As SqlTransaction = Nothing
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '更新処理中のカーソルを<処理中>にするため
        Dim tmpCursor As Cursor

        '更新処理
        'SQL本文用の変数定義
        Dim Sc As SqlCommon = New SqlCommon
        Dim sqlQuery0 As Text.StringBuilder
        Dim sqlQuery1 As Text.StringBuilder
        Dim tantoName As String
        Try
            tmpCursor = Cursor.Current
            Cursor.Current = Cursors.WaitCursor

            sqlQuery0 = Sc.CreateFS002_01DeleteTantosha()
            'データコマンドを作成する
            command = New SqlCommand(sqlQuery0.ToString, connection)
            Try
                'コネクションを開く
                connection.Open()
                'トランザクションの開始
                tran = connection.BeginTransaction
                command.Transaction = tran
                'Delete文を実行
                command.ExecuteNonQuery()

                For i = 0 To DataGridView1.Rows.Count - 1
                    If Me.DataGridView1(0, i).Value IsNot DBNull.Value Then
                        tantoName = Trim(Me.DataGridView1(0, i).Value)
                        If tantoName <> "" Then
                            sqlQuery1 = Sc.CreateFS002_01InsertTantosha()
                            'SQL文のバインド変数箇所に値を設定する
                            sqlQuery1.Replace("@REPLACE1", "'" & tantoName & "'")  'ピッキング担当者名
                            command.CommandText = sqlQuery1.ToString
                            'insert文を実行
                            command.ExecuteNonQuery()
                        End If
                    End If
                Next i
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
                ''呼び出し元にexceptionを返す
                'Throw ex
                MessageBox.Show(
            "登録処理でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

                'メッセージを画面に出力する
                'Me.MessageLabel.Text = "印刷処理でエラーが発生しました。"
            Finally
                'リソース解放
                tran.Dispose()
                command.Dispose()
                connection.Close()
            End Try

            Try
                '再表示実行
                ExecSearch()
            Catch ex As Exception
                MessageBox.Show(
                    "登録後の再表示でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

                'メッセージを画面に出力する
                'Me.MessageLabel.Text = "印刷後の再表示でエラーが発生しました。"
            End Try
            Cursor.Current = tmpCursor

        Catch ex As Exception
            MessageBox.Show(
            "登録処理でエラーが発生しました。",
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            'Me.MessageLabel.Text = "印刷処理でエラーが発生しました。"
        End Try
    End Sub

    ''' <summary>
    ''' 「キャンセルボタン」押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CanclButton_Click(sender As Object, e As EventArgs) Handles CanclButton.Click

        Try
            '処理に時間がかかるようならここでカーソルを<処理中>に変える
            'Dim tmpCursor As Cursor
            'tmpCursor = Cursor.Current
            'Cursor.Current = Cursors.WaitCursor
            '再表示実行
            ExecSearch()
            'Cursor.Current = tmpCursor
        Catch ex As Exception
            MessageBox.Show(
                    "再表示でエラーが発生しました。",
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            'Me.MessageLabel.Text = "再表示でエラーが発生しました。"
        End Try

    End Sub
End Class
