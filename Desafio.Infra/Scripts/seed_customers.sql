USE Desafio;
GO

INSERT INTO Customers (Id, Name, Email, BirthDate, Cpf, CreatedAt, UpdatedAt)
VALUES
    (NEWID(), 'Joao da Silva', 'joao.silva@email.com',  '1990-05-15', '12345678901', GETUTCDATE(), NULL),
    (NEWID(), 'Maria Souza',   'maria.souza@email.com', '1985-11-03', '98765432100', GETUTCDATE(), NULL),
    (NEWID(), 'Carlos Lima',   'carlos.lima@email.com', '1995-07-22', '45678912345', GETUTCDATE(), NULL);
GO
