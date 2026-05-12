Option Explicit

Dim swApp As SldWorks.SldWorks
Dim swDraw As SldWorks.DrawingDoc
Dim swSelMgr As SldWorks.SelectionMgr

Sub main()

    Set swApp = Application.SldWorks
    Set swDraw = swApp.ActiveDoc

    If swDraw Is Nothing Then
        MsgBox "Please open a Drawing document.", vbExclamation
        Exit Sub
    End If

    Set swSelMgr = swDraw.SelectionManager

    If swSelMgr.GetSelectedObjectCount2(-1) < 2 Then
        MsgBox "Select the SOURCE entity first, then the TARGET entities (2+ total).", vbInformation
        Exit Sub
    End If

    Dim srcObj As Object
    Set srcObj = swSelMgr.GetSelectedObject6(1, -1)

    If Not (TypeOf srcObj Is SldWorks.SketchSegment) Then
        MsgBox "First selected object must be a Sketch Segment (line/arc/etc).", vbExclamation
        Exit Sub
    End If

    Dim swSrc As SldWorks.SketchSegment
    Set swSrc = srcObj

    Dim srcColor As Long
    Dim srcStyle As Long
    Dim srcWidth As Long
    Dim srcLayer As String
    Dim srcConstruction As Boolean

    srcColor = swSrc.Color
    srcStyle = swSrc.Style
    srcWidth = swSrc.Width
    srcLayer = swSrc.Layer
    srcConstruction = swSrc.ConstructionGeometry

    Dim i As Integer
    Dim failCount As Integer
    failCount = 0

    For i = 2 To swSelMgr.GetSelectedObjectCount2(-1)

        Dim tgtObj As Object
        Set tgtObj = swSelMgr.GetSelectedObject6(i, -1)

        If TypeOf tgtObj Is SldWorks.SketchSegment Then
            Dim swTgt As SldWorks.SketchSegment
            Set swTgt = tgtObj
            swTgt.Color = srcColor
            swTgt.Style = srcStyle
            swTgt.Width = srcWidth
            swTgt.Layer = srcLayer
            swTgt.ConstructionGeometry = srcConstruction
        ElseIf TypeOf tgtObj Is SldWorks.SketchPoint Then
            Dim swPt As SldWorks.SketchPoint
            Set swPt = tgtObj
            swPt.Color = srcColor
            swPt.Layer = srcLayer
        ElseIf TypeOf tgtObj Is SldWorks.Note Then
            Dim swNote As SldWorks.Note
            Set swNote = tgtObj
            Dim swAnnNote As SldWorks.Annotation
            Set swAnnNote = swNote.GetAnnotation()
            swAnnNote.Layer = srcLayer
        ElseIf TypeOf tgtObj Is SldWorks.DisplayDimension Then
            Dim swDispDim As SldWorks.DisplayDimension
            Set swDispDim = tgtObj
            Dim swAnnDim As SldWorks.Annotation
            Set swAnnDim = swDispDim.GetAnnotation()
            swAnnDim.Layer = srcLayer
        Else
            On Error Resume Next
            tgtObj.Layer = srcLayer
            On Error GoTo 0
            failCount = failCount + 1
        End If

    Next i

    swDraw.GraphicsRedraw2

   ' Dim msg As String
   ' msg = "Match Properties applied." & vbCrLf & _
          "Layer: " & srcLayer & vbCrLf & _
          "Color: " & srcColor & vbCrLf & _
          "Style: " & srcStyle & vbCrLf & _
          "Width: " & srcWidth
   ' If failCount > 0 Then
   '     msg = msg & vbCrLf & vbCrLf & failCount & " entity type(s) only had Layer applied (Color/Style/Width not supported for that type)."
   ' End If
   ' MsgBox msg, vbInformation

End Sub

