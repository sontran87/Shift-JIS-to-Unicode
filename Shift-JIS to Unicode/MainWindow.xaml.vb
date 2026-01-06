Imports Microsoft.Win32
Imports System.IO
Imports System.Text
Imports System.Windows
Imports System.Diagnostics

Partial Public Class MainWindow
    Inherits Window

    ' Lưu danh sách file đã chọn
    Private SelectedFiles() As String

    Public Sub New()
        InitializeComponent()
    End Sub

    ' ===================== SELECT INPUT =====================
    Private Sub BtnSelectInput_Click(sender As Object, e As RoutedEventArgs)

        Dim dlg As New OpenFileDialog()
        dlg.Filter = "CSV Files|*.csv|Text Files|*.txt|All Files|*.*"
        dlg.Title = "Chọn file CSV Shift-JIS (có thể chọn nhiều file)"
        dlg.Multiselect = True

        If dlg.ShowDialog() = True Then

            SelectedFiles = dlg.FileNames

            ' Hiển thị danh sách file (phân cách ;)
            TxtInput.Text = String.Join(";", SelectedFiles)

            ' Nếu chỉ 1 file → gợi ý output file
            If SelectedFiles.Length = 1 Then
                Dim dir As String = Path.GetDirectoryName(SelectedFiles(0))
                Dim name As String = Path.GetFileNameWithoutExtension(SelectedFiles(0))
                TxtOutput.Text = Path.Combine(dir, name & "_unicode.csv")
            Else
                ' Nếu nhiều file → output chỉ để lấy thư mục
                Dim dir As String = Path.GetDirectoryName(SelectedFiles(0))
                TxtOutput.Text = Path.Combine(dir, "output_unicode.csv")
            End If

            BtnOpenInputFolder.IsEnabled = True
            BtnOpenOutputFolder.IsEnabled = False
        End If
    End Sub

    ' ===================== SELECT OUTPUT =====================
    Private Sub BtnSelectOutput_Click(sender As Object, e As RoutedEventArgs)

        Dim dlg As New SaveFileDialog()
        dlg.Filter = "CSV Unicode|*.csv"
        dlg.Title = "Chọn nơi lưu (dùng thư mục cho batch)"

        If SelectedFiles IsNot Nothing AndAlso SelectedFiles.Length > 0 Then
            dlg.InitialDirectory = Path.GetDirectoryName(SelectedFiles(0))
            dlg.FileName = "output_unicode.csv"
        End If

        If dlg.ShowDialog() = True Then
            TxtOutput.Text = dlg.FileName
        End If
    End Sub

    ' ===================== CONVERT =====================
    Private Sub BtnConvert_Click(sender As Object, e As RoutedEventArgs)

        If SelectedFiles Is Nothing OrElse SelectedFiles.Length = 0 Then
            MessageBox.Show("❌ Chưa chọn file!", "Thiếu dữ liệu",
                            MessageBoxButton.OK, MessageBoxImage.Warning)
            Exit Sub
        End If

        If String.IsNullOrEmpty(TxtOutput.Text) Then
            MessageBox.Show("❌ Chưa chọn Output!", "Thiếu dữ liệu",
                            MessageBoxButton.OK, MessageBoxImage.Warning)
            Exit Sub
        End If

        BtnConvert.IsEnabled = False
        BtnConvert.Content = "⏳ Đang chuyển..."
        Cursor = Cursors.Wait

        Try
            If SelectedFiles.Length = 1 Then
                ConvertSingleFile(SelectedFiles(0), TxtOutput.Text)
            Else
                ConvertMultipleFiles(SelectedFiles, TxtOutput.Text)
            End If

            BtnOpenOutputFolder.IsEnabled = True

        Catch ex As Exception
            MessageBox.Show("❌ Lỗi: " & ex.Message, "Chuyển đổi thất bại",
                            MessageBoxButton.OK, MessageBoxImage.Error)
        Finally
            BtnConvert.Content = "🚀 CHUYỂN ĐỔI SHIFT-JIS → UNICODE"
            BtnConvert.IsEnabled = True
            Cursor = Nothing
        End Try
    End Sub

    ' ===================== SINGLE FILE =====================
    Private Sub ConvertSingleFile(inputFile As String, outputFile As String)

        If Not File.Exists(inputFile) Then
            Throw New Exception("File nguồn không tồn tại")
        End If

        Dim sjis As Encoding = Encoding.GetEncoding(932)
        Dim utf8 As New UTF8Encoding(True)

        Dim content As String =
            System.IO.File.ReadAllText(inputFile, sjis)

        System.IO.File.WriteAllText(outputFile, content, utf8)

        MessageBox.Show(
            "✅ CHUYỂN ĐỔI 1 FILE THÀNH CÔNG!" & vbCrLf & vbCrLf &
            Path.GetFileName(inputFile),
            "Single Convert",
            MessageBoxButton.OK,
            MessageBoxImage.Information)
    End Sub

    ' ===================== MULTIPLE FILES =====================
    Private Sub ConvertMultipleFiles(files() As String, outputPath As String)

        Dim outputDir As String = Path.GetDirectoryName(outputPath)

        If Not Directory.Exists(outputDir) Then
            Directory.CreateDirectory(outputDir)
        End If

        Dim sjis As Encoding = Encoding.GetEncoding(932)
        Dim utf8 As New UTF8Encoding(True)

        Dim success As Integer = 0
        Dim fail As Integer = 0

        For Each inputFile As String In files
            Try
                Dim name As String = Path.GetFileNameWithoutExtension(inputFile)
                Dim outputFile As String =
                    Path.Combine(outputDir, name & "_unicode.csv")

                Dim content As String =
                    System.IO.File.ReadAllText(inputFile, sjis)

                System.IO.File.WriteAllText(outputFile, content, utf8)

                success += 1
            Catch
                fail += 1
            End Try
        Next

        MessageBox.Show(
            "✅ BATCH HOÀN TẤT!" & vbCrLf & vbCrLf &
            "Thành công: " & success & vbCrLf &
            "Thất bại: " & fail,
            "Batch Convert",
            MessageBoxButton.OK,
            MessageBoxImage.Information)
    End Sub

    ' ===================== OPEN FOLDER =====================
    Private Sub BtnOpenInputFolder_Click(sender As Object, e As RoutedEventArgs)
        If SelectedFiles IsNot Nothing AndAlso SelectedFiles.Length > 0 Then
            Process.Start("explorer.exe", "/select,""" & SelectedFiles(0) & """")
        End If
    End Sub

    Private Sub BtnOpenOutputFolder_Click(sender As Object, e As RoutedEventArgs)
        If Not String.IsNullOrEmpty(TxtOutput.Text) AndAlso File.Exists(TxtOutput.Text) Then
            Process.Start("explorer.exe", "/select,""" & TxtOutput.Text & """")
        End If
    End Sub

End Class
