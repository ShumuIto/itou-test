<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS015_01Form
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.ExecuteButton = New MetroFramework.Controls.MetroButton()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'ExecuteButton
        '
        Me.ExecuteButton.Location = New System.Drawing.Point(81, 113)
        Me.ExecuteButton.Name = "ExecuteButton"
        Me.ExecuteButton.Size = New System.Drawing.Size(117, 27)
        Me.ExecuteButton.TabIndex = 1011
        Me.ExecuteButton.Text = "実行(Enter)"
        Me.ExecuteButton.UseSelectable = True
        '
        'FS015_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.ExecuteButton)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS015_01Form"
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
        Me.Controls.SetChildIndex(Me.LabelConseptMessage, 0)
        Me.Controls.SetChildIndex(Me.ExecuteButton, 0)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ExecuteButton As MetroFramework.Controls.MetroButton
End Class
