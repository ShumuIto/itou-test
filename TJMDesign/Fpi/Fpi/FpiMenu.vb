Imports TJMDesign.Fpi.FpiSystem
Imports TJMDesign.Fpi.FpiInquiry

Public Class FpiMenu
    Inherits MetroFramework.Forms.MetroForm

    Public initFormID As String

    Private Sub FpiMenu_Shown(sender As Object, e As EventArgs) Handles Me.Shown
        'タイトルバーの設定
        'Me.Text = "FPI Ver." & My.Application.Info.Version.ToString()
        Me.labelVersion.Text = "Ver." & My.Application.Info.Version.Major.ToString & "." &
             My.Application.Info.Version.Minor.ToString & "." &
              My.Application.Info.Version.Build.ToString

        'ボタン表示判定
        If (System.Configuration.ConfigurationManager.AppSettings("FS001_01Flg") = "0") Then
            Me.FS001_01Button.Visible = False
            Me.FS001_01Label_C.Visible = False
            Me.FS001_01Label_F.Visible = False
        End If
        If (System.Configuration.ConfigurationManager.AppSettings("FS002_01Flg") = "0") Then
            Me.FS002_01Button.Visible = False
            Me.FS002_01Label_C.Visible = False
            Me.FS002_01Label_F.Visible = False
        End If
        If (System.Configuration.ConfigurationManager.AppSettings("FS003_01Flg") = "0") Then
            Me.FS003_01Button.Visible = False
            Me.FS003_01Label_C.Visible = False
            Me.FS003_01Label_F.Visible = False
        End If
        If (System.Configuration.ConfigurationManager.AppSettings("FS004_01Flg") = "0") Then
            Me.FS004_01Button.Visible = False
            Me.FS004_01Label_C.Visible = False
            Me.FS004_01Label_F.Visible = False
        End If
        If (System.Configuration.ConfigurationManager.AppSettings("FS005_01Flg") = "0") Then
            Me.FS005_01Button.Visible = False
            Me.FS005_01Label_C.Visible = False
            Me.FS005_01Label_F.Visible = False
        End If
        'If (System.Configuration.ConfigurationManager.AppSettings("FS006_01Flg") = "0") Then
        '    Me.FS006_01Button.Visible = False
        'End If '現状機能なし
        If (System.Configuration.ConfigurationManager.AppSettings("FS007_01Flg") = "0") Then
            Me.FS007_01Button.Visible = False
            Me.FS007_01Label_C.Visible = False
            Me.FS007_01Label_F.Visible = False
        End If
        If (System.Configuration.ConfigurationManager.AppSettings("FS009_01Flg") = "0") Then
            Me.FS009_01Button.Visible = False
            Me.FS009_01Label_C.Visible = False
            Me.FS009_01Label_F.Visible = False
        End If
        If (System.Configuration.ConfigurationManager.AppSettings("FS010_01Flg") = "0") Then
            Me.FS010_01Button.Visible = False
            Me.FS010_01Label_C.Visible = False
            Me.FS010_01Label_F.Visible = False
        End If
        If (System.Configuration.ConfigurationManager.AppSettings("FS011_01Flg") = "0") Then
            Me.FS011_01Button.Visible = False
            Me.FS011_01Label_C.Visible = False
            Me.FS011_01Label_F.Visible = False
        End If
        'If (System.Configuration.ConfigurationManager.AppSettings("FS012_01Flg") = "0") Then
        '    Me.FS012_01Button.Visible = False
        'End If　'現状機能なし

        If (System.Configuration.ConfigurationManager.AppSettings("FS014_01Flg") = "0") Then
            Me.FS014_01Button.Visible = False
            Me.FS014_01Label_C.Visible = False
            Me.FS014_01Label_F.Visible = False
        End If

        '[FS016]資材出庫リスト一括印刷画面
        If (System.Configuration.ConfigurationManager.AppSettings("FS016_01Flg") = "0") Then
            Me.FS016_01Button.Visible = False
            Me.FS016_01Label_C.Visible = False
            Me.FS016_01Label_F.Visible = False
        End If

        '[FS018]物流在庫ピッキングリスト印刷画面
        If (System.Configuration.ConfigurationManager.AppSettings("FS018_01Flg") = "0") Then
            Me.FS018_01Button.Visible = False
            Me.FS018_01Label_C.Visible = False
            Me.FS018_01Label_F.Visible = False
        End If

        '[FS020]天板図面検索画面
        If (System.Configuration.ConfigurationManager.AppSettings("FS020_01Flg") = "0") Then
            Me.FS020_01Button.Visible = False
            Me.FS020_01Label_C.Visible = False
            Me.FS020_01Label_F.Visible = False
        End If


        '[FS021]ワークトップ加工情報登録画面
        If (System.Configuration.ConfigurationManager.AppSettings("FS021_01Flg") = "0") Then
            Me.FS021_01Button.Visible = False
            Me.FS021_01Label_C.Visible = False
            Me.FS021_01Label_F.Visible = False
        End If

        '[FS024]シンクピッキングリスト印刷画面
        If (System.Configuration.ConfigurationManager.AppSettings("FS024_01Flg") = "0") Then
            Me.FS024_01Button.Visible = False
            Me.FS024_01Label_C.Visible = False
            Me.FS024_01Label_F.Visible = False
        End If

        '[FS026]購買オーダー修正画面
        If (System.Configuration.ConfigurationManager.AppSettings("FS026_01Flg") = "0") Then
            Me.FS026_01Button.Visible = False
            Me.FS026_01Label_C.Visible = False
            Me.FS026_01Label_F.Visible = False
        End If

        '[FS035]パパネッツ用ラベル発行画面
        If (System.Configuration.ConfigurationManager.AppSettings("FS035_01Flg") = "0") Then
            Me.FS035_01Button.Visible = False
            Me.FS035_01Label_C.Visible = False
            Me.FS035_01Label_F.Visible = False
        End If

        '[FS029]製品外注検討画面
        If (System.Configuration.ConfigurationManager.AppSettings("FS029_01Flg") = "0") Then
            Me.FS029_01Button.Visible = False
            Me.FS029_01Label_C.Visible = False
            Me.FS029_01Label_F.Visible = False
        End If



        '帳票・共通部品デバッグ用メニューボタン
        '・帳票・共通部品デバッグするためのメニューボタンです。
        '　通常はオフするようにしてください。
        If (System.Configuration.ConfigurationManager.AppSettings("FS999_01Flg") = "0") Then
            Me.FS999_DEBUG_Button.Visible = False
            Me.FS999_DEBUG_Label_C.Visible = False
            Me.FS999_DEBUG_Label_F.Visible = False
        End If

        '初期のタブを固定
        Me.MenuTabControl.SelectedTab = Me.MenuTabControl.TabPages("TabPage_Seizo")

        '初期画面IDが登録されている場合初期表示をその画面とする
        If Not String.IsNullOrWhiteSpace(initFormID) Then
            Dim menuTabControlIndex As String
            'PerformClickを使用するにはタブコントローラをそのボタンが配置されているタブを有効にしなくてはならないため外部でINDEXを設定
            menuTabControlIndex = System.Configuration.ConfigurationManager.AppSettings(String.Format("{0}_Tab_Index", initFormID))

            If Not String.IsNullOrWhiteSpace(menuTabControlIndex) Then
                MenuTabControl.SelectedIndex = Integer.Parse(menuTabControlIndex)
            End If

            'formIDからボタンを指定してコントローラ取得
            Dim cs As Control() = Me.Controls.Find(String.Format("{0}_01Button", initFormID), True)
            If cs.Length > 0 Then
                '取得したボタンをクリックして画面を表示する
                Dim formButton As MetroFramework.Controls.MetroTile = CType(cs(0), MetroFramework.Controls.MetroTile)
                formButton.Visible = True
                Dim test As Boolean = cs(0).CanSelect
                formButton.PerformClick()
            End If

        End If

    End Sub

    Private Sub FS001_01Button_Click(sender As Object, e As EventArgs) Handles FS001_01Button.Click
        'インスタンスを作成する
        Dim f As New FS001_01Form()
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

    Private Sub FS002_01Button_Click(sender As Object, e As EventArgs) Handles FS002_01Button.Click
        'インスタンスを作成する
        Dim f As New FS002_01Form()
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

    Private Sub FS003_01Button_Click(sender As Object, e As EventArgs) Handles FS003_01Button.Click
        'インスタンスを作成する
        Dim f As New FS003_01Form()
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
    Private Sub FS004_01Button_Click(sender As Object, e As EventArgs) Handles FS004_01Button.Click
        'インスタンスを作成する
        Dim f As New FS004_01Form()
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

    Private Sub FS005_01Button_Click(sender As Object, e As EventArgs) Handles FS005_01Button.Click
        'インスタンスを作成する
        Dim f As New FS005_01Form()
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

    Private Sub FS014_01Button_Click(sender As Object, e As EventArgs) Handles FS014_01Button.Click
        'インスタンスを作成する
        Dim f As New FS014_01Form()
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



    Private Sub FS009_01Button_Click(sender As Object, e As EventArgs) Handles FS009_01Button.Click
        'インスタンスを作成する
        Dim f As New FS009_01Form()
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

    Private Sub FS011_01Button_Click(sender As Object, e As EventArgs) Handles FS011_01Button.Click
        'インスタンスを作成する
        Dim f As New FS011_01Form()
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

    Private Sub FS016_01Button_Click(sender As Object, e As EventArgs) Handles FS016_01Button.Click
        'インスタンスを作成する
        Dim f As New FS016_01Form()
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

    Private Sub Button99_Click(sender As Object, e As EventArgs) Handles FS999_DEBUG_Button.Click
        '★共通部品デバッグ画面を表示させる
        'インスタンスを作成する
        Dim f As New FC999_99Form()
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

    Private Sub FS007_01Button_Click(sender As Object, e As EventArgs) Handles FS007_01Button.Click
        'インスタンスを作成する
        Dim f As New FS007_01Form()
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

    Private Sub FS012_01Button_Click(sender As Object, e As EventArgs) Handles FS012_01Button.Click
        'インスタンスを作成する
        Dim f As New FS012_01Form()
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


    Private Sub FS015_01Button_Click(sender As Object, e As EventArgs) Handles FS015_01Button.Click
        'インスタンスを作成する
        Dim f As New FS015_01Form()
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

    Private Sub FS017_01Button_Click(sender As Object, e As EventArgs) Handles FS017_01Button.Click
        'インスタンスを作成する
        Dim f As New FS017_01Form()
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

    Private Sub FS018_01Button_Click(sender As Object, e As EventArgs) Handles FS018_01Button.Click
        'インスタンスを作成する
        Dim f As New FS018_01Form()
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

    Private Sub FS020_01Button_Click(sender As Object, e As EventArgs) Handles FS020_01Button.Click
        'インスタンスを作成する
        Dim f As New FS020_01Form()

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

    Private Sub FS021_01Button_Click(sender As Object, e As EventArgs) Handles FS021_01Button.Click
        'インスタンスを作成する
        Dim f As New FS021_01Form()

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
    
    
    Private Sub FS024_01Button_Click(sender As Object, e As EventArgs) Handles FS024_01Button.Click
        'インスタンスを作成する
        Dim f As New FS024_01Form()
        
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
    
    Private Sub FS026_01Button_Click(sender As Object, e As EventArgs) Handles FS026_01Button.Click
        'インスタンスを作成する
        Dim f As New FS026_01Form()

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

    Private Sub FS029_01Button_Click(sender As Object, e As EventArgs) Handles FS029_01Button.Click
        'インスタンスを作成する
        Dim f As New FS029_01Form()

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
Private Sub FS031_02Button_Click(sender As Object, e As EventArgs) Handles FS031_02Button.Click
        'インスタンスを作成する
        Dim f As New FS031_02Form()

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

    Private Sub FS031_03Button_Click(sender As Object, e As EventArgs) Handles FS031_03Button.Click
        'インスタンスを作成する
        Dim f As New FS031_03Form()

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

    Private Sub FS035_01Button_Click(sender As Object, e As EventArgs) Handles FS035_01Button.Click
        Dim f As New FS035_01Form()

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

    Private Sub FS031_04Button_Click(sender As Object, e As EventArgs) Handles FS031_04Button.Click
        'インスタンスを作成する
        Dim f As New FS031_04Form()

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
    End Sub '遷移先から戻った時にメニューを表示
    
     Private Sub FS023_01Button_Click(sender As Object, e As EventArgs) Handles FS023_01Button.Click
        'インスタンスを作成する
        Dim f As New FS023_01Form()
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

End Class