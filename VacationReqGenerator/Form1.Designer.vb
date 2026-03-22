<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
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

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.TextBox2 = New System.Windows.Forms.TextBox()
        Me.MaskedTextBox1 = New System.Windows.Forms.TextBox()
        Me.MaskedTextBox2 = New System.Windows.Forms.TextBox()
        Me.TextBossName = New System.Windows.Forms.TextBox()
        Me.TextEmployeeName = New System.Windows.Forms.TextBox()
        Me.TextDays = New System.Windows.Forms.TextBox()
        Me.dtpStart = New System.Windows.Forms.DateTimePicker()
        Me.btnCreateStatement = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(414, 55)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(171, 48)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Формат"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(414, 109)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(171, 48)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "Таблица"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(414, 163)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(171, 48)
        Me.Button3.TabIndex = 2
        Me.Button3.Text = "График"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'TextBox1
        '
        Me.TextBox1.Location = New System.Drawing.Point(23, 55)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(235, 31)
        Me.TextBox1.TabIndex = 3
        '
        'TextBox2
        '
        Me.TextBox2.Location = New System.Drawing.Point(23, 109)
        Me.TextBox2.Name = "TextBox2"
        Me.TextBox2.Size = New System.Drawing.Size(235, 31)
        Me.TextBox2.TabIndex = 4
        '
        'MaskedTextBox1
        '
        Me.MaskedTextBox1.Location = New System.Drawing.Point(23, 163)
        Me.MaskedTextBox1.Name = "MaskedTextBox1"
        Me.MaskedTextBox1.Size = New System.Drawing.Size(235, 31)
        Me.MaskedTextBox1.TabIndex = 5
        '
        'MaskedTextBox2
        '
        Me.MaskedTextBox2.Location = New System.Drawing.Point(23, 219)
        Me.MaskedTextBox2.Name = "MaskedTextBox2"
        Me.MaskedTextBox2.Size = New System.Drawing.Size(235, 31)
        Me.MaskedTextBox2.TabIndex = 6
        '
        'TextBossName
        '
        Me.TextBossName.Location = New System.Drawing.Point(12, 384)
        Me.TextBossName.Name = "TextBossName"
        Me.TextBossName.Size = New System.Drawing.Size(235, 31)
        Me.TextBossName.TabIndex = 7
        '
        'TextEmployeeName
        '
        Me.TextEmployeeName.Location = New System.Drawing.Point(253, 384)
        Me.TextEmployeeName.Name = "TextEmployeeName"
        Me.TextEmployeeName.Size = New System.Drawing.Size(235, 31)
        Me.TextEmployeeName.TabIndex = 8
        '
        'TextDays
        '
        Me.TextDays.Location = New System.Drawing.Point(253, 421)
        Me.TextDays.Name = "TextDays"
        Me.TextDays.Size = New System.Drawing.Size(235, 31)
        Me.TextDays.TabIndex = 10
        '
        'dtpStart
        '
        Me.dtpStart.Location = New System.Drawing.Point(12, 421)
        Me.dtpStart.Name = "dtpStart"
        Me.dtpStart.Size = New System.Drawing.Size(235, 31)
        Me.dtpStart.TabIndex = 11
        '
        'btnCreateStatement
        '
        Me.btnCreateStatement.Location = New System.Drawing.Point(533, 384)
        Me.btnCreateStatement.Name = "btnCreateStatement"
        Me.btnCreateStatement.Size = New System.Drawing.Size(171, 48)
        Me.btnCreateStatement.TabIndex = 12
        Me.btnCreateStatement.Text = "Генерувати"
        Me.btnCreateStatement.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(12.0!, 25.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(834, 561)
        Me.Controls.Add(Me.btnCreateStatement)
        Me.Controls.Add(Me.dtpStart)
        Me.Controls.Add(Me.TextDays)
        Me.Controls.Add(Me.TextEmployeeName)
        Me.Controls.Add(Me.TextBossName)
        Me.Controls.Add(Me.MaskedTextBox2)
        Me.Controls.Add(Me.MaskedTextBox1)
        Me.Controls.Add(Me.TextBox2)
        Me.Controls.Add(Me.TextBox1)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents MaskedTextBox1 As TextBox
    Friend WithEvents MaskedTextBox2 As TextBox
    Friend WithEvents TextBossName As TextBox
    Friend WithEvents TextEmployeeName As TextBox
    Friend WithEvents TextDays As TextBox
    Friend WithEvents dtpStart As DateTimePicker
    Friend WithEvents btnCreateStatement As Button
End Class
