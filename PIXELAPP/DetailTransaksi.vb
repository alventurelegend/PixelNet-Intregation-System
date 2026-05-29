Imports System.Net.Http
Imports Newtonsoft.Json

Public Class DetailTransaksi

    Async Sub LoadData()
        Dim client As New HttpClient()
        Dim id = Delivery.IdTransaksi

        Try
            Dim respon = Await client.GetAsync($"http://202.155.95.237:5000/api/Transaction/detail/{id}")
            If respon.IsSuccessStatusCode Then
                Dim json = Await respon.Content.ReadAsStringAsync
                Dim data = JsonConvert.DeserializeObject(Of List(Of DetailList))(json)
                dgvDetail.DataSource = data
                dgvDetail.Columns(0).HeaderText = "Pesanan"
                dgvDetail.Columns(1).HeaderText = "Jumlah"
            Else
                MessageBox.Show(respon.StatusCode)
            End If
        Catch ex As Exception
            MessageBox.Show("Error" & ex.Message)
        End Try
    End Sub
    Private Sub DetailTransaksi_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub
End Class

