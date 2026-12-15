
-- =====================================
-- BANCO DE DADOS: CONTROLE_CHAMADOS
-- =====================================

CREATE DATABASE IF NOT EXISTS controle_chamados
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE controle_chamados;

-- =====================================
-- TABELA: USUARIOS
-- =====================================

CREATE TABLE IF NOT EXISTS usuarios (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    nome VARCHAR(120) NOT NULL,
    email VARCHAR(180) NOT NULL UNIQUE,
    senha_hash VARCHAR(255) NOT NULL,
    data_cadastro DATETIME NOT NULL
        DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

-- =====================================
-- TABELA: CHAMADOS
-- =====================================

CREATE TABLE IF NOT EXISTS chamados (
    id INT NOT NULL AUTO_INCREMENT PRIMARY KEY,
    usuario_id INT NOT NULL,
    titulo VARCHAR(160) NOT NULL,
    categoria VARCHAR(80) NOT NULL,
    prioridade VARCHAR(30) NOT NULL,
    descricao TEXT NOT NULL,

    status ENUM(
        'Em andamento',
        'Concluído'
    ) NOT NULL DEFAULT 'Em andamento',

    data_abertura DATETIME NOT NULL
        DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_chamados_usuario
    FOREIGN KEY (usuario_id)
    REFERENCES usuarios(id)
    ON DELETE CASCADE,

    INDEX idx_chamados_usuario_status
    (usuario_id, status),

    INDEX idx_chamados_data
    (data_abertura)

) ENGINE=InnoDB;

-- =====================================
-- VERIFICAR TABELAS
-- =====================================

SHOW TABLES;

DESCRIBE usuarios;

DESCRIBE chamados;
