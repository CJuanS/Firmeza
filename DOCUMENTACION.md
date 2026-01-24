
# Proyecto Firmeza

## 1. Descripción general

El proyecto **Firmeza** es un sistema empresarial desarrollado con **ASP.NET Core (.NET 8)** cuyo objetivo es gestionar productos y clientes de manera segura y estructurada, aplicando principios de **Clean Architecture**.

La solución está compuesta por tres aplicaciones principales:

* **Firmeza.API**: API REST responsable de exponer la lógica del sistema, manejar la autenticación, la autorización y el acceso a datos.
* **Firmeza.Admin**: Aplicación web administrativa basada en Razor Pages para la gestión interna de productos y clientes.
* **Firmeza.Client**: Aplicación web cliente que consume la API y permite a los usuarios autenticarse, registrarse y visualizar la información según su rol.

El sistema implementa **autenticación y autorización mediante Identity y JWT**, diferenciando claramente entre usuarios con rol **Admin** y usuarios con rol **User**.
El enfoque principal del proyecto es garantizar **separación de responsabilidades**, **seguridad**, **mantenibilidad** y **escalabilidad**.

---

## 2. Arquitectura aplicada

El proyecto implementa **Clean Architecture**, separando la solución en capas claramente definidas, evitando dependencias directas entre capas internas y externas.

### Principios aplicados

* **Separación de responsabilidades**
* **Inversión de dependencias**
* **Independencia del framework**
* **Facilidad de mantenimiento y pruebas**

### Capas de la arquitectura

#### 2.1 Domain

Contiene las **entidades del dominio** y las reglas básicas del negocio.
No depende de ningún framework ni tecnología externa.

Ejemplos:

* Product
* Client

Esta capa representa el **núcleo del sistema**.

---

#### 2.2 Application

Contiene la **lógica de aplicación** y los **casos de uso**.

Incluye:

* DTOs
* Interfaces de repositorios
* Servicios de aplicación
* Mapeos con AutoMapper

Esta capa **orquesta el dominio**, pero no conoce detalles de infraestructura como bases de datos o frameworks web.

---

#### 2.3 Infrastructure

Implementa los detalles técnicos del sistema.

Incluye:

* Entity Framework Core
* Identity
* ApplicationDbContext
* Repositorios concretos
* Configuración de base de datos
* Seed de usuarios y roles

Esta capa depende de Application y Domain, pero **nunca al revés**.

---

#### 2.4 API

Expone la funcionalidad del sistema mediante **endpoints REST**.

Responsabilidades:

* Autenticación y autorización con JWT
* Validación de roles
* Exposición de operaciones CRUD
* Comunicación entre cliente y backend

La API actúa como **punto central de acceso** al sistema.

---

#### 2.5 Admin y Client

Son capas de **presentación**, responsables únicamente de la interfaz de usuario.

* **Admin**: Panel interno para gestión completa del sistema.
* **Client**: Interfaz para usuarios finales.

Ambas consumen la API y **no acceden directamente a la base de datos**.

---

### Beneficios de la arquitectura

* Facilita la evolución del sistema
* Permite cambios tecnológicos sin afectar el dominio
* Mejora la legibilidad y el orden del código
* Refuerza buenas prácticas profesionales

## 3. Tecnologías utilizadas

El proyecto Firmeza fue desarrollado utilizando tecnologías modernas del ecosistema **.NET**, seleccionadas para garantizar estabilidad, seguridad y mantenibilidad.

### Backend

* **.NET 8 / ASP.NET Core**
  Framework principal para la construcción de la API y aplicaciones web.
* **C# 8**
  Lenguaje utilizado para la implementación de la lógica del sistema.
* **ASP.NET Core Web API**
  Para la exposición de servicios REST.
* **Entity Framework Core**
  ORM utilizado para el acceso a datos y manejo de la persistencia.
* **ASP.NET Core Identity**
  Gestión de usuarios, contraseñas y roles.
* **JWT (JSON Web Tokens)**
  Autenticación y autorización basada en tokens.
* **AutoMapper**
  Mapeo entre entidades del dominio y DTOs.
* **PostgreSQL**
  Sistema de base de datos relacional utilizado por el proyecto.
