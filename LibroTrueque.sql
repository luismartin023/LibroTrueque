
IF DB_ID('LibroTrueque') IS NOT NULL
BEGIN
    ALTER DATABASE LibroTrueque SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE LibroTrueque;
END
GO
CREATE DATABASE LibroTrueque;
GO
USE LibroTrueque;
GO

CREATE TABLE Usuarios (
    id       INT IDENTITY(1,1) PRIMARY KEY,
    nombre   NVARCHAR(100) NOT NULL,
    email    NVARCHAR(120) NOT NULL UNIQUE,
    telefono NVARCHAR(20)  NOT NULL,
    pass_hash NVARCHAR(64) NOT NULL
);

CREATE TABLE Libros (
    id          INT IDENTITY(1,1) PRIMARY KEY,
    usuario_id  INT NOT NULL REFERENCES Usuarios(id),
    titulo      NVARCHAR(150) NOT NULL,
    autor       NVARCHAR(120) NOT NULL,
    grado       NVARCHAR(60)  NOT NULL,
    condicion   NVARCHAR(30)  NOT NULL,
    disponible  BIT NOT NULL DEFAULT 1,
    buscado     BIT NOT NULL DEFAULT 0
);

CREATE TABLE Intercambios (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    libro_propio_id INT NOT NULL REFERENCES Libros(id),
    libro_ajeno_id  INT NOT NULL REFERENCES Libros(id),
    proponente_id   INT NOT NULL REFERENCES Usuarios(id),
    receptor_id     INT NOT NULL REFERENCES Usuarios(id),
    estado          NVARCHAR(15) NOT NULL DEFAULT 'pendiente',
    fecha           DATETIME NOT NULL DEFAULT GETDATE()
);
GO

DECLARE @h NVARCHAR(64) = '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92';

INSERT INTO Usuarios (nombre, email, telefono, pass_hash) VALUES
(N'María Santos',   N'maria@correo.com',   N'809-555-0101', @h),
(N'José Ramírez',   N'jose@correo.com',    N'809-555-0102', @h),
(N'Carmen Peña',    N'carmen@correo.com',  N'809-555-0103', @h);

INSERT INTO Libros (usuario_id, titulo, autor, grado, condicion) VALUES
(1, N'Matemáticas 4to',          N'Santillana',       N'4to secundaria', N'bueno'),
(1, N'Lengua Española 4to',      N'Editorial SM',     N'4to secundaria', N'usado'),
(1, N'Ciencias Sociales 6to',    N'Alfaguara',        N'6to primaria',   N'nuevo'),
(2, N'Física 5to',               N'Pearson',          N'5to secundaria', N'bueno'),
(2, N'Química 5to',              N'McGraw-Hill',      N'5to secundaria', N'usado'),
(2, N'Historia Dominicana',      N'Editora ABC',      N'3ro secundaria', N'bueno'),
(3, N'Inglés Intermedio',        N'Oxford',           N'2do secundaria', N'nuevo'),
(3, N'Biología 3ro',             N'Norma',            N'3ro secundaria', N'usado');

INSERT INTO Libros (usuario_id, titulo, autor, grado, condicion, buscado) VALUES
(1, N'Física 5to',        N'Pearson',  N'5to secundaria', N'bueno', 1),
(2, N'Lengua Española 4to', N'Editorial SM', N'4to secundaria', N'bueno', 1),
(3, N'Matemáticas 4to',   N'Santillana', N'4to secundaria', N'usado', 1);

INSERT INTO Intercambios (libro_propio_id, libro_ajeno_id, proponente_id, receptor_id)
VALUES (3, 4, 1, 2);
GO

SELECT 'Usuarios' tabla, COUNT(*) filas FROM Usuarios
UNION ALL SELECT 'Libros', COUNT(*) FROM Libros
UNION ALL SELECT 'Intercambios', COUNT(*) FROM Intercambios;
