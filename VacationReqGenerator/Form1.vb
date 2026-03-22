Imports Word = Microsoft.Office.Interop.Word

Public Class Form1
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim oWord As Word.Application
        Dim oDoc As Word.Document
        Dim oPara1 As Word.Paragraph, oPara2 As Word.Paragraph
        Dim oPara3 As Word.Paragraph
        Dim oRng As Word.Range
        oWord = CreateObject(“Word.Application”)
        oWord.Visible = True
        oDoc = oWord.Documents.Add
        oPara1 = oDoc.Content.Paragraphs.Add
        oPara1.Range.Text = “ Фамилия “ & TextBox2.Text & “ Имя “ & TextBox1.Text & “ Год рождения “ & MaskedTextBox1.Text & “ Телефон “ & MaskedTextBox2.Text
        oPara1.Range.Font.Bold = False
        oPara1.Format.SpaceAfter = 24
        oPara1.Range.InsertParagraphAfter()
        oPara2 = oDoc.Content.Paragraphs.Add(oDoc.Bookmarks.Item("\endofdoc").Range)
        oPara2.Range.Font.Bold = True
        oPara2.Range.Text = “ “ & TextBox2.Text & “ “ & TextBox1.Text & “ “ & MaskedTextBox1.Text & “ “ & MaskedTextBox2.Text
        oPara2.Format.SpaceAfter = 12
        oPara2.Range.InsertParagraphAfter()
        oPara3 = oDoc.Content.Paragraphs.Add(oDoc.Bookmarks.Item("\endofdoc").Range)
        oPara3.Range.Text = oPara3.Range.Font.Bold = False
        oPara3.Format.SpaceAfter = 24
        oPara3.Range.InsertParagraphAfter()
        oRng = oDoc.Bookmarks.Item("\endofdoc").Range
        oRng.InsertParagraphAfter()
        oRng.InsertAfter("Конец документа")
    End Sub
    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        Dim oWord As Word.Application
        Dim oDoc As Word.Document
        Dim oTable As Word.Table
        Dim oPara1 As Word.Paragraph, oPara2 As Word.Paragraph
        Dim oPara3 As Word.Paragraph, oPara4 As Word.Paragraph
        Dim oRng As Word.Range
        oWord = CreateObject(“Word.Application”)
        oWord.Visible = True
        oDoc = oWord.Documents.Add
        oPara1 = oDoc.Content.Paragraphs.Add
        oPara1.Range.Text = “ Фамилия “ & TextBox2.Text & “ Имя “ & TextBox1.Text & “ Год рождения “ & MaskedTextBox1.Text & “ Телефон “ & MaskedTextBox2.Text
        oPara1.Range.Font.Bold = False
        oPara1.Format.SpaceAfter = 24
        oPara1.Range.InsertParagraphAfter()
        oPara2 = oDoc.Content.Paragraphs.Add(oDoc.Bookmarks.Item(“\endofdoc”).Range)
        oPara2.Range.Font.Bold = True
        oPara2.Range.Text = “ “ & TextBox2.Text & “ “ & TextBox1.Text & “ “ & MaskedTextBox1.Text & “ “ & MaskedTextBox2.Text
        oPara2.Format.SpaceAfter = 12
        oPara2.Range.InsertParagraphAfter()
        oPara3 = oDoc.Content.Paragraphs.Add(oDoc.Bookmarks.Item(“\endofdoc”).Range)
        oPara3.Range.Text = "Пример форматирования"
        oPara3.Range.Font.Bold = False
        oPara3.Format.SpaceAfter = 24
        oPara3.Range.InsertParagraphAfter()
        oTable = oDoc.Tables.Add(oDoc.Bookmarks.Item(“\endofdoc”).Range, 2, 4)
        oTable.Range.ParagraphFormat.SpaceAfter = 6
        oTable.Cell(1, 1).Range.Text = “ Фамилия “
        oTable.Cell(1, 2).Range.Text = “ Имя “
        oTable.Cell(1, 3).Range.Text = “ Год рождения “
        oTable.Cell(1, 4).Range.Text = “ Телефон “
        oTable.Cell(2, 1).Range.Text = TextBox1.Text
        oTable.Cell(2, 2).Range.Text = TextBox2.Text
        oTable.Cell(2, 3).Range.Text = MaskedTextBox1.Text
        oTable.Cell(2, 4).Range.Text = MaskedTextBox2.Text
        oTable.Rows.Item(1).Range.Font.Bold = True
        oTable.Rows.Item(1).Range.Font.Italic = True
        oPara4 = oDoc.Content.Paragraphs.Add(oDoc.Bookmarks.Item(“\endofdoc”).Range)
        oPara4.Range.InsertParagraphBefore()
        oPara4.Range.Text = “Пример форматирования”
        oPara4.Format.SpaceAfter = 24
        oPara4.Range.InsertParagraphAfter()
        oTable = oDoc.Tables.Add(oDoc.Bookmarks.Item(“\endofdoc”).Range, 4, 2)
        oTable.Range.ParagraphFormat.SpaceAfter = 6
        oTable.Cell(1, 1).Range.Text = “ Фамилия “
        oTable.Cell(2, 1).Range.Text = “ Имя “
        oTable.Cell(3, 1).Range.Text = “ Год рождения “
        oTable.Cell(4, 1).Range.Text = “ Телефон “
        oTable.Cell(1, 2).Range.Text = TextBox1.Text
        oTable.Cell(2, 2).Range.Text = TextBox2.Text
        oTable.Cell(3, 2).Range.Text = MaskedTextBox1.Text
        oTable.Cell(4, 2).Range.Text = MaskedTextBox2.Text
        oTable.Columns.Item(1).Width = oWord.InchesToPoints(2)
        oTable.Columns.Item(2).Width = oWord.InchesToPoints(3)
        oRng = oDoc.Bookmarks.Item(“\endofdoc”).Range
        oRng.InsertParagraphAfter()
        oRng.InsertAfter(“Конец документа “)
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        Dim oWord As Word.Application
        Dim oDoc As Word.Document
        Dim oPara1 As Word.Paragraph
        Dim oRng As Word.Range
        Dim oShape As Word.InlineShape
        Dim oChart As Object
        'Start Word and open the document template.
        oWord = CreateObject(“Word.Application”)
        oWord.Visible = True
        oDoc = oWord.Documents.Add
        'Insert a paragraph at the beginning of the document.
        oPara1 = oDoc.Content.Paragraphs.Add
        oPara1.Range.Text = “ Фамилия “ & TextBox2.Text & “ Имя “ & TextBox1.Text & “ Год рождения “ & MaskedTextBox1.Text & “ Телефон “ & MaskedTextBox2.Text
        oPara1.Range.Font.Bold = False
        oPara1.Format.SpaceAfter = 24 '24 pt spacing after paragraph.
        oPara1.Range.InsertParagraphAfter()
        'Insert a chart and change the chart.
        oShape = oDoc.Bookmarks.Item(“\endofdoc”).Range.InlineShapes.AddOLEObject(ClassType:=”MSGraph.Chart.8”, FileName _
:=””, LinkToFile:=False, DisplayAsIcon:=False)
        oChart = oShape.OLEFormat.Object
        oChart.charttype = 4
        oChart.Application.Update()
        oChart.Application.Quit()
        oShape.Width = oWord.InchesToPoints(6.25)
        oShape.Height = oWord.InchesToPoints(6.25)
        oRng = oDoc.Bookmarks.Item(“\endofdoc”).Range
        oRng.InsertParagraphAfter()
        oRng.InsertAfter(“Конец документа.”)
    End Sub


    Private Sub btnCreateStatement_click(sender As Object, e As EventArgs) Handles btnCreateStatement.Click
        Dim oWord As Word.Application = New Word.Application()
        Dim oDoc As Word.Document = oWord.Documents.Add()
        oWord.Visible = True

        Dim oPara1 As Word.Paragraph = oDoc.Content.Paragraphs.Add()
        oPara1.Range.Text = "Директору ТОВ 'Айтишники'" & vbCrLf & "п. " & TextBossName.Text
        oPara1.Alignment = Word.WdParagraphAlignment.wdAlignParagraphRight
        oPara1.Range.InsertParagraphAfter()

        Dim oPara2 As Word.Paragraph = oDoc.Content.Paragraphs.Add()
        oPara2.Range.Text = "ЗАЯВА"
        oPara2.Range.Font.Bold = True
        oPara2.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter
        oPara2.Range.InsertParagraphAfter()

        Dim oPara3 As Word.Paragraph = oDoc.Content.Paragraphs.Add()
        oPara3.Range.Font.Bold = False
        oPara3.Range.Text = "Прошу надати мені щорічну відпустку з " &
                            dtpStart.Value.ToShortDateString() & " тривалістю " &
                            TextDays.Text & " календарних днів."
        oPara3.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft
        oPara3.Range.InsertParagraphAfter()

        Dim oPara4 As Word.Paragraph = oDoc.Content.Paragraphs.Add()
        oPara4.Range.Text = vbCrLf & "_________  " & TextEmployeeName.Text
        oPara4.Range.InsertParagraphAfter()

        MessageBox.Show("Документ створено успішно!")
    End Sub
End Class
