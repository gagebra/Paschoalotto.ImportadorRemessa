

VB.NET (Windows Forms) para a importação e processamento de arquivos de remessa (.xlsx), com enriquecimento de dados e persistência em banco de dados relacional.

## Tecnologias Utilizadas

- Linguagem: VB.NET (.NET 10.0)
- Banco de Dados: PostgreSQL
- Bibliotecas: - ClosedXML (Manipulação de Excel)
  - Npgsql(Conector PostgreSQL)
  - Newtonsoft.Json (Tratamento de dados da API)
  - System.Net.Http (Consumo de API Rest)

## Funcionalidades Principais

- Validação Dinâmica de Layout: O sistema consulta o banco de dados para validar se as colunas do arquivo Excel estão de acordo com o esperado antes de iniciar o processamento.
- Processamento Assíncrono: Utilização de `Async/Await` para chamadas de API, garantindo que a interface do usuário não trave durante o processamento.
- Integração: Integração com a API `RandomUser` para buscar endereços fictícios baseados no processamento.
- Separação de Entidades: Os dados são distribuídos de forma lógica entre as tabelas `clientes`, `contratos` e `parcelas`.
- Tratamento de Inconsistências: Log detalhado exibido ao final da importação informando erros de API, CPFs vazios ou falhas de leitura.

## CRUD
O projeto contempla todas as operações do CRUD de forma explícita:
- Create: Inserção de novos Clientes, Contratos e Parcelas.
- Read: Consulta à tabela de layout e verificação de existência de parcelas antes da inserção.
- Update: Implementação de `UPSERT` (ON CONFLICT) na tabela de clientes para manter os dados sempre atualizados sem duplicidade.
- Delete: Limpeza automática de parcelas pré-existentes para garantir a integridade de reimportações.

## Para testar
1. Banco de Dados: Abra o script SQL localizado em `/Scripts/comandos.sql`, lá terá os meus comandos SQL utilizados para as tabelas.
2. String de Conexão: `ConexaoBD.vb` e ajuste de credenciais (Host, Port, User, Password).
3. Execução: Abrir o arquivo `.sln` no Visual Studio