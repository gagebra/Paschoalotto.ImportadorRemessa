Imports ClosedXML.Excel
Imports Npgsql
Imports System.Net.Http
Imports Newtonsoft.Json.Linq

Public Class Form1
    ' Lista para armazenar inconsistências
    Private inconsistencias As New List(Of String)()

    Private Sub btnSelecionar_Click(sender As Object, e As EventArgs) Handles btnSelecionar.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Arquivos Excel (*.xlsx)|*.xlsx"
            If ofd.ShowDialog() = DialogResult.OK Then
                txtCaminhoArquivo.Text = ofd.FileName
            End If
        End Using
    End Sub

    Private Async Sub btnProcessar_Click(sender As Object, e As EventArgs) Handles btnProcessar.Click
        If String.IsNullOrWhiteSpace(txtCaminhoArquivo.Text) Then
            MessageBox.Show("Por favor, selecione o arquivo primeiro!")
            Return
        End If

        inconsistencias.Clear() ' Limpa erros de processamentos anteriores

        Try
            Using workbook As New XLWorkbook(txtCaminhoArquivo.Text)
                Dim worksheet = workbook.Worksheet(1)

                ' --- VALIDAÇÃO DE LAYOUT ---
                Dim colunasArquivo As New List(Of String)
                ' Lê as primeiras 10 colunas do cabeçalho
                For i As Integer = 1 To 10
                    colunasArquivo.Add(worksheet.Cell(1, i).GetValue(Of String)().Trim().ToUpper())
                Next

                Dim colunasBanco As New List(Of String)
                Using conn = ConexaoBD.GetConexao()
                    conn.Open()
                    Dim cmdLayout = New NpgsqlCommand("SELECT coluna_esperada FROM layout_sistema", conn)
                    Using reader = cmdLayout.ExecuteReader()
                        While reader.Read()
                            colunasBanco.Add(reader("coluna_esperada").ToString().Trim().ToUpper())
                        End While
                    End Using
                End Using

                ' Verifica se todas as colunas do banco existem no arquivo
                Dim faltando = colunasBanco.Except(colunasArquivo).ToList()
                If faltando.Count > 0 Then
                    Dim msgErro = "Layout Inválido! Colunas faltando: " & String.Join(", ", faltando)
                    Dim result = MessageBox.Show(msgErro & vbCrLf & "Deseja prosseguir mesmo assim?", "Validação de Layout", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
                    If result = DialogResult.No Then Return
                End If

                ' --- PROCESSAMENTO DOS DADOS ---
                Dim linhas = worksheet.RangeUsed().RowsUsed().Skip(1)

                For Each linha In linhas
                    Try
                        ' Tratamento para garantir que o CPF seja String (evita erro de zeros à esquerda)
                        Dim cli As New Cliente() With {
                            .CPF = linha.Cell(1).GetValue(Of String)().Trim(),
                            .Nome = linha.Cell(6).GetValue(Of String)()
                        }

                        ' Captura de dados de contrato e parcelas para as novas tabelas
                        Dim numContrato = linha.Cell(2).GetValue(Of String)().Trim()
                        Dim numParcela = linha.Cell(3).GetValue(Of Integer)()
                        Dim vencimento = linha.Cell(4).GetValue(Of Date)()
                        Dim valor = linha.Cell(5).GetValue(Of Decimal)()

                        If String.IsNullOrWhiteSpace(cli.CPF) Then
                            inconsistencias.Add("Linha " & linha.RowNumber() & ": CPF vazio.")
                            Continue For
                        End If

                        ' Processo assíncrono
                        Await BuscarEnderecoAPI(cli)
                        SalvarNoBanco(cli, numContrato, numParcela, vencimento, valor)

                    Catch ex As Exception
                        inconsistencias.Add("Erro na linha " & linha.RowNumber() & ": " & ex.Message)
                    End Try
                Next
            End Using

            ' --- FINALIZAÇÃO E POP-UP DE INCONSISTÊNCIAS ---
            Dim mensagemFinal = "Processamento concluído com sucesso!"
            If inconsistencias.Count > 0 Then
                mensagemFinal &= vbCrLf & vbCrLf & "Algumas inconsistências foram encontradas:" & vbCrLf & String.Join(vbCrLf, inconsistencias.Take(5))
                If inconsistencias.Count > 5 Then mensagemFinal &= vbCrLf & "...e mais " & (inconsistencias.Count - 5) & " erros."
            End If

            MessageBox.Show(mensagemFinal, "Finalização", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Falha crítica no processamento: " & ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Async Function BuscarEnderecoAPI(cli As Cliente) As Task
        Try
            Using http As New HttpClient()
                http.Timeout = TimeSpan.FromSeconds(5)
                Dim jsonString = Await http.GetStringAsync("https://randomuser.me/api/")
                Dim dados = JObject.Parse(jsonString)("results")(0)

                cli.Logradouro = dados("location")("street")("name").ToString()
                cli.Cidade = dados("location")("city").ToString()
                cli.UF = "SP"
            End Using
        Catch
            cli.Logradouro = "Endereço não encontrado"
            cli.Cidade = "Cidade não informada"
            cli.UF = "ND"
            inconsistencias.Add("CPF " & cli.CPF & ": Falha na API de endereço.")
        End Try
    End Function

    Private Sub SalvarNoBanco(cli As Cliente, numContrato As String, numParcela As Integer, vencimento As Date, valor As Decimal)
        Using conn = ConexaoBD.GetConexao()
            conn.Open()
            Using trans = conn.BeginTransaction()
                Try
                    ' Inserção/Atualização do Cliente
                    Dim sqlCli = "INSERT INTO clientes (cpf, nome_cliente, logradouro, cidade, uf) " &
                                 "VALUES (@cpf, @nome, @log, @cid, @uf) " &
                                 "ON CONFLICT (cpf) DO UPDATE SET nome_cliente = EXCLUDED.nome_cliente;"
                    Using cmd = New NpgsqlCommand(sqlCli, conn)
                        cmd.Parameters.AddWithValue("cpf", If(cli.CPF, String.Empty))
                        cmd.Parameters.AddWithValue("nome", If(cli.Nome, String.Empty))
                        cmd.Parameters.AddWithValue("log", If(cli.Logradouro, "Não informado"))
                        cmd.Parameters.AddWithValue("cid", If(cli.Cidade, "Não informado"))
                        cmd.Parameters.AddWithValue("uf", If(cli.UF, "ND"))
                        cmd.ExecuteNonQuery()
                    End Using

                    ' Inserção do Contrato 
                    Dim sqlContrato = "INSERT INTO contratos (numero_contrato, cliente_cpf) " &
                                      "VALUES (@num, @cpf) " &
                                      "ON CONFLICT (numero_contrato) DO NOTHING;"
                    Using cmdContrato = New NpgsqlCommand(sqlContrato, conn)
                        cmdContrato.Parameters.AddWithValue("num", numContrato)
                        cmdContrato.Parameters.AddWithValue("cpf", cli.CPF)
                        cmdContrato.ExecuteNonQuery()
                    End Using

                    ' [READ] - Verificação para o CRUD
                    Dim existe As Integer
                    Dim sqlCheck = "SELECT COUNT(*) FROM parcelas WHERE numero_contrato = @num AND numero_parcela = @parc"
                    Using cmdCheck = New NpgsqlCommand(sqlCheck, conn)
                        cmdCheck.Parameters.AddWithValue("num", numContrato)
                        cmdCheck.Parameters.AddWithValue("parc", numParcela)
                        existe = Convert.ToInt32(cmdCheck.ExecuteScalar())
                    End Using

                    ' [DELETE] - Se existir, deleta
                    If existe > 0 Then
                        Dim sqlDel = "DELETE FROM parcelas WHERE numero_contrato = @num AND numero_parcela = @parc"
                        Using cmdDel = New NpgsqlCommand(sqlDel, conn)
                            cmdDel.Parameters.AddWithValue("num", numContrato)
                            cmdDel.Parameters.AddWithValue("parc", numParcela)
                            cmdDel.ExecuteNonQuery()
                        End Using
                    End If

                    ' Inserção da Parcela 
                    Dim sqlParcela = "INSERT INTO parcelas (numero_contrato, numero_parcela, valor, data_vencimento) " &
                                     "VALUES (@num, @parc, @val, @venc);"
                    Using cmdParc = New NpgsqlCommand(sqlParcela, conn)
                        cmdParc.Parameters.AddWithValue("num", numContrato)
                        cmdParc.Parameters.AddWithValue("parc", numParcela)
                        cmdParc.Parameters.AddWithValue("val", valor)
                        cmdParc.Parameters.AddWithValue("venc", vencimento)
                        cmdParc.ExecuteNonQuery()
                    End Using

                    trans.Commit()
                Catch ex As Exception
                    trans.Rollback()
                    Throw New Exception("Erro ao persistir dados: " & ex.Message)
                End Try
            End Using
        End Using
    End Sub
End Class