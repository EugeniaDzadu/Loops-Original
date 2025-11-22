<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        lstName = New ListBox()
        btnAddName = New Button()
        btnExit = New Button()
        lblTo = New Label()
        txtTo = New TextBox()
        lblNoOfTimes = New Label()
        txtNoOfTimes = New TextBox()
        btnClear = New Button()
        txtFrom = New TextBox()
        lblFrom = New Label()
        SuspendLayout()
        ' 
        ' lstName
        ' 
        lstName.FormattingEnabled = True
        lstName.Location = New Point(539, 126)
        lstName.Name = "lstName"
        lstName.Size = New Size(357, 344)
        lstName.TabIndex = 0
        ' 
        ' btnAddName
        ' 
        btnAddName.Location = New Point(978, 132)
        btnAddName.Name = "btnAddName"
        btnAddName.Size = New Size(94, 29)
        btnAddName.TabIndex = 1
        btnAddName.Text = "Calculate"
        btnAddName.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(978, 194)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(94, 29)
        btnExit.TabIndex = 2
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' lblTo
        ' 
        lblTo.AutoSize = True
        lblTo.Location = New Point(427, 96)
        lblTo.Name = "lblTo"
        lblTo.Size = New Size(25, 20)
        lblTo.TabIndex = 3
        lblTo.Text = "To"
        ' 
        ' txtTo
        ' 
        txtTo.Location = New Point(635, 93)
        txtTo.Name = "txtTo"
        txtTo.Size = New Size(261, 27)
        txtTo.TabIndex = 4
        ' 
        ' lblNoOfTimes
        ' 
        lblNoOfTimes.AutoSize = True
        lblNoOfTimes.Location = New Point(427, 19)
        lblNoOfTimes.Name = "lblNoOfTimes"
        lblNoOfTimes.Size = New Size(95, 20)
        lblNoOfTimes.TabIndex = 5
        lblNoOfTimes.Text = "No. Of Times"
        ' 
        ' txtNoOfTimes
        ' 
        txtNoOfTimes.Location = New Point(635, 12)
        txtNoOfTimes.Name = "txtNoOfTimes"
        txtNoOfTimes.Size = New Size(261, 27)
        txtNoOfTimes.TabIndex = 6
        ' 
        ' btnClear
        ' 
        btnClear.Location = New Point(978, 274)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(94, 29)
        btnClear.TabIndex = 7
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = True
        ' 
        ' txtFrom
        ' 
        txtFrom.Location = New Point(635, 53)
        txtFrom.Name = "txtFrom"
        txtFrom.Size = New Size(261, 27)
        txtFrom.TabIndex = 8
        ' 
        ' lblFrom
        ' 
        lblFrom.AutoSize = True
        lblFrom.Location = New Point(427, 60)
        lblFrom.Name = "lblFrom"
        lblFrom.Size = New Size(43, 20)
        lblFrom.TabIndex = 9
        lblFrom.Text = "From"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(1189, 512)
        Controls.Add(lblFrom)
        Controls.Add(txtFrom)
        Controls.Add(btnClear)
        Controls.Add(txtNoOfTimes)
        Controls.Add(lblNoOfTimes)
        Controls.Add(txtTo)
        Controls.Add(lblTo)
        Controls.Add(btnExit)
        Controls.Add(btnAddName)
        Controls.Add(lstName)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lstName As ListBox
    Friend WithEvents btnAddName As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents lblTo As Label
    Friend WithEvents txtTo As TextBox
    Friend WithEvents lblNoOfTimes As Label
    Friend WithEvents txtNoOfTimes As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents txtFrom As TextBox
    Friend WithEvents lblFrom As Label

End Class
