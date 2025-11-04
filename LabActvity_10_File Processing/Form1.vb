
Imports System.IO
Public Class Form1
        Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim input As String = InputBox("Enter numbers separated by commas (e.g., 5,3,8,1):", "Input Numbers")

            If String.IsNullOrWhiteSpace(input) Then
                MessageBox.Show("No input provided. Exiting application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Application.Exit()
                Return
            End If

        Dim filePath As String = "numbers.txt"
            Try
                File.WriteAllText(filePath, input)
                MessageBox.Show("Numbers saved to file successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show($"Error writing to file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End Try

        Dim fileContent As String
        Try
            fileContent = File.ReadAllText(filePath)
        Catch ex As Exception
            MessageBox.Show($"Error reading from file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try
        Dim numbers As List(Of Integer)
        Try
            numbers = fileContent.Split(","c).Select(Function(n) Convert.ToInt32(n.Trim())).OrderBy(Function(n) n).ToList()
        Catch ex As Exception
            MessageBox.Show($"Error processing numbers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End Try
        Console.WriteLine("Sorted Numbers:")
            For Each num In numbers
                Console.WriteLine(num)
            Next

            MessageBox.Show("Sorted numbers displayed in the console.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End Sub
    End Class


