Public Module DpiHelper
    <System.Runtime.CompilerServices.Extension>
    <System.Runtime.Versioning.SupportedOSPlatform("windows")>
    Public Function PixelScale(form As System.Windows.Forms.Form, value As Integer) As Integer
        Return CInt(Math.Round(value * (form.DeviceDpi / 96.0F)))
    End Function
End Module
