Imports System.IO

Module UAS_Project_Visual
    Structure PesananJahit
        Public NomorPesanan As String
        Public NamaCustomer As String
        Public JenisJahitan As String
        Public JumlahItem As Integer


        Public BiayaKain As Double
        Public OngkosJahit As Double
        Public OngkosDesain As Double
        Public OngkosLainLain As Double

        Public TotalCostPerItem As Double
        Public TotalHarga As Double
        Public UangMuka As Double
        Public Sisa As Double
        Public StatusPembayaran As String
    End Structure

    Dim daftarPesanan As New List(Of PesananJahit)
    Function HitungTotalCost(ByVal biayaKain As Double, ByVal ongkosJahit As Double,
                             ByVal ongkosDesain As Double, ByVal ongkosLainLain As Double) As Double
        Return biayaKain + ongkosJahit + ongkosDesain + ongkosLainLain
    End Function
    Function TentukanStatus(ByVal sisa As Double) As String
        If sisa <= 0 Then
            Return "LUNAS"
        ElseIf sisa < 50000 Then
            Return "HAMPIR LUNAS"
        Else
            Return "BELUM LUNAS"
        End If
    End Function
    Sub BacaDataDariFile(ByVal namaFile As String)
        Try
            Console.WriteLine("Membaca file: " & namaFile)
            Console.WriteLine()

            If Not File.Exists(namaFile) Then
                Console.WriteLine("File tidak ditemukan!")
                Return
            End If

            Dim lines() As String = File.ReadAllLines(namaFile)
            daftarPesanan.Clear()
            For i As Integer = 1 To lines.Length - 1
                Dim data() As String = lines(i).Split(","c)

                If data.Length >= 8 Then
                    Dim pesanan As New PesananJahit
                    pesanan.NomorPesanan = data(0).Trim()
                    pesanan.NamaCustomer = data(1).Trim()
                    pesanan.JenisJahitan = data(2).Trim()
                    pesanan.JumlahItem = Convert.ToInt32(data(3).Trim())
                    pesanan.BiayaKain = Convert.ToDouble(data(4).Trim())
                    pesanan.OngkosJahit = Convert.ToDouble(data(5).Trim())
                    pesanan.OngkosDesain = Convert.ToDouble(data(6).Trim())
                    pesanan.OngkosLainLain = Convert.ToDouble(data(7).Trim())
                    pesanan.UangMuka = Convert.ToDouble(data(8).Trim())
                    pesanan.TotalCostPerItem = HitungTotalCost(pesanan.BiayaKain,
                                                               pesanan.OngkosJahit,
                                                               pesanan.OngkosDesain,
                                                               pesanan.OngkosLainLain)
                    pesanan.TotalHarga = pesanan.TotalCostPerItem * pesanan.JumlahItem
                    pesanan.Sisa = pesanan.TotalHarga - pesanan.UangMuka
                    pesanan.StatusPembayaran = TentukanStatus(pesanan.Sisa)
                    daftarPesanan.Add(pesanan)
                End If
            Next

            Console.WriteLine("Berhasil membaca " & daftarPesanan.Count & " pesanan")
            Console.WriteLine()

        Catch ex As Exception
            Console.WriteLine("ERROR: " & ex.Message)
        End Try
    End Sub
    Sub TampilkanDataPesanan()
        Console.WriteLine("===========================================")
        Console.WriteLine("DAFTAR PESANAN JAHIT RUMAHAN ADELICIOUS")
        Console.WriteLine("===========================================")
        Console.WriteLine()

        ' PERULANGAN: Tampilkan tiap pesanan
        For i As Integer = 0 To daftarPesanan.Count - 1
            Console.WriteLine("Pesanan ke-" & (i + 1))
            Console.WriteLine("No Pesanan       : " & daftarPesanan(i).NomorPesanan)
            Console.WriteLine("Nama Customer    : " & daftarPesanan(i).NamaCustomer)
            Console.WriteLine("Jenis Jahitan    : " & daftarPesanan(i).JenisJahitan)
            Console.WriteLine("Jumlah Item      : " & daftarPesanan(i).JumlahItem & " pcs")
            Console.WriteLine()
            Console.WriteLine("Detail Biaya:")
            Console.WriteLine("  Biaya Kain       : Rp " & daftarPesanan(i).BiayaKain.ToString("N0"))
            Console.WriteLine("  Ongkos Jahit     : Rp " & daftarPesanan(i).OngkosJahit.ToString("N0"))
            Console.WriteLine("  Ongkos Desain    : Rp " & daftarPesanan(i).OngkosDesain.ToString("N0"))
            Console.WriteLine("  Ongkos Lain-lain : Rp " & daftarPesanan(i).OngkosLainLain.ToString("N0"))
            Console.WriteLine("  -------------------------------------------")
            Console.WriteLine("  Total Cost/Item  : Rp " & daftarPesanan(i).TotalCostPerItem.ToString("N0"))
            Console.WriteLine()
            Console.WriteLine("Total Harga      : Rp " & daftarPesanan(i).TotalHarga.ToString("N0"))
            Console.WriteLine("Uang Muka        : Rp " & daftarPesanan(i).UangMuka.ToString("N0"))
            Console.WriteLine("Sisa Pembayaran  : Rp " & daftarPesanan(i).Sisa.ToString("N0"))
            Console.WriteLine("Status           : " & daftarPesanan(i).StatusPembayaran)
            Console.WriteLine("-------------------------------------------")
            Console.WriteLine()
        Next

        Console.WriteLine("Total: " & daftarPesanan.Count & " pesanan")
        Console.WriteLine()
    End Sub

    ' Program utama
    Sub Main()
        Console.WriteLine("*******************************************")
        Console.WriteLine("Ujian Akhir Semester Pemrograman Visual")
        Console.WriteLine("Program Manajeman Usaha Jahit Adelicious")
        Console.WriteLine("*******************************************")
        Console.WriteLine()

        ' Baca data dari file
        BacaDataDariFile("PesananJahitAdelicious.txt")

        ' Tampilkan data
        If daftarPesanan.Count > 0 Then
            TampilkanDataPesanan()
            Console.WriteLine("Program selesai!")
        Else
            Console.WriteLine("Tidak ada data untuk diproses.")
        End If

        Console.WriteLine()
        Console.WriteLine("Tekan sembarang tombol untuk keluar...")
        Console.ReadKey()
    End Sub
End Module