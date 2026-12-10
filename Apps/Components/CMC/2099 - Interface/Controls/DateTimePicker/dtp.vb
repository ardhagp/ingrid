Namespace UI.Control
    Public Class Dtp
        Inherits System.Windows.Forms.DateTimePicker

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Public Sub New()
            InitializeComponent()
            MyBase.Font = Component.Properties.globalFontTxt
            MyBase.MaxDate = DateAdd(DateInterval.Year, 10, Now.Date)
            MyBase.MinDate = DateAdd(DateInterval.Year, -100, Now.Date)

            If XOLinkedLabel IsNot Nothing Then
                XOLinkedLabel.Height = XOPixelScale(Me, XOLinkedLabel.Height)
            End If
        End Sub

        <System.Runtime.Versioning.SupportedOSPlatform("windows")>
        Private Sub Dtp_EnabledChanged(sender As Object, e As EventArgs) Handles Me.EnabledChanged
            If (XOResetOnDisabled) AndAlso Not (Me.Enabled) Then
                MyBase.MaxDate = DateAdd(DateInterval.Year, 10, Now.Date)
                MyBase.MinDate = DateAdd(DateInterval.Year, -100, Now.Date)
                Value = Now.Date
            End If
        End Sub

        <System.ComponentModel.Category("XO.Format"),
            System.ComponentModel.Description("Resets the component’s date value to its default state whenever the control becomes disabled")>
        Private varResetOnDisabled As Boolean
        Public Property XOResetOnDisabled As Boolean
            Get
                Return varResetOnDisabled
            End Get
            Set(value As Boolean)
                varResetOnDisabled = value
            End Set
        End Property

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
        Private Function XOPixelScale(control As System.Windows.Forms.DateTimePicker, value As Integer) As Integer
            Return CInt(Math.Round(value * (control.DeviceDpi / 96.0F)))
        End Function
    End Class
End Namespace