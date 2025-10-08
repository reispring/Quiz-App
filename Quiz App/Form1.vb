Public Class Form1
    ' Parallel arrays for questions and answers
    Private questions() As String = {
        "What is the capital of Nueva Vizacaya?",
        "What planet is known as the Red Planet?",
        "How many continents are there?",
        "What gas do humans breathe in?",
        "What is 10 / 2?",
        "What color is a banana?",
        "What is the opposite of cold?",
        "How many days are in a week?",
        "What do bees make?",
        "Which ocean is the largest?",
        "Who developed VS Code?",
        "Who is the world's first computer programmer?",
        "What does HTML stand for?",
        "Which language is primarily used to style web pages?",
        "What does CPU stand for?"
    }

    Private answers() As String = {
        "bayombong",
        "mars",
        "7",
        "oxygen",
        "5",
        "yellow",
        "hot",
        "7",
        "honey",
        "pacific",
        "microsoft",
        "ada lovelace",
        "hypertext markup language",
        "css",
        "central processing unit"
    }

    Private currentQuestion As Integer = 0
    Private score As Integer = 0
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowQuestion()
        Label2.Text = ""
    End Sub

    Private Sub ShowQuestion()
        If currentQuestion < questions.Length Then
            Label1.Text = questions(currentQuestion)
            TextBox1.Text = ""
        Else
            Label1.Text = "Quiz finished! Your score: " & score & "/" & questions.Length
            TextBox1.Enabled = False
            Button1.Enabled = False
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            Dim userAnswer As String = TextBox1.Text.Trim().ToLower()

            If userAnswer = "" Then
                Throw New ApplicationException("Please enter an answer.")
            End If

            If userAnswer = answers(currentQuestion).ToLower() Then
                Label2.Text = "Correct!"
                Label2.ForeColor = Color.Green
                score += 1
            Else
                Label2.Text = "Wrong! The correct answer is " & answers(currentQuestion)
                Label2.ForeColor = Color.Red
            End If

            currentQuestion += 1
            ShowQuestion()

        Catch ex As ApplicationException
            Label2.Text = ex.Message
            Label2.ForeColor = Color.OrangeRed
        End Try
    End Sub
End Class
