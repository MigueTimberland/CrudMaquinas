CREATE TABLE TblGeMaquina
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Codigo VARCHAR(20) NOT NULL,
    Nombre VARCHAR(100) NOT NULL,
    Marca VARCHAR(100) NOT NULL,
    Modelo VARCHAR(100) NOT NULL,
    Serie VARCHAR(100) NOT NULL,
    Estado VARCHAR(20) NOT NULL,
    Ubicacion VARCHAR(100) NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT(GETDATE())
);

INSERT INTO TblGeMaquina
(Codigo, Nombre, Marca, Modelo, Serie, Estado, Ubicacion)
VALUES
('MQ001','Torno CNC','Haas','VF-2','SR1001','Activo','Planta A'),
('MQ002','Fresadora','Mazak','VCN530','SR1002','Activo','Planta B'),
('MQ003','Compresor','Atlas Copco','GA30','SR1003','Inactivo','Bodega'),
('MQ004','Soldadora','Lincoln','PowerMig','SR1004','Activo','Planta C'),
('MQ005','Prensa Hidráulica','Bosch','PH200','SR1005','Mantenimiento','Taller');

SELECT * FROM TblGeMaquina;


CREATE TABLE TblGeLogAuditoria (
    [Id]            INT            IDENTITY (1, 1) NOT NULL,
    [Entidad]       NVARCHAR (MAX) NULL,
    [Accion]        NVARCHAR (MAX) NULL,
    [ValoresNuevos] NVARCHAR (MAX) NULL,
    [Fecha]         DATETIME2 (7)  NOT NULL,
    [Usuario]       NVARCHAR (MAX) NULL,
    CONSTRAINT [PK_TblGeLogAuditoria] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

select * from TblGeLogAuditoria
