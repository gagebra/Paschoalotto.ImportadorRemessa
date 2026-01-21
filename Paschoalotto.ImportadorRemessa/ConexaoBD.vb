Imports Npgsql

Public Class ConexaoBD
    Private Shared strConexao As String = "Host=localhost;Port=5432;Username=postgres;Password=admin123;Database=db_paschoalotto"

    Public Shared Function GetConexao() As NpgsqlConnection
        Return New NpgsqlConnection(strConexao)
    End Function
End Class