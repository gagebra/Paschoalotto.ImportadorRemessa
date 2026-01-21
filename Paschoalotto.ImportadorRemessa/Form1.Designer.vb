<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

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

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnSelecionar = New Button()
        txtCaminhoArquivo = New TextBox()
        btnProcessar = New Button()
        SuspendLayout()
        ' 
        ' btnSelecionar
        ' 
        btnSelecionar.Location = New Point(310, 148)
        btnSelecionar.Name = "btnSelecionar"
        btnSelecionar.Size = New Size(125, 40)
        btnSelecionar.TabIndex = 0
        btnSelecionar.Text = "Selecionar Arquivo"
        btnSelecionar.UseVisualStyleBackColor = True
        ' 
        ' txtCaminhoArquivo
        ' 
        txtCaminhoArquivo.Location = New Point(180, 231)
        txtCaminhoArquivo.Name = "txtCaminhoArquivo"
        txtCaminhoArquivo.ReadOnly = True
        txtCaminhoArquivo.Size = New Size(389, 23)
        txtCaminhoArquivo.TabIndex = 1
        ' 
        ' btnProcessar
        ' 
        btnProcessar.Location = New Point(310, 295)
        btnProcessar.Name = "btnProcessar"
        btnProcessar.Size = New Size(125, 43)
        btnProcessar.TabIndex = 2
        btnProcessar.Text = "Iniciar Processamento"
        btnProcessar.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(btnProcessar)
        Controls.Add(txtCaminhoArquivo)
        Controls.Add(btnSelecionar)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents btnSelecionar As Button
    Friend WithEvents txtCaminhoArquivo As TextBox
    Friend WithEvents btnProcessar As Button
End Class