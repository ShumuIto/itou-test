<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS017_01Form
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
        Me.CheckBoxFR019 = New System.Windows.Forms.CheckBox()
        Me.CheckBoxFR020 = New System.Windows.Forms.CheckBox()
        Me.CheckBoxFR025 = New System.Windows.Forms.CheckBox()
        Me.CheckBoxFR026 = New System.Windows.Forms.CheckBox()
        Me.DateTimePickerBegin = New MetroFramework.Controls.MetroDateTime()
        Me.DateTimePickerEnd = New MetroFramework.Controls.MetroDateTime()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.CheckBoxFR030 = New System.Windows.Forms.CheckBox()
        Me.SuspendLayout()
        '
        'MenuButton
        '
        '
        'ExecuteButton
        '
        Me.ExecuteButton.Location = New System.Drawing.Point(69, 123)
        Me.ExecuteButton.Name = "ExecuteButton"
        Me.ExecuteButton.Size = New System.Drawing.Size(117, 27)
        Me.ExecuteButton.TabIndex = 1012
        Me.ExecuteButton.Text = "実行(Enter)"
        Me.ExecuteButton.UseSelectable = True
        '
        'CheckBoxFR019
        '
        Me.CheckBoxFR019.AutoSize = True
        Me.CheckBoxFR019.Location = New System.Drawing.Point(69, 260)
        Me.CheckBoxFR019.Name = "CheckBoxFR019"
        Me.CheckBoxFR019.Size = New System.Drawing.Size(147, 16)
        Me.CheckBoxFR019.TabIndex = 1015
        Me.CheckBoxFR019.Text = "ワークトップ最終積込リスト"
        Me.CheckBoxFR019.UseVisualStyleBackColor = True
        '
        'CheckBoxFR020
        '
        Me.CheckBoxFR020.AutoSize = True
        Me.CheckBoxFR020.Location = New System.Drawing.Point(69, 294)
        Me.CheckBoxFR020.Name = "CheckBoxFR020"
        Me.CheckBoxFR020.Size = New System.Drawing.Size(84, 16)
        Me.CheckBoxFR020.TabIndex = 1016
        Me.CheckBoxFR020.Text = "配送指図書"
        Me.CheckBoxFR020.UseVisualStyleBackColor = True
        '
        'CheckBoxFR025
        '
        Me.CheckBoxFR025.AutoSize = True
        Me.CheckBoxFR025.Location = New System.Drawing.Point(69, 327)
        Me.CheckBoxFR025.Name = "CheckBoxFR025"
        Me.CheckBoxFR025.Size = New System.Drawing.Size(84, 16)
        Me.CheckBoxFR025.TabIndex = 1017
        Me.CheckBoxFR025.Text = "配送検査書"
        Me.CheckBoxFR025.UseVisualStyleBackColor = True
        '
        'CheckBoxFR026
        '
        Me.CheckBoxFR026.AutoSize = True
        Me.CheckBoxFR026.Location = New System.Drawing.Point(69, 362)
        Me.CheckBoxFR026.Name = "CheckBoxFR026"
        Me.CheckBoxFR026.Size = New System.Drawing.Size(144, 16)
        Me.CheckBoxFR026.TabIndex = 1018
        Me.CheckBoxFR026.Text = "配送検査書（兼受領書）"
        Me.CheckBoxFR026.UseVisualStyleBackColor = True
        '
        'DateTimePickerBegin
        '
        Me.DateTimePickerBegin.Location = New System.Drawing.Point(69, 190)
        Me.DateTimePickerBegin.MinimumSize = New System.Drawing.Size(0, 29)
        Me.DateTimePickerBegin.Name = "DateTimePickerBegin"
        Me.DateTimePickerBegin.Size = New System.Drawing.Size(138, 29)
        Me.DateTimePickerBegin.TabIndex = 1019
        '
        'DateTimePickerEnd
        '
        Me.DateTimePickerEnd.Location = New System.Drawing.Point(248, 190)
        Me.DateTimePickerEnd.MinimumSize = New System.Drawing.Size(0, 29)
        Me.DateTimePickerEnd.Name = "DateTimePickerEnd"
        Me.DateTimePickerEnd.Size = New System.Drawing.Size(138, 29)
        Me.DateTimePickerEnd.TabIndex = 1020
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("MS UI Gothic", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(128, Byte))
        Me.Label1.Location = New System.Drawing.Point(216, 197)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(22, 15)
        Me.Label1.TabIndex = 1021
        Me.Label1.Text = "～"
        '
        'CheckBoxFR030
        '
        Me.CheckBoxFR030.AutoSize = True
        Me.CheckBoxFR030.Location = New System.Drawing.Point(69, 395)
        Me.CheckBoxFR030.Name = "CheckBoxFR030"
        Me.CheckBoxFR030.Size = New System.Drawing.Size(136, 16)
        Me.CheckBoxFR030.TabIndex = 1022
        Me.CheckBoxFR030.Text = "西濃ラベル発行指示書"
        Me.CheckBoxFR030.UseVisualStyleBackColor = True
        '
        'FS017_01Form
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.CheckBoxFR030)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.DateTimePickerEnd)
        Me.Controls.Add(Me.DateTimePickerBegin)
        Me.Controls.Add(Me.CheckBoxFR026)
        Me.Controls.Add(Me.CheckBoxFR025)
        Me.Controls.Add(Me.CheckBoxFR020)
        Me.Controls.Add(Me.CheckBoxFR019)
        Me.Controls.Add(Me.ExecuteButton)
        Me.Location = New System.Drawing.Point(0, 0)
        Me.Name = "FS017_01Form"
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
        Me.Controls.SetChildIndex(Me.CheckBoxFR019, 0)
        Me.Controls.SetChildIndex(Me.CheckBoxFR020, 0)
        Me.Controls.SetChildIndex(Me.CheckBoxFR025, 0)
        Me.Controls.SetChildIndex(Me.CheckBoxFR026, 0)
        Me.Controls.SetChildIndex(Me.DateTimePickerBegin, 0)
        Me.Controls.SetChildIndex(Me.DateTimePickerEnd, 0)
        Me.Controls.SetChildIndex(Me.Label1, 0)
        Me.Controls.SetChildIndex(Me.CheckBoxFR030, 0)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents ExecuteButton As MetroFramework.Controls.MetroButton
    Friend WithEvents CheckBoxFR019 As CheckBox
    Friend WithEvents CheckBoxFR020 As CheckBox
    Friend WithEvents CheckBoxFR025 As CheckBox
    Friend WithEvents CheckBoxFR026 As CheckBox
    Friend WithEvents DateTimePickerBegin As MetroFramework.Controls.MetroDateTime
    Friend WithEvents DateTimePickerEnd As MetroFramework.Controls.MetroDateTime
    Friend WithEvents Label1 As Label
    Friend WithEvents CheckBoxFR030 As CheckBox
End Class
