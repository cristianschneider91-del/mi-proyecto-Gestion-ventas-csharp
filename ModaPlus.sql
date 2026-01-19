CREATE TABLE Producto (
  IdProducto INT IDENTITY(1,1) PRIMARY KEY,
  Codigo NVARCHAR(50) NULL,
  Nombre NVARCHAR(100) NOT NULL,
  PrecioVenta DECIMAL(18,2) NOT NULL,
  CostoUnitario DECIMAL(18,2) NOT NULL,
  Stock INT NOT NULL DEFAULT 0
);

CREATE TABLE Venta (
  IdVenta INT IDENTITY(1,1) PRIMARY KEY,
  FechaVenta DATE NOT NULL,
  IdProducto INT NOT NULL,
  Cantidad INT NOT NULL,
  PrecioUnitario DECIMAL(18,2) NOT NULL,
  ImporteTotal AS (Cantidad * PrecioUnitario) PERSISTED,
  CONSTRAINT FK_Venta_Producto FOREIGN KEY (IdProducto) REFERENCES Producto(IdProducto)
);

CREATE TABLE CostoDirecto (
  IdCosto INT IDENTITY(1,1) PRIMARY KEY,
  IdVenta INT NOT NULL,
  CostoUnitario DECIMAL(18,2) NOT NULL,
  Cantidad INT NOT NULL,
  ImporteCosto AS (Cantidad * CostoUnitario) PERSISTED,
  CONSTRAINT FK_Costo_Venta FOREIGN KEY (IdVenta) REFERENCES Venta(IdVenta)
);

CREATE TABLE GastoOperativo (
  IdGasto INT IDENTITY(1,1) PRIMARY KEY,
  Fecha DATE NOT NULL,
  TipoGasto NVARCHAR(50) NOT NULL,
  Descripcion NVARCHAR(200) NULL,
  Importe DECIMAL(18,2) NOT NULL
);

CREATE TABLE EstadoResultados (
  IdEstado INT IDENTITY(1,1) PRIMARY KEY,
  FechaElaboracion DATE NOT NULL,
  VentasNetas DECIMAL(18,2),
  CostosDirectos DECIMAL(18,2),
  GastosOperativos DECIMAL(18,2),
  UtilidadBruta DECIMAL(18,2),
  UtilidadNeta DECIMAL(18,2)
);

SELECT * FROM Producto;
INSERT INTO Producto (Codigo, Nombre, PrecioVenta, CostoUnitario, Stock)
VALUES ('P001', 'Camisa', 12000, 8000, 10);

