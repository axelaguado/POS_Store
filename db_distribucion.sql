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

-- VErificamos el correcto funcionamiento ejecutando el codigo.  
DECLARE @fecha_nacimiento DATE;
SET @fecha_nacimiento = '1999-11-25';
SELECT dbo.fn_CalcularEdad(@fecha_nacimiento) as Edad
 