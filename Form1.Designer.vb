<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form remplace la méthode Dispose pour nettoyer la liste des composants.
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

    'Requise par le Concepteur Windows Form
    Private components As System.ComponentModel.IContainer

    'REMARQUE : la procédure suivante est requise par le Concepteur Windows Form
    'Elle peut être modifiée à l'aide du Concepteur Windows Form.  
    'Ne la modifiez pas à l'aide de l'éditeur de code.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Me.btnAjouter = New System.Windows.Forms.Button()
        Me.btnAfficher = New System.Windows.Forms.Button()
        Me.btnAnnuler = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtnom = New System.Windows.Forms.TextBox()
        Me.txtprenom = New System.Windows.Forms.TextBox()
        Me.txtnote = New System.Windows.Forms.TextBox()
        Me.dgvEtudiants = New System.Windows.Forms.DataGridView()
        Me.Column1 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column2 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Column3 = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.ErrorProvider1 = New System.Windows.Forms.ErrorProvider(Me.components)
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        CType(Me.dgvEtudiants, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnAjouter
        '
        Me.btnAjouter.BackColor = System.Drawing.Color.Red
        Me.btnAjouter.Location = New System.Drawing.Point(12, 296)
        Me.btnAjouter.Name = "btnAjouter"
        Me.btnAjouter.Size = New System.Drawing.Size(102, 50)
        Me.btnAjouter.TabIndex = 0
        Me.btnAjouter.Text = "ajouter"
        Me.btnAjouter.UseVisualStyleBackColor = False
        '
        'btnAfficher
        '
        Me.btnAfficher.BackColor = System.Drawing.Color.Red
        Me.btnAfficher.Location = New System.Drawing.Point(144, 296)
        Me.btnAfficher.Name = "btnAfficher"
        Me.btnAfficher.Size = New System.Drawing.Size(113, 50)
        Me.btnAfficher.TabIndex = 1
        Me.btnAfficher.Text = "affich"
        Me.btnAfficher.UseVisualStyleBackColor = False
        '
        'btnAnnuler
        '
        Me.btnAnnuler.BackColor = System.Drawing.Color.Red
        Me.btnAnnuler.Location = New System.Drawing.Point(283, 296)
        Me.btnAnnuler.Name = "btnAnnuler"
        Me.btnAnnuler.Size = New System.Drawing.Size(118, 50)
        Me.btnAnnuler.TabIndex = 2
        Me.btnAnnuler.Text = "annuler"
        Me.btnAnnuler.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Fuchsia
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(39, 42)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(75, 36)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "nom"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.Fuchsia
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(-6, 101)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(121, 36)
        Me.Label2.TabIndex = 4
        Me.Label2.Text = "prenom"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.Fuchsia
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(39, 185)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(77, 36)
        Me.Label3.TabIndex = 5
        Me.Label3.Text = "note"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.MediumTurquoise
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(394, 9)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(169, 46)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "etudiant"
        '
        'txtnom
        '
        Me.txtnom.Location = New System.Drawing.Point(183, 42)
        Me.txtnom.Name = "txtnom"
        Me.txtnom.Size = New System.Drawing.Size(537, 22)
        Me.txtnom.TabIndex = 7
        '
        'txtprenom
        '
        Me.txtprenom.Location = New System.Drawing.Point(183, 114)
        Me.txtprenom.Name = "txtprenom"
        Me.txtprenom.Size = New System.Drawing.Size(537, 22)
        Me.txtprenom.TabIndex = 8
        '
        'txtnote
        '
        Me.txtnote.Location = New System.Drawing.Point(189, 198)
        Me.txtnote.Name = "txtnote"
        Me.txtnote.Size = New System.Drawing.Size(531, 22)
        Me.txtnote.TabIndex = 9
        '
        'dgvEtudiants
        '
        Me.dgvEtudiants.BackgroundColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.dgvEtudiants.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.dgvEtudiants.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Column1, Me.Column2, Me.Column3})
        Me.dgvEtudiants.Location = New System.Drawing.Point(102, 447)
        Me.dgvEtudiants.Name = "dgvEtudiants"
        Me.dgvEtudiants.RowHeadersWidth = 51
        Me.dgvEtudiants.RowTemplate.Height = 24
        Me.dgvEtudiants.Size = New System.Drawing.Size(827, 211)
        Me.dgvEtudiants.TabIndex = 10
        '
        'Column1
        '
        Me.Column1.HeaderText = "nom"
        Me.Column1.MinimumWidth = 6
        Me.Column1.Name = "Column1"
        Me.Column1.Width = 125
        '
        'Column2
        '
        Me.Column2.HeaderText = "prenom"
        Me.Column2.MinimumWidth = 6
        Me.Column2.Name = "Column2"
        Me.Column2.Width = 125
        '
        'Column3
        '
        Me.Column3.HeaderText = "note"
        Me.Column3.MinimumWidth = 6
        Me.Column3.Name = "Column3"
        Me.Column3.Width = 125
        '
        'ErrorProvider1
        '
        Me.ErrorProvider1.ContainerControl = Me
        '
        'GroupBox1
        '
        Me.GroupBox1.BackColor = System.Drawing.Color.LightSeaGreen
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.txtnom)
        Me.GroupBox1.Controls.Add(Me.txtnote)
        Me.GroupBox1.Controls.Add(Me.btnAnnuler)
        Me.GroupBox1.Controls.Add(Me.Label3)
        Me.GroupBox1.Controls.Add(Me.btnAfficher)
        Me.GroupBox1.Controls.Add(Me.Label2)
        Me.GroupBox1.Controls.Add(Me.btnAjouter)
        Me.GroupBox1.Controls.Add(Me.txtprenom)
        Me.GroupBox1.Location = New System.Drawing.Point(80, 58)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(858, 362)
        Me.GroupBox1.TabIndex = 11
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "ajouter etudiant"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Cyan
        Me.ClientSize = New System.Drawing.Size(1072, 658)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.dgvEtudiants)
        Me.Controls.Add(Me.Label4)
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.dgvEtudiants, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ErrorProvider1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnAjouter As Button
    Friend WithEvents btnAfficher As Button
    Friend WithEvents btnAnnuler As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents txtnom As TextBox
    Friend WithEvents txtprenom As TextBox
    Friend WithEvents txtnote As TextBox
    Friend WithEvents dgvEtudiants As DataGridView
    Friend WithEvents Column1 As DataGridViewTextBoxColumn
    Friend WithEvents Column2 As DataGridViewTextBoxColumn
    Friend WithEvents Column3 As DataGridViewTextBoxColumn
    Friend WithEvents ErrorProvider1 As ErrorProvider
    Friend WithEvents GroupBox1 As GroupBox
End Class
