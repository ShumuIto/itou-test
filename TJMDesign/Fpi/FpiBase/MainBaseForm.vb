''' <summary>
''' メインベースフォームクラス
''' </summary>
Public Class MainBaseForm
    Inherits MetroFramework.Forms.MetroForm

    ''' <summary>
    ''' [メニューへ]ボタン処理
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MenuButton_Click(sender As Object, e As EventArgs) Handles MenuButton.Click

        'フォームをクローズする
        Me.Close()

    End Sub

    ''' <summary>
    ''' フォームリサイズイベント
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub MainBaseForm_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize

        'リサイズ時に画面の高さに合わせてメッセージ表示欄を固定する
        Me.FooterBorderLabel.Top = Me.Height - 70
        Me.MessageLabel.Top = Me.Height - 65
    End Sub
End Class
