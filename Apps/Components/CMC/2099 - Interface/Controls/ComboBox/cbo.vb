Namespace UI.Control
    ''' <project>CMCC</project>
    ''' <author>Ardha Gp</author>
    ''' <summary>
    ''' Custom combo box
    ''' </summary>
    <System.ComponentModel.DesignerCategory("Code")>
    Public Class Cbo
        Inherits System.Windows.Forms.ComboBox

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New()
            InitializeComponent()
            MyBase.Font = Component.Properties.globalFontLbl
            MyBase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
            MyBase.FlatStyle = System.Windows.Forms.FlatStyle.Flat
            MyBase.DoubleBuffered = True

            If XOLinkedLabel IsNot Nothing Then
                XOLinkedLabel.Height = XOPixelScale(Me, XOLinkedLabel.Height)
            End If
        End Sub

        Private varLinkedLabel As UI.Control.ULbl
        <System.ComponentModel.Category("XO.Format"),
            System.ComponentModel.Description("Specifies the label control that is visually linked to this component")>
        Public Property XOLinkedLabel() As UI.Control.ULbl
            Get
                Return varLinkedLabel
            End Get
            Set(value As UI.Control.ULbl)
                varLinkedLabel = value
            End Set
        End Property

        '<System.Runtime.CompilerServices.Extension>
        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Function XOPixelScale(control As System.Windows.Forms.ComboBox, value As Integer) As Integer
            Return CInt(Math.Round(value * (control.DeviceDpi / 96.0F)))
        End Function
    End Class
End Namespace