# Parcial #3 — Aplicaciones de Consola en C# (.NET 10)

> **📅 Fecha:** 30/11/2026

## 📋 Contenido del Repositorio

Este repositorio reúne la implementación práctica del **Parcial #3**, conformado por tres aplicaciones de consola desarrolladas en **C# (.NET 10)** dentro de una solución unificada (`Parcial3.sln`). Los proyectos abordan tres ejes fundamentales: **programación orientada a objetos con polimorfismo** (`01_PolimorfismoFiguras`), **serialización de objetos a JSON** con `Newtonsoft.Json` (`02_SerializacionJson`) y **autenticación segura de usuarios con BCrypt** conectada a **MySQL** (`03_AutenticacionBCrypt`).

Cada ejercicio está organizado de forma modular separando modelos de dominio (`Models/`), acceso a datos (`Data/`) y utilidades de entrada en consola (`Services/`). El sistema de autenticación utiliza consultas SQL parametrizadas mediante `MySql.Data.MySqlClient` para prevenir inyección SQL, almacena únicamente hashes con factor de trabajo `12` generados por `BCrypt.Net-Next` y audita cada intento de acceso en la base de datos `LoginBCrypt`.

### 🛠️ Tecnologías Utilizadas

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![.NET](https://img.shields.io/badge/.NET%2010-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![Newtonsoft.Json](https://img.shields.io/badge/Newtonsoft.Json-13.0.3-000000?style=for-the-badge&logo=json&logoColor=white)
![BCrypt](https://img.shields.io/badge/BCrypt.Net--Next-4.0.3-2E7D32?style=for-the-badge&logo=letsencrypt&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL%208.0-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio%202026-5C2D91?style=for-the-badge&logo=visual-studio&logoColor=white)
![Git](https://img.shields.io/badge/Git-F05032?style=for-the-badge&logo=git&logoColor=white)

- **Lenguaje / Framework:** C# / .NET 10 (`net10.0`)
- **Bibliotecas NuGet:** `Newtonsoft.Json` (`13.0.3`), `BCrypt.Net-Next` (`4.0.3`), `MySql.Data` (`26.10.0`)
- **Base de datos:** MySQL Server 8.0 (esquema `LoginBCrypt` con tablas `Usuarios` e `IntentosLogin`)
- **Herramientas:** Microsoft Visual Studio 2026, .NET CLI, MySQL Workbench 8.0, Git & GitHub

### 🧩 Componentes y Bibliotecas Utilizadas

- **Jerarquía de Clases (`Figura`, `Rectangulo`, `Cuadrado`, `Triangulo`):** Clase base abstracta con métodos polimórficos `CalcularArea()` y `CalcularPerimetro()`, validación de medidas positivas y cálculo triangular mediante la fórmula de Herón.
- **Modelo y Serializador JSON (`Estudiante`, `JsonConvert.SerializeObject`):** Registro inmutable (`record`) serializado a formato JSON compacto mediante `Newtonsoft.Json`.
- **Repositorio SQL (`AutenticacionRepositorio`):** Capa de acceso a datos con `MySqlConnection` y `MySqlCommand` parametrizados para consultar usuarios, registrar altas y auditar intentos de inicio de sesión.
- **Criptografía (`BCrypt.Net.BCrypt`):** Generación de hashes con sal aleatoria (`HashPassword` con factor de trabajo `12`) y verificación segura (`Verify`) sin almacenar contraseñas en texto plano.
- **Entrada Segura en Consola (`ConsolaEntrada`):** Captura de campos obligatorios y lectura de contraseñas enmascaradas con `*` y soporte para retroceso (`Console.ReadKey(true)`).

---

## 📸 Capturas de Pantalla y Problemas Resueltos

### Arquitectura y Problemas Resueltos

- **Problema / Requisito #1 (Polimorfismo con Arreglo de Tipo Base):** Se diseñó la clase abstracta `Figura` y sus subclases `Rectangulo`, `Cuadrado` y `Triangulo`, almacenando instancias heterogéneas en un arreglo `Figura[]` y recorriéndolas polimórficamente para reportar área y perímetro con formato tabular uniforme.
- **Problema / Requisito #2 (Serialización a JSON):** Se encapsularon los datos del estudiante en el registro `Estudiante` (`Nombre`, `Edad`, `Carrera`) y se transformó la instancia a una cadena JSON válida con `JsonConvert.SerializeObject`.
- **Problema / Requisito #3 (Autenticación Segura con BCrypt y Auditoría en MySQL):** Se implementó el flujo completo de registro (con longitud mínima de 6 caracteres y validación de usuario único), inicio de sesión verificado contra el hash almacenado, enmascaramiento de contraseña en consola y registro automático de intentos exitosos y fallidos en `IntentosLogin`.

---

### 1. Jerarquía de Figuras y Polimorfismo (`01_PolimorfismoFiguras`)

*Salida tabular generada al recorrer el arreglo `Figura[]` calculando áreas y perímetros:*

![Ejercicio 1 - Figuras](./imgs/ejercicio_1.png)

### 2. Serialización a JSON con Newtonsoft.Json (`02_SerializacionJson`)

*Serialización del objeto con los datos del estudiante a una cadena JSON:*

![Ejercicio 2 - JSON](./imgs/ejercicio_2.png)

### 3. Sistema de Autenticación con BCrypt y Auditoría en MySQL (`03_AutenticacionBCrypt`)

*Registro de usuario con hash BCrypt, inicio de sesión exitoso, acceso denegado e historial de auditoría en consola y MySQL Workbench:*

![Ejercicio 3 - Flujo Exitoso](./imgs/ejercicio_3_flujo_exitoso.png)
![Ejercicio 3 - Acceso Denegado](./imgs/ejercicio_3_acceso_denegado.png)
![Ejercicio 3 - Historial de Intentos](./imgs/ejercicio_3_intentos.png)
![Ejercicio 3 - Intentos por Usuario](./imgs/ejercicio_3_intentos_por_usuario.png)

---

## 📂 Estructura de Carpetas o Directorios

```text
Parcial3/
├── 01_PolimorfismoFiguras/
│   ├── Models/
│   │   ├── Cuadrado.cs                 # Subclase Cuadrado
│   │   ├── Figura.cs                   # Clase abstracta base Figura
│   │   ├── Rectangulo.cs               # Subclase Rectangulo
│   │   └── Triangulo.cs                # Subclase Triangulo (fórmula de Herón)
│   ├── PolimorfismoFiguras.csproj      # Archivo de proyecto .NET 10
│   └── Program.cs                      # Arreglo polimórfico Figura[] e impresión tabular
├── 02_SerializacionJson/
│   ├── Models/
│   │   └── Estudiante.cs               # Registro Estudiante serializable
│   ├── Program.cs                      # Serialización con Newtonsoft.Json
│   └── SerializacionJson.csproj        # Archivo de proyecto .NET 10
├── 03_AutenticacionBCrypt/
│   ├── Data/
│   │   └── AutenticacionRepositorio.cs # Acceso a MySQL con consultas parametrizadas
│   ├── Database/
│   │   ├── LoginBCrypt.sql             # Script DDL de la BD LoginBCrypt y sus tablas
│   │   └── LoginBCrypt_Backup.sql      # Respaldo con estructura y datos de ejemplo
│   ├── Models/
│   │   ├── CredencialesUsuario.cs      # Proyección de hash y nombre completo
│   │   └── IntentoAcceso.cs            # Modelo de auditoría de intentos de acceso
│   ├── Services/
│   │   └── ConsolaEntrada.cs           # Lectura validada y contraseña enmascarada con '*'
│   ├── AutenticacionBCrypt.csproj      # Archivo de proyecto .NET 10 (BCrypt + MySql.Data)
│   └── Program.cs                      # Menú interactivo de registro, login e historial
├── imgs/                               # Capturas de ejecución y evidencia en MySQL
│   ├── ejercicio_1.png
│   ├── ejercicio_2.png
│   ├── ejercicio_3_acceso_denegado.png
│   ├── ejercicio_3_flujo_exitoso.png
│   ├── ejercicio_3_intentos.png
│   └── ejercicio_3_intentos_por_usuario.png
├── .gitignore                          # Exclusión de bin/, obj/, .vs/ y *.user
├── Parcial3.sln                        # Solución de Visual Studio con los tres proyectos
└── README.md                           # Documentación del repositorio
```

## 🚀 Instrucciones de Ejecución / Uso

Pasos para configurar y ejecutar los proyectos en un entorno local:

1. **Clonar el repositorio:**

   ```bash
   git clone https://github.com/jacu2006/Parcial3.git
   cd Parcial3
   ```

2. **Configurar la base de datos en MySQL (para el Ejercicio 3):**
   - Verificar que **MySQL Server 8.0** esté en ejecución.
   - En **MySQL Workbench**, ejecutar `03_AutenticacionBCrypt/Database/LoginBCrypt.sql` para crear la base de datos `LoginBCrypt` vacía, o importar `03_AutenticacionBCrypt/Database/LoginBCrypt_Backup.sql` mediante **Server → Data Import** para incluir los usuarios e intentos de prueba.

3. **Verificar la cadena de conexión en `03_AutenticacionBCrypt/Program.cs`:**
   - Confirmar que la constante `CadenaConexion` coincida con sus credenciales locales de MySQL:

   ```csharp
   const string CadenaConexion =
       "Server=localhost;Port=3306;Database=LoginBCrypt;Uid=root;Pwd=demo";
   ```

4. **Compilar y ejecutar los proyectos:**
   - Abrir `Parcial3.sln` en **Visual Studio 2026** o usar la CLI de .NET desde la raíz del repositorio:

   ```bash
   dotnet build Parcial3.sln
   dotnet run --project 01_PolimorfismoFiguras
   dotnet run --project 02_SerializacionJson
   dotnet run --project 03_AutenticacionBCrypt
   ```

## 👤 Autor y Contexto

- **Nombre:** Javier Acuña
- **Grupo:** 1IL133
- **Asignatura:** Herramientas de la Programación Aplicada III (.Net)
- **Instructora:** Ing. Irina Fong
- **Institución:** Universidad Tecnológica de Panamá (UTP) — Facultad de Ingeniería de Sistemas Computacionales (FISC)
- **Fecha de Realización:** 23/11/2026

## 📚 Referencias

- [Documentación oficial de C# — Microsoft Learn](https://learn.microsoft.com/es-es/dotnet/csharp/)
- [Clases y miembros abstractos en C# — Microsoft Learn](https://learn.microsoft.com/es-es/dotnet/csharp/language-reference/keywords/abstract)
- [Documentación oficial de Newtonsoft.Json](https://www.newtonsoft.com/json/help/html/Introduction.htm)
- [BCrypt.Net-Next — Repositorio oficial](https://github.com/BcryptNet/bcrypt.net)
- [Documentación oficial de MySQL Connector/NET (`MySql.Data`)](https://dev.mysql.com/doc/connector-net/en/)
