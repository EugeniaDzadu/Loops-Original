Public Class Form1
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click
        Me.Close()
    End Sub

    Private Sub btnAddName_Click(sender As Object, e As EventArgs) Handles btnAddName.Click
        'Me.lstName.Items.Add(Me.txtName.Text)

        Dim intFrom As Integer = 0
        Dim intTo As Integer = 0
        Dim noOfTimes As Integer = 0

        'Check If the User Input Is Numeric in all 3 boxes
        If IsNumeric(Me.txtNoOfTimes.Text) Or
            IsNumeric(Me.txtFrom.Text) Or
            IsNumeric(Me.txtTo.Text) Then

            'Convert the User Input to Integer And assign them to the variables declared above
            noOfTimes = CInt(Me.txtNoOfTimes.Text)
            intFrom = CInt(Me.txtFrom.Text)
            intTo = CInt(Me.txtTo.Text)

        Else
            MessageBox.Show("Please enter numeric values.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim Counter As Integer = 0
        Dim strAns As String

        'Numbering List items
        'For Counter = intFrom To intTo
        '    strAns = noOfTimes & "x " & Counter & " = " & (noOfTimes * Counter)


        '    lstName.Items.Add(strAns)
        '    Me.lstName.Items.Add($"{Counter}. {Me.txtTo.Text}")
        'Next

        Do While intFrom <= intTo
            'Do Until intFrom = intTo
            strAns = noOfTimes & "x " & intFrom & " = " & (noOfTimes * intFrom)
            lstName.Items.Add(strAns)
            intFrom += 1
            'Counter += 1 ' Add this line to prevent the infinite loop
        Loop

        'While intFrom <= intTo
        '    strAns = noOfTimes & "x" & intFrom & "=" & noOfTimes * intFrom
        '    lstName.Items.Add(strAns)
        '    intFrom += 1

        'End While
    End Sub


    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        lstName.Items.Clear()
    End Sub
End Class
