<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS018_01Form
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
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.Label3 = New MetroFramework.Controls.MetroLabel()
        Me.ShukkaDateTimePicker = New MetroFramework.Controls.MetroDateTime()
        Me.SalesOrderNoTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.ExecuteButton = New MetroFramework.Controls.MetroButton()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(25, 144)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 19)
        Me.Label2.TabIndex = 1001
        Me.Label2.Text = "出荷日"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(25, 192)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 19)
        Me.Label3.TabIndex = 1002
        Me.Label3.Text = "受注番号"
        Me.Label3.Visible = False
        '
        'ShukkaDateTimePicker
        '
        Me.ShukkaDateTimePicker.Font = New System.Drawing.Font("Meiryo UI", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.ShukkaDateTimePicker.FontSize = MetroFramework.MetroDateTimeSize.Tall
        Me.ShukkaDateTimePicker.Location = New System.Drawing.Point(105, 140)
        Me.ShukkaDateTimePicker.MinimumSize = New System.Drawing.Size(0, 29)
        Me.ShukkaDateTimePicker.Name = "ShukkaDateTimePicker"
        Me.ShukkaDateTimePicker.Size = New System.Drawing.Size(240, 29)
        Me.ShukkaDateTimePicker.TabIndex = 1004
        '
        'SalesOrderNoTextBox
        '
        '
        '
        '
        Me.SalesOrderNoTextBox.CustomButton.Image = Nothing
        Me.SalesOrderNoTextBox.CustomButton.Location = New System.Drawing.Point(125, 2)
        Me.SalesOrderNoTextBox.CustomButton.Name = ""
        Me.SalesOrderNoTextBox.CustomButton.Size = New System.Drawing.Size(23, 23)
        Me.SalesOrderNoTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.SalesOrderNoTextBox.CustomButton.TabIndex = 1
        Me.SalesOrderNoTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.SalesOrderNoTextBox.CustomButton.UseSelectable = True
        Me.SalesOrderNoTextBox.CustomButton.Visible = False
        Me.SalesOrderNoTextBox.Lines = New String(-1) {}
        Me.SalesOrderNoTextBox.Location = New System.Drawing.Point(104, 188)
        Me.SalesOrderNoTextBox.MaxLength = 32767
        Me.SalesOrderNoTextBox.Name = "SalesOrderNoTextBox"
        Me.SalesOrderNoTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.SalesOrderNoTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.SalesOrderNoTextBox.SelectedText = ""
        Me.SalesOrderNoTextBox.SelectionLength = 0
        Me.SalesOrderNoTextBox.SelectionStart = 0
        Me.SalesOrderNoTextBox.ShortcutsEnabled = True
        Me.SalesOrderNoTextBox.Size = New System.Drawing.Size(151, 28)
        Me.SalesOrderNoTextBox.TabIndex = 1005
        Me.SalesOrderNoTextBox.UseSelectable = True
        Me.SalesOrderNoTextBox.Visible = False
        Me.SalesOrderNoTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.SalesOrderNoTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel)
        '
        'ExecuteButton
        '
        Me.ExecuteButton.BackColor = System.Drawing.Color.DeepSkyBlue
        Me.ExecuteButton.FontSize = MetroFramework.MetroButtonSize.Tall
        Me.ExecuteButton.Location = New System.Drawing.Point(418, 131)
        Me.ExecuteButton.Name = "ExecuteButton"
        Me.ExecuteButton.Size = New System.Drawing.Size(240, 80)
        Me.ExecuteButton.TabIndex = 1006
        Me.ExecuteButton.Text = "実行"
        Me.ExecuteButton.UseSelectable = True
        '
        'FS018_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.ExecuteButton)
        Me.Controls.Add(Me.SalesOrderNoTextBox)
        Me.Controls.Add(Me.ShukkaDateTimePicker)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS018_01Form"
        Me.Controls.SetChildIndex(Me.LabelConseptMessage, 0)
        Me.Controls.SetChildIndex(Me.KouteiIdLabel, 0)
        Me.Controls.SetChildIndex(Me.AuthorityCodeLabel, 0)
        Me.Controls.SetChildIndex(Me.ListPrinterNameLabel, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel1, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel2, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel3, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel4, 0)
        Me.Controls.SetChildIndex(Me.LabelPrinterNameLabel5, 0)
        Me.Controls.SetChildIndex(Me.MessageLabel, 0)
        Me.Controls.SetChildIndex(Me.MenuButton, 0)
        Me.Controls.SetChildIndex(Me.TerminalIdLabel, 0)
        Me.Controls.SetChildIndex(Me.WindowName, 0)
        Me.Controls.SetChildIndex(Me.Label2, 0)
        Me.Controls.SetChildIndex(Me.Label3, 0)
        Me.Controls.SetChildIndex(Me.ShukkaDateTimePicker, 0)
        Me.Controls.SetChildIndex(Me.SalesOrderNoTextBox, 0)
        Me.Controls.SetChildIndex(Me.ExecuteButton, 0)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents Label3 As MetroFramework.Controls.MetroLabel
    Friend WithEvents ShukkaDateTimePicker As MetroFramework.Controls.MetroDateTime
    Friend WithEvents SalesOrderNoTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents ExecuteButton As MetroFramework.Controls.MetroButton
End Class
