Imports System.Data.SqlTypes

Public Class Form1

    Dim roomRates As New Dictionary(Of String, Decimal) From {
        {"Standard", 5300},
        {"Deluxe", 6800},
        {"Suite", 21000},
        {"Family", 14000}
    }

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBoxRoomType.Items.AddRange(New String() {"Standard", "Deluxe", "Suite", "Family"})
        ComboBoxRoomType.DropDownStyle = ComboBoxStyle.DropDownList
        lblDateTime.Text = DateTime.Now.ToString("MMMM dd, yyyy hh:mm:ss tt")
        Timer1.Start()

        Dim id As String = "HDL" & DateTime.Now.ToString("yyyyMMddHHmmss")
        txtTransactionID.Text = id

        AddHandler PanelGcash.Click, AddressOf Panel_Click
        AddHandler PanelCard.Click, AddressOf Panel_Click
        AddHandler PanelBank.Click, AddressOf Panel_Click
    End Sub


    Private Sub ComboBoxRoomType_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBoxRoomType.SelectedIndexChanged
        Dim selectedType As String = ComboBoxRoomType.SelectedItem.ToString()
        If roomRates.ContainsKey(selectedType) Then
            LabelRoomRate.Text = "₱" & roomRates(selectedType).ToString("N2")
        End If
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        lblDateTime.Text = DateTime.Now.ToString("MMMM dd, yyyy hh:mm:ss tt")
    End Sub

    Private Sub txtContactNumber_KeyPress(sender As Object, e As KeyPressEventArgs) Handles txtContactNumber.KeyPress
        If Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    Private Sub TabControl1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles TabControl1.SelectedIndexChanged
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim startDate As Date = DateTimePicker1.Value.Date
        Dim endDate As Date = DateTimePicker2.Value.Date
        Dim today As Date = DateTime.Today

        If String.IsNullOrWhiteSpace(txtCustomerName.Text) OrElse
           String.IsNullOrWhiteSpace(txtContactNumber.Text) OrElse
           String.IsNullOrWhiteSpace(txtRoomNumber.Text) OrElse
           String.IsNullOrWhiteSpace(txtTransactionID.Text) Then

            MessageBox.Show("Please fill out all required fields: Name, Contact Number, and Room Number.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If txtContactNumber.Text.Length < 11 OrElse txtContactNumber.Text.Length > 11 Then
            MessageBox.Show("Contact number must be exactly 11 digits.", "Invalid Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If Not txtContactNumber.Text.StartsWith("09") Then
            MessageBox.Show("Contact number must start with '09'.", "Invalid Contact Number Format", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If txtRoomNumber.Text.Length <> 2 Then
            MessageBox.Show("Room number must be exactly 2 digits (e.g., 01, 25).", "Invalid Room Number", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If startDate < today Then
            MessageBox.Show("You cannot book a date before today.", "Invalid Booking Date", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If endDate < startDate Then
            MessageBox.Show("End date cannot be before start date.", "Invalid Booking Range", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        If ComboBoxRoomType.SelectedIndex = -1 Then
            MessageBox.Show("Please select a room type.", "Room Type Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim numDays As Integer = (endDate - startDate).Days + 1
        Dim selectedRoomType As String = ComboBoxRoomType.SelectedItem.ToString()
        Dim rate As Decimal = roomRates(selectedRoomType)
        Dim total As Decimal = rate * numDays

        Label1.Text = "Number of days: " & numDays
        LabelRoomRate.Text = "Room rate: ₱" & rate.ToString("N2")
        LabelTotalPrice.Text = "Total price: ₱" & total.ToString("N2")
    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub

    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub

    Private Sub Label29_Click(sender As Object, e As EventArgs) Handles lblDateTime1.Click

    End Sub

    Private Sub Timer_Tick2(sender As Object, e As EventArgs) Handles Timer2.Tick
        lblDateTime1.Text = DateTime.Now.ToString("MMMM dd, yyyy hh:mm:ss tt")
    End Sub

    Private Sub LabelTotalPrice_Click(sender As Object, e As EventArgs) Handles LabelTotalPrice.Click

    End Sub

    Private Sub Label33_Click(sender As Object, e As EventArgs) Handles Label33.Click

    End Sub

    Private selectedPanel As Panel = Nothing

    Private Sub Panel_Click(sender As Object, e As EventArgs)
        Dim clickedPanel As Panel = CType(sender, Panel)
        ResetPanelBorders()
        clickedPanel.BorderStyle = BorderStyle.FixedSingle
        selectedPanel = clickedPanel
    End Sub

    Private Sub ResetPanelBorders()
        For Each pnl As Panel In New Panel() {PanelGcash, PanelCard, PanelBank}
            pnl.BorderStyle = BorderStyle.None
        Next
    End Sub

End Class
