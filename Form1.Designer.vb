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
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        Label7 = New Label()
        BtnHitung = New Button()
        BtnClear = New Button()
        BtnExit = New Button()
        KodeBarang = New TextBox()
        NamaBarang = New TextBox()
        HargaSatuan = New TextBox()
        Jumlah = New TextBox()
        TotalHarga = New TextBox()
        SatuanBarang = New ComboBox()
        Discount = New TextBox()
        SuspendLayout()
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = SystemColors.ControlDarkDark
        Label1.Location = New Point(61, 55)
        Label1.Name = "Label1"
        Label1.Size = New Size(133, 28)
        Label1.TabIndex = 0
        Label1.Text = "Kode Barang"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(61, 107)
        Label2.Name = "Label2"
        Label2.Size = New Size(119, 25)
        Label2.TabIndex = 1
        Label2.Text = "Nama Barang"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(61, 157)
        Label3.Name = "Label3"
        Label3.Size = New Size(66, 25)
        Label3.TabIndex = 2
        Label3.Text = "Satuan"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Location = New Point(61, 204)
        Label4.Name = "Label4"
        Label4.Size = New Size(119, 25)
        Label4.TabIndex = 3
        Label4.Text = "Harga Satuan"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Location = New Point(61, 256)
        Label5.Name = "Label5"
        Label5.Size = New Size(67, 25)
        Label5.TabIndex = 4
        Label5.Text = "Jumlah"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Location = New Point(61, 306)
        Label6.Name = "Label6"
        Label6.Size = New Size(102, 25)
        Label6.TabIndex = 5
        Label6.Text = "Discount %"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.Location = New Point(61, 364)
        Label7.Name = "Label7"
        Label7.Size = New Size(49, 25)
        Label7.TabIndex = 6
        Label7.Text = "Total"
        ' 
        ' BtnHitung
        ' 
        BtnHitung.Location = New Point(61, 458)
        BtnHitung.Name = "BtnHitung"
        BtnHitung.Size = New Size(133, 47)
        BtnHitung.TabIndex = 7
        BtnHitung.Text = "Hitung"
        BtnHitung.UseVisualStyleBackColor = True
        ' 
        ' BtnClear
        ' 
        BtnClear.Location = New Point(234, 458)
        BtnClear.Name = "BtnClear"
        BtnClear.Size = New Size(133, 47)
        BtnClear.TabIndex = 8
        BtnClear.Text = "Clear"
        BtnClear.UseVisualStyleBackColor = True
        ' 
        ' BtnExit
        ' 
        BtnExit.Location = New Point(410, 458)
        BtnExit.Name = "BtnExit"
        BtnExit.Size = New Size(133, 47)
        BtnExit.TabIndex = 9
        BtnExit.Text = "Exit"
        BtnExit.UseVisualStyleBackColor = True
        ' 
        ' KodeBarang
        ' 
        KodeBarang.Location = New Point(221, 55)
        KodeBarang.Name = "KodeBarang"
        KodeBarang.Size = New Size(252, 31)
        KodeBarang.TabIndex = 10
        ' 
        ' NamaBarang
        ' 
        NamaBarang.Location = New Point(221, 104)
        NamaBarang.Name = "NamaBarang"
        NamaBarang.Size = New Size(252, 31)
        NamaBarang.TabIndex = 11
        ' 
        ' HargaSatuan
        ' 
        HargaSatuan.Location = New Point(221, 201)
        HargaSatuan.Name = "HargaSatuan"
        HargaSatuan.Size = New Size(252, 31)
        HargaSatuan.TabIndex = 12
        ' 
        ' Jumlah
        ' 
        Jumlah.Location = New Point(221, 253)
        Jumlah.Name = "Jumlah"
        Jumlah.Size = New Size(252, 31)
        Jumlah.TabIndex = 13
        ' 
        ' TotalHarga
        ' 
        TotalHarga.Location = New Point(221, 361)
        TotalHarga.Name = "TotalHarga"
        TotalHarga.Size = New Size(252, 31)
        TotalHarga.TabIndex = 14
        ' 
        ' SatuanBarang
        ' 
        SatuanBarang.FormattingEnabled = True
        SatuanBarang.Location = New Point(221, 154)
        SatuanBarang.Name = "SatuanBarang"
        SatuanBarang.Size = New Size(252, 33)
        SatuanBarang.TabIndex = 15
        ' 
        ' Discount
        ' 
        Discount.Location = New Point(221, 303)
        Discount.Name = "Discount"
        Discount.Size = New Size(132, 31)
        Discount.TabIndex = 16
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(745, 583)
        Controls.Add(Discount)
        Controls.Add(SatuanBarang)
        Controls.Add(TotalHarga)
        Controls.Add(Jumlah)
        Controls.Add(HargaSatuan)
        Controls.Add(NamaBarang)
        Controls.Add(KodeBarang)
        Controls.Add(BtnExit)
        Controls.Add(BtnClear)
        Controls.Add(BtnHitung)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Name = "Form1"
        Text = "Form Entry Barang"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents BtnHitung As Button
    Friend WithEvents BtnClear As Button
    Friend WithEvents BtnExit As Button
    Friend WithEvents KodeBarang As TextBox
    Friend WithEvents NamaBarang As TextBox
    Friend WithEvents HargaSatuan As TextBox
    Friend WithEvents Jumlah As TextBox
    Friend WithEvents TotalHarga As TextBox
    Friend WithEvents SatuanBarang As ComboBox
    Friend WithEvents Discount As TextBox

End Class
