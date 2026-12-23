DROP DATABASE db_distribucion;
USE master;  

SELECT * FROM Caja

SELECT * FROM Categoria_gasto
SELECT * FROM Categoria_producto
SELECT * FROM Cliente
SELECT * FROM Compra
SELECT * FROM Contacto
SELECT * FROM Detalle_compra
SELECT * FROM Detalle_venta
SELECT * FROM Direccion
SELECT * FROM Empleado
SELECT * FROM Estado_compra
SELECT * FROM Gasto
SELECT * FROM Metodo_pago
SELECT * FROM Movimiento_caja
SELECT * FROM Pago
SELECT * FROM Persona
SELECT * FROM Persona_fisica
SELECT * FROM Persona_juridica
SELECT * FROM Producto
SELECT * FROM Proveedor
SELECT * FROM Tipo_movimiento
SELECT * FROM Tipo_usuario
SELECT * FROM Usuario
SELECT * FROM Venta
 

--------------------------------------------------------------------  

CREATE TABLE Persona (
	id_persona INT IDENTITY (1, 1),  
	CONSTRAINT PK_persona PRIMARY KEY (id_persona),  
); 

 EXEC sp_help 'Persona'
-------------------------------------------------------------------- 

CREATE TABLE Persona_fisica (
  id_persona INT NOT NULL,
  dni_persona INT NOT NULL,
  nombre_persona VARCHAR(100) NOT NULL,
  apellido_persona VARCHAR(100) NOT NULL,
  fecha_nacimiento DATE NOT NULL,
  sexo VARCHAR(10) NOT NULL,
  CONSTRAINT FK_persona_fisica FOREIGN KEY (id_persona) REFERENCES Persona (id_persona),
  CONSTRAINT PK_personafisica PRIMARY KEY (id_persona)
);
 
-- Restricciones de la tabla
ALTER TABLE Persona_fisica ADD CONSTRAINT UNQ_dni_persona UNIQUE (dni_persona);
ALTER TABLE Persona_fisica ADD CONSTRAINT CHK_dni_persona CHECK (dni_persona >= 0 AND dni_persona <= 99999999);
ALTER TABLE Persona_fisica ADD CONSTRAINT CHK_edad_persona CHECK (dbo.fn_CalcularEdad(fecha_nacimiento) >= 18);
ALTER TABLE Persona_fisica ADD CONSTRAINT CHK_sexo_persona CHECK (sexo = 'Mujer' OR sexo = 'Hombre');
--------------------------------------------------------------------
 
 CREATE TABLE Persona_juridica ( 
	id_persona INT NOT NULL,
	razon_social VARCHAR(100) NOT NULL,
	nombre_comercial VARCHAR(100) NOT NULL,
	CUIT BIGINT NOT NULL,
	CONSTRAINT FK_persona_juridica FOREIGN KEY (id_persona) REFERENCES Persona (id_persona),
    CONSTRAINT PK_personajuridica PRIMARY KEY (id_persona)
 ); 

 -- Restricciones de la tabla
 ALTER TABLE Persona_juridica ADD CONSTRAINT UNQ_razon_social UNIQUE (razon_social); 
 ALTER TABLE Persona_juridica ADD CONSTRAINT CHK_cuit_juridica CHECK (CUIT >= 0 AND CUIT <= 99999999999);
 ALTER TABLE Persona_juridica ADD CONSTRAINT UNQ_cuit UNIQUE (CUIT); 
 -------------------------------------------------------------------

CREATE TABLE Direccion (
	id_direccion INT IDENTITY (1, 1), 
	id_persona INT NOT NULL,
	cod_postal INT NOT NULL, -- Se ejecuto antes de establecerlo como NOT NULL 
	calle VARCHAR (100) NOT NULL,
	altura INT NOT NULL,
	piso VARCHAR(10),
	depto INT,
	CONSTRAINT PK_direccion PRIMARY KEY (id_direccion),  
	CONSTRAINT FK_persona FOREIGN KEY (id_persona) REFERENCES Persona (id_persona) 
);  

ALTER TABLE Direccion ALTER COLUMN cod_postal INT NOT NULL; 
-------------------------------------------------------------------