* **Swagger (Swashbuckle)**
  Documentación y prueba de endpoints de la API.

---

### Frontend / Presentación

* **Razor Pages**
  Para las aplicaciones web Admin y Client.
* **Bootstrap 5 (CDN)**
  Estilos visuales básicos para mejorar la experiencia de usuario sin sobrecargar el proyecto.
* **HTML5 / CSS3**
  Estructura y presentación de las vistas.

---

### Herramientas de desarrollo

* **JetBrains Rider**
  IDE utilizado para el desarrollo del proyecto.
* **.NET CLI**
  Para ejecución, migraciones y administración del proyecto.
* **Git**
  Control de versiones.

---

## 4. Estructura de la solución

La solución está organizada en múltiples proyectos, cada uno con una responsabilidad específica, siguiendo los principios de **Clean Architecture**.

```
Firmeza
│
├── Firmeza.Domain
│   └── Entidades del dominio
│
├── Firmeza.Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Servicios
│   └── Mapeos
│
├── Firmeza.Infrastructure
│   ├── DbContext
│   ├── Repositorios
│   ├── Identity
│   └── Seed de datos
│
├── Firmeza.API
│   ├── Controllers
│   ├── Autenticación (JWT)
│   └── Endpoints REST
│
├── Firmeza.Admin
│   └── Panel administrativo (Razor Pages)
│
├── Firmeza.Client
│   └── Aplicación cliente (Razor Pages)
│
└── DOCUMENTACION.md
```

---

### Descripción de proyectos clave

* **Firmeza.Domain**
  Contiene únicamente las entidades del negocio. No depende de ningún otro proyecto.

* **Firmeza.Application**
  Define los casos de uso, servicios y contratos. Es el intermediario entre el dominio y la infraestructura.

* **Firmeza.Infrastructure**
  Implementa el acceso a datos, Identity y configuraciones técnicas.

* **Firmeza.API**
  Expone la funcionalidad del sistema de forma segura mediante endpoints REST.

* **Firmeza.Admin**
  Permite la gestión completa de productos y clientes desde un panel interno.

* **Firmeza.Client**
  Permite a los usuarios registrarse, autenticarse y consumir información desde la API.


## 5. Seguridad y autenticación

El sistema Firmeza implementa un esquema de **seguridad basado en Identity y JWT**, garantizando el acceso controlado a los recursos del sistema según el rol del usuario.

### 5.1 Gestión de usuarios y roles

La gestión de usuarios se realiza mediante **ASP.NET Core Identity**, utilizando las tablas estándar del framework para almacenar:

* Usuarios
* Roles
* Relación usuario–rol
* Contraseñas en formato cifrado (hash)

El sistema define dos roles principales:

* **Admin**: usuario con acceso completo a operaciones de creación, edición y eliminación.
* **User**: usuario con acceso restringido únicamente a la visualización de información.

Los roles se crean automáticamente mediante un **Seed de datos** al iniciar la aplicación, asegurando que el sistema siempre disponga de los roles necesarios.

---

### 5.2 Autenticación con JWT

La autenticación se basa en **JSON Web Tokens (JWT)**:

1. El usuario envía sus credenciales al endpoint de login.
2. La API valida las credenciales mediante Identity.
3. Si son válidas, la API genera un token JWT firmado.
4. El token contiene:

  * Identificador del usuario
  * Email
  * Rol(es)
5. El token se devuelve al cliente.

Este token se envía en cada solicitud posterior mediante el encabezado:

```
Authorization: Bearer {token}
```

---

### 5.3 Autorización por rol

La API utiliza atributos de autorización para restringir el acceso a ciertos endpoints:

* Endpoints de lectura: accesibles para usuarios autenticados.
* Endpoints de escritura (crear, editar, eliminar): restringidos al rol **Admin**.

Esto garantiza que:

* Un usuario normal no pueda modificar información.
* Las reglas de seguridad se apliquen desde el backend.

---

### 5.4 Registro de usuarios

El sistema permite el **registro de nuevos usuarios** desde la aplicación Client.

* Los usuarios registrados obtienen automáticamente el rol **User**.
* No se permite la asignación de roles administrativos desde el frontend.
* La creación de usuarios administradores se controla desde el código (Seed).

