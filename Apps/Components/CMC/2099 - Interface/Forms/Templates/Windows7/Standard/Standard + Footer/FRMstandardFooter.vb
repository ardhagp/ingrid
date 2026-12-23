Namespace UI.Canvas
    Public Class FRMstandardFooter
        Inherits UI.Canvas.FRMstandard

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New()

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            Dim varPanelHeightScale = DpiHelper.PixelScale(Me, 64)
            PnlBottomButton.Height = varPanelHeightScale
            pnl_.Height = DpiHelper.PixelScale(Me, 60)
        End Sub
    End Class
End Namespace