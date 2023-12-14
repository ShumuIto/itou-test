
' 一覧にて処理(内製･未処理･外注)を選択するコントロール
Public Class FS029MethodSelecter

    'Public Event SelChange() '選択が変更された時に発生するイベント

    'ﾗｼﾞｵﾎﾞﾀﾝの選択状態ﾌﾟﾛﾊﾟﾃｨ(0:内製 9:未処理 1:外注)
    Private _SelStat As Integer = 0
    Public Property value() As Integer
        Get
            Return _SelStat
        End Get
        Set(ByVal value As Integer)
            _SelStat = SetStat(value)
            'RaiseEvent SelChange()
        End Set
    End Property

    Private Function SetStat(ByVal value As Integer) As Integer

        If value = 0 Then
            '内製
            RadioButton1.Checked = True
            RadioButton2.Checked = False
            RadioButton3.Checked = False
        ElseIf value = 9 Then
            '未処理
            RadioButton1.Checked = False
            RadioButton2.Checked = True
            RadioButton3.Checked = False
        ElseIf value = 1 Then
            '外注
            RadioButton1.Checked = False
            RadioButton2.Checked = False
            RadioButton3.Checked = True
        Else
            RadioButton1.Checked = False
            RadioButton2.Checked = False
            RadioButton3.Checked = False
        End If

        Return value

    End Function

    '「↑」キー、「↓」キーによるラジオボタンの選択変更を抑止する
    Protected Overrides Function ProcessDialogKey(ByVal keyData As Keys) As Boolean
        Select Case keyData
            Case Keys.Up
                SendKeys.SendWait("{ESC}")
                Return True
            Case Keys.Down
                SendKeys.SendWait("{ESC}")
                Return True
            Case Keys.Left
                If _SelStat = 0 Then
                    SendKeys.SendWait("{ESC}")
                    Return True
                End If
            Case Keys.Right
                If _SelStat = 1 Then
                    SendKeys.SendWait("{ESC}")
                    Return True
                End If
        End Select
        Return MyBase.ProcessDialogKey(keyData)
    End Function

    'FS029MethodSelecterEditingControlのインターフェースに必要
    Protected Overridable Sub OnValueChanged(eventargs As EventArgs)

    End Sub

    Private Sub RadioButton1_Click(sender As Object, e As System.EventArgs) Handles RadioButton1.Click
        If CType(sender, RadioButton).Checked Then
            _SelStat = 0
        End If
    End Sub

    Private Sub RadioButton2_Click(sender As Object, e As System.EventArgs) Handles RadioButton2.Click
        If CType(sender, RadioButton).Checked Then
            _SelStat = 9
        End If
    End Sub

    Private Sub RadioButton3_Click(sender As Object, e As System.EventArgs) Handles RadioButton3.Click
        If CType(sender, RadioButton).Checked Then
            _SelStat = 1
        End If
    End Sub

End Class
