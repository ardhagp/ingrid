Namespace UI.Canvas
    Public Class FRMstandardFindFooter
        Inherits UI.Canvas.FRMstandardFind

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New()

            ' This call is required by the designer.
            InitializeComponent()

            ' Add any initialization after the InitializeComponent() call.
            Dim varPanelHeightScale = DpiHelper.PixelScale(Me, 64)
            PnlBottomButton.Height = varPanelHeightScale
        End Sub
    End Class
End Namespace