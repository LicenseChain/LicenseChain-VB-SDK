Imports System
Imports System.Reflection

Module Program
    Sub Main()
        Dim asm = Assembly.Load("LicenseChain.VB.SDK")
        Dim clientType = asm.GetTypes().First(Function(t) t.Name = "LicenseChainClient")
        Dim ctor = clientType.GetConstructor(New Type() {GetType(String), GetType(String)})
        If ctor Is Nothing Then Throw New Exception("LicenseChainClient constructor not found")
        Dim client = ctor.Invoke(New Object() {"test-api-key", "https://api.licensechain.app"})

        ExpectArgument(clientType, client, "ActivateDeviceAsync", New Object() {" ", Nothing, Nothing}, "license_key")
        ExpectArgument(clientType, client, "DeactivateDeviceAsync", New Object() {"KEY-1", " ", Nothing}, "activation_token")

        Console.WriteLine("activation helpers: ok")
    End Sub

    Private Sub ExpectArgument(clientType As Type, client As Object, methodName As String, args As Object(), token As String)
        Dim method = clientType.GetMethod(methodName)
        If method Is Nothing Then Throw New Exception(methodName & " is missing")
        Try
            Dim task = CType(method.Invoke(client, args), System.Threading.Tasks.Task)
            task.GetAwaiter().GetResult()
            Throw New Exception("expected empty " & token & " to fail")
        Catch ex As TargetInvocationException When ex.InnerException IsNot Nothing AndAlso ex.InnerException.Message.Contains(token)
        Catch ex As ArgumentException When ex.Message.Contains(token)
        Catch ex As AggregateException When ex.InnerException IsNot Nothing AndAlso ex.InnerException.Message.Contains(token)
        End Try
    End Sub
End Module
