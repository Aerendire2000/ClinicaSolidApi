# ClinicaSolidApi

Tarea Modulo 3 - Sesion 4: Web API de la clinica con Entity Framework Core, DTOs, JWT y BCrypt aplicando los principios SOLID.

## Como ejecutar

1. Revisar la cadena de conexion en `appsettings.json` (uso LocalDB).
2. Ejecutar el proyecto. La base de datos `ClinicaSolidDB` se crea sola con la migracion y los datos de ejemplo.
3. En Swagger registrar un usuario en `/api/auth/registro`, hacer login y pegar el token en **Authorize**.

Roles: 1 = Administrador (puede eliminar), 2 = Recepcionista.

## SOLID

- **S**: `TokenServicio` solo genera el JWT y `CitaServicio` tiene las reglas de las citas; los controladores solo atienden la peticion.
- **O**: los descuentos se agregan creando una clase nueva y registrandola en `Program.cs`, sin modificar `CitaServicio`.
- **L**: todos los descuentos implementan `IDescuento` y se pueden intercambiar.
- **I**: las citas tienen una interfaz de lectura (`ICitaLecturaRepositorio`) y otra de escritura (`ICitaEscrituraRepositorio`).
- **D**: los controladores y servicios reciben interfaces y en `Program.cs` se registran con `AddScoped`.
