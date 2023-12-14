Imports System.Configuration
Imports TJMDesign.Fpi.FpiCommon
Imports System.Data.SqlClient

Public Class FC999_99Form
    '固定値  
    Dim connection As New SqlClient.SqlConnection
    Dim A4PrinterName As String
    Dim LabelPrinterName1 As String
    Dim LabelPrinterName3 As String
    Dim LabelPrinterName4 As String

    '「メニューへ戻る」を押下したかどうかの判断用
    Dim backMenuFlg As Boolean

    '外部DB用コネクション
    Dim connectionInfoForCamDB As New SqlClient.SqlConnection

    'FL003 マルナカボーリングCSVパス
    Dim marunakaCSVPath1 As String = ""
    Dim marunakaCSVPath2 As String = ""


    Private Sub FC999_99Form_Shown(sender As Object, e As EventArgs) Handles Me.Shown

        '画面名の設定
        Me.WindowName.Text = "FPI    Ver." & My.Application.Info.Version.ToString() & "    " & "FS999_99"
        'タイトルバーの設定
        Me.Text = "共通部品デバッグ用画面"

        'プリンタ名の設定
        A4PrinterName = Me.ListPrinterNameLabel.Text
        LabelPrinterName1 = Me.LabelPrinterNameLabel1.Text
        LabelPrinterName3 = Me.LabelPrinterNameLabel3.Text

        '【App.Config】からコネクションを指定する
        connection = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfo").ConnectionString)
        connectionInfoForCamDB = New SqlClient.SqlConnection(ConfigurationManager.ConnectionStrings("connectionInfoForCAMDatabase").ConnectionString)

        '【App.Config】からマルナカボーリングCSVフォルダパスを取得する。
        marunakaCSVPath1 = ConfigurationManager.AppSettings("FL003_01_CSV_FolderPass1")
        marunakaCSVPath2 = ConfigurationManager.AppSettings("FL003_01_CSV_FolderPass2")

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'FC002テスト ステータス20
        Dim FC002Test As New FC002
        Dim result As String

        result = FC002Test.UpdateStatus(connection,
                                         "maruyamaaa",
                                         "5493960010",
                                         "20",
                                         "20",
                                         "0")

        'result = FC002Test.UpdateStatus(connection,
        '                                 "maruyama",
        '                                 "4844380000",
        '                                 "21",
        '                                 "0")
        Dim a As String = result

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'FC002テスト ステータス40
        Dim FC002Test As New FC002
        Dim result As String

        result = FC002Test.UpdateStatus(connection,
                                         "maruyama",
                                         "5489259999",
                                         "40",
                                         "40",
                                         "0")
        Dim a As String = result

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'FC002テスト ステータス120
        Dim FC002Test As New FC002
        Dim result As String

        'result = FC002Test.UpdateStatus(connection,
        '                                 "maruyama",
        '                                 "E065046911",
        '                                 "20",
        '                                 "1")
        result = FC002Test.UpdateStatus(connection,
                                         "maruyama",
                                         "9E065046911",
                                         "20",
                                         "20",
                                         "1")
        Dim a As String = result

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        'FC002テスト ステータス140
        Dim FC002Test As New FC002
        Dim result As String

        result = FC002Test.UpdateStatus(connection,
                                         "maruyamaa",
                                         "E065046911",
                                         "40",
                                         "40",
                                         "1")
        Dim a As String = result

    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim FC004Test As New FC004
        Dim result As String = ""
        'FC004テスト
        Dim i As Integer = 4

        If i = 0 Then
            '0.入力パラメータ指定のオーダー番号がない場合はエラー
            Try
                result = FC004Test.UpdateMLocationNo(connection, "maruyama", "x844380000")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then
            '1.入力パラメータ指定のオーダー番号が親オーダーNoのときはエラー
            result = FC004Test.UpdateMLocationNo(connection, "maruyama", "4967510020")

        ElseIf i = 2 Then
            '2.入力パラメータ指定のオーダー番号から、親オーダーNoのレコードが見つからないときはエラー
            '親オーダー：496751002xが見つからない
            result = FC004Test.UpdateMLocationNo(connection, "maruyama", "E065048601")

        ElseIf i = 3 Then
            '3.入力パラメータ指定のオーダー番号から、親オーダーが見つかった。
            '親オーダーの一時置場で、子オーダーが更新される
            '親オーダー：496751002xが見つからない
            result = FC004Test.UpdateMLocationNo(connection, "maruyama", "E065046940")

        ElseIf i = 4 Then
            '4.入力パラメータ指定のオーダー番号から、親オーダーの一時置場：location_noは空だった。
            'M番号マスタで対象のデータがなかった。採番できませんエラーが発生
            result = FC004Test.UpdateMLocationNo(connection, "maruyama", "E065046940")

        ElseIf i = 5 Then
            '4.入力パラメータ指定のオーダー番号から、親オーダーの一時置場：location_noは空だった。
            'M番号マスタでMINのM番号が取得され、親、子が更新される。
            result = FC004Test.UpdateMLocationNo(connection, "maruyama", "E065046940")

        End If

        Dim a As String = result

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Dim FC005Test As New FC005
        Dim result As String = ""
        'FC005テスト
        Dim i As Integer = 4

        If i = 0 Then
            '0.入力パラメータ指定のオーダー番号がない場合はエラー
            Try
                result = FC005Test.UpdateCMLocationNo(connection, "maruyama", "x844380000")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        ElseIf i = 1 Then
            '1.入力パラメータ指定のオーダー番号が親オーダーNoのときはエラー
            result = FC005Test.UpdateCMLocationNo(connection, "maruyama", "4967510020")

        ElseIf i = 2 Then
            '2.入力パラメータ指定のオーダー番号から、親オーダーNoのレコードが見つからないときはエラー
            '親オーダー：496751002xが見つからない
            result = FC005Test.UpdateCMLocationNo(connection, "maruyama", "E065048601")

        ElseIf i = 3 Then
            '3.入力パラメータ指定のオーダー番号から、親オーダーが見つかった。
            '親オーダーの一時置場で、子オーダーが更新される
            result = FC005Test.UpdateCMLocationNo(connection, "maruyama", "E065046940")

        ElseIf i = 4 Then
            '4.入力パラメータ指定のオーダー番号から、親オーダーの一時置場：location_noは空だった。
            'M番号マスタで対象のデータがなかった。採番できませんエラーが発生
            Try
                result = FC005Test.UpdateCMLocationNo(connection, "maruyama", "E065046940")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 5 Then
            '4.入力パラメータ指定のオーダー番号から、親オーダーの一時置場：location_noは空だった。
            'M番号マスタでMINのM番号が取得され、親、子が更新される
            result = FC005Test.UpdateCMLocationNo(connection, "maruyama", "E065046940")

        End If

        Dim a As String = result

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Dim FC006Test As New FC006
        Dim result As String = ""

        'FC006テスト
        Dim i As Integer = 3

        If i = 0 Then
            '0.入力パラメータ指定のオーダー番号がない場合はエラー
            '"ZE00024"：該当データ存在しません　が返る。
            Try
                result = FC006Test.UpdateTOKLocationNo(connection, "maruyama", "x844380000")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then
            '1.入力パラメータ指定のオーダー番号が親オーダー
            'デバッグ途中で、無理やり、存在しない受注番号を指定する
            '"ZE00024"：該当データ存在しません　が返る。
            'カゴ車Noありの状態で、製造オーダーの一時置場を更新する。
            result = FC006Test.UpdateTOKLocationNo(connection, "maruyama", "4967510020")

        ElseIf i = 2 Then
            '3.カゴ車Noがnullの場合のパスを確認する。
            '注文番号の先頭3桁が"135"の場合
            result = FC006Test.UpdateTOKLocationNo(connection, "maruyama", "4967510060")

        ElseIf i = 3 Then
            '3.カゴ車Noがnullの場合のパスを確認する。
            '注文番号の先頭3桁が"135"以外の場合
            Try
                'result = FC006Test.UpdateTOKLocationNo(connection, "maruyama", "4972450480")
                result = FC006Test.UpdateTOKLocationNo(connection, "maruyama", "5007590010")


            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        End If

        Dim a As String = result

    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Dim FC007Test As New FC007
        Dim result As String = ""

        'FC007テスト
        Dim i As Integer = 101

        If i = 0 Then
            '0.入力パラメータ指定のオーダー番号がない場合はエラー
            '"ZE00024"：該当データ存在しません　が返る。
            Try
                result = FC007Test.InsertDoorLocationNo(connection, "maruyama", "4967510020", "D01")
                'result = FC007Test.InsertLocationNo(connection, "maruyama", "x844380000", "D01")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then
            '1.入力パラメータ指定のオーダー番号が親オーダー
            'デバッグ途中で、無理やり、存在しない受注番号を指定する
            '"ZE00024"：該当データ存在しません　が返る。
            'カゴ車Noありの状態で、製造オーダーの一時置場を更新する。
            result = FC007Test.InsertDoorLocationNo(connection, "maruyama", "4967510020", "D02")

        ElseIf i = 101 Then
            'FS001_01 共通処理：扉台車番号解放処理をデバッグ、テストするためのデータ更新処理
            'この処理を通した後に、
            'FS001_01LogicクラスのDeleteDoorMasterUpdateLocationNoメソッドを呼び出し、
            'DeleteDoorMasterUpdateLocationNoの動作を確認する。

            result = FC007Test.InsertDoorLocationNo(connection, "FS001_TEST", "4967510020", "D02")
            result = FC007Test.InsertDoorLocationNo(connection, "FS001_TEST", "E065046931", "D02")
            result = FC007Test.InsertDoorLocationNo(connection, "FS001_TEST", "E065046932", "D02")
            result = FC007Test.InsertDoorLocationNo(connection, "FS001_TEST", "E065046933", "D02")
            result = FC007Test.InsertDoorLocationNo(connection, "FS001_TEST", "E065046940", "D02")

        End If
        Dim a As String = result

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Dim FC008Test As New FC008
        Dim result As String = ""

        'FC008テスト
        Dim i As Integer = 2

        If i = 0 Then
            '0.入力パラメータの手動採番番号が5桁以上の場合はエラー
            '"FE00006"が返る。
            Try
                result = FC008Test.UpdateManualLocationNo(connection, "maruyama", "4967510020", "RX78-2")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then
            '1.入力パラメータのオーダーNoが存在しない場合はエラー
            '"ZE00024"が返る。
            Try
                result = FC008Test.UpdateManualLocationNo(connection, "maruyama", "x967510020", "RX781")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 2 Then
            '2.正常終了パターン
            Try
                result = FC008Test.UpdateManualLocationNo(connection, "maruyama", "4967510020", "RX781")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try


        End If

        Dim a As String = result
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        Dim FC003Test As New FC003
        Dim result As String = ""

        'FC003→FS004テスト
        Dim i As Integer = 1

        If i = 0 Then
            Try
                result = FC003Test.IchijiOkiba(connection, "maruyama", "", "0", "", "")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then
            Try
                result = FC003Test.IchijiOkiba(connection, "maruyama", "E065046940", "1", "", "")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        End If

        Dim a As String = result

    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles Button11.Click
        Dim FC003Test As New FC003
        Dim result As String = ""

        'FC003→FS005テスト
        Dim i As Integer = 0

        If i = 0 Then
            Try
                result = FC003Test.IchijiOkiba(connection, "maruyama", "E065046940", "2", "", "")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then

        End If

        Dim a As String = result

    End Sub

    Private Sub Button12_Click(sender As Object, e As EventArgs) Handles Button12.Click
        Dim FC003Test As New FC003
        Dim result As String = ""

        'FC003→FS006テスト
        Dim i As Integer = 0

        If i = 0 Then
            Try
                result = FC003Test.IchijiOkiba(connection, "maruyama", "4967510020", "3", "", "")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then

        End If

        Dim a As String = result

    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles Button13.Click
        Dim FC003Test As New FC003
        Dim result As String = ""

        'FC003→FS007テスト
        Dim i As Integer = 0

        If i = 0 Then
            Try
                result = FC003Test.IchijiOkiba(connection, "maruyama", "4967510020", "4", "D02", "")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then

        End If

        Dim a As String = result

    End Sub

    Private Sub Button14_Click(sender As Object, e As EventArgs) Handles Button14.Click
        Dim FC003Test As New FC003
        Dim result As String = ""

        'FC003→FS008テスト
        Dim i As Integer = 0

        If i = 0 Then
            Try
                result = FC003Test.IchijiOkiba(connection, "maruyama", "4967510020", "5", "", "MS06S")
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then

        End If

        Dim a As String = result

    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles Button17.Click
        'FC009_1
        Dim FC009Test As New FC009
        Dim result As String = ""
        'PDFフォルダパス（app.configより取得）
        Dim dirPath() As String = {"", "", ""}

        'FC009→FS010テスト
        Dim i As Integer = 0

        If i = 0 Then
            Try
                result = FC009Test.ZumenKidou(connection, "4967510020", "1", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then
        End If

        Dim a As String = result

    End Sub

    Private Sub Button16_Click(sender As Object, e As EventArgs) Handles Button16.Click
        'FC009_2
        Dim FC009Test As New FC009
        Dim result As String = ""
        'PDFフォルダパス（app.configより取得）
        Dim dirPath() As String = {"", "", ""}

        'FC009→FS011テスト
        Dim i As Integer = 0

        If i = 0 Then
            Try
                result = FC009Test.ZumenKidou(connection, "4967510020", "2", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then
        End If

        Dim a As String = result

    End Sub

    Private Sub Button15_Click(sender As Object, e As EventArgs) Handles Button15.Click
        'FC009_3
        Dim FC009Test As New FC009
        Dim result As String = ""
        'PDFフォルダパス（app.configより取得）
        Dim dirPath() As String = {"", "", ""}

        'FC009→FS012テスト
        Dim i As Integer = 0

        If i = 0 Then
            Try
                result = FC009Test.ZumenKidou(connection, "4967510070", "3", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try

        ElseIf i = 1 Then
        End If

        Dim a As String = result


    End Sub

    Private Sub Button20_Click(sender As Object, e As EventArgs) Handles Button20.Click
        'FC010_1
        Dim FC010Test As New FC010
        Dim result As String = ""
        'PDFフォルダパス（app.configより取得）
        Dim dirPath() As String = {"", "", ""}

        'FS010テスト
        Dim i As Integer = 1


        If i = 0 Then
            Try
                'エラーPDFファイルが表示される
                'result = FC010Test.DispBuzaizuPdt(connection, "x844380000")
                result = FC010Test.DispBuzaizuPdf(connection, "4844380000", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        ElseIf i = 1 Then
            Try
                '部材図EKのPDFファイルが表示される（FT0216）
                result = FC010Test.DispBuzaizuPdf(connection, "4967510020", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        ElseIf i = 2 Then
            Try
                '部材図StのPDFファイルが表示される（FT0216）
                result = FC010Test.DispBuzaizuPdf(connection, "1219310120", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        End If

        Dim a As String = result

    End Sub

    Private Sub Button19_Click(sender As Object, e As EventArgs) Handles Button19.Click
        'FC011_1
        Dim FC011Test As New FC011
        Dim result As String = ""
        'PDFフォルダパス（app.configより取得）
        Dim dirPath() As String = {"", "", ""}

        'FS011テスト
        Dim i As Integer = 1

        If i = 0 Then
            Try
                'エラーPDFファイルが表示される
                'result = FC011Test.DispKumizuPdf(connection, "x844380000")
                result = FC011Test.DispKumizuPdf(connection, "4844380000", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        ElseIf i = 1 Then
            Try
                '組図EKのPDFファイルが表示される（FT0216）
                result = FC011Test.DispKumizuPdf(connection, "4967510020", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        ElseIf i = 2 Then
            Try
                '組図図StのPDFファイルが表示される（FT0216）
                result = FC011Test.DispKumizuPdf(connection, "1219310120", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        End If

        Dim a As String = result

    End Sub

    Private Sub Button18_Click(sender As Object, e As EventArgs) Handles Button18.Click
        'FC012_1
        Dim FC012Test As New FC012
        Dim result As String = ""
        'PDFフォルダパス（app.configより取得）
        Dim dirPath() As String = {"", "", ""}
        'FS012テスト
        Dim i As Integer = 1

        If i = 0 Then
            Try
                'エラーPDFファイルが表示される
                'result = FC012Test.DispTokuchuIraishoPdf(connection, "x844380000")
                result = FC012Test.DispTokuchuIraishoPdf(connection, "4844380000", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        ElseIf i = 1 Then
            Try
                '特注依頼書のPDFファイルが表示される（FT0034）
                result = FC012Test.DispTokuchuIraishoPdf(connection, "4967510070", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        ElseIf i = 2 Then
            Try
                '組図図StのPDFファイルが表示される（FT0216）
                result = FC012Test.DispTokuchuIraishoPdf(connection, "1219310120", dirPath)
            Catch ex As Exception
                LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
            End Try
        End If

        Dim a As String = result


    End Sub

    Private Sub Button21_Click(sender As Object, e As EventArgs) Handles Button21.Click
        '帳票FR012_カゴ車積込リストのテスト１

        Dim Lg As FS001_01Logic = New FS001_01Logic
        '=============================================
        'デバッグ用のオーダーNo（本来は画面から取得）
        'Dim orderNo As String = "E065046911"
        'Dim orderNo As String = "5034230010"
        Dim orderNo As String = "E080399450"
        '=============================================
        '---FR012出力処理---
        Dim FR012rpt As New FR012

        '帳票データの取得
        Try
            'データ取得
            Dim FR012Ds = Lg.CreateFR012Dataset(connection, orderNo)

            '出力対象が0件の場合、印刷処理を止める
            If (FR012Ds.Tables("FR012Dt").Rows.Count = 0) Then
                'メッセージ出力なり、ログ出力なりを実装する
                MessageBox.Show(
                "FR012の検索結果は0件です。" & vbCrLf &
                "オーダーNo[" + orderNo + "]",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                Exit Sub
            End If

            '--カゴ車Noのチェック--
            Dim dtRow As DataRow = FR012Ds.Tables("FR012Dt").Rows(0)
            Dim cargoNo As String = dtRow("cargo_no")       'カゴ車No
            'カゴ車番号が空の場合はエラー
            If String.IsNullOrEmpty(cargoNo) Then
                'メッセージボックスを出力する（仮）
                MessageBox.Show(
                "当製造オーダーはかご車番号が存在しません。[" + orderNo + "]",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                Exit Sub
            End If

            'クリスタルレポートのデータソースにデータセット
            FR012rpt.SetDataSource(FR012Ds)
            '出力先プリンタ名を指定
            FR012rpt.PrintOptions.PrinterName = A4PrinterName
            'クリスタルレポートをプリンタに出力する
            FR012rpt.PrintToPrinter(1, False, 0, 0)
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            LogCommon.LogError("FR012の帳票出力でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            "FR012の帳票出力でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Exit Sub
        End Try

    End Sub

    Private Sub Button22_Click(sender As Object, e As EventArgs) Handles Button22.Click
        '帳票FR010_着工順 - 扉番地検索リストリストのテスト１

        '=============================================
        'デバッグ用のオーダーNo（本来は画面から取得）

        'Dim seisanDate As String = "2018/12/04"
        'Dim seisanDate As String = "2019/01/09"
        Dim seisanDate As String = "2019/11/13"
        Dim seisanCycle As String = "1"
        Dim picListNo As String = "04"
        Dim bumonCode As String = "0023"
        Dim bumonCodeASM As String = "0223"
        Dim zanCount As String = "21"
        Dim printCount As String = "0"
        Dim taishou As String = "2F組イ"
        '=============================================
        Dim Lg As FS005_01Logic = New FS005_01Logic

        '---FR010出力処理---
        Dim FR010rpt As FR010 = New FR010

        '帳票データの取得
        Try
            'データ取得
            Dim FR010Ds = Lg.CreateFR010Dataset(
                                connection,
                                seisanDate,     '生産日
                                seisanCycle,    '生産サイクル
                                picListNo,      'PicList用フィールド（2桁）
                                bumonCode,      '部門コード
                                zanCount,　　   '数量
                                printCount,　　 '印刷回数
                                taishou,        '対象項目
                                bumonCodeAsm    '部門コードASM
            )

            '出力対象が0件の場合、印刷処理を止める
            If (FR010Ds.Tables("FR010Dt").Rows.Count = 0) Then
                'メッセージ出力なり、ログ出力なりを実装する
                MessageBox.Show(
                "FR010の検索結果は0件です。" & vbCrLf &
                "生産日[" + seisanDate + "]" & vbCrLf &
                "生産日サイクル[" + seisanCycle + "]" & vbCrLf &
                "PicListフィールド番号[" + picListNo + "]",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                Exit Sub
            End If

            'クリスタルレポートのデータソースにデータセット
            FR010rpt.SetDataSource(FR010Ds)
            '出力先プリンタ名を指定
            FR010rpt.PrintOptions.PrinterName = A4PrinterName
            'クリスタルレポートをプリンタに出力する
            FR010rpt.PrintToPrinter(1, False, 0, 0)
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            LogCommon.LogError("FR010の帳票出力でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            "FR010の帳票出力でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Exit Sub
        End Try

    End Sub

    Private Sub Button23_Click(sender As Object, e As EventArgs) Handles Button23.Click
        '帳票FR003_扉引出ピッキングリスト(単品ASM用)のテスト１

        '=============================================
        'デバッグ用のオーダーNo（本来は画面から取得）
        'Dim orderNo As String = "4967510010"       '正常系だけど、領域Cなし
        'Dim orderNo As String = "5052060020"       '正常系
        'Dim orderNo As String = "1219310120"       '明細情報なし
        'Dim orderNo As String = "Z052060020"        'ヘッダ情報なし
        '=============================================
        Dim Lg As FS001_01Logic = New FS001_01Logic

        'Dim orderNo As String = "5477730012"       'よく分からないがやってみる h,A,B
        'Dim orderNo As String = "5391740090"        'h,A,C
        Dim orderNo As String = "5424520050"        'h,A,B,C
        '---FR003出力処理---
        Dim FR003rpt As FR003 = New FR003

        '帳票データの取得
        Try
            'データ取得
            Dim FR003Ds = Lg.CreateFR003Dataset(connection, orderNo)

            '出力対象が0件の場合、印刷処理を止める
            If (FR003Ds.Tables("FR003Dt").Rows.Count = 0) Then
                'メッセージ出力なり、ログ出力なりを実装する
                MessageBox.Show(
                "このオーダーには扉・引き出しの明細はありません。" & vbCrLf &
                "オーダーNo[" + orderNo + "]",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                Exit Sub
            End If

            'クリスタルレポートのデータソースにデータセット
            FR003rpt.SetDataSource(FR003Ds)
            '出力先プリンタ名を指定
            FR003rpt.PrintOptions.PrinterName = A4PrinterName
            'クリスタルレポートをプリンタに出力する
            FR003rpt.PrintToPrinter(1, False, 0, 0)
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            LogCommon.LogError("FR003の帳票出力でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            "FR003の帳票出力でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Exit Sub
        End Try

    End Sub

    Private Sub Button24_Click(sender As Object, e As EventArgs) Handles Button24.Click
        'FS001_01 共通処理：扉台車番号解放処理のデバッグ
        'FS001_01LogicクラスのDeleteDoorMasterUpdateLocationNoメソッドを呼び出す。

        'FS001_01ロジッククラスを定義
        Dim Lg As FS001_01Logic = New FS001_01Logic

        Dim result As String = ""
        '=============================================
        'デバッグ用のオーダーNo（本来は画面から取得）
        Dim orderNo As String = "5391740040"
        '=============================================
        Dim reprintCheck As Int32 = 1       '再
        'Dim reprintCheck As Int32 = 0   

        '---FL003出力処理---
        Dim FL003rpt As FL003 = New FL003

        '帳票データの取得
        Try
            Dim FL003Ds = Lg.CreateFL003Dataset(connection, orderNo, connectionInfoForCamDB, reprintCheck, marunakaCSVPath1, marunakaCSVPath2)

            '出力対象が0件の場合、印刷処理を止める
            If (FL003Ds.Tables("FL003Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL003rpt.SetDataSource(FL003Ds)
                '出力先プリンタ名を指定
                FL003rpt.PrintOptions.PrinterName = LabelPrinterName3
                'クリスタルレポートをプリンタに出力する
                FL003rpt.PrintToPrinter(1, False, 0, 0)

                '完了文言を設定
                '                completeMessage = "加工ラベル"
            Else
                MessageBox.Show(
                        "FL003の帳票出力でエラーが発生しました。",
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = "FL003の帳票出力でエラーが発生しました。"

                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError("FL003_加工ラベルの出力でエラーが発生しました。",
                                    ex,
                                    Me.[GetType]().Name)

            'エラーが発生した為、イベント処理を中断する
            MessageBox.Show(
                    String.Format("FL003_加工ラベルの出力でエラーが発生しました。"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format("FL003_加工ラベルの出力でエラーが発生しました。")

            Exit Sub
        End Try

        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        '固定のpdfファイルを開く。実際は条件により選択する
        Dim fname As String = "D:\Work\TJMD\FPI\20210113_chohyo_FR001_5.pdf"

        Select Case System.IO.Path.GetExtension(fname)
            Case ".pdf", ".PDF"
                '---拡張子がPDFの場合---
                Try
                    'PDFファイル表示の実行（exe実行）
                    Lc.ExecShowPDFViewer(connection, fname)
                Catch ex As Exception
                    Throw ex
                End Try
            Case Else
                'PDFファイル以外
        End Select

        '正常終了時２秒間待機
        Call SleepDoEvents(2000)

        ''2021/1/25 FL003テストのため以下をコメントにする。
        'Try
        '    result = Lg.DeleteDoorMasterUpdateLocationNo(connection, "test", orderNo)
        'Catch ex As Exception
        '    LogCommon.LogError("エラーが発生しました。", ex, Me.[GetType]().Name)
        'End Try
        'Dim a As String = result
    End Sub

    '下記SubがOKなら、共有Sub群があるファイルに移動し、Publicにしてもよいかもしれない。もちろんこのままでも可
    ' 関数名    : SleepDoEvents
    ' 返り値    : 無し
    ' 引き数    : mSec(i) : スリープ時間（ミリ秒）
    ' 機能説明  : 画面が固まらないスリープ
    Private Sub SleepDoEvents(ByVal mSec As Long)
        Dim i As Long
        For i = 0 To mSec - 1 Step 100
            System.Threading.Thread.Sleep(100)
            System.Windows.Forms.Application.DoEvents()
        Next i
    End Sub

    Private Sub Button25_Click(sender As Object, e As EventArgs) Handles Button25.Click
        '帳票FR004_未完了リストのテスト１

        '=============================================
        'デバッグ用のオーダーNo（本来は画面から取得）
        'Dim orderNo As String = "5061480010"       '正常系
        'Dim orderNo As String = "5019370220"       '異常系
        '202007a Dim orderNo As String = "5434840040"
        Dim orderNo As String = "5434840050"

        '202007a Dim dataKind As String = "1"       '明細全て（製造オーダー、ピッキングリスト）
        Dim dataKind As String = "2"       '明細ピッキングリストのみ

        '=============================================
        Dim Lg As FS002_02Logic = New FS002_02Logic

        '---FR004出力処理---
        Dim FR004rpt As FR004 = New FR004

        '帳票データの取得
        Try
            'データ取得
            Dim FR004Ds = Lg.CreateFR004Dataset(connection, orderNo, dataKind)

            '出力対象が0件の場合、印刷処理を止める
            If (FR004Ds.Tables("FR004Dt").Rows.Count = 0) Then
                '単体デバッグとしてメッセージ出力してます。
                MessageBox.Show(
                "未完了リストのデータなし。" & vbCrLf &
                "オーダーNo[" + orderNo + "]",
                "単体デバッグです",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                Exit Sub
            End If

            'クリスタルレポートのデータソースにデータセット
            FR004rpt.SetDataSource(FR004Ds)
            '出力先プリンタ名を指定
            FR004rpt.PrintOptions.PrinterName = A4PrinterName
            'クリスタルレポートをプリンタに出力する
            FR004rpt.PrintToPrinter(1, False, 0, 0)
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            LogCommon.LogError("FR004の帳票出力でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            "FR004の帳票出力でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Exit Sub
        End Try

    End Sub

    Private Sub Button26_Click(sender As Object, e As EventArgs) Handles Button26.Click
        '帳票FR005_扉引出ピッキングリスト(ライン組立用)のテスト

        '=============================================
        'デバッグ用のオーダーNo（本来は画面から取得）
        'Dim orderNo As String = "5041500031"       '正常系、領域A,B,Cあり
        'Dim orderNo As String = "1219310120"       '明細情報なし
        'Dim orderNo As String = "Z052060020"        'ヘッダ情報なし
        'Dim orderNo As String = "5024140031"       '正常系、領域A,B,Cあり
        'Dim orderNo As String = "5391740010"       '正常系、領域A,B,Cあり
        'Dim orderNo As String = "5531570010"       '正常系、領域A,B,Cあり
        Dim orderNo As String = "5668910030"        '5391740010 5527800070 5428110030 5391740040
        '=============================================
        Dim Lg As FS002_02Logic = New FS002_02Logic

        '---FR005出力処理---
        Dim FR005rpt As FR005 = New FR005
        Dim FR015rpt As FR015 = New FR015

        Dim tantoshaName As String = "テスト担当者"
        Dim spnFlg As Integer = ""

        '帳票データの取得
        Try

            Dim chakkoujuncard() As String = {"0", "", ""}
            'データ取得
            Dim FR005Ds = Lg.CreateFR005Dataset(connection, orderNo, tantoshaName, chakkoujuncard, spnFlg)

            '出力対象が0件の場合、印刷処理を止める
            If (FR005Ds.Tables("FR005Dt").Rows.Count = 0) Then
                'メッセージ出力なり、ログ出力なりを実装する
                MessageBox.Show(
                "このオーダーには扉・引き出しの明細はありません。" & vbCrLf &
                "オーダーNo[" + orderNo + "]",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                Exit Sub
            End If

            'クリスタルレポートのデータソースにデータセット
            FR005rpt.SetDataSource(FR005Ds)
            '出力先プリンタ名を指定
            FR005rpt.PrintOptions.PrinterName = A4PrinterName
            'クリスタルレポートをプリンタに出力する
            FR005rpt.PrintToPrinter(1, False, 0, 0)

            '着工順カード出力
            If chakkoujuncard(0) = "1" Then

                'データ取得
                Dim FR015Ds = Lg.CreateFR015Dataset(chakkoujuncard)

                'クリスタルレポートのデータソースにデータセット
                FR015rpt.SetDataSource(FR015Ds)
                '出力先プリンタ名を指定
                FR015rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR015rpt.PrintToPrinter(1, False, 0, 0)

            End If

        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            LogCommon.LogError("FR005の帳票出力でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            "FR005の帳票出力でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Exit Sub
        End Try

    End Sub

    Private Sub Button27_Click(sender As Object, e As EventArgs) Handles Button27.Click
        'FR001キャビネットピッキングリスト兼チェックシート

        '=============================================
        'デバッグ用のオーダーNo（本来は画面から取得）
        'Dim orderNo As String = "5108620020"
        'Dim orderNo As String = "5108530020"
        'Dim orderNo As String = "5108530010"
        'Dim orderNo As String = "5108620010"
        'Dim orderNo As String = "5070740020"    '複数ページあり
        'Dim orderNo As String = "5391740050" 'kato 出力テスト
        'Dim orderNo As String = "5495920010"  '重複？ラッドにはなかった
        Dim orderNo As String = "5481700010"  'kato 出力テスト 最初のデータ5488020010,5463550150,5481700010

        Dim floorNo As String = "2"
        Dim tantosha As String = "テスト担当者"
        '=============================================
        Dim Lg As FS002_02Logic = New FS002_02Logic

        '---FR001出力処理---
        Dim FR001rpt As FR001 = New FR001
        Dim FR015rpt As FR015 = New FR015

        Dim chakkoujuncard() As String = {"0", "", ""}

        '帳票データの取得
        Try
            Dim kubunLabel As String = ""

            'データ取得
            Dim FR001Ds = Lg.CreateFR001Dataset(connection, orderNo, floorNo, tantosha, connectionInfoForCamDB, chakkoujuncard)

            '出力対象が0件の場合、印刷処理を止める
            If (FR001Ds.Tables("FR001Dt").Rows.Count = 0) Then
                'メッセージ出力なり、ログ出力なりを実装する
                MessageBox.Show(
                "このオーダーNoのデータがありません。" & vbCrLf &
                "オーダーNo[" + orderNo + "]",
                "エラー",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
                Exit Sub
            End If

            'クリスタルレポートのデータソースにデータセット
            FR001rpt.SetDataSource(FR001Ds)
            '出力先プリンタ名を指定
            FR001rpt.PrintOptions.PrinterName = A4PrinterName
            'クリスタルレポートをプリンタに出力する
            FR001rpt.PrintToPrinter(1, False, 0, 0)

            '着工順カード出力
            If chakkoujuncard(0) = "1" Then

                'データ取得
                Dim FR015Ds = Lg.CreateFR015Dataset(chakkoujuncard)

                'クリスタルレポートのデータソースにデータセット
                FR015rpt.SetDataSource(FR015Ds)
                '出力先プリンタ名を指定
                FR015rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR015rpt.PrintToPrinter(1, False, 0, 0)

            End If

        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            LogCommon.LogError("FR001の帳票出力でエラーが発生しました。",
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            "FR001の帳票出力でエラーが発生しました。",
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
            Exit Sub
        End Try
    End Sub

    ''' <summary>
    ''' 画面終了時の処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS004_01Form_Closing(sender As Object, e As EventArgs) Handles Me.Closed
        '【App.Config】からのコネクションを閉じる
        'connection.Dispose()
        If Not backMenuFlg Then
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
        '【App.Config】からのコネクションを閉じる
        connection.Dispose()
        '情報ログ出力
        LogCommon.LogInfo(Me.WindowName.Text & "を終了しました。",
                          Me.[GetType]().Name)
    End Sub

    Private Sub Button28_Click(sender As Object, e As EventArgs) Handles Button28.Click
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Mc As MessageCommon = New MessageCommon
        Dim FL006rpt As New FL006

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL006Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", "5303250460"))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL006Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL006Dt")
        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        '---FL003出力処理---
        Try

            'クリスタルレポートのデータソースにデータセット
            FL006rpt.SetDataSource(rpDataset)
            '出力先プリンタ名を指定
            FL006rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel3.Text
            'クリスタルレポートをプリンタに出力する
            FL006rpt.PrintToPrinter(1, False, 0, 0)
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FL006_部品Noラベル"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL006_部品Noラベル")

            Return
        End Try

        'バーコード用チェックデジット更新
        'Lc.AddCheckDigit(rpDataset, "FL006Dt", "order_no", "order_no_cd")

        '正常終了した場合は、Form処理にデータセットを返す
    End Sub

    Private Sub Button29_Click(sender As Object, e As EventArgs) Handles Button29.Click
        '共通処理を使用する
        Dim Lc As LogicCommon = New LogicCommon
        Dim Mc As MessageCommon = New MessageCommon
        Dim FL001rpt As New FL001

        'SQL本文を取得する
        Dim Sc As SqlCommon = New SqlCommon
        Dim query = Sc.CreateFL001Query()

        'データコマンドを作成
        Dim command As New SqlCommand(query.ToString, connection)

        'パラメータに渡す値を紐付ける

        With command.Parameters
            .Add(New SqlParameter("@REPLACE0", "1"))
            .Add(New SqlParameter("@REPLACE1", "再"))
            .Add(New SqlParameter("@REPLACE2", "1224250010"))
        End With

        'クリレポ用にデータセットを定義
        Dim rpDataset As DataSet = New DataSet("FL001Ds")

        'SQLデータアダプターを定義
        Dim sDataAdapter As New SqlDataAdapter
        Try
            'コネクションを開く
            connection.Open()
            'データアダプターにデータコマンドを格納（SQL）
            sDataAdapter.SelectCommand = command
            'データ読込（データセットに格納する）
            sDataAdapter.Fill(rpDataset, "FL001Dt")

            '透かし文字取得
            Lc.GetFL001WaterMark(command, rpDataset, connection)

        Catch ex As Exception
            'エラー時SQL出力
            LogCommon.LogError(Lc.createSqlErrorString(command).ToString,
                               ex,
                               Me.[GetType]().Name)
        Finally
            '実行した SQL コマンドを破棄
            command.Dispose()
            sDataAdapter.Dispose()
            connection.Close()
        End Try

        'バーコード用チェックデジット更新
        Lc.AddCheckDigit(rpDataset, "FL001Dt", "order_no", "order_no_cd")

        '---FL003出力処理---
        Try

            'クリスタルレポートのデータソースにデータセット
            FL001rpt.SetDataSource(rpDataset)
            '出力先プリンタ名を指定
            FL001rpt.PrintOptions.PrinterName = Me.LabelPrinterNameLabel3.Text
            'クリスタルレポートをプリンタに出力する
            FL001rpt.PrintToPrinter(1, False, 0, 0)
        Catch ex As Exception
            'エラーが発生した為、イベント処理を中断する
            MessageBox.Show(
            String.Format(Mc.Messages("FE00029"), "FL006_部品Noラベル"),
            "エラー",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL006_部品Noラベル")

            Return
        End Try


        '正常終了した場合は、Form処理にデータセットを返す
    End Sub

    Private Sub MetroButton1_Click(sender As Object, e As EventArgs) Handles MetroButton1.Click
        'インスタンスを作成する
        'インスタンスを作成する
        Dim f As New FS999_01Form()
        '遷移先にログイン情報を引き渡し
        f.TerminalIdLabel.Text = Me.TerminalIdLabel.Text
        f.KouteiIdLabel.Text = Me.KouteiIdLabel.Text
        f.AuthorityCodeLabel.Text = Me.AuthorityCodeLabel.Text
        f.ListPrinterNameLabel.Text = Me.ListPrinterNameLabel.Text
        f.LabelPrinterNameLabel1.Text = Me.LabelPrinterNameLabel1.Text
        f.LabelPrinterNameLabel2.Text = Me.LabelPrinterNameLabel2.Text
        f.LabelPrinterNameLabel3.Text = Me.LabelPrinterNameLabel3.Text
        f.LabelPrinterNameLabel4.Text = Me.LabelPrinterNameLabel4.Text
        f.LabelPrinterNameLabel5.Text = Me.LabelPrinterNameLabel5.Text
        Me.Hide() '遷移後にメニューを非表示
        f.ShowDialog()
        Me.Show() '遷移先から戻った時にメニューを表示
    End Sub

    Private Sub MetroButton2_Click(sender As Object, e As EventArgs) Handles MetroButton2.Click
        'FL004 帳票テスト
        LabelPrinterName4 = Me.LabelPrinterNameLabel4.Text
        Dim Mc As MessageCommon = New MessageCommon
        'FS001_01ロジッククラスを定義
        Dim Lg As FS001_01Logic = New FS001_01Logic
        '完了文言
        Dim completeMessage As String = String.Empty

        '=============================================
        'デバッグ用のオーダーNo（本来は画面から取得）
        Dim outputOrderNo As String = "5903310030"
        'Dim outputOrderNo As String = "5805260090"
        '=============================================
        '---FL004出力処理---
        Dim FL004rpt As New FL004
        Try
            'データ取得
            Dim FL004Ds = Lg.CreateFL004Dataset(connection, outputOrderNo)
            '出力対象が0件の場合、印刷処理を止める
            If (FL004Ds.Tables("FL004Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FL004rpt.SetDataSource(FL004Ds)
                '出力先プリンタ名を指定
                'FL004rpt.PrintOptions.PrinterName = LabelPrinterName4
                FL004rpt.PrintOptions.PrinterName = LabelPrinterName4
                'クリスタルレポートをプリンタに出力する
                FL004rpt.PrintToPrinter(1, False, 0, 0)

                '完了文言を設定
                completeMessage = "出荷ラベル、製造Noラベル"
            Else
                'FL004の件数が0件の場合は正常扱いとする
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FL004_製造Noラベル"),
                                    ex,
                                    Me.[GetType]().Name)

            'エラーが発生した為、イベント処理を中断する
            MessageBox.Show(
                    String.Format(Mc.Messages("FE00029"), "FL004_製造Noラベル"),
                    "エラー",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FL004_製造Noラベル")

            Return
        End Try
    End Sub

    Private Sub MetroButton3_Click(sender As Object, e As EventArgs) Handles MetroButton3.Click
        'FR006 品揃
        Dim Mc As MessageCommon = New MessageCommon
        Dim Lg As FS011_01Logic = New FS011_01Logic
        Dim ds As DataSet = New DataSet
        Dim orderNoList As EnumerableRowCollection

        Dim selCombo As Integer = 0 '画面　品揃
        Dim shukkaDate As String = "2021/08/02" 　'画面の出荷日
        Dim orderTypeFlg As Integer = 0 '画面　全て:0、キッチン:1、収納:2

        '---FR006出力処理---
        Try
            ds = Lg.SelOrderNo(connection, shukkaDate, orderTypeFlg)
            orderNoList = From en In ds.Tables(0).AsEnumerable()
                          Select en

            '対象オーダー番号存在確認
            If orderNoList.Cast(Of DataRow).Count() <= 0 Then
                MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                'イベント処理を中断する
                Exit Sub
            End If
            Dim FR006rpt As New FR006
            'データ取得
            Dim FR006Ds = Lg.CreateFR006Dataset(connection, ds.Tables(0), selCombo)
            '出力対象が0件の場合、印刷処理を止める
            If (FR006Ds.Tables("FR006Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR006rpt.SetDataSource(FR006Ds)
                '出力先プリンタ名を指定
                FR006rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR006rpt.PrintToPrinter(1, False, 0, 0)
            Else
                MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                '戻り値が0件の為、処理を中断する
                Exit Sub
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書"),
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try
    End Sub

    Private Sub MetroButton4_Click(sender As Object, e As EventArgs) Handles MetroButton4.Click
        'FR014
        Dim Mc As MessageCommon = New MessageCommon
        Dim Lg As FS011_01Logic = New FS011_01Logic
        Dim ds As DataSet = New DataSet
        Dim orderNoList As EnumerableRowCollection

        Dim selCombo As String = "0" '画面　品揃
        Dim shukkaDate As String = "2022/01/10" 　'画面の出荷日
        Dim orderTypeFlg As Integer = 0 '画面　全て:0、キッチン:1、収納:2
        '---FR014出力処理--- 　※「品揃」の時のみ
        Try
            ds = Lg.SelOrderNo(connection, shukkaDate, orderTypeFlg)
            orderNoList = From en In ds.Tables(0).AsEnumerable()
                          Select en

            '対象オーダー番号存在確認
            If orderNoList.Cast(Of DataRow).Count() <= 0 Then
                MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書")

                'カーソルを通常状態とする
                Cursor.Current = Cursors.Default

                'イベント処理を中断する
                Exit Sub
            End If

            Dim FR014rpt As New FR014
            'データ取得
            Dim FR014Ds = Lg.CreateFR014Dataset(connection, ds.Tables(0))
            '出力対象が0件の場合、印刷処理を止める
            If (FR014Ds.Tables("FR014Dt").Rows.Count > 0) Then
                'クリスタルレポートのデータソースにデータセット
                FR014rpt.SetDataSource(FR014Ds)
                '出力先プリンタ名を指定
                FR014rpt.PrintOptions.PrinterName = A4PrinterName
                'クリスタルレポートをプリンタに出力する
                FR014rpt.PrintToPrinter(1, False, 0, 0)
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR014_着工作業指示書（品揃え）"),
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                        String.Format(Mc.Messages("FE00029"), "FR014_着工作業指示書（品揃え）"),
                        "エラー",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR014_着工作業指示書（品揃え）")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try
    End Sub

    Private Sub MetroButton5_Click(sender As Object, e As EventArgs) Handles MetroButton5.Click
        'FR006 Webオーダー品揃
        Dim Mc As MessageCommon = New MessageCommon
        Dim Lg As FS011_01Logic = New FS011_01Logic

        Dim ds As DataSet = New DataSet
        Dim orderNoList As EnumerableRowCollection
        Dim selCombo As Integer = 1 '画面　Webオーダー品揃
        Dim selOrderno As String = "608893" '画面　受注番号

        '---FR006出力処理--
        Try
            ds = Lg.SelWebOrderNo(connection, selOrderno)
            orderNoList = From en In ds.Tables(0).AsEnumerable()
                          Select en

            '対象オーダー番号存在確認
            If orderNoList.Cast(Of DataRow).Count() <= 0 Then
                MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                'メッセージを画面に出力する
                Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書")
            End If

            If orderNoList.Cast(Of DataRow).Count() > 0 Then
                Dim FR006rpt As New FR006
                'データ取得
                Dim FR006Ds = Lg.CreateFR006Dataset(connection, ds.Tables(0), selCombo)
                '出力対象が0件の場合、印刷処理を止める
                If (FR006Ds.Tables("FR006Dt").Rows.Count > 0) Then
                    'クリスタルレポートのデータソースにデータセット
                    FR006rpt.SetDataSource(FR006Ds)
                    '出力先プリンタ名を指定
                    FR006rpt.PrintOptions.PrinterName = A4PrinterName
                    'クリスタルレポートをプリンタに出力する
                    FR006rpt.PrintToPrinter(1, False, 0, 0)
                Else
                    MessageBox.Show(
                            String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "情報",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

                    'メッセージを画面に出力する
                    Me.MessageLabel.Text = String.Format(Mc.Messages("FI00009"), "FR006_品揃え部品出庫リスト発行指示書")
                End If
            End If
        Catch ex As Exception
            LogCommon.LogError(String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書"),
                                       ex,
                                       Me.[GetType]().Name)
            MessageBox.Show(
                            String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書"),
                            "エラー",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            'メッセージを画面に出力する
            Me.MessageLabel.Text = String.Format(Mc.Messages("FE00029"), "FR006_品揃え部品出庫リスト発行指示書")

            'カーソルを通常状態とする
            Cursor.Current = Cursors.Default

            'エラーが発生した為、イベント処理を中断する
            Exit Sub
        End Try
    End Sub
End Class
