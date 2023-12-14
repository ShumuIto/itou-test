Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports TJMDesign.Fpi.FpiSystem
Public Class FpiLogin
    Inherits MetroFramework.Forms.MetroForm

    '固定値
    Dim connection As New SqlClient.SqlConnection

    '複数のメソッドで同じDataSetを使用する
    Dim ds As DataSet = New DataSet("FpiLoginDs")

    Dim terminal_id As String

    Public CommandLineArgs As String

    'バックグラウンドの終了を示すフラグ（Shown後に即閉じる）
    Dim IsBgProcess As Boolean

    ''' <summary>
    ''' ロード（バッチ処理用）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FpiLogin_Load(sender As Object, e As EventArgs) Handles Me.Load
        'ログ出力用のユーザ名・マシン名を設定する
        LogCommon.LogSetting()


        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)

        ''ログ出力用のユーザ名・マシン名を設定する
        'LogCommon.LogSetting()
        If Not String.IsNullOrWhiteSpace(CommandLineArgs) Then
            If CommandLineArgs.Equals(ConstCommon.FormID.FS013) Then
                Dim fS013_01Logic As New FS013_01Logic
                Dim exportFL006Result As Boolean

                exportFL006Result = fS013_01Logic.ExportFL006()

                If Not exportFL006Result Then
                    'エラー処理を行う場合ここに記載
                End If

                '情報ログ出力
                LogCommon.LogInfo("FS013　仕入先用部材番号バッチ印刷を終了しました。",
                              Me.[GetType]().Name)

            ElseIf CommandLineArgs.Equals(ConstCommon.FormID.FS015) Then
                Dim fs015_01Form As New FS015_01Form
                fs015_01Form.ExecuteBackgroundPrint()
            ElseIf CommandLineArgs.Equals(ConstCommon.FormID.FS032) Then
                Dim fS032_01Logic As New FS032_01Logic
                Dim WtCdNoRegistResult As Boolean

                WtCdNoRegistResult = fS032_01Logic.InportWTchakkoujun()
                If Not WtCdNoRegistResult Then
                    'エラー処理を行う場合ここに記載
                End If

                '情報ログ出力
                LogCommon.LogInfo("FS032　WT用着工順登録バッチを終了しました。",
                              Me.[GetType]().Name)

            End If

            IsBgProcess = True
        End If

        ' バッチ起動のパラメーター取得
        'If Not AppDomain.CurrentDomain.SetupInformation.ActivationArguments Is Nothing Then

        '    If AppDomain.CurrentDomain.SetupInformation.ActivationArguments.ActivationData(0).Equals(ConstCommon.FormID.FS032) Then
        '        Dim fS032_01Logic As New FS032_01Logic
        '        Dim WtCdNoRegistResult As Boolean

        '        WtCdNoRegistResult = fS032_01Logic.InportWTchakkoujun()
        '        If Not WtCdNoRegistResult Then
        '            'エラー処理を行う場合ここに記載
        '        End If

        '        '情報ログ出力
        '        LogCommon.LogInfo("FS032　WT用着工順登録バッチを終了しました。",
        '                          Me.[GetType]().Name)
        '    End If

        '    IsBgProcess = True
        'End If

    End Sub

    ''' <summary>
    ''' 画面読み込み時の処理（初期表示）
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FpiLogin_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        'バックグラウンド処理の場合即閉じる
        If IsBgProcess Then
            Me.Close()
        End If

        Try
            '---コンボボックス作成処理---
            Dim Lg As FpiLoginLogic = New FpiLoginLogic

            ds = Lg.ReturnTerminalId(connection, ds)
            ds = Lg.ReturnKouteiId(connection, ds)

        Catch ex As Exception
            MessageBox.Show("コンボボックス生成時にエラーが発生しました。")
            Exit Sub
        End Try

        Me.KouteiComboBox.DataSource = ds.Tables("KouteiComboBox")
        Me.KouteiComboBox.DisplayMember = "koutei_name"
        Me.KouteiComboBox.ValueMember = "koutei_id"
        'テキスト編集不可とする
        Me.KouteiComboBox.DropDownStyle = ComboBoxStyle.DropDownList

        '端末名を取得
        terminal_id = Environment.MachineName

        '端末IDに紐づくレコードがある場合は先頭の1行から工程IDを取得する
        Dim tRow = From en In ds.Tables(0).AsEnumerable()
                   Where en.Field(Of String)("terminal_id") = terminal_id
                   Select en
        If (tRow.Count = 0) Then
            '端末がDBに存在しない場合は、ログイン情報が取得できない為エラーと扱い画面を閉じる
            MessageBox.Show(
                "端末情報がDBから取得できません。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
            Me.Close()
        Else
            Dim kRow = From en In ds.Tables("KouteiComboBox").AsEnumerable()
                       Where en.Field(Of String)("koutei_id") = tRow(0)("koutei_id").ToString
                       Select en
            '工程名デフォルト値を設定
            Me.KouteiComboBox.SelectedValue = kRow(0)("koutei_id").ToString

            'userSettingsを取得する/指定があればuser.configを作成する
            getMySettings()
        End If

    End Sub

    ''' <summary>
    ''' ログインボタン押下時イベント処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub LoginButton_Click(sender As Object, e As EventArgs) Handles LoginButton.Click
        'コンボボックスで選択されたDataRowを取得
        Dim selKouteiComboBoxRow = Me.KouteiComboBox.SelectedItem

        '入力チェック
        If (selKouteiComboBoxRow("koutei_name").Equals(DBNull.Value)) Then
            MessageBox.Show(
                "工程名が空です。",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
            Exit Sub
        End If

        'メニュー画面を起動
        Dim f As New FpiMenu()
        Dim tRow = From en In ds.Tables(0).AsEnumerable()
                   Where en.Field(Of String)("terminal_id") = terminal_id
                   Select en

        '遷移先にログイン情報を引き渡し
        f.TerminalIdLabel.Text = tRow(0)("terminal_id")
        f.KouteiIdLabel.Text = selKouteiComboBoxRow("koutei_id")
        f.AuthorityCodeLabel.Text = tRow(0)("authority_code")
        f.ListPrinterNameLabel.Text = tRow(0)("list_printer_name")
        f.LabelPrinterNameLabel1.Text = tRow(0)("label_printer_name_1")
        f.LabelPrinterNameLabel2.Text = tRow(0)("label_printer_name_2")
        f.LabelPrinterNameLabel3.Text = tRow(0)("label_printer_name_3")
        f.LabelPrinterNameLabel4.Text = tRow(0)("label_printer_name_4")
        f.LabelPrinterNameLabel5.Text = tRow(0)("label_printer_name_5")
        f.initFormID = tRow(0)("initial_menu")

        'ログイン情報をログ出力
        Dim sb As New System.Text.StringBuilder()
        With sb
            .AppendLine("FPIシステムにログインしました。")
            .AppendLine("----------------------")
            .AppendLine("【FPIログイン】")
            .AppendLine("端末ID　　　　　　：" & tRow(0)("terminal_id"))
            .AppendLine("工程名　　　　　　：" & selKouteiComboBoxRow("koutei_name"))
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
        f.Show()
        Me.Close()

    End Sub

    ''' <summary>
    ''' userSettingsを取得する
    ''' </summary>
    ''' <param name=""></param>
    Private Sub getMySettings()

        'メールタイトル
        LogCommon.ermlSubject = My.Settings("Subject")
        '送信者の名前
        LogCommon.ermlFrom_Name = My.Settings("From_Name")
        '送信者のメールアドレス
        LogCommon.ermlFrom_Address = My.Settings("From_Address")
        '宛先の名前
        LogCommon.ermlTo_Name = My.Settings("To_Name")
        '宛先のメールアドレス
        LogCommon.ermlTo_Address(0) = My.Settings("To_Address")
        '宛先のメールアドレス2～6 値なし、ではなく、キーそのものがない場合があるかもしれない。
        Try
            LogCommon.ermlTo_Address(1) = My.Settings("To_Address2")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlTo_Address(2) = My.Settings("To_Address3")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlTo_Address(3) = My.Settings("To_Address4")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlTo_Address(4) = My.Settings("To_Address5")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlTo_Address(5) = My.Settings("To_Address6")
        Catch ex As Exception
        End Try

        Try
            LogCommon.ermlCc_Address(0) = My.Settings("Cc_Address")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlCc_Address(1) = My.Settings("Cc_Address2")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlCc_Address(2) = My.Settings("Cc_Address3")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlCc_Address(3) = My.Settings("Cc_Address4")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlCc_Address(4) = My.Settings("Cc_Address5")
        Catch ex As Exception
        End Try
        Try
            LogCommon.ermlCc_Address(5) = My.Settings("Cc_Address6")
        Catch ex As Exception
        End Try

        'user.configファイルを作成する否か
        Dim UserConfigCrStr As String = ConfigurationManager.AppSettings("UserConfig_CREATE")
        Dim UserConfigCr As Boolean = (Strings.UCase(UserConfigCrStr) = "YES")

        Dim myConfig As System.Configuration.Configuration = System.Configuration.ConfigurationManager.OpenExeConfiguration(System.Configuration.ConfigurationUserLevel.PerUserRoamingAndLocal)
        If UserConfigCr Then
            LogCommon.LogInfo("Create user.configのFilePath：" & myConfig.FilePath)
            '設定の値を変更する(User.configを作成するため)
            My.Settings("Subject") = My.Settings("Subject")   'ex "エラー報告メール"
            My.Settings("From_Name") = My.Settings("From_Name") 'ex "FPIシステム担当"
            My.Settings("From_Address") = My.Settings("From_Address") 'ex "from@tjmdesigm.com"
            My.Settings("To_Name") = My.Settings("To_Name") 'ex "FPI担当者担当"
            Try
                My.Settings("To_Address") = My.Settings("To_Address") 'ex "to@tjmdesigm.com"
            Catch ex As Exception
            End Try
            Try
                My.Settings("To_Address2") = My.Settings("To_Address2")
            Catch ex As Exception
            End Try
            Try
                My.Settings("To_Address3") = My.Settings("To_Address3")
            Catch ex As Exception
            End Try
            Try
                My.Settings("To_Address4") = My.Settings("To_Address4")
            Catch ex As Exception
            End Try
            Try
                My.Settings("To_Address5") = My.Settings("To_Address5")
            Catch ex As Exception
            End Try
            Try
                My.Settings("To_Address6") = My.Settings("To_Address6")
            Catch ex As Exception
            End Try
            Try
                My.Settings("Cc_Address") = My.Settings("Cc_Address")
            Catch ex As Exception
            End Try
            Try
                My.Settings("Cc_Address2") = My.Settings("Cc_Address2")
            Catch ex As Exception
            End Try
            Try
                My.Settings("Cc_Address3") = My.Settings("Cc_Address3")
            Catch ex As Exception
            End Try
            Try
                My.Settings("Cc_Address4") = My.Settings("Cc_Address4")
            Catch ex As Exception
            End Try
            Try
                My.Settings("Cc_Address5") = My.Settings("Cc_Address5")
            Catch ex As Exception
            End Try
            Try
                My.Settings("Cc_Address6") = My.Settings("Cc_Address6")
            Catch ex As Exception
            End Try
            My.Settings.Save()
        Else
            LogCommon.LogInfo("Read user.configのFilePath：" & myConfig.FilePath)
        End If
    End Sub

End Class