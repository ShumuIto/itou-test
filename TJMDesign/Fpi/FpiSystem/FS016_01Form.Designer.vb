<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class FS016_01Form
    Inherits TJMDesign.Fpi.FpiBase.MainBaseForm

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()>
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
        Me.ShukkaDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.MetroLabel1 = New MetroFramework.Controls.MetroLabel()
        Me.ShohinRadioButton1 = New MetroFramework.Controls.MetroRadioButton()
        Me.ShohinRadioButton2 = New MetroFramework.Controls.MetroRadioButton()
        Me.ExecuteButton = New MetroFramework.Controls.MetroButton()
        Me.MetroLabel2 = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel3 = New MetroFramework.Controls.MetroLabel()
        Me.OutputRadioButton1 = New MetroFramework.Controls.MetroRadioButton()
        Me.OutputRadioButton2 = New MetroFramework.Controls.MetroRadioButton()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        Me.MenuButton.Location = New System.Drawing.Point(1065, 34)
        '
        'TerminalIdLabel
        '
        Me.TerminalIdLabel.Location = New System.Drawing.Point(1165, 9)
        '
        'AuthorityCodeLabel
        '
        Me.AuthorityCodeLabel.Location = New System.Drawing.Point(662, 9)
        '
        'ListPrinterNameLabel
        '
        Me.ListPrinterNameLabel.Location = New System.Drawing.Point(740, 9)
        '
        'LabelPrinterNameLabel1
        '
        Me.LabelPrinterNameLabel1.Location = New System.Drawing.Point(832, 9)
        '
        'KouteiIdLabel
        '
        Me.KouteiIdLabel.Location = New System.Drawing.Point(596, 9)
        '
        'LabelPrinterNameLabel2
        '
        Me.LabelPrinterNameLabel2.Location = New System.Drawing.Point(596, 37)
        '
        'LabelPrinterNameLabel3
        '
        Me.LabelPrinterNameLabel3.Location = New System.Drawing.Point(662, 37)
        '
        'LabelPrinterNameLabel4
        '
        Me.LabelPrinterNameLabel4.Location = New System.Drawing.Point(740, 37)
        '
        'LabelPrinterNameLabel5
        '
        Me.LabelPrinterNameLabel5.Location = New System.Drawing.Point(832, 37)
        '
        'MessageLabel
        '
        Me.MessageLabel.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        '
        'ShukkaDateTimePicker
        '
        Me.ShukkaDateTimePicker.Location = New System.Drawing.Point(135, 225)
        Me.ShukkaDateTimePicker.MinimumSize = New System.Drawing.Size(0, 29)
        Me.ShukkaDateTimePicker.Name = "ShukkaDateTimePicker"
        Me.ShukkaDateTimePicker.Size = New System.Drawing.Size(200, 29)
        Me.ShukkaDateTimePicker.TabIndex = 1010
        '
        'MetroLabel1
        '
        Me.MetroLabel1.AutoSize = True
        Me.MetroLabel1.Location = New System.Drawing.Point(51, 227)
        Me.MetroLabel1.Name = "MetroLabel1"
        Me.MetroLabel1.Size = New System.Drawing.Size(51, 19)
        Me.MetroLabel1.TabIndex = 1011
        Me.MetroLabel1.Text = "出荷日"
        '
        'ShohinRadioButton1
        '
        Me.ShohinRadioButton1.AutoSize = True
        Me.ShohinRadioButton1.Checked = True
        Me.ShohinRadioButton1.Location = New System.Drawing.Point(3, 12)
        Me.ShohinRadioButton1.Name = "ShohinRadioButton1"
        Me.ShohinRadioButton1.Size = New System.Drawing.Size(62, 15)
        Me.ShohinRadioButton1.TabIndex = 1014
        Me.ShohinRadioButton1.TabStop = True
        Me.ShohinRadioButton1.Text = "キッチン"
        Me.ShohinRadioButton1.UseSelectable = True
        '
        'ShohinRadioButton2
        '
        Me.ShohinRadioButton2.AutoSize = True
        Me.ShohinRadioButton2.Location = New System.Drawing.Point(110, 12)
        Me.ShohinRadioButton2.Name = "ShohinRadioButton2"
        Me.ShohinRadioButton2.Size = New System.Drawing.Size(49, 15)
        Me.ShohinRadioButton2.TabIndex = 1014
        Me.ShohinRadioButton2.Text = "収納"
        Me.ShohinRadioButton2.UseSelectable = True
        '
        'ExecuteButton
        '
        Me.ExecuteButton.Location = New System.Drawing.Point(51, 317)
        Me.ExecuteButton.Name = "ExecuteButton"
        Me.ExecuteButton.Size = New System.Drawing.Size(123, 39)
        Me.ExecuteButton.TabIndex = 1015
        Me.ExecuteButton.Text = "実行(Enter)"
        Me.ExecuteButton.UseSelectable = True
        '
        'MetroLabel2
        '
        Me.MetroLabel2.AutoSize = True
        Me.MetroLabel2.Location = New System.Drawing.Point(51, 172)
        Me.MetroLabel2.Name = "MetroLabel2"
        Me.MetroLabel2.Size = New System.Drawing.Size(65, 19)
        Me.MetroLabel2.TabIndex = 1016
        Me.MetroLabel2.Text = "商品区分"
        '
        'MetroLabel3
        '
        Me.MetroLabel3.AutoSize = True
        Me.MetroLabel3.Location = New System.Drawing.Point(51, 117)
        Me.MetroLabel3.Name = "MetroLabel3"
        Me.MetroLabel3.Size = New System.Drawing.Size(65, 19)
        Me.MetroLabel3.TabIndex = 1017
        Me.MetroLabel3.Text = "出力対象"
        '
        'OutputRadioButton1
        '
        Me.OutputRadioButton1.AutoSize = True
        Me.OutputRadioButton1.Enabled = False
        Me.OutputRadioButton1.Location = New System.Drawing.Point(3, 12)
        Me.OutputRadioButton1.Name = "OutputRadioButton1"
        Me.OutputRadioButton1.Size = New System.Drawing.Size(49, 15)
        Me.OutputRadioButton1.TabIndex = 1018
        Me.OutputRadioButton1.Text = "品揃"
        Me.OutputRadioButton1.UseSelectable = True
        '
        'OutputRadioButton2
        '
        Me.OutputRadioButton2.AutoSize = True
        Me.OutputRadioButton2.Checked = True
        Me.OutputRadioButton2.Enabled = False
        Me.OutputRadioButton2.Location = New System.Drawing.Point(110, 12)
        Me.OutputRadioButton2.Name = "OutputRadioButton2"
        Me.OutputRadioButton2.Size = New System.Drawing.Size(81, 15)
        Me.OutputRadioButton2.TabIndex = 1019
        Me.OutputRadioButton2.TabStop = True
        Me.OutputRadioButton2.Text = "別梱パーツ"
        Me.OutputRadioButton2.UseSelectable = True
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ShohinRadioButton2)
        Me.Panel1.Controls.Add(Me.ShohinRadioButton1)
        Me.Panel1.Location = New System.Drawing.Point(135, 162)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(413, 45)
        Me.Panel1.TabIndex = 1020
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.OutputRadioButton2)
        Me.Panel2.Controls.Add(Me.OutputRadioButton1)
        Me.Panel2.Location = New System.Drawing.Point(135, 105)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(413, 45)
        Me.Panel2.TabIndex = 1021
        '
        'FS016_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.MetroLabel3)
        Me.Controls.Add(Me.MetroLabel2)
        Me.Controls.Add(Me.ExecuteButton)
        Me.Controls.Add(Me.MetroLabel1)
        Me.Controls.Add(Me.ShukkaDateTimePicker)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Margin = New System.Windows.Forms.Padding(4)
        Me.Name = "FS016_01Form"
        Me.Padding = New System.Windows.Forms.Padding(27, 75, 27, 25)
        Me.Controls.SetChildIndex(Me.LabelConseptMessage, 0)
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
        Me.Controls.SetChildIndex(Me.ShukkaDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel1, 0)
        Me.Controls.SetChildIndex(Me.ExecuteButton, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel2, 0)
        Me.Controls.SetChildIndex(Me.MetroLabel3, 0)
        Me.Controls.SetChildIndex(Me.Panel1, 0)
        Me.Controls.SetChildIndex(Me.Panel2, 0)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ShukkaDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents MetroLabel1 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ShohinRadioButton1 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents ShohinRadioButton2 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents ExecuteButton As MetroFramework.Controls.MetroButton
    Friend WithEvents MetroLabel2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents OutputRadioButton1 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents OutputRadioButton2 As MetroFramework.Controls.MetroRadioButton
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel

End Class
