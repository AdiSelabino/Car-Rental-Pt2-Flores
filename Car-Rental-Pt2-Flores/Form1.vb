Imports System.Data.SqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Dim cmd As MySqlCommand
    Dim reader As MySqlDataReader


    Dim connString As String = "Server=localhost;Database=CarRentalDB;Uid=root;Pwd=yourpassword;"


    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        conn = New MySqlConnection(connString)
    End Sub


    Private Sub btnAdd_Click(sender As Object, e As EventArgs) Handles btnAdd.Click
        Try
            conn.Open()
            Dim query As String = "INSERT INTO RentalTransactions (CarModel, RenterName, StartDate, EndDate) VALUES (@CarModel, @RenterName, @StartDate, @EndDate)"
            cmd = New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@CarModel", txtCarModel.Text)
            cmd.Parameters.AddWithValue("@RenterName", txtRenterName.Text)
            cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value.ToString("yyyy-MM-dd"))

            cmd.ExecuteNonQuery()

            MessageBox.Show("Rental transaction added successfully!")

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub btnViewAll_Click(sender As Object, e As EventArgs) Handles btnViewAll.Click
        Try
            conn.Open()
            Dim query As String = "SELECT * FROM RentalTransactions"
            cmd = New MySqlCommand(query, conn)
            reader = cmd.ExecuteReader()


            dgvRentalTransactions.Rows.Clear()

            While reader.Read()
                dgvRentalTransactions.Rows.Add(reader("ID"), reader("CarModel"), reader("RenterName"), reader("StartDate"), reader("EndDate"))
            End While

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Try
            conn.Open()
            Dim query As String = "UPDATE RentalTransactions SET CarModel=@CarModel, RenterName=@RenterName, StartDate=@StartDate, EndDate=@EndDate WHERE ID=@ID"
            cmd = New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@CarModel", txtCarModel.Text)
            cmd.Parameters.AddWithValue("@RenterName", txtRenterName.Text)
            cmd.Parameters.AddWithValue("@StartDate", dtpStartDate.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@EndDate", dtpEndDate.Value.ToString("yyyy-MM-dd"))
            cmd.Parameters.AddWithValue("@ID", txtID.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Rental transaction updated successfully!")

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub


    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Try
            conn.Open()
            Dim query As String = "DELETE FROM RentalTransactions WHERE ID=@ID"
            cmd = New MySqlCommand(query, conn)

            cmd.Parameters.AddWithValue("@ID", txtID.Text)

            cmd.ExecuteNonQuery()

            MessageBox.Show("Rental transaction deleted successfully!")

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        Finally
            conn.Close()
        End Try
    End Sub
End Class
