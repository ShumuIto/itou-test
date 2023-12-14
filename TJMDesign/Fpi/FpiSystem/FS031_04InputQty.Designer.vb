<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FS031_04InputQty
    Inherits System.Windows.Forms.Form

    'フォームがコンポーネントの一覧をクリーンアップするために dispose をオーバーライドします。
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Windows フォーム デザイナーで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナーで必要です。
    'Windows フォーム デザイナーを使用して変更できます。  
    'コード エディターを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.CancelButton = New MetroFramework.Controls.MetroButton()
        Me.OkButton = New MetroFramework.Controls.MetroButton()
        Me.QtyTextBox = New MetroFramework.Controls.MetroTextBox()
        Me.MetroLabel = New MetroFramework.Controls.MetroLabel()
        Me.MetroLabel1 = New MetroFramework.Controls.MetroLabel()
        Me.SuspendLayout()
        '
        'CancelButton
        '
        Me.CancelButton.Location = New System.Drawing.Point(93, 79)
        Me.CancelButton.Name = "CancelButton"
        Me.CancelButton.Size = New System.Drawing.Size(75, 25)
        Me.CancelButton.TabIndex = 12
        Me.CancelButton.Text = "キャンセル"
        Me.CancelButton.UseSelectable = True
        '
        'OkButton
        '
        Me.OkButton.Location = New System.Drawing.Point(12, 79)
        Me.OkButton.Name = "OkButton"
        Me.OkButton.Size = New System.Drawing.Size(75, 25)
        Me.OkButton.TabIndex = 11
        Me.OkButton.Text = "OK"
        Me.OkButton.UseSelectable = True
        '
        'QtyTextBox
        '
        '
        '
        '
        Me.QtyTextBox.CustomButton.Image = Nothing
        Me.QtyTextBox.CustomButton.Location = New System.Drawing.Point(89, 2)
        Me.QtyTextBox.CustomButton.Name = ""
        Me.QtyTextBox.CustomButton.Size = New System.Drawing.Size(15, 15)
        Me.QtyTextBox.CustomButton.Style = MetroFramework.MetroColorStyle.Blue
        Me.QtyTextBox.CustomButton.TabIndex = 1
        Me.QtyTextBox.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light
        Me.QtyTextBox.CustomButton.UseSelectable = True
        Me.QtyTextBox.CustomButton.Visible = False
        Me.QtyTextBox.Lines = New String(-1) {}
        Me.QtyTextBox.Location = New System.Drawing.Point(12, 44)
        Me.QtyTextBox.MaxLength = 5
        Me.QtyTextBox.Name = "QtyTextBox"
        Me.QtyTextBox.PasswordChar = Global.Microsoft.VisualBasic.ChrW(0)
        Me.QtyTextBox.ScrollBars = System.Windows.Forms.ScrollBars.None
        Me.QtyTextBox.SelectedText = ""
        Me.QtyTextBox.SelectionLength = 0
        Me.QtyTextBox.SelectionStart = 0
        Me.QtyTextBox.ShortcutsEnabled = True
        Me.QtyTextBox.Size = New System.Drawing.Size(107, 20)
        Me.QtyTextBox.TabIndex = 1021
        Me.QtyTextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        Me.QtyTextBox.UseSelectable = True
        Me.QtyTextBox.WaterMarkColor = System.Drawing.Color.FromArgb(CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer), CType(CType(109, Byte), Integer))
        Me.QtyTextBox.WaterMarkFont = New System.Drawing.Font("Segoe UI", 14.25!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        '
        'MetroLabel
        '
        Me.MetroLabel.BackColor = System.Drawing.Color.Transparent
        Me.MetroLabel.ForeColor = System.Drawing.Color.White
        Me.MetroLabel.Location = New System.Drawing.Point(12, 9)
        Me.MetroLabel.Name = "MetroLabel"
        Me.MetroLabel.Size = New System.Drawing.Size(166, 23)
        Me.MetroLabel.TabIndex = 1043
        Me.MetroLabel.Text = "ブック数を入力してください。"
        Me.MetroLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.MetroLabel.UseCustomBackColor = True
        Me.MetroLabel.UseCustomForeColor = True
        '
        'MetroLabel1
        '
        Me.MetroLabel1.AutoSize = True
        Me.MetroLabel1.BackColor = System.Drawing.Color.Transparent
        Me.MetroLabel1.ForeColor = System.Drawing.Color.White
        Me.MetroLabel1.Location = New System.Drawing.Point(125, 44)
        Me.MetroLabel1.Name = "MetroLabel1"
        Me.MetroLabel1.Size = New System.Drawing.Size(38, 19)
        Me.MetroLabel1.TabIndex = 1044
        Me.MetroLabel1.Text = "ブック"
        Me.MetroLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.MetroLabel1.UseCustomBackColor = True
        Me.MetroLabel1.UseCustomForeColor = True
        '
        'FS031_04InputQty
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.BackColor = System.Drawing.Color.FromArgb(CType(CType(91, Byte), Integer), CType(CType(155, Byte), Integer), CType(CType(213, Byte), Integer))
        Me.ClientSize = New System.Drawing.Size(256, 128)
        Me.ControlBox = False
        Me.Controls.Add(Me.MetroLabel1)
        Me.Controls.Add(Me.MetroLabel)
        Me.Controls.Add(Me.QtyTextBox)
        Me.Controls.Add(Me.CancelButton)
        Me.Controls.Add(Me.OkButton)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "FS031_04InputQty"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents CancelButton As MetroFramework.Controls.MetroButton
    Friend WithEvents OkButton As MetroFramework.Controls.MetroButton
    Friend WithEvents QtyTextBox As MetroFramework.Controls.MetroTextBox
    Friend WithEvents MetroLabel As MetroFramework.Controls.MetroLabel
    Friend WithEvents MetroLabel1 As MetroFramework.Controls.MetroLabel
End Class
