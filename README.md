# WinFormsEF6Demo

## Descripción
Aplicación de escritorio en **C# WinForms** con **Entity Framework 6** para gestionar inventarios de **Bodegas** y **Productos**. Permite realizar operaciones **CRUD** (Crear, Leer, Actualizar y Eliminar).

## Funcionalidad

- **Bodega:** Agregar, editar, eliminar y visualizar registros. Campos: Descripción, Ubicación, Responsable.
- **Producto:** Agregar, editar, eliminar y visualizar registros. Campos: Descripción, Estado (A/I), PVP ($), IVA (%).

## Base de Datos
- Conexión en `App.config`. Cambiar `Initial Catalog=iti` si la base de datos se llama diferente.
- **Tablas:**  

```sql
CREATE TABLE dbo.BODEGA(
    BOD_CODIGO INT IDENTITY(1,1) PRIMARY KEY,
    BOD_DESCRIPCION VARCHAR(150),
    BOD_UBICACION VARCHAR(100),
    BOD_RESPONSABLE VARCHAR(100)
);

CREATE TABLE dbo.PRODUCTO(
    PRO_CODIGO INT IDENTITY(1,1) PRIMARY KEY,
    PRO_DESCRIPCION VARCHAR(150),
    PRO_ESTADO CHAR(1),
    PRO_PVP NUMERIC(18,6),
    PRO_IVA INT
);
