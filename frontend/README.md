# Administración

Aplicación web de administración desarrollada como una SPA con Vue 3, Vue
Router, Pinia y Vite. Permite crear cuentas, iniciar y cerrar sesión, consultar
y actualizar el perfil propio y, para usuarios con rol `ADMIN`, administrar los
perfiles de otros usuarios.

## Funcionalidades

- **Autenticación:** registro e inicio de sesión con correo y contraseña. La
  sesión se recupera consultando al backend y se mantiene mediante cookies.
- **Panel:** página de bienvenida para usuarios autenticados, con acceso al
  perfil.
- **Mi perfil:** consulta de nombre, correo, teléfono, rol y estado; edición de
  datos y eliminación de la cuenta.
- **Administración:** tabla de usuarios con edición de datos, rol y estado, y
  eliminación de usuarios. Esta sección solo se muestra y permite acceder a
  cuentas con rol `ADMIN`.
- **Navegación protegida:** las rutas privadas requieren sesión; la ruta de
  administración además requiere permisos de administrador. Las páginas de
  acceso y registro son para visitantes.

Los roles que maneja la interfaz son `JOYENT`, `CRITIC` y `ADMIN`; los estados
son `ACTIVE`, `INACTIVE` y `BLOCKED`.

## Requisitos

- Node.js y npm.
- Un backend compatible con las rutas descritas en
  [Integración con el backend](#integración-con-el-backend).

## Instalación y desarrollo

1. Instala las dependencias:

   ```bash
   npm install
   ```

2. Configura la URL base del backend en `.env.local`:

   ```env
   VITE_API_URL=http://localhost:3000/api
   ```

   Puedes usar `.env.example` como referencia. Sustituye la URL por la de tu
   backend; la aplicación lee esta variable al crear el cliente HTTP.

3. Inicia el servidor de desarrollo:

   ```bash
   npm run dev
   ```

Vite muestra en la terminal la dirección local donde puedes abrir la app.

## Comandos

| Comando | Descripción |
| --- | --- |
| `npm run dev` | Inicia el servidor de desarrollo de Vite. |
| `npm run build` | Compila la app para producción en `dist/`. |
| `npm run preview` | Sirve localmente la compilación de `dist/` para revisarla. |

## Rutas de la aplicación

| Ruta | Acceso | Contenido |
| --- | --- | --- |
| `/login` | Visitantes | Formulario de inicio de sesión. |
| `/register` | Visitantes | Formulario de registro. |
| `/` | Usuarios autenticados | Panel de bienvenida. |
| `/profile` | Usuarios autenticados | Perfil y acciones sobre la cuenta propia. |
| `/admin` | Solo administradores | Gestión de usuarios. |

Al intentar abrir una ruta protegida sin sesión, la app redirige al inicio de
sesión y conserva la ruta de destino para volver a ella después de autenticarse.

## Integración con el backend

El cliente HTTP está configurado con `VITE_API_URL`, envía JSON y habilita
`withCredentials` para incluir cookies. El servidor debe permitir solicitudes
con credenciales desde el origen de la aplicación (CORS) y configurar
correctamente las cookies de sesión.

La app espera que el backend exponga estas operaciones:

| Método | Ruta | Uso |
| --- | --- | --- |
| `POST` | `/auth/register` | Crear una cuenta. El formulario envía `email`, `password`, `displayName` y `tel`. |
| `POST` | `/auth/login` | Iniciar sesión. Envía `email` y `password`. |
| `GET` | `/users/me` | Consultar la sesión y los datos del usuario autenticado. |
| `POST` | `/auth/logout` | Cerrar la sesión. |
| `GET` | `/users` | Obtener usuarios (operación disponible en el servicio de perfiles). |
| `PUT` | `/users/me/credentials` | Actualizar los datos del perfil propio. |
| `DELETE` | `/users/me` | Eliminar la cuenta propia. |
| `GET` | `/admin/users` | Listar usuarios para el panel de administración. |
| `POST` | `/admin/users` | Crear un usuario desde administración. |
| `PUT` | `/admin/users/:id` | Actualizar los datos de un usuario. |
| `PATCH` | `/admin/users/:id/rol` | Cambiar el rol de un usuario. |
| `PATCH` | `/admin/users/:id/status` | Cambiar el estado de un usuario. |
| `DELETE` | `/admin/users/:id` | Eliminar un usuario. |
| `GET` | `/admin/counts/users` | Consultar conteos de usuarios (operación disponible en el servicio de administración). |

Los servicios de administración también envían los campos de perfil `name`,
`email`, `tel` y `avatarUrl`; para cambios administrativos, la interfaz envía
por separado `role` y `status`. El endpoint `/users/me` debe devolver los datos
del usuario e incluir su `role` para que la app determine los permisos.

## Estructura del proyecto

```text
.
├── .env.example
├── .gitignore
├── index.html
├── package.json
├── package-lock.json
├── vite.config.js
├── public/
│   ├── favicon.svg
│   └── icons.svg
└── src/
    ├── App.vue
    ├── main.js
    ├── style.css
    ├── assets/
    │   └── styles/
    │       ├── global.css
    │       ├── main.css
    │       ├── reset.css
    │       └── variables.css
    ├── components/
    │   ├── AppHeader.vue
    │   └── BaseModal.vue
    ├── composables/
    │   └── useModal.js
    ├── features/
    │   ├── admin/
    │   │   ├── components/UpdateForm.vue
    │   │   └── views/AdminView.vue
    │   ├── auth/
    │   │   ├── components/
    │   │   │   ├── LoginForm.vue
    │   │   │   └── RegisterForm.vue
    │   │   └── views/
    │   │       ├── LoginView.vue
    │   │       └── RegisterView.vue
    │   ├── dashboard/views/DashboardView.vue
    │   └── profiles/
    │       ├── components/
    │       │   ├── ChangeForm.vue
    │       │   └── ProfileCard.vue
    │       └── views/ProfileView.vue
    ├── layouts/
    │   ├── AuthLayout.vue
    │   └── DashboardLayout.vue
    ├── router/index.js
    ├── services/
    │   ├── admin.service.js
    │   ├── api.js
    │   ├── auth.service.js
    │   └── profile.service.js
    └── stores/
        ├── admin.store.js
        ├── auth.store.js
        └── profile.store.js
```

### Archivos de configuración y entrada

- **`.env.example`:** plantilla para definir `VITE_API_URL`.
- **`.gitignore`:** excluye dependencias, compilaciones, archivos locales y
  archivos del editor.
- **`package.json` / `package-lock.json`:** dependencias, comandos npm y
  versiones instaladas de forma reproducible.
- **`vite.config.js`:** activa el complemento de Vue en Vite.
- **`index.html`:** documento raíz, metadatos, favicon, título inicial y punto
  de montaje de la aplicación. También carga Font Awesome desde CDN.
- **`src/main.js`:** crea la aplicación Vue, instala Pinia y Vue Router, carga
  los estilos globales y monta el componente raíz.
- **`src/App.vue`:** estructura raíz; presenta la cabecera y la vista de la
  ruta actual.
- **`src/style.css`:** hoja de estilos del scaffold inicial de Vite; no se
  importa actualmente desde el punto de entrada.

### Código dentro de `src/`

- **`assets/styles/`:** estilos compartidos. `reset.css` normaliza estilos,
  `variables.css` define colores y tokens visuales, `global.css` establece
  reglas generales de la interfaz y `main.css` define la base del contenedor
  principal.
- **`components/`:** componentes reutilizables. `AppHeader.vue` muestra la
  cabecera para visitantes; `BaseModal.vue` implementa un diálogo accesible
  reutilizado por los formularios de edición y confirmación.
- **`composables/useModal.js`:** estado y acciones básicos para abrir y cerrar
  un modal.
- **`features/`:** funcionalidades agrupadas por dominio:
  - **`auth/`:** vistas y formularios de registro e inicio de sesión.
  - **`dashboard/`:** vista principal posterior al inicio de sesión.
  - **`profiles/`:** vista, tarjeta y formulario para consultar, editar o
    eliminar el perfil propio.
  - **`admin/`:** vista de gestión de usuarios y formulario para editar sus
    datos, rol y estado.
- **`layouts/`:** marcos de página. `AuthLayout.vue` centra las páginas de
  acceso y registro; `DashboardLayout.vue` proporciona navegación lateral,
  datos del usuario, cierre de sesión y el área de las vistas autenticadas.
- **`router/index.js`:** declara las rutas y aplica las comprobaciones de
  sesión, rol administrador y acceso de visitantes.
- **`services/`:** comunicación HTTP con el backend. `api.js` configura Axios;
  `auth.service.js`, `profile.service.js` y `admin.service.js` agrupan las
  operaciones de autenticación, perfil y administración.
- **`stores/`:** estado de Pinia. `auth.store.js` mantiene usuario y sesión;
  `profile.store.js` gestiona cambios y eliminación del perfil propio;
  `admin.store.js` carga y actualiza la lista de usuarios de administración.

## Recursos públicos

- **`public/favicon.svg`:** icono de la aplicación.
- **`public/icons.svg`:** símbolos SVG compartidos disponibles como recurso
  público.
