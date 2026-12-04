-- Script SQL para crias a tabela de produtos
CREATE TABLE PRODUTOS (
    ID               UNIQUEIDENTIFIER PRIMARY KEY,
    NOME             VARCHAR (150)    NOT NULL,
    PRECO            DECIMAL (10, 2)  NOT NULL,
    QUANTIDADE       INT              NOT NULL,
    DATAHORACADASTRO DATETIME         NOT NULL,
    CATEGORIA        INT              NOT NULL,
    CHECK (CATEGORIA IN (1, 2, 3, 4, 5))
);