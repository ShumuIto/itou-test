Public Class FS031_02InputQty
    '原板マスタ選択時の枚数受け渡し用
    Public GenbanQty As Integer = 0

    ''' <summary>
    ''' 初期表示
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub FS031_02InputQty_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.QtyTextBox.Text = ""
        Me.QtyTextBox.Focus()
    End Sub

    ''' <summary>
    ''' 数字以外の入力を抑止する
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub QtyTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles QtyTextBox.KeyPress
        If e.KeyChar <> "0" And
           e.KeyChar <> "1" And
           e.KeyChar <> "2" And
           e.KeyChar <> "3" And
           e.KeyChar <> "4" And
           e.KeyChar <> "5" And
           e.KeyChar <> "6" And
           e.KeyChar <> "7" And
           e.KeyChar <> "8" And
           e.KeyChar <> "9" And
           e.KeyChar <> vbBack Then
            e.KeyChar = ""
        End If
    End Sub

    ''' <summary>
    ''' ＯＫボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub OkButton_Click(sender As Object, e As EventArgs) Handles OkButton.Click
        If Not IsNumeric(Me.QtyTextBox.Text.Trim()) Then
            Exit Sub
        End If
        GenbanQty = CType(Me.QtyTextBox.Text.Trim(), Integer)
        Me.Close()
    End Sub

    ''' <summary>
    ''' キャンセルボタンクリック
    ''' </summary>
    ''' <param name="sender"></param>
    ''' <param name="e"></param>
    Private Sub CancelButton_Click(sender As Object, e As EventArgs) Handles CancelButton.Click
        GenbanQty = -1
        Me.Close()
    End Sub

End Class