CREATE TABLE Contacto (
	id_contacto INT IDENTITY (1, 1),
	id_persona INT NOT NULL,
	telefono BIGINT NOT NULL, 
	email VARCHAR(50), 
	sitio_web VARCHAR(150),
	CONSTRAINT PK_Contacto PRIMARY KEY (id_contacto),
	CONSTRAINT FK_contacto_persona FOREIGN KEY (id_persona) REFERENCES Persona (id_persona) 
);

ALTER TABLE Contacto ADD CONSTRAINT UNQ_telefono_contacto UNIQUE (telefono);
ALTER TABLE Contacto ADD CONSTRAINT UNQ_email_contacto UNIQUE (email);
-------------------------------------------------------------------- 

CREATE TABLE Cliente (
	id_cliente INT IDENTITY (1, 1),
	id_persona INT NOT NULL,
	estado_cliente BIT NOT NULL,
	CONSTRAINT PK_cliente PRIMARY KEY (id_cliente),
	CONSTRAINT FK_cliente_persona FOREIGN KEY (id_persona) REFERENCES Persona(id_persona) 
);

-- Rstricciones de integridad ..
ALTER TABLE Cliente ADD CONSTRAINT UNQ_cliente_persona UNIQUE (id_persona);
-------------------------------------------------------------------- 

CREATE TABLE Proveedor (  
	id_proveedor INT IDENTITY (1, 1),
	id_persona INT NOT NULL,
	estado_proveedor BIT NOT NULL,
	CONSTRAINT PK_proveedor PRIMARY KEY (id_proveedor),
	CONSTRAINT FK_proveedor_persona FOREIGN KEY (id_persona) REFERENCES Persona(id_persona) 
);

-- Rstricciones de integridad ..
ALTER TABLE Proveedor ADD CONSTRAINT UNQ_proveedor_persona UNIQUE (id_persona);
--------------------------------------------------------------------

CREATE TABLE Empleado (
	id_empleado INT IDENTITY (1, 1),
	id_persona INT NOT NULL, 
	CONSTRAINT PK_empleado PRIMARY KEY (id_empleado),
	CONSTRAINT FK_empleado_persona FOREIGN KEY (id_persona) REFERENCES Persona(id_persona) 
);

-- Rstricciones de integridad ..
ALTER TABLE Empleado ADD CONSTRAINT UNQ_empleado_persona UNIQUE (id_persona); 
--------------------------------------------------------------------

CREATE TABLE Usuario (  
	id_usuario INT IDENTITY (1, 1),
	id_empleado INT NOT NULL,
	username VARCHAR(100) NOT NULL,
	contraseña VARCHAR(100) NOT NULL, 
	tipo_perfil INT NOT NULL,
	estado BIT NOT NULL, 
	CONSTRAINT PK_usuario PRIMARY KEY (id_usuario),
	CONSTRAINT FK_usuario_tipo FOREIGN KEY (tipo_perfil) REFERENCES Tipo_usuario(id_tipo),
	CONSTRAINT FK_usuario_empleado FOREIGN KEY (id_empleado) REFERENCES Empleado (id_empleado)   
);

-- Restricciones de integridad --
ALTER TABLE Usuario ADD CONSTRAINT UNQ_usuario_empleado UNIQUE (id_empleado); 
ALTER TABLE Usuario ADD CONSTRAINT UNQ_usuario_username UNIQUE (username); 
ALTER TABLE Usuario ADD CONSTRAINT CHK_usuario_contraseña CHECK (LEN(contraseña) > 8); 
-------------------------------------------------------------------
 
 CREATE TABLE Tipo_usuario (
  id_tipo INT IDENTITY (1,1),
  descripcion_tipo VARCHAR(50) NOT NULL,
  CONSTRAINT PK_tipo_usuario PRIMARY KEY (id_tipo)
);

