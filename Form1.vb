Imports MySql.Data.MySqlClient
Imports System.Data

Public Class Form1
    ' Keep a single connection string configuration
    Dim connString As String = "Server=localhost;Database=products;Uid=root;Pwd=;"
    Dim con As New MySqlConnection(connString)

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Test connection and load initial data
        Try
            con.Open()
            Label1.Text = "Status: Connected"
            con.Close()

            ' Call LoadData to populate the grid on startup
            LoadData()
        Catch ex As Exception
            Label1.Text = "Status: Connection Failed"
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Sub LoadData()
        Try
            ' Use Using blocks to automatically close and dispose of resources
            Using dbCon As New MySqlCommand("SELECT * FROM prod_item", con)
                Using da As New MySqlDataAdapter(dbCon)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DataGridView1.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    Private Sub addBtn_Click(sender As Object, e As EventArgs) Handles addBtn.Click
        ' Validate that fields are not empty
        If itemId.Text = "" Or itemName.Text = "" Or itemCode.Text = "" Then
            MessageBox.Show("Please fill in all fields.")
            Exit Sub
        End If

        Try
            ' Use parameterized queries to prevent SQL Injection
            Dim query As String = "INSERT INTO prod_item (itemId, itemName, itemCode) VALUES (@id, @name, @code)"

            Using cmd As New MySqlCommand(query, con)
                cmd.Parameters.AddWithValue("@id", itemId.Text)
                cmd.Parameters.AddWithValue("@name", itemName.Text)
                cmd.Parameters.AddWithValue("@code", itemCode.Text)

                con.Open()
                cmd.ExecuteNonQuery()
                con.Close()
            End Using

            MessageBox.Show("Item added successfully!")

            ' Refresh the grid view
            LoadData()
            ClearTextBoxes()

        Catch ex As Exception
            con.Close()
            MessageBox.Show("Error adding item: " & ex.Message)
        End Try
    End Sub

    Private Sub viewBtn_Click(sender As Object, e As EventArgs) Handles viewBtn.Click
        ' Manual refresh button
        LoadData()
    End Sub

    Sub ClearTextBoxes()
        itemId.Clear()
        itemName.Clear()
        itemCode.Clear()
    End Sub
End Class
