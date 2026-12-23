Imports System.Drawing.Drawing2D

Public Module UiHelper
    Public Sub MakeCardPanel(pnl As Panel, Optional radius As Integer = 12, Optional borderColor As Color = Nothing)
        If borderColor = Color.Empty Then
            borderColor = Color.FromArgb(214, 228, 242)
        End If

        pnl.BackColor = Color.White
        pnl.Padding = New Padding(16)

        RemoveHandler pnl.Paint, AddressOf CardPanel_Paint
        AddHandler pnl.Paint, AddressOf CardPanel_Paint
        pnl.Tag = Tuple.Create(radius, borderColor)
        pnl.Invalidate()
    End Sub

    Private Sub CardPanel_Paint(sender As Object, e As PaintEventArgs)
        Dim pnl = DirectCast(sender, Panel)
        Dim cfg = DirectCast(pnl.Tag, Tuple(Of Integer, Color))
        Dim radius = cfg.Item1
        Dim borderColor = cfg.Item2

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect = New RectangleF(0.5F, 0.5F, pnl.Width - 1.5F, pnl.Height - 1.5F)

        Using path As GraphicsPath = GetRoundedRect(rect, radius)
            Using brush As New SolidBrush(pnl.BackColor)
                e.Graphics.FillPath(brush, path)
            End Using
            Using pen As New Pen(borderColor, 1.0F)
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
    End Sub

    Private Function GetRoundedRect(r As RectangleF, radius As Integer) As GraphicsPath
        Dim d = radius * 2.0F
        Dim path As New GraphicsPath()
        path.AddArc(r.X, r.Y, d, d, 180, 90)
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90)
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90)
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Module