-- Insercion de los tipos de usuario --
INSERT Tipo_usuario (descripcion_tipo) VALUES ('Administrador');
INSERT Tipo_usuario (descripcion_tipo) VALUES ('Gerente');
INSERT Tipo_usuario (descripcion_tipo) VALUES ('Empleado'); 
------------------------------------------------------------------- 
 
 CREATE TABLE Compra ( 
	 id_compra INT IDENTITY(1, 1), 
	 id_proveedor INT NOT NULL,
	 fecha_emision DATE NOT NULL,
	 fecha_confirmacion DATE,
	 monto_total DECIMAL(10, 2) NOT NULL,
	 estado_compra INT NOT NULL,
	 CONSTRAINT PK_compra PRIMARY KEY (id_compra),
	 CONSTRAINT FK_compra_proveedor FOREIGN KEY (id_proveedor) REFERENCES Proveedor(id_proveedor), 
	 CONSTRAINT FK_compra_estado FOREIGN KEY (estado_compra) REFERENCES Estado_compra (id_estado)
 );   

 ALTER TABLE Compra ADD CONSTRAINT CHK_monto_compra CHECK (monto_total > 0);
 ALTER TABLE Compra ADD CONSTRAINT CHK_emision_confirmacion CHECK (fecha_emision <= fecha_confirmacion);
 -------------------------------------------------------------------
 
 CREATE TABLE Estado_compra (
	id_estado INT IDENTITY (1, 1),
	descripcion_estado VARCHAR(30) NOT NULL,
	CONSTRAINT PK_estado PRIMARY KEY (id_estado)
 );

 -- Insercion de los tipos de usuario --
INSERT Estado_compra (descripcion_estado) VALUES ('Cancelada');
INSERT Estado_compra (descripcion_estado) VALUES ('Pendiente');
INSERT Estado_compra (descripcion_estado) VALUES ('Confirmada'); 
 -------------------------------------------------------------------
 
 CREATE TABLE Detalle_compra ( 
	  id_detalle INT IDENTITY(1, 1),
	  id_compra INT NOT NULL,
	  id_producto INT NOT NULL,
	  cantidad_producto INT NOT NULL,   
	  subtotal_producto DECIMAL(10, 2) NOT NULL,
	  informacion_acerca VARCHAR (100),
	  CONSTRAINT PK_detalle PRIMARY KEY (id_detalle),
	  CONSTRAINT FK_detalle_compra FOREIGN KEY (id_compra) REFERENCES Compra(id_compra), 
	  CONSTRAINT FK_detalle_producto FOREIGN KEY (id_producto) REFERENCES Producto(id_producto)
 );  

 ALTER TABLE Detalle_compra ADD CONSTRAINT CHK_cantidad_producto CHECK (cantidad_producto > 0)
 ALTER TABLE Detalle_compra ADD CONSTRAINT CHK_subtotal_producto CHECK (subtotal_producto > 0)
 ------------------------------------------------------------------- 

CREATE TABLE Producto (
  id_producto INT IDENTITY (1, 1),
  marca_producto VARCHAR(50) NOT NULL,
  nombre_producto VARCHAR(50) NOT NULL,
  descripcion_producto VARCHAR(200),
  categoria_producto INT NOT NULL,
  contenido_producto VARCHAR (50) NOT NULL,
  stock_producto INT NOT NULL DEFAULT 0,
  stock_minimo INT NOT NULL DEFAULT 0,
  precio_costo DECIMAL (10, 2) NOT NULL DEFAULT 0, 
  precio_venta DECIMAL (10, 2) NOT NULL DEFAULT 0, 
  sku_producto VARCHAR (50),
  estado_producto BIT NOT NULL,
  CONSTRAINT PK_producto PRIMARY KEY (id_producto),
  CONSTRAINT FK_producto_categoria FOREIGN KEY (categoria_producto) REFERENCES categoria_producto(id_categoria)
); 
 
-----------------------------------------------------------------------------------------

CREATE TABLE Categoria_producto (
  id_categoria INT IDENTITY (1, 1) NOT NULL,
  descripcion_categoria VARCHAR(50) NOT NULL,
  estado_categoria BIT NOT NULL,
  CONSTRAINT PK_categoria PRIMARY KEY (id_categoria)
); 

-----------------------------------------------------------------------------------------

