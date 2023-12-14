Imports log4net

Public Class LogCommon
    'Log4netオブジェクト宣言
    Private Shared log As ILog = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType)

    'エラーメール設定
    'タイトル
    Public Shared ermlSubject As String = ""
    '送信者の名前
    Public Shared ermlFrom_Name As String = ""
    '送信者のメールアドレス
    Public Shared ermlFrom_Address As String = ""
    '宛先の名前
    Public Shared ermlTo_Name As String = ""
    ''宛先のメールアドレス
    ''Public Shared ermlTo_Address As String = ""
    '宛先のメールアドレス1～6
    Public Shared ermlTo_Address() As String = {"", "", "", "", "", ""}
    'CCのメールアドレス1～6
    Public Shared ermlCc_Address() As String = {"", "", "", "", "", ""}


    ''' <summary>
    ''' Debugレベルログ出力
    ''' </summary>
    ''' <param name="str"></param>
    Public Shared Sub LogDebug(ByVal str As String)
        log.Debug(str)
    End Sub

    ''' <summary>
    ''' Infoレベルログ出力
    ''' </summary>
    ''' <param name="str">ログ出力文字列</param>
    Public Shared Sub LogInfo(ByVal str As String)
        log.Info(str)
    End Sub

    ''' <summary>
    ''' Infoレベルログ出力（出力文言にログクラス名追加）
    ''' </summary>
    ''' <param name="str">ログ出力文字列</param>
    ''' <param name="className">クラス名</param>
    Public Shared Sub LogInfo(ByVal str As String, ByVal className As String)
        GlobalContext.Properties("className") = className
        log.Info(str)
    End Sub

    ''' <summary>
    ''' Warnレベルログ出力
    ''' </summary>
    ''' <param name="str">ログ出力文字列</param>
    Public Shared Sub LogWarn(ByVal str As String, ByVal ex As Exception)
        log.Warn(str, ex)
    End Sub

    ''' <summary>
    ''' Errorレベルログ出力
    ''' </summary>
    ''' <param name="str">ログ出力文字列</param>
    ''' <param name="ex"></param>
    Public Shared Sub LogError(ByVal str As String, ByVal ex As Exception)
        log.Error(str, ex)
        'Errorエラー時はメール送信する
        SendErrMail("Error", ex.Message, str)
    End Sub

    ''' <summary>
    ''' Errorレベルログ出力（出力文言にログクラス名追加）
    ''' </summary>
    ''' <param name="str">ログ出力文字列</param>
    ''' <param name="ex"></param>
    ''' <param name="className">クラス名</param>
    Public Shared Sub LogError(ByVal str As String, ByVal ex As Exception, ByVal className As String)
        GlobalContext.Properties("className") = className
        log.Error(str, ex)
        'Errorエラー時はメール送信する
        SendErrMail("Error", ex.Message, str)
    End Sub

    ''' <summary>
    ''' Fatalレベルログ出力
    ''' </summary>
    ''' <param name="str">ログ出力文字列</param>
    Public Shared Sub LogFatal(ByVal str As String, ByVal ex As Exception)
        log.Fatal(str, ex)
        'Fatalエラー時はメール送信する
        SendErrMail("Fatal", ex.Message, str)
    End Sub


    ''' <summary>
    ''' ログ出力に必要なユーザ名・マシン名をプロパティに設定する
    ''' </summary>
    Public Shared Sub LogSetting()
        GlobalContext.Properties("userName") = Environment.UserName
        GlobalContext.Properties("machineName") = Environment.MachineName
    End Sub

    ''' <summary>
    ''' ログ出力に合わせてエラー通知メールを送信する
    ''' </summary>
    ''' <param name="strLevel">エラーレベル Error or Fatal</param>
    ''' <param name="errstr">エラー内容</param>
    ''' <param name="logstr">ログに書かれた内容</param>
    Public Shared Async Sub SendErrMail(ByVal strLevel As String, ByVal errstr As String, ByVal logstr As String)

        Try
            Dim mailsvSection As System.Collections.Specialized.NameValueCollection = CType(System.Configuration.ConfigurationManager.GetSection("mailsvSettings"), System.Collections.Specialized.NameValueCollection)

            'メールタイトル
            Dim Subject As String = ermlSubject
            'メール本文
            Dim BodyText As String = "エラーが発生しました。[" & strLevel & "]" & vbCrLf & vbCrLf & errstr & vbCrLf
            BodyText = BodyText & "userName:" & Environment.UserName & vbCrLf & "machineName:" & Environment.MachineName & vbCrLf
            BodyText = BodyText & vbCrLf & logstr
            '送信者の名前
            Dim From_Name As String = ermlFrom_Name
            '送信者のメールアドレス
            Dim From_Address As String = ermlFrom_Address
            '宛先の名前
            Dim To_Name As String = ermlTo_Name
            '宛先のメールアドレス
            'Dim To_Address As String = ermlTo_Address
            'SMTP サーバー
            Dim SmtpServer As String = mailsvSection("SmtpServer")
            'ポート
            Dim Port As Integer = CType(mailsvSection("Port"), Integer)
            'サーバー認証ユーザー名
            Dim Auth_Username As String = mailsvSection("Auth_Username")
            'サーバー認証パスワード
            Dim Auth_Password As String = mailsvSection("Auth_Password")

            Dim oMsg = New MimeKit.MimeMessage
            '送信者
            oMsg.From.Add(New MimeKit.MailboxAddress(From_Name, From_Address))
            '宛先
            ''oMsg.To.Add(New MimeKit.MailboxAddress(To_Name, To_Address))

            '宛先とCC アドレスの設定があればAddする
            For i As Integer = 0 To 5
                If ermlTo_Address(i) <> "" Then
                    oMsg.To.Add(New MimeKit.MailboxAddress(To_Name, ermlTo_Address(i)))
                End If
                To_Name = ""
            Next
            For i As Integer = 0 To 5
                If ermlCc_Address(i) <> "" Then
                    oMsg.Cc.Add(New MimeKit.MailboxAddress("", ermlCc_Address(i)))
                End If
            Next

            'タイトル
            oMsg.Subject = Subject
            '本文
            Dim oTextPart = New MimeKit.TextPart(MimeKit.Text.TextFormat.Text)
            oTextPart.Text = BodyText
            oMsg.Body = oTextPart

            Using oClient = New MailKit.Net.Smtp.SmtpClient()
                Try
                    Await oClient.ConnectAsync(SmtpServer, Port, MailKit.Security.SecureSocketOptions.None) '接続
                    If Auth_Username <> "" And Auth_Password <> "" Then
                        Await oClient.AuthenticateAsync(Auth_Username, Auth_Password) '認証
                    End If
                    Await oClient.SendAsync(oMsg) '送信
                    Await oClient.DisconnectAsync(True) '切断
                Catch ex As Exception
                    log.Error("メールの送信が失敗しました。", ex)
                    Throw New Exception(ex.Message & vbCrLf & vbCrLf & "メールの送信が失敗しました。")
                End Try
            End Using

        Catch ex As Exception
            log.Error("FPI.exe.configファイルの読み込みに失敗しました。", ex)
            Throw ex
        End Try
    End Sub
End Class
