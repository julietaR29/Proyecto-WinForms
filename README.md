# 🖥️ Gestión de Artículos — C# .NET + SQL Server + WinForms

Aplicación de escritorio para ABM de artículos, marcas y categorías de un comercio, con filtros, validaciones y persistencia en SQL Server.

## 📸 Capturas

**Pantalla principal** con los artículos cargados:

![Pantalla principal](docs/01-grilla.png)

**Búsqueda** por nombre:

![Búsqueda con resultados](docs/02-busqueda.png)

**Alta de artículo:**

![Formulario de alta](docs/03-alta.png)

**Validación** al intentar modificar sin seleccionar una fila:

![Guardia de selección](docs/04-guardia.png)
## Funcionalidades
- ABM de artículos, marcas y categorías
- Filtros por marca / categoría / texto
- Validaciones y manejo de errores
- Acceso a datos con ADO.NET
- Arquitectura en capas: Presentación / Negocio / Dominio

## 🛠️ Tecnologías
C# · .NET Framework 4.8 · WinForms · SQL Server · ADO.NET · Visual Studio

## 📂 Estructura
- `Presentacion/` → formularios WinForms (capa de presentación)
- `Negocio/` → reglas de negocio y acceso a datos con ADO.NET
- `dominio/` → entidades (`Articulo`, `Marca`, `Categoria`)
- `database/CATALOGO_DB.sql` → script de la base de datos con datos de ejemplo
- `GestionArticulos.slnx` → solución

## ▶️ Cómo ejecutar

1. **Crear la base de datos**: ejecutar `database/CATALOGO_DB.sql` en SSMS, o por consola:
   ```
   sqlcmd -S localhost\SQLEXPRESS -i database\CATALOGO_DB.sql
   ```
2. **Revisar la connection string** en `Presentacion/App.config` si tu instancia de SQL Server no es `localhost\SQLEXPRESS`.
3. Abrir `GestionArticulos.slnx` en **Visual Studio** (no VS Code) y presionar **F5**.

> > La carpeta de imágenes se crea automáticamente en `%APPDATA%\GestionArticulos\imagenes` la primera vez que se carga un artículo con imagen local.

## 👩‍💻 Autora
Julieta Rodriguez — UTN FRGP
- GitHub: https://github.com/julietaR29
- LinkedIn: https://www.linkedin.com/in/julieta-rodriguez0811/
