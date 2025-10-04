Imports System

Module Program
    Sub Main()
        ' Deklarasi variabel
        Dim angka1 As Double
        Dim angka2 As Double

        ' Input dari pengguna
        Console.Write("Masukkan Angka: ")
        angka1 = Convert.ToDouble(Console.ReadLine())

        Console.Write("Masukkan Angka: ")
        angka2 = Convert.ToDouble(Console.ReadLine())

        ' Proses dan hasil
        Dim penjumlahan As Double = Math.Abs(angka1 + angka2)
        Dim perkalian As Double = Math.Abs(angka1 * angka2)

        Dim pembagian As Double
        If angka2 <> 0 Then
            pembagian = Math.Abs(angka1 / angka2)
        Else
            Console.WriteLine("Pembagian: Tidak bisa membagi dengan nol.")
            pembagian = Double.NaN
        End If

        Dim modulus As Double
        If angka2 <> 0 Then
            modulus = Math.Abs(angka1 Mod angka2)
        Else
            Console.WriteLine("Modulus: Tidak bisa operasi modulus dengan nol.")
            modulus = Double.NaN
        End If

        ' Tampilkan hasil
        Console.WriteLine(vbCrLf & "Hasil Operasi:")
        Console.WriteLine("Penjumlahan: " & penjumlahan)
        Console.WriteLine("Perkalian: " & perkalian)
        If Not Double.IsNaN(pembagian) Then
            Console.WriteLine("Pembagian: " & pembagian)
        End If
        If Not Double.IsNaN(modulus) Then
            Console.WriteLine("Modulus: " & modulus)
        End If

        Console.WriteLine()
        Console.WriteLine("Tekan sembarang tombol untuk keluar...")
        Console.ReadKey()
    End Sub

End Module
