<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class FpiLogin
    'Inherits System.Windows.Forms.Form
    Inherits MetroFramework.Forms.MetroForm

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
        Me.KouteiComboBox = New MetroFramework.Controls.MetroComboBox()
        Me.Label2 = New MetroFramework.Controls.MetroLabel()
        Me.LoginButton = New MetroFramework.Controls.MetroButton()
        Me.SuspendLayout()
        '
        'KouteiComboBox
        '
        Me.KouteiComboBox.BackColor = System.Drawing.SystemColors.Window
        Me.KouteiComboBox.FormattingEnabled = True
        Me.KouteiComboBox.ItemHeight = 23
        Me.KouteiComboBox.Location = New System.Drawing.Point(28, 94)
        Me.KouteiComboBox.Name = "KouteiComboBox"
        Me.KouteiComboBox.Size = New System.Drawing.Size(205, 29)
        Me.KouteiComboBox.TabIndex = 1
        Me.KouteiComboBox.UseCustomBackColor = True
        Me.KouteiComboBox.UseCustomForeColor = True
        Me.KouteiComboBox.UseSelectable = True
        Me.KouteiComboBox.UseStyleColors = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(28, 72)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(51, 19)
        Me.Label2.TabIndex = 3
        Me.Label2.Text = "工程名"
        '
        'LoginButton
        '
        Me.LoginButton.Location = New System.Drawing.Point(28, 129)
        Me.LoginButton.Name = "LoginButton"
        Me.LoginButton.Size = New System.Drawing.Size(75, 23)
        Me.LoginButton.TabIndex = 4
        Me.LoginButton.Text = "ログイン"
        Me.LoginButton.UseSelectable = True
        '
        'FpiLogin
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(284, 175)
        Me.Controls.Add(Me.LoginButton)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.KouteiComboBox)
        Me.Name = "FpiLogin"
        Me.Text = "FpiLogin"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents KouteiComboBox As MetroFramework.Controls.MetroComboBox
    Friend WithEvents Label2 As MetroFramework.Controls.MetroLabel
    Friend WithEvents LoginButton As MetroFramework.Controls.MetroButton 
End Class
