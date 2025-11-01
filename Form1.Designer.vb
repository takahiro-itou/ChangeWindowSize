<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmSettings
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

    'Windows フォーム デザイナで必要です。
    Private components As System.ComponentModel.IContainer

    'メモ: 以下のプロシージャは Windows フォーム デザイナで必要です。
    'Windows フォーム デザイナを使用して変更できます。  
    'コード エディタを使って変更しないでください。
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.txtHeight = New System.Windows.Forms.TextBox
        Me.Label2 = New System.Windows.Forms.Label
        Me.txtWidth = New System.Windows.Forms.TextBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.rbSize4 = New System.Windows.Forms.RadioButton
        Me.rbSize3 = New System.Windows.Forms.RadioButton
        Me.rbSize2 = New System.Windows.Forms.RadioButton
        Me.rbSize1 = New System.Windows.Forms.RadioButton
        Me.btnResize = New System.Windows.Forms.Button
        Me.btnClose = New System.Windows.Forms.Button
        Me.GroupBox2.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.txtHeight)
        Me.GroupBox2.Controls.Add(Me.Label2)
        Me.GroupBox2.Controls.Add(Me.txtWidth)
        Me.GroupBox2.Controls.Add(Me.Label1)
        Me.GroupBox2.Location = New System.Drawing.Point(15, 138)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(263, 60)
        Me.GroupBox2.TabIndex = 1
        Me.GroupBox2.TabStop = False
        Me.GroupBox2.Text = "フリーサイズ(&S)"
        '
        'txtHeight
        '
        Me.txtHeight.Location = New System.Drawing.Point(192, 18)
        Me.txtHeight.Name = "txtHeight"
        Me.txtHeight.Size = New System.Drawing.Size(48, 19)
        Me.txtHeight.TabIndex = 3
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(139, 23)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(47, 12)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "高さ(&H)："
        '
        'txtWidth
        '
        Me.txtWidth.Location = New System.Drawing.Point(64, 20)
        Me.txtWidth.Name = "txtWidth"
        Me.txtWidth.Size = New System.Drawing.Size(48, 19)
        Me.txtWidth.TabIndex = 1
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(18, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(40, 12)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "幅(&W)："
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.rbSize4)
        Me.GroupBox1.Controls.Add(Me.rbSize3)
        Me.GroupBox1.Controls.Add(Me.rbSize2)
        Me.GroupBox1.Controls.Add(Me.rbSize1)
        Me.GroupBox1.Location = New System.Drawing.Point(15, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(263, 120)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "固定サイズ(&F)"
        '
        'rbSize4
        '
        Me.rbSize4.AutoSize = True
        Me.rbSize4.Location = New System.Drawing.Point(6, 90)
        Me.rbSize4.Name = "rbSize4"
        Me.rbSize4.Size = New System.Drawing.Size(77, 16)
        Me.rbSize4.TabIndex = 3
        Me.rbSize4.Text = "1&280x1024"
        Me.rbSize4.UseVisualStyleBackColor = True
        '
        'rbSize3
        '
        Me.rbSize3.AutoSize = True
        Me.rbSize3.Location = New System.Drawing.Point(6, 68)
        Me.rbSize3.Name = "rbSize3"
        Me.rbSize3.Size = New System.Drawing.Size(71, 16)
        Me.rbSize3.TabIndex = 2
        Me.rbSize3.Text = "&1024x768"
        Me.rbSize3.UseVisualStyleBackColor = True
        '
        'rbSize2
        '
        Me.rbSize2.AutoSize = True
        Me.rbSize2.Checked = True
        Me.rbSize2.Location = New System.Drawing.Point(6, 46)
        Me.rbSize2.Name = "rbSize2"
        Me.rbSize2.Size = New System.Drawing.Size(65, 16)
        Me.rbSize2.TabIndex = 1
        Me.rbSize2.TabStop = True
        Me.rbSize2.Text = "&800x600"
        Me.rbSize2.UseVisualStyleBackColor = True
        '
        'rbSize1
        '
        Me.rbSize1.AutoSize = True
        Me.rbSize1.Location = New System.Drawing.Point(6, 24)
        Me.rbSize1.Name = "rbSize1"
        Me.rbSize1.Size = New System.Drawing.Size(65, 16)
        Me.rbSize1.TabIndex = 0
        Me.rbSize1.Text = "&640x480"
        Me.rbSize1.UseVisualStyleBackColor = True
        '
        'btnResize
        '
        Me.btnResize.Location = New System.Drawing.Point(52, 209)
        Me.btnResize.Name = "btnResize"
        Me.btnResize.Size = New System.Drawing.Size(75, 23)
        Me.btnResize.TabIndex = 2
        Me.btnResize.Text = "サイズ変更(&R)"
        Me.btnResize.UseVisualStyleBackColor = True
        '
        'btnClose
        '
        Me.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnClose.Location = New System.Drawing.Point(166, 209)
        Me.btnClose.Name = "btnClose"
        Me.btnClose.Size = New System.Drawing.Size(75, 23)
        Me.btnClose.TabIndex = 3
        Me.btnClose.Text = "閉じる(&C)"
        Me.btnClose.UseVisualStyleBackColor = True
        '
        'frmSettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 12.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnClose
        Me.ClientSize = New System.Drawing.Size(292, 244)
        Me.Controls.Add(Me.btnClose)
        Me.Controls.Add(Me.btnResize)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.GroupBox2)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.Name = "frmSettings"
        Me.Text = "ウィンドウ・サイズの変更"
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents rbSize4 As System.Windows.Forms.RadioButton
    Friend WithEvents rbSize3 As System.Windows.Forms.RadioButton
    Friend WithEvents rbSize2 As System.Windows.Forms.RadioButton
    Friend WithEvents rbSize1 As System.Windows.Forms.RadioButton
    Friend WithEvents txtHeight As System.Windows.Forms.TextBox
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents txtWidth As System.Windows.Forms.TextBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents btnResize As System.Windows.Forms.Button
    Friend WithEvents btnClose As System.Windows.Forms.Button

End Class