CREATE TABLE Gasto(
  id_gasto INT IDENTITY (1, 1) NOT NULL,
  fecha_registro DATETIME NOT NULL,
  periodo_gasto DATE NOT NULL,
  descripcion_gasto VARCHAR(100) NOT NULL,
  monto_gasto DECIMAL(10, 2) NOT NULL,
  categoria_gasto INT NOT NULL,
  estado_gasto BIT NOT NULL,
  CONSTRAINT PK_gasto PRIMARY KEY (id_gasto),
  CONSTRAINT FK_gasto_categoria FOREIGN KEY (categoria_gasto) REFERENCES Categoria_gasto(id_categoria)
); 
 
 ALTER TABLE Gasto ADD CONSTRAINT CHK_monto_gasto CHECK (monto_gasto > 0)
-----------------------------------------------------------------------------------------

CREATE TABLE Categoria_gasto(
  id_categoria INT IDENTITY (1, 1) NOT NULL,
  descripcion_categoria VARCHAR(50) NOT NULL,
  estado_categoria BIT NOT NULL,
  CONSTRAINT PK_categoria_gasto PRIMARY KEY (id_categoria)
); 

-----------------------------------------------------------------------------------------
-- Sectora Caja --
-----------------------------------------------------------------------------------------

CREATE TABLE Caja(
   id_caja INT IDENTITY (1, 1) NOT NULL,
   id_usuario INT NOT NULL,
   fecha_apertura DATETIME NOT NULL,
   fecha_cierre DATETIME,
   saldo_inicial DECIMAL (10, 2) NOT NULL DEFAULT 0,
   saldo_cierre DECIMAL (10, 2),
   estado_caja BIT NOT NULL,
   CONSTRAINT PK_caja PRIMARY KEY (id_caja),
   CONSTRAINT FK_caja_usuario FOREIGN KEY (id_usuario) REFERENCES Usuario(id_usuario)
);

ALTER TABLE Caja ADD saldo_esperado DECIMAL(10, 2) NOT NULL DEFAULT 0; 
ALTER TABLE Caja ADD CONSTRAINT CHK_apertura_cierre CHECK (fecha_apertura <= fecha_cierre)
-----------------------------------------------------------------------------------------

CREATE TABLE Tipo_movimiento(
  id_tipo INT IDENTITY (1, 1) NOT NULL,
  descripcion_tipo VARCHAR (100) NOT NULL,
  estado_tipo BIT NOT NULL,
  CONSTRAINT PK_tipo PRIMARY KEY (id_tipo)
);

-----------------------------------------------------------------------------------------

CREATE TABLE Movimiento_caja(
  id_movimiento INT IDENTITY (1, 1) NOT NULL,
  id_caja INT NOT NULL,
  id_tipo INT NOT NULL,
  monto_movimiento DECIMAL (10, 2) NOT NULL,
  descripcion_movimiento VARCHAR (200) NOT NULL,
  fecha_movimiento DATETIME NOT NULL,
  estado_movimiento BIT NOT NULL,
  CONSTRAINT PK_movimiento PRIMARY KEY (id_movimiento),
  CONSTRAINT FK_movimiento_caja FOREIGN KEY (id_caja) REFERENCES Caja(id_caja),
  CONSTRAINT FK_movimiento_tipo FOREIGN KEY (id_tipo) REFERENCES Tipo_movimiento(id_tipo) 
);
 
 ALTER TABLE Movimiento_caja ADD CONSTRAINT CHK_monto_movimiento CHECK (monto_movimiento > 0);
-----------------------------------------------------------------------------------------
-- Sector Venta --
-----------------------------------------------------------------------------------------

CREATE TABLE Venta(
  id_venta INT IDENTITY (1, 1) NOT NULL,
  id_caja INT NOT NULL,
  id_cliente INT NOT NULL,
  fecha_venta DATETIME NOT NULL,
  monto_venta DECIMAL (10, 2) NOT NULL,
  estado_venta BIT NOT NULL,
  CONSTRAINT PK_venta PRIMARY KEY (id_venta),
  CONSTRAINT FK_venta_caja FOREIGN KEY (id_caja) REFERENCES Caja(id_caja),
  CONSTRAINT FK_venta_cliente FOREIGN KEY (id_cliente) REFERENCES Cliente(id_cliente) 
);
 
 ALTER TABLE Venta ADD CONSTRAINT CHK_monto_venta CHECK (monto_venta > 0);
