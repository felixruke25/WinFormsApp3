<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRestaurantTip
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRestaurantTip))
        Me.picWaiter = New PictureBox()
        Me.lblBill = New Label()
        Me.lblTipPercentage = New Label()
        Me.txtTipAmount = New Label()
        Me.txtBill = New TextBox()
        txtTipPercent = New TextBox()
        Me.lbl = New TextBox()
        btnCalculate = New Button()
        btnExit = New Button()
        CType(Me.picWaiter, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' picWaiter
        ' 
        Me.picWaiter.Image = CType(resources.GetObject("picWaiter.Image"), Image)
        Me.picWaiter.Location = New Point(12, 52)
        Me.picWaiter.Name = "picWaiter"
        Me.picWaiter.Size = New Size(215, 191)
        Me.picWaiter.SizeMode = PictureBoxSizeMode.StretchImage
        Me.picWaiter.TabIndex = 0
        Me.picWaiter.TabStop = False
        ' 
        ' lblBill
        ' 
        Me.lblBill.AutoSize = True
        Me.lblBill.Location = New Point(266, 53)
        Me.lblBill.Name = "lblBill"
        Me.lblBill.Size = New Size(85, 20)
        Me.lblBill.TabIndex = 2
        Me.lblBill.Text = "Bill amount"
        ' 
        ' lblTipPercentage
        ' 
        Me.lblTipPercentage.AutoSize = True
        Me.lblTipPercentage.Location = New Point(266, 119)
        Me.lblTipPercentage.Name = "lblTipPercentage"
        Me.lblTipPercentage.Size = New Size(84, 20)
        Me.lblTipPercentage.TabIndex = 3
        Me.lblTipPercentage.Text = "Tip percent"
        ' 
        ' txtTipAmount
        ' 
        Me.txtTipAmount.AutoSize = True
        Me.txtTipAmount.Location = New Point(265, 188)
        Me.txtTipAmount.Name = "txtTipAmount"
        Me.txtTipAmount.Size = New Size(78, 20)
        Me.txtTipAmount.TabIndex = 4
        Me.txtTipAmount.Text = "tipamount"
        ' 
        ' txtBill
        ' 
        Me.txtBill.Location = New Point(265, 75)
        Me.txtBill.Name = "txtBill"
        Me.txtBill.Size = New Size(175, 27)
        Me.txtBill.TabIndex = 5
        ' 
        ' txtTipPercent
        ' 
        txtTipPercent.Location = New Point(265, 141)
        txtTipPercent.Name = "txtTipPercent"
        txtTipPercent.Size = New Size(175, 27)
        txtTipPercent.TabIndex = 6
        ' 
        ' lbl
        ' 
        Me.lbl.Location = New Point(265, 216)
        Me.lbl.Name = "lbl"
        Me.lbl.Size = New Size(175, 27)
        Me.lbl.TabIndex = 7
        ' 
        ' btnCalculate
        ' 
        btnCalculate.Location = New Point(30, 324)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(146, 54)
        btnCalculate.TabIndex = 8
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = True
        ' 
        ' btnExit
        ' 
        btnExit.Location = New Point(230, 324)
        btnExit.Name = "btnExit"
        btnExit.Size = New Size(167, 54)
        btnExit.TabIndex = 9
        btnExit.Text = "Exit"
        btnExit.UseVisualStyleBackColor = True
        ' 
        ' frmRestaurantTip
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnExit)
        Controls.Add(btnCalculate)
        Controls.Add(Me.lbl)
        Controls.Add(txtTipPercent)
        Controls.Add(Me.txtBill)
        Controls.Add(Me.txtTipAmount)
        Controls.Add(Me.lblTipPercentage)
        Controls.Add(Me.lblBill)
        Controls.Add(Me.picWaiter)
        Name = "frmRestaurantTip"
        Text = "restaurant tip"
        CType(Me.picWaiter, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents txtTipPercent As TextBox
    Friend WithEvents TextBox3 As TextBox
    Friend WithEvents btnCalculate As Button
    Friend WithEvents btnExit As Button

End Class
