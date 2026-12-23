Namespace UI.Canvas
    Public Class FRMstandardFind
        Inherits UI.Canvas.FRMstandard

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New()

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            PnlFind.Height = DpiHelper.PixelScale(Me, 60)
        End Sub
    End Class
End Namespace