<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainBaseForm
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
        Me.Const_UserID = New MetroFramework.Controls.MetroLabel()
        Me.MenuButton = New MetroFramework.Controls.MetroButton()
        Me.HeaderBorderLine = New MetroFramework.Controls.MetroLabel()
        Me.TerminalIdLabel = New MetroFramework.Controls.MetroLabel()
        Me.WindowName = New MetroFramework.Controls.MetroLabel()
        Me.KouteiIdLabel = New MetroFramework.Controls.MetroLabel()
        Me.AuthorityCodeLabel = New MetroFramework.Controls.MetroLabel()
        Me.ListPrinterNameLabel = New MetroFramework.Controls.MetroLabel()
        Me.LabelPrinterNameLabel1 = New MetroFramework.Controls.MetroLabel()
        Me.LabelPrinterNameLabel2 = New MetroFramework.Controls.MetroLabel()
        Me.LabelPrinterNameLabel3 = New MetroFramework.Controls.MetroLabel()
        Me.LabelPrinterNameLabel4 = New MetroFramework.Controls.MetroLabel()
        Me.LabelPrinterNameLabel5 = New MetroFramework.Controls.MetroLabel()
        Me.FooterBorderLabel = New MetroFramework.Controls.MetroLabel()
        Me.MessageLabel = New MetroFramework.Controls.MetroLabel()
        Me.LabelConseptMessage = New MetroFramework.Controls.MetroLabel()
        Me.SuspendLayout()
        '
        'Const_UserID
        '
        Me.Const_UserID.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Const_UserID.AutoSize = True
        Me.Const_UserID.Location = New System.Drawing.Point(1035, 10)
        Me.Const_UserID.Name = "Const_UserID"
        Me.Const_UserID.Size = New System.Drawing.Size(88, 19)
        Me.Const_UserID.TabIndex = 2
        Me.Const_UserID.Text = "端末ＩＤ　："
        '
        'MenuButton
        '
        Me.MenuButton.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.MenuButton.Location = New System.Drawing.Point(1113, 33)
        Me.MenuButton.Name = "MenuButton"
        Me.MenuButton.Size = New System.Drawing.Size(105, 24)
        Me.MenuButton.TabIndex = 998
        Me.MenuButton.Text = "メニューへ"
        Me.MenuButton.UseSelectable = True
        '
        'HeaderBorderLine
        '
        Me.HeaderBorderLine.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.HeaderBorderLine.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.HeaderBorderLine.Location = New System.Drawing.Point(3, 71)
        Me.HeaderBorderLine.Name = "HeaderBorderLine"
        Me.HeaderBorderLine.Size = New System.Drawing.Size(1302, 3)
        Me.HeaderBorderLine.TabIndex = 7
        '
        'TerminalIdLabel
        '
        Me.TerminalIdLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TerminalIdLabel.AutoSize = True
        Me.TerminalIdLabel.Location = New System.Drawing.Point(1135, 11)
        Me.TerminalIdLabel.Name = "TerminalIdLabel"
        Me.TerminalIdLabel.Size = New System.Drawing.Size(37, 19)
        Me.TerminalIdLabel.TabIndex = 10
        Me.TerminalIdLabel.Text = "〇〇"
        '
        'WindowName
        '
        Me.WindowName.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.WindowName.AutoSize = True
        Me.WindowName.BackColor = System.Drawing.Color.Transparent
        Me.WindowName.FontSize = MetroFramework.MetroLabelSize.Small
        Me.WindowName.FontWeight = MetroFramework.MetroLabelWeight.Regular
        Me.WindowName.ForeColor = System.Drawing.SystemColors.Desktop
        Me.WindowName.Location = New System.Drawing.Point(3, 687)
        Me.WindowName.MinimumSize = New System.Drawing.Size(140, 15)
        Me.WindowName.Name = "WindowName"
        Me.WindowName.Size = New System.Drawing.Size(59, 15)
        Me.WindowName.TabIndex = 11
        Me.WindowName.Text = "〇〇〇〇"
        Me.WindowName.UseCustomBackColor = True
        Me.WindowName.UseCustomForeColor = True
        Me.WindowName.UseStyleColors = True
        '
        'KouteiIdLabel
        '
        Me.KouteiIdLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.KouteiIdLabel.AutoSize = True
        Me.KouteiIdLabel.Location = New System.Drawing.Point(612, 9)
        Me.KouteiIdLabel.Name = "KouteiIdLabel"
        Me.KouteiIdLabel.Size = New System.Drawing.Size(37, 19)
        Me.KouteiIdLabel.TabIndex = 1000
        Me.KouteiIdLabel.Text = "〇〇"
        Me.KouteiIdLabel.Visible = False
        '
        'AuthorityCodeLabel
        '
        Me.AuthorityCodeLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.AuthorityCodeLabel.AutoSize = True
        Me.AuthorityCodeLabel.Location = New System.Drawing.Point(678, 9)
        Me.AuthorityCodeLabel.Name = "AuthorityCodeLabel"
        Me.AuthorityCodeLabel.Size = New System.Drawing.Size(37, 19)
        Me.AuthorityCodeLabel.TabIndex = 1001
        Me.AuthorityCodeLabel.Text = "〇〇"
        Me.AuthorityCodeLabel.Visible = False
        '
        'ListPrinterNameLabel
        '
        Me.ListPrinterNameLabel.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.ListPrinterNameLabel.AutoSize = True
        Me.ListPrinterNameLabel.Location = New System.Drawing.Point(756, 9)
        Me.ListPrinterNameLabel.Name = "ListPrinterNameLabel"
        Me.ListPrinterNameLabel.Size = New System.Drawing.Size(37, 19)
        Me.ListPrinterNameLabel.TabIndex = 1002
        Me.ListPrinterNameLabel.Text = "〇〇"
        Me.ListPrinterNameLabel.Visible = False
        '
        'LabelPrinterNameLabel1
        '
        Me.LabelPrinterNameLabel1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelPrinterNameLabel1.AutoSize = True
        Me.LabelPrinterNameLabel1.Location = New System.Drawing.Point(848, 9)
        Me.LabelPrinterNameLabel1.Name = "LabelPrinterNameLabel1"
        Me.LabelPrinterNameLabel1.Size = New System.Drawing.Size(37, 19)
        Me.LabelPrinterNameLabel1.TabIndex = 1003
        Me.LabelPrinterNameLabel1.Text = "〇〇"
        Me.LabelPrinterNameLabel1.Visible = False
        '
        'LabelPrinterNameLabel2
        '
        Me.LabelPrinterNameLabel2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelPrinterNameLabel2.AutoSize = True
        Me.LabelPrinterNameLabel2.Location = New System.Drawing.Point(612, 37)
        Me.LabelPrinterNameLabel2.Name = "LabelPrinterNameLabel2"
        Me.LabelPrinterNameLabel2.Size = New System.Drawing.Size(37, 19)
        Me.LabelPrinterNameLabel2.TabIndex = 1004
        Me.LabelPrinterNameLabel2.Text = "〇〇"
        Me.LabelPrinterNameLabel2.Visible = False
        '
        'LabelPrinterNameLabel3
        '
        Me.LabelPrinterNameLabel3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelPrinterNameLabel3.AutoSize = True
        Me.LabelPrinterNameLabel3.Location = New System.Drawing.Point(678, 37)
        Me.LabelPrinterNameLabel3.Name = "LabelPrinterNameLabel3"
        Me.LabelPrinterNameLabel3.Size = New System.Drawing.Size(37, 19)
        Me.LabelPrinterNameLabel3.TabIndex = 1005
        Me.LabelPrinterNameLabel3.Text = "〇〇"
        Me.LabelPrinterNameLabel3.Visible = False
        '
        'LabelPrinterNameLabel4
        '
        Me.LabelPrinterNameLabel4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelPrinterNameLabel4.AutoSize = True
        Me.LabelPrinterNameLabel4.Location = New System.Drawing.Point(756, 37)
        Me.LabelPrinterNameLabel4.Name = "LabelPrinterNameLabel4"
        Me.LabelPrinterNameLabel4.Size = New System.Drawing.Size(37, 19)
        Me.LabelPrinterNameLabel4.TabIndex = 1006
        Me.LabelPrinterNameLabel4.Text = "〇〇"
        Me.LabelPrinterNameLabel4.Visible = False
        '
        'LabelPrinterNameLabel5
        '
        Me.LabelPrinterNameLabel5.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelPrinterNameLabel5.AutoSize = True
        Me.LabelPrinterNameLabel5.Location = New System.Drawing.Point(848, 37)
        Me.LabelPrinterNameLabel5.Name = "LabelPrinterNameLabel5"
        Me.LabelPrinterNameLabel5.Size = New System.Drawing.Size(37, 19)
        Me.LabelPrinterNameLabel5.TabIndex = 1007
        Me.LabelPrinterNameLabel5.Text = "〇〇"
        Me.LabelPrinterNameLabel5.Visible = False
        '
        'FooterBorderLabel
        '
        Me.FooterBorderLabel.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.FooterBorderLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.FooterBorderLabel.Location = New System.Drawing.Point(3, 576)
        Me.FooterBorderLabel.Name = "FooterBorderLabel"
        Me.FooterBorderLabel.Size = New System.Drawing.Size(1302, 3)
        Me.FooterBorderLabel.TabIndex = 1008
        '
        'MessageLabel
        '
        Me.MessageLabel.AutoSize = True
        Me.MessageLabel.Location = New System.Drawing.Point(25, 583)
        Me.MessageLabel.Name = "MessageLabel"
        Me.MessageLabel.Size = New System.Drawing.Size(0, 0)
        Me.MessageLabel.TabIndex = 1009
        '
        'LabelConseptMessage
        '
        Me.LabelConseptMessage.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.LabelConseptMessage.AutoSize = True
        Me.LabelConseptMessage.BackColor = System.Drawing.Color.Transparent
        Me.LabelConseptMessage.FontSize = MetroFramework.MetroLabelSize.Small
        Me.LabelConseptMessage.FontWeight = MetroFramework.MetroLabelWeight.Regular
        Me.LabelConseptMessage.ForeColor = System.Drawing.SystemColors.Desktop
        Me.LabelConseptMessage.Location = New System.Drawing.Point(1033, 687)
        Me.LabelConseptMessage.MinimumSize = New System.Drawing.Size(140, 15)
        Me.LabelConseptMessage.Name = "LabelConseptMessage"
        Me.LabelConseptMessage.Size = New System.Drawing.Size(258, 15)
        Me.LabelConseptMessage.TabIndex = 1010
        Me.LabelConseptMessage.Text = "FPI is a Fluid, Polyfunctional, Integrated system."
        Me.LabelConseptMessage.UseCustomBackColor = True
        Me.LabelConseptMessage.UseCustomForeColor = True
        Me.LabelConseptMessage.UseStyleColors = True
        '
        'MainBaseForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1308, 708)
        Me.Controls.Add(Me.LabelConseptMessage)
        Me.Controls.Add(Me.MessageLabel)
        Me.Controls.Add(Me.FooterBorderLabel)
        Me.Controls.Add(Me.LabelPrinterNameLabel5)
        Me.Controls.Add(Me.LabelPrinterNameLabel4)
        Me.Controls.Add(Me.LabelPrinterNameLabel3)
        Me.Controls.Add(Me.LabelPrinterNameLabel2)
        Me.Controls.Add(Me.LabelPrinterNameLabel1)
        Me.Controls.Add(Me.ListPrinterNameLabel)
        Me.Controls.Add(Me.AuthorityCodeLabel)
        Me.Controls.Add(Me.KouteiIdLabel)
        Me.Controls.Add(Me.WindowName)
        Me.Controls.Add(Me.TerminalIdLabel)
        Me.Controls.Add(Me.HeaderBorderLine)
        Me.Controls.Add(Me.MenuButton)
        Me.Controls.Add(Me.Const_UserID)
        Me.Name = "MainBaseForm"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Const_UserID As MetroFramework.Controls.MetroLabel
    Friend WithEvents HeaderBorderLine As MetroFramework.Controls.MetroLabel
    Protected WithEvents MenuButton As MetroFramework.Controls.MetroButton
    Public WithEvents TerminalIdLabel As MetroFramework.Controls.MetroLabel
    Public WithEvents AuthorityCodeLabel As MetroFramework.Controls.MetroLabel
    Public WithEvents ListPrinterNameLabel As MetroFramework.Controls.MetroLabel
    Public WithEvents LabelPrinterNameLabel1 As MetroFramework.Controls.MetroLabel
    Public WithEvents KouteiIdLabel As MetroFramework.Controls.MetroLabel
    Public WithEvents LabelPrinterNameLabel2 As MetroFramework.Controls.MetroLabel
    Public WithEvents LabelPrinterNameLabel3 As MetroFramework.Controls.MetroLabel
    Public WithEvents LabelPrinterNameLabel4 As MetroFramework.Controls.MetroLabel
    Public WithEvents LabelPrinterNameLabel5 As MetroFramework.Controls.MetroLabel
    Friend WithEvents FooterBorderLabel As MetroFramework.Controls.MetroLabel
    Public WithEvents MessageLabel As MetroFramework.Controls.MetroLabel
    Public WithEvents WindowName As MetroFramework.Controls.MetroLabel
    Public WithEvents LabelConseptMessage As MetroFramework.Controls.MetroLabel
End Class