-----------------------------------------------------------------------------------------

CREATE TABLE Detalle_venta(
  id_detalle INT IDENTITY (1, 1) NOT NULL,
  id_venta INT NOT NULL,
  id_producto INT NOT NULL,
  cantidad_producto INT NOT NULL,
  precio_costo DECIMAL(10,2) NOT NULL, 
  precio_unitario DECIMAL(10,2) NOT NULL,
  subtotal DECIMAL(10,2), 
  CONSTRAINT PK_detalleVenta PRIMARY KEY (id_detalle),
  CONSTRAINT FK_detalle_venta FOREIGN KEY (id_venta) REFERENCES Venta(id_venta),
  CONSTRAINT FK_detalleVenta_producto FOREIGN KEY (id_producto) REFERENCES Producto(id_producto)
); 

ALTER TABLE Detalle_venta ADD CONSTRAINT CHK_precio_unitario CHECK (precio_unitario > 0);
ALTER TABLE Detalle_venta ADD CONSTRAINT CHK_subtotal_detalle CHECK (subtotal > 0);
-----------------------------------------------------------------------------------------
-- Sector Pago / Cobro --
-----------------------------------------------------------------------------------------
CREATE TABLE Metodo_pago(
  id_metodo INT IDENTITY (1, 1) NOT NULL,
  descripcion_metodo VARCHAR (100) NOT NULL,
  estado_metodo BIT NOT NULL,
  CONSTRAINT PK_metodo PRIMARY KEY (id_metodo)
);

INSERT Metodo_pago(descripcion_metodo, estado_metodo) VALUES ('Efectivo', 1);
INSERT Metodo_pago(descripcion_metodo, estado_metodo) VALUES ('Debito', 1);
INSERT Metodo_pago(descripcion_metodo, estado_metodo) VALUES ('Credito', 1);
INSERT Metodo_pago(descripcion_metodo, estado_metodo) VALUES ('Transferencia', 1);
-----------------------------------------------------------------------------------------

CREATE TABLE Pago(
	id_pago INT IDENTITY (1, 1) NOT NULL,
	id_venta INT NOT NULL,
	id_metodo INT NOT NULL, 
	importe_pago DECIMAL (10,2) NOT NULL,
	fecha_pago DATETIME NOT NULL,
	estado_pago BIT NOT NULL,
	CONSTRAINT PK_pago PRIMARY KEY (id_pago),
    CONSTRAINT FK_pago_metodo FOREIGN KEY (id_metodo) REFERENCES Metodo_pago(id_metodo),
	CONSTRAINT FK_pago_venta FOREIGN KEY (id_venta) REFERENCES Venta(id_venta),
);

ALTER TABLE Pago ADD CONSTRAINT CHK_importe_pago CHECK (importe_pago > 0);
-----------------------------------------------------------------------------------------
 
 -- Funciones utilizadas
GO
CREATE OR ALTER FUNCTION  dbo.fn_CalcularEdad (@fecha_nacimiento DATE)
RETURNS INT
AS
BEGIN
	DECLARE @edad INT;

	SET @edad = DATEDIFF(year, @fecha_nacimiento, GETDATE()) 
	 
	IF (MONTH(GETDATE()) < MONTH(@fecha_nacimiento) OR ((MONTH(GETDATE()) = MONTH(@fecha_nacimiento)) AND (DAY(GETDATE()) < DAY(@fecha_nacimiento)))) 
	BEGIN
		SET @edad = @edad - 1;
	END

	RETURN @edad;
END
GO

-- Verificamos el correcto funcionamiento ejecutando el codigo.  
DECLARE @fecha_nacimiento DATE;
SET @fecha_nacimiento = '1999-11-25';
SELECT dbo.fn_CalcularEdad(@fecha_nacimiento) as Edad

USE [db_distribucion];
GO

SET NOCOUNT ON;
BEGIN TRAN;

