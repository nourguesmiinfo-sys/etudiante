

Imports System.Drawing.Text
Imports System.Text



Module Etudiant
    '' Définition de la structure Étudiant dans un module 
    Public Structure Etudiants
        Dim nom As String
        Dim note As Double
        Dim prenom As String
    End Structure
    Public listeEtudiants As New List(Of Etudiants) 'creation une liste de type etudiante
    Public Sub ajouter(E As Etudiants) 'cree un procedure ajouter 
        If Not existe(E.nom) Then 'si existe=false ya3ni mhoch mwjoud 9bal
            listeEtudiants.Add(E) 'add this student in the list (al fin !)
            MessageBox.Show("Ajout avec succes" & listeEtudiants.Count()) 'count indique le nb etudiant
        Else
            MessageBox.Show("l'etudiant existe dejà!", "Erreur")
        End If
    End Sub
    Public Function existe(ch As String) As Boolean
        For Each et As Etudiants In listeEtudiants
            If et.nom = ch Then
                Return True
            End If
        Next
        Return False
    End Function
End Module






Public Class Form1

    Private Sub btnAjouter_Click(sender As Object, e As EventArgs) Handles btnAjouter.Click
        Dim test As Boolean = True
        Dim nom As String
            Dim prenom As String
            Dim note As Double
            Dim etudiant As Etudiants
            ErrorProvider1.Clear()
            nom = txtnom.Text.Trim()
        prenom = txtprenom.Text.Trim() 'na7it les espace avant/apres
        If nom = "" Then
                ErrorProvider1.SetError(txtnom, "veuiller indiquer le nom")
                test = False
            End If
            If prenom = "" Then
            ErrorProvider1.SetError(txtprenom, "veuiller indiquer le prenom") 'haka tjik kil * bijnb il textprenom twrik fech rlot bil vbt t3awen barcha 7asl
            test = False
            End If
        If Not Double.TryParse(txtnote.Text, note) Then 'ya3ni false mnjmch nconvertih 
            ErrorProvider1.SetError(txtnote, "veuiller indiquer une note numerique.")
            test = False
        ElseIf note < 0 OrElse note > 20 Then
            ErrorProvider1.SetError(txtnote, "veilller introduire une note entre 0 et 20")
                test = False
            End If
        If test Then 'jwk behi test=true
            etudiant.nom = nom
            etudiant.note = note
            etudiant.prenom = prenom
            ajouter(etudiant) 'procedure 3mltha fil module mais tnjm t3aytlha fost il class 5tr golobal hia 
        End If
    End Sub
    Private Sub btnAnnuler_Click(sender As Object, e As EventArgs) Handles btnAnnuler.Click
        txtnom.Clear()
        txtprenom.Clear()
        txtnote.Clear()
        txtnom.Focus()
    End Sub
    Private Sub btnAfficher_Click(sender As Object, e As EventArgs) Handles btnAfficher.Click
        dgvEtudiants.Rows.Clear() '' Vider toutes les lignes du DataGridView
        If listeEtudiants.Count = 0 Then 'Vérifie si la liste listeEtudiants est vide (aucun étudiant enregistré).
            MessageBox.Show("Aucun etudiant enregistré.", "Information") 'Affiche un message d’information si la liste est vide.
            Exit Sub 'Arrête la procédure pour ne contunu l execution de la code 
        End If
        For Each et As Etudiants In listeEtudiants
            dgvEtudiants.Rows.Add(et.nom, et.prenom, et.note) 'Ajoute une nouvelle ligne avec les info de chaque etudiante 
        Next

        '“ajouter des lignes dans le DataGridView” = “afficher les données à l’utilisateur”. so yeh fil memoire tu stoker les etudianta dans un lise
    End Sub

    Private Sub txtnote_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtnote.KeyPress
            Dim txt = CType(sender, TextBox)
            Dim ch = e.KeyChar
        'contrôler la saisie dans txtnote 
        If Char.IsControl(ch) Then 'Si la touche est une touche de contrôle (Ex: Retour arrière)Autorise les touches spéciales comme Retour arrière (Backspace) ou Suppr.
            Return
        End If
        If Char.IsDigit(ch) Then 'Si la touche est un chiffre Autorise les chiffres (0 à 9).
            Return
        End If
        If ch = "."c OrElse ch = ","c Then ' Si la touche est un point ou une virgule Autorise un seul point ou une seule virgule pour les nombres décimaux.
            If txt.Text.Contains(".") OrElse txt.Text.Contains(",") Then
                e.Handled = True 'Si ce n’est ni un chiffre, ni un point, ni une touche de contrôle → bloquer la saisie
            End If
            Return
        End If
    End Sub


End Class

