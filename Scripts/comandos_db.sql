-- Criar Tabela de Clientes
CREATE TABLE IF NOT EXISTS clientes (
    cpf VARCHAR(14) PRIMARY KEY,
    nome_cliente VARCHAR(255),
    logradouro VARCHAR(255),
    cidade VARCHAR(100),
    uf VARCHAR(2)
);

-- Criar Tabela de Contratos
CREATE TABLE IF NOT EXISTS contratos (
    numero_contrato VARCHAR(50) PRIMARY KEY,
    cliente_cpf VARCHAR(14) REFERENCES clientes(cpf),
    data_importacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Criar Tabela de Parcelas (Aqui entra o CRUD: Create/Read/Delete)
CREATE TABLE IF NOT EXISTS parcelas (
    id SERIAL PRIMARY KEY,
    numero_contrato VARCHAR(50) REFERENCES contratos(numero_contrato),
    numero_parcela INTEGER,
    valor DECIMAL(10,2),
    data_vencimento DATE
);

-- Criar Tabela de Layout para Validação Dinâmica
CREATE TABLE IF NOT EXISTS layout_sistema (
    id SERIAL PRIMARY KEY,
    coluna_esperada VARCHAR(50)
);

-- Inserir colunas padrão para o teste
INSERT INTO layout_sistema (coluna_esperada) VALUES 
('CPF'), ('CONTRATO'), ('PARCELA'), ('VENCIMENTO'), ('VALOR'), ('NOME');