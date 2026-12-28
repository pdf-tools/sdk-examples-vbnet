''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''
'
' File:            Program.vb
'
' Usage:           PdfToolsBarcodes <inputPath> <outputPath> <barcodesPath>
'                  
' Title:           Extract barcodes from a PDF
'                  
' Description:     Detect barcodes in a PDF document and write them as XML.
'                  The processed PDF is written to the output path; the
'                  recognized barcodes (value, type, page, and bounding box)
'                  are written to a separate XML file.
'                  
' Author:          PDF Tools AG
'
' Copyright:       Copyright(C) 2026 PDF Tools AG, Switzerland
'                  Permission to use, copy, modify, And distribute this
'                  software And its documentation for any purpose And without
'                  fee Is hereby granted, provided that the above copyright
'                  notice appear in all copies And that both that copyright
'                  notice And this permission notice appear in supporting
'                  documentation. This software Is provided "as is" without
'                  express Or implied warranty.
'
''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''''

Imports System.IO
Imports PdfTools.Pdf
Imports PdfTools.Ocr

Namespace PdfToolsBarcodes
    Module Program
        Sub Usage()
            Console.WriteLine("Usage: PdfToolsBarcodes <inputPath> <outputPath> <barcodesPath>")
        End Sub

        Sub Main(args As String())
            ' Check command line parameters
            If args.Length < 3 OrElse args.Length > 3 Then
                Usage()
                Return
            End If

            Try
                ' By default, a test license key is active. In this case, a watermark is added to the output. 
                ' If you have a license key, please uncomment the following call and set the license key.
                ' PdfTools.Sdk.Initialize("<-- insert license key -->")

                Barcodes(args(0), args(1), args(2))
                Console.WriteLine("Execution successful.")
            Catch ex As Exception
                Console.WriteLine(ex.Message)
            End Try
        End Sub

        Private Sub Barcodes(inPath As String, outPath As String, barcodesPath As String)
            ' Create the barcode reader OCR engine
            Using ocrEngine = Engine.Create("barcodes")

                ' Open input document
                Using inStr = File.OpenRead(inPath)
                    Using inDoc = Document.Open(inStr)

                        ' Configure OCR options for barcode extraction
                        Dim options = New OcrOptions()

                        ' Configure barcode handling: extract detected barcodes as XML
                        Using barcodesStr = File.Create(barcodesPath)
                            options.BarcodeOptions.Mode = BarcodeHandling.Extract
                            options.BarcodeOptions.XmlOutputStream = barcodesStr

                            ' Configure page OCR: process all non-empty pages so the barcode engine runs on each
                            options.PageOptions.Mode = PageProcessingMode.All

                            ' Create the OCR processor and add a warning handler
                            Dim processor = New Processor()
                            AddHandler processor.Warning, Sub(s, e)
                                                              Console.WriteLine("- {0}: {1} ({2}{3})",
                                                                  e.Category, e.Message, e.Context,
                                                                  If(e.PageNo > 0, " page " & e.PageNo, ""))
                                                          End Sub

                            ' Create stream for output PDF
                            Using outStr = File.Create(outPath)

                                ' Process the document: detect barcodes and write them to barcodesPath as XML
                                Using outDoc = processor.Process(inDoc, ocrEngine, outStr, options)
                                End Using
                            End Using
                        End Using
                    End Using
                End Using
            End Using
        End Sub
    End Module
End Namespace