Este enfoque evita vulnerabilidades y respeta buenas prácticas de seguridad.

---

## 6. Flujo del sistema

El sistema Firmeza funciona bajo un flujo claro de interacción entre sus componentes.

### 6.1 Flujo general

1. El usuario accede a la aplicación Client.
2. Puede registrarse o iniciar sesión.
3. Al iniciar sesión, recibe un token JWT.
4. El token se almacena en sesión y se envía a la API en cada solicitud.
5. La API valida el token y el rol del usuario.
6. Según el rol:

  * **User**: puede visualizar información.
  * **Admin**: puede gestionar productos y clientes.
7. La API accede a la base de datos mediante Entity Framework Core.
8. Los resultados se devuelven al Client o Admin.

---

### 6.2 Flujo del Admin

1. El administrador accede al panel Admin.
2. Visualiza un dashboard con información general.
3. Gestiona productos y clientes mediante operaciones CRUD.
4. Las validaciones se aplican antes de persistir los cambios.
5. Las acciones exitosas muestran mensajes de confirmación.

---

### 6.3 Flujo del Client

1. El usuario se autentica o se registra.
2. Accede a la visualización de productos.
3. El sistema valida su sesión en cada acción.
4. El usuario puede cerrar sesión en cualquier momento.


## 7. Base de datos

El sistema utiliza una **base de datos relacional PostgreSQL** para la persistencia de la información, gestionada a través de **Entity Framework Core**.

### 7.1 Modelo de datos

La base de datos se compone de dos grupos principales de tablas:

#### 7.1.1 Tablas del dominio

Corresponden a las entidades propias del sistema:

* **Products**

  * Id
  * Name
  * Price
  * Stock

* **Clients**

  * Id
  * FullName
  * Email

Estas tablas representan la información central del negocio y se gestionan mediante repositorios y servicios de aplicación.

---

#### 7.1.2 Tablas de Identity

ASP.NET Core Identity crea y gestiona automáticamente las tablas necesarias para la autenticación y autorización, entre ellas:

* **AspNetUsers**
* **AspNetRoles**
* **AspNetUserRoles**
* **AspNetUserClaims**
* **AspNetRoleClaims**
* **AspNetUserLogins**
* **AspNetUserTokens**

Estas tablas permiten:

* Persistir usuarios registrados
* Asociar usuarios a roles
* Gestionar credenciales de forma segura

---

### 7.2 Migraciones

La creación y actualización del esquema de la base de datos se realiza mediante **migraciones de Entity Framework Core**.

El proceso seguido fue:

1. Definición del `DbContext`.
2. Creación de migraciones mediante la CLI de .NET.
3. Ejecución de las migraciones para generar la base de datos.

Este enfoque permite versionar el esquema y aplicar cambios de forma controlada.

---

### 7.3 Persistencia y seguridad

* Las contraseñas nunca se almacenan en texto plano.
* Identity utiliza algoritmos de hash seguros.
* El acceso a la base de datos se realiza exclusivamente desde la capa Infrastructure.
* Ninguna capa de presentación accede directamente a la base de datos.

---

## 8. Interfaz de usuario

El proyecto cuenta con dos interfaces de usuario claramente diferenciadas, diseñadas para distintos tipos de usuarios.

---

### 8.1 Panel administrativo (Admin)

El panel **Firmeza.Admin** está destinado a la gestión interna del sistema.

Características:

* Dashboard con métricas generales.
* Gestión completa de productos y clientes (CRUD).
* Interfaz sobria y clara.
* Validaciones visuales y mensajes de confirmación.
* Acceso restringido a usuarios autorizados.

El diseño prioriza la claridad y la eficiencia sobre aspectos estéticos avanzados.

---

### 8.2 Aplicación cliente (Client)

La aplicación **Firmeza.Client** está orientada a los usuarios finales.

Características:

* Registro de usuarios.
* Inicio y cierre de sesión.
* Visualización de productos.
* Interfaz moderna y amigable.
* Manejo de errores y validaciones visibles.

La comunicación con el backend se realiza exclusivamente a través de la API, utilizando JWT para mantener la seguridad.



