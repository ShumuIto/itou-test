<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS007_01Form
    Inherits TJMDesign.Fpi.FpiBase.MainBaseForm

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.ExecuteButton = New MetroFramework.Controls.MetroButton()
        Me.Label1 = New MetroFramework.Controls.MetroLabel()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.Label3 = New MetroFramework.Controls.MetroLabel()
        Me.FL003Label = New MetroFramework.Controls.MetroLabel()
        Me.Label5 = New MetroFramework.Controls.MetroLabel()
        Me.FL001Label = New MetroFramework.Controls.MetroLabel()
        Me.FR013Label = New MetroFramework.Controls.MetroLabel()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'ExecuteButton
        '
        Me.ExecuteButton.Location = New System.Drawing.Point(76, 114)
        Me.ExecuteButton.Name = "ExecuteButton"
        Me.ExecuteButton.Size = New System.Drawing.Size(117, 27)
        Me.ExecuteButton.TabIndex = 1010
        Me.ExecuteButton.Text = "実行(Enter)"
        Me.ExecuteButton.UseSelectable = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(74, 183)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(69, 19)
        Me.Label1.TabIndex = 1011
        Me.Label1.Text = "出荷ラベル"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(74, 207)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(69, 19)
        Me.Label2.TabIndex = 1011
        Me.Label2.Text = "加工ラベル"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(74, 235)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(79, 19)
        Me.Label3.TabIndex = 1011
        Me.Label3.Text = "加工指示書"
        '
        'FL003Label
        '
        Me.FL003Label.AutoSize = True
        Me.FL003Label.Location = New System.Drawing.Point(174, 207)
        Me.FL003Label.Name = "FL003Label"
        Me.FL003Label.Size = New System.Drawing.Size(16, 19)
        Me.FL003Label.TabIndex = 1012
        Me.FL003Label.Text = "0"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(74, 155)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 19)
        Me.Label5.TabIndex = 1011
        Me.Label5.Text = "出力結果"
        '
        'FL001Label
        '
        Me.FL001Label.AutoSize = True
        Me.FL001Label.Location = New System.Drawing.Point(174, 183)
        Me.FL001Label.Name = "FL001Label"
        Me.FL001Label.Size = New System.Drawing.Size(16, 19)
        Me.FL001Label.TabIndex = 1012
        Me.FL001Label.Text = "0"
        '
        'FR013Label
        '
        Me.FR013Label.AutoSize = True
        Me.FR013Label.Location = New System.Drawing.Point(174, 235)
        Me.FR013Label.Name = "FR013Label"
        Me.FR013Label.Size = New System.Drawing.Size(16, 19)
        Me.FR013Label.TabIndex = 1012
        Me.FR013Label.Text = "0"
        '
        'FS007_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.FL001Label)
        Me.Controls.Add(Me.FR013Label)
        Me.Controls.Add(Me.FL003Label)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ExecuteButton)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS007_01Form"
        Me.Controls.SetChildIndex(Me.MenuButton, 0)
        Me.Controls.SetChildIndex(Me.TerminalIdLabel, 0)
        Me.Controls.SetChildIndex(Me.WindowName, 0)
        Me.Controls.SetChildIndex(Me.KouteiIdLabel, 0)
        Me.Controls.SetChildIndex(Me.AuthorityCodeLabel, 0)
        Me.Controls.SetChildIndex(Me.ListPrinterNameLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel1, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel2, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel3, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel4, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel5, 0)
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
        Me.Controls.SetChildIndex(Me.ExecuteButton, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.Label5, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.FL003Label, 0)
        Me.Controls.SetChildIndex(Me.FR013Label, 0)
        Me.Controls.SetChildIndex(Me.FL001Label, 0)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ExecuteButton As MetroFramework.Controls.MetroButton
    Friend WithEvents Label1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents FL003Label As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label5 As MetroFramework.Controls.MetroLabel
    Friend WithEvents FL001Label As MetroFramework.Controls.MetroLabel
    Friend WithEvents FR013Label As MetroFramework.Controls.MetroLabel
    'Friend WithEvents ExecuteButton As Button
    'Friend WithEvents Label1 As Label
    'Friend WithEvents Label2 As Label
    'Friend WithEvents Label3 As Label
    'Friend WithEvents FL003Label As Label
    'Friend WithEvents Label5 As Label
    'Friend WithEvents FL001Label As Label
    'Friend WithEvents FR013Label As Label
End Class
