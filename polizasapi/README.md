# polizasapi
test de polizas api

## PASOS PARA INSTALACION DE BASE DE DATOS
1. Abrir el proyecto de visual studio
2. Abrir la consola de administrador de paquetes
3. Ejecutar el comando "Add-Migration Tablas" para crear el archivo que generara toda la estructura de las tablas que se requieren para el sistema.
4. Ejecutar el commando "Update-Database" para ejecutar y crear todo en la base de datos

## CONSIDERACIONES IMPORTANTES ANTES DE LA INSTALACION DE LA BASE DE DATOS
1. Se tiene que tener configurado correctamente la conexion a la base datos, esto se puede ajustar en el archivo "appSettings.Development.json", SE DEBERA DE CAMBIAR SOLAMENTE LOS VALORES DE LA PROPIEDAD LLAMADA: DEFAULTCONNECTION".

## PASOS PARA EL USO O PRUEBA DE LOS ENDPOINT CON SWAGGER
1. Abrir el proyecto en visual studio
2. Ejecutar el proyecto
3. Una vez abierto en la ventana del navegador que abra, ahi solo agregar a la ruta que ya muestra lo siguiente: "swagger/index.html" y dar enter, y se abrira el portal de pruebas con swagger.
4. Se pueden probar todos los enpoints

## CODIGOS DE RESPUESTA PARA CADA ENPOINT
1.- ENDPOINTS DE CLIENTES
- GET api/clientes: 200 OK
- GET api/clientesdto: 200 OK, 401 Unauthorized
- GET api/clientes/{id}?incluirPolizas=true|false: 200 OK, 404 Not Found, 401 Unauthorized
- POST api/clientes: 201 Created, 400 Bad Request, 401 Unauthorized
- PUT api/clientes/{id}: 200 OK, 400 Bad Request, 404 Not Found, 401 Unauthorized
- DELETE api/clientes/{id}: 200 OK, 404 Not Found, 401 Unauthorized

2.- ENDPOINTS DE POLIZAS
- GET api/polizas: 200 OK
- GET api/polizas/{id}: 200 OK, 404 Not Found, 401 Unauthorized
- POST api/polizas: 201 Created, 400 Bad Request, 401 Unauthorized
- PUT api/polizas/{id}: 204 No Content, 400 Bad Request, 404 Not Found, 401 Unauthorized
- DELETE api/polizas/{id}: 204 No Content, 404 Not Found, 401 Unauthorized

