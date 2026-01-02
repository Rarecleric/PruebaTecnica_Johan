# PruebaTecnica_Johan
Proyecto hecho en Blazor web app (.Net 10) con Entity Framework core - Code First

# Requisito
- .Net 10 SDK
- Sql server
- Visual studio 2022

# Ejecutar
desde la consola de manejo de paquetes:

Add-Migration InitialCreate
Update-Database

# Estructura del proyecto
Modelos -> Entidad producto
Datos -> AppDbContext

Componentes
  *Paginas -> Productos.razor
  *Layout -> Menu y layout

wwwroot -> Archivos estaitcos (CSS)

Program.cs -> configuracion principal
appsettings.json -> cadena de conexion

# Funcionalidades
* CRUD de productos
* Agregar productos
* Editar productos
* Eliminar productos
* Listado dinámico de prodcutos

# Arquitectura
* Blazor web
* Entity framework core
* code first
* inyeccion de dependencias
* Separacion basica por capas (UI, modelos, datos)

# Notas
La vase de datos se genera automaticamente mediante Entity framework core - code first

# Autor 
Johan Sebastian Gaviria Gomez