BEGIN TRY
    -- 1. Tabla temporal en memoria con tus productos reales activos y con stock > 0
    DECLARE @Productos TABLE (
        idx INT IDENTITY(1,1),
        id_producto INT,
        precio_costo DECIMAL(18,2),
        precio_venta DECIMAL(18,2),
        es_por_peso BIT -- 1 = gramos (precios bajos por gramo), 0 = unidad
    );

    INSERT INTO @Productos (id_producto, precio_costo, precio_venta, es_por_peso)
    VALUES
        (1, 2000.00, 3000.00, 0), (2, 640.00, 1500.00, 0),   (3, 2.00, 4.50, 1),
        (4, 2500.00, 3500.00, 0), (5, 1.82, 4.00, 1),       (6, 2.50, 5.00, 1),
        (7, 2.00, 3.50, 1),       (8, 587.42, 3900.00, 0),  (9, 1.92, 3.60, 1),
        (10, 0.90, 2.00, 1),      (11, 416.66, 1000.00, 0), (12, 2000.00, 3500.00, 0),
        (13, 0.01, 1000.00, 0),   (14, 5.93, 9.00, 1),      (15, 1625.00, 2500.00, 0),
        (16, 5.00, 8.00, 1),      (17, 580.33, 1000.00, 0), (18, 1.64, 5.00, 1),
        (19, 1.77, 3.50, 1),      (20, 1.17, 2.40, 1),      (21, 1.63, 3.20, 1),
        (22, 106.77, 250.00, 0),  (23, 1.00, 2.00, 1),      (24, 3.44, 5.50, 1),
        (25, 3.00, 5.00, 1),      (26, 4700.61, 5900.00, 0),(27, 1.82, 6.50, 1),
        (28, 1.30, 4.50, 1),      (29, 96.25, 250.00, 0),   (30, 125.00, 333.33, 0),
        (31, 1425.00, 2500.00, 0),(32, 1.03, 2.00, 1),      (33, 357.14, 500.00, 0),
        (35, 300.00, 2000.00, 0), (36, 5.00, 8.00, 1),      (37, 1.71, 3.40, 1),
        (38, 1.08, 2.00, 1),      (39, 0.87, 3.00, 1),      (40, 1.50, 3.00, 1),
        (41, 975.00, 1500.00, 0), (42, 2500.00, 4000.00, 0),(43, 2500.00, 3500.00, 0),
        (44, 1.90, 4.20, 1),      (45, 2500.00, 4000.00, 0),(46, 5.50, 8.00, 1),
        (53, 150.00, 400.00, 0),  (54, 25000.00, 30000.00, 0),(56, 1250.00, 2500.00, 0),
        (57, 2200.00, 3500.00, 0),(62, 2200.00, 3500.00, 0),(63, 2200.00, 3500.00, 0);

    DECLARE @totalProds INT = (SELECT COUNT(*) FROM @Productos);

    -- 2. Variables de control de fechas y turnos
    DECLARE @fechaActual DATE = '2026-01-01';
    DECLARE @fechaFin DATE = '2026-12-20';

    WHILE @fechaActual <= @fechaFin
    BEGIN
        DECLARE @turno INT = 1; -- 1: Mañana (User 2), 2: Tarde (User 3), 3: Noche (User 4)

        WHILE @turno <= 3
        BEGIN
            DECLARE @idUsuario INT, @fechaApertura DATETIME, @fechaCierre DATETIME;
            DECLARE @saldoInicial DECIMAL(18,2) = 10000.00;
            DECLARE @idCaja INT;

            IF @turno = 1
            BEGIN
                SET @idUsuario = 2;
                SET @fechaApertura = DATEADD(HOUR, 6, CAST(@fechaActual AS DATETIME));
                SET @fechaCierre   = DATEADD(MINUTE, 59, DATEADD(HOUR, 11, CAST(@fechaActual AS DATETIME)));
            END
            ELSE IF @turno = 2
            BEGIN
                SET @idUsuario = 3;
                SET @fechaApertura = DATEADD(MINUTE, 1, DATEADD(HOUR, 12, CAST(@fechaActual AS DATETIME)));
                SET @fechaCierre   = DATEADD(MINUTE, 59, DATEADD(HOUR, 17, CAST(@fechaActual AS DATETIME)));
            END
            ELSE
            BEGIN
                SET @idUsuario = 4;
                SET @fechaApertura = DATEADD(HOUR, 18, CAST(@fechaActual AS DATETIME));
                SET @fechaCierre   = DATEADD(MINUTE, 59, DATEADD(HOUR, 23, CAST(@fechaActual AS DATETIME)));
            END

            -- Insertamos la Caja inicialmente con saldos base y luego actualizamos el cierre exacto
            INSERT INTO Caja (id_usuario, fecha_apertura, fecha_cierre, saldo_inicial, saldo_cierre, saldo_esperado, estado_caja)
            VALUES (@idUsuario, @fechaApertura, @fechaCierre, @saldoInicial, 0, 0, 0);
            SET @idCaja = SCOPE_IDENTITY();

            -- Movimientos manuales ocasionales para dar realismo (1 ingreso cada 4 turnos, 1 egreso cada 3 turnos)
            IF (ABS(CHECKSUM(NEWID())) % 4 = 0)
            BEGIN
                INSERT INTO Movimiento_caja (id_caja, id_tipo, monto_movimiento, descripcion_movimiento, fecha_movimiento, estado_movimiento)
                VALUES (@idCaja, 2, 5000.00, 'Ingreso de cambio chico', DATEADD(MINUTE, 15, @fechaApertura), 1);
            END

            IF (ABS(CHECKSUM(NEWID())) % 3 = 0)
            BEGIN
                INSERT INTO Movimiento_caja (id_caja, id_tipo, monto_movimiento, descripcion_movimiento, fecha_movimiento, estado_movimiento)
                VALUES (@idCaja, 1, 1500.00, 'Gasto bolsas y limpieza', DATEADD(MINUTE, 120, @fechaApertura), 1);
            END

            -- 3. Generamos exactamente 10 ventas para este turno
            DECLARE @v INT = 1;
            WHILE @v <= 10
            BEGIN
                -- Distribuimos las 10 ventas a lo largo de las ~5.5 horas del turno (cada 30 mins aprox)
                DECLARE @fechaVenta DATETIME = DATEADD(MINUTE, (@v * 30) + (ABS(CHECKSUM(NEWID())) % 10), @fechaApertura);
                
                -- ~5% de las ventas serán canceladas (estado_venta = 0) para dar realismo a reportes y auditoría
                DECLARE @estadoVenta BIT = CASE WHEN (ABS(CHECKSUM(NEWID())) % 20 = 0) THEN 0 ELSE 1 END;

                DECLARE @idVenta INT;
                INSERT INTO Venta (id_caja, id_cliente, fecha_venta, monto_venta, estado_venta)
                VALUES (@idCaja, 1, @fechaVenta, 0, @estadoVenta);
                SET @idVenta = SCOPE_IDENTITY();

                -- Cada venta tendrá entre 1 y 3 productos distintos
                DECLARE @cantItems INT = 1 + (ABS(CHECKSUM(NEWID())) % 3);
                DECLARE @i INT = 1;
                DECLARE @montoTotalVenta DECIMAL(18,2) = 0;

                WHILE @i <= @cantItems
                BEGIN
                    DECLARE @randIdx INT = 1 + (ABS(CHECKSUM(NEWID())) % @totalProds);
                    DECLARE @idProd INT, @pCosto DECIMAL(18,2), @pVenta DECIMAL(18,2), @esPeso BIT;

                    SELECT @idProd = id_producto, @pCosto = precio_costo, @pVenta = precio_venta, @esPeso = es_por_peso
                    FROM @Productos WHERE idx = @randIdx;

                    -- Si es por peso: 500g, 1000g, 1500g o 2000g. Si es por unidad: 1 o 2 unidades.
                    DECLARE @cantidad INT = CASE 
                        WHEN @esPeso = 1 THEN (1 + (ABS(CHECKSUM(NEWID())) % 4)) * 500
                        ELSE 1 + (ABS(CHECKSUM(NEWID())) % 2)
                    END;

                    DECLARE @subtotal DECIMAL(18,2) = ROUND(@cantidad * @pVenta, 2);
                    SET @montoTotalVenta = @montoTotalVenta + @subtotal;

                    INSERT INTO Detalle_venta (id_venta, id_producto, cantidad_producto, precio_costo, precio_unitario, subtotal)
                    VALUES (@idVenta, @idProd, @cantidad, @pCosto, @pVenta, @subtotal);

                    SET @i = @i + 1;
                END

                -- Actualizamos el monto total de la cabecera Venta
                UPDATE Venta SET monto_venta = @montoTotalVenta WHERE id_venta = @idVenta;

                -- 4. Generamos el Pago y (si es Efectivo y sobra cambio) el Movimiento de Vuelto
                DECLARE @idMetodo INT = 1 + (ABS(CHECKSUM(NEWID())) % 4); -- 1: Efectivo, 2: Transf, 3: Debito, 4: Credito

                IF @idMetodo = 1
                BEGIN
                    -- Redondeamos al billete de $1000 o $5000 superior para simular pago en efectivo real
                    DECLARE @importePagado DECIMAL(18,2) = CEILING(@montoTotalVenta / 1000.0) * 1000.0;
                    -- A veces paga con billete más grande (+1000 o +2000) para generar vuelto frecuente
                    IF (ABS(CHECKSUM(NEWID())) % 2 = 0)
                        SET @importePagado = @importePagado + 1000.00;

                    INSERT INTO Pago (id_venta, id_metodo, importe_pago, fecha_pago, estado_pago)
                    VALUES (@idVenta, 1, @importePagado, @fechaVenta, @estadoVenta);

                    DECLARE @vuelto DECIMAL(18,2) = @importePagado - @montoTotalVenta;
                    IF @vuelto > 0
                    BEGIN
                        INSERT INTO Movimiento_caja (id_caja, id_tipo, monto_movimiento, descripcion_movimiento, fecha_movimiento, estado_movimiento)
                        VALUES (@idCaja, 1, @vuelto, 'Vuelto correspondiente a la Venta #' + CAST(@idVenta AS VARCHAR), @fechaVenta, @estadoVenta);
                    END
                END
                ELSE
                BEGIN
                    -- Métodos electrónicos pagan el monto exacto
                    INSERT INTO Pago (id_venta, id_metodo, importe_pago, fecha_pago, estado_pago)
                    VALUES (@idVenta, @idMetodo, @montoTotalVenta, @fechaVenta, @estadoVenta);
                END

                SET @v = @v + 1;
            END

            -- 5. Calculamos y cerramos los saldos exactos de la Caja según tus reglas de arqueo
            DECLARE @pagosEfectivo DECIMAL(18,2) = ISNULL((
                SELECT SUM(p.importe_pago)
                FROM Pago p
                INNER JOIN Venta v ON p.id_venta = v.id_venta
                WHERE v.id_caja = @idCaja AND v.estado_venta = 1 AND p.estado_pago = 1 AND p.id_metodo = 1
            ), 0);

            DECLARE @ingresosCaja DECIMAL(18,2) = ISNULL((
                SELECT SUM(monto_movimiento)
                FROM Movimiento_caja
                WHERE id_caja = @idCaja AND estado_movimiento = 1 AND id_tipo = 2
            ), 0);

            DECLARE @egresosCaja DECIMAL(18,2) = ISNULL((
                SELECT SUM(monto_movimiento)
                FROM Movimiento_caja
                WHERE id_caja = @idCaja AND estado_movimiento = 1 AND id_tipo = 1
            ), 0);

            DECLARE @saldoEsperado DECIMAL(18,2) = @saldoInicial + @pagosEfectivo + @ingresosCaja - @egresosCaja;

            UPDATE Caja
            SET saldo_esperado = @saldoEsperado,
                saldo_cierre = @saldoEsperado
            WHERE id_caja = @idCaja;

            SET @turno = @turno + 1;
        END
		SET @fechaActual = DATEADD(DAY, 1, @fechaActual);
END
COMMIT TRAN;
PRINT 'Carga masiva completada con éxito (1.062 cajas y 10.620 ventas generadas).';
END TRY
BEGIN CATCH
ROLLBACK TRAN;
PRINT 'Error en la carga masiva: ' + ERROR_MESSAGE();
END CATCH;
GO
 