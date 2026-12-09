# PROYECTO DE DESARROLLO DE SOFTWARE

## Sistema Inteligente de Gestión de Distribuidoras

**Nombre:** OrderFlow 
**Tipo de proyecto:** Aplicación web empresarial SaaS
**Modalidad:** Proyecto personal
**Desarrollador:** Jesús Adrián González Madrigal
**Versión del enunciado:** 1.0

---

# 1. Descripción del proyecto

Se requiere desarrollar una aplicación web que permita automatizar los procesos comerciales y administrativos de empresas distribuidoras de productos, inicialmente enfocada en frutas, verduras y alimentos.

El sistema deberá permitir que los clientes realicen sus pedidos mediante un portal web, mientras que los administradores podrán gestionar productos, clientes, proveedores, precios, unidades de medida, inventario, compras, facturación y entregas.

La aplicación deberá consolidar los pedidos recibidos, calcular las cantidades necesarias de cada producto y generar automáticamente órdenes de compra en formato PDF para cada proveedor.

Además, deberá incorporar una integración con QuickBooks para facilitar los procesos contables y un agente de inteligencia artificial capaz de consultar información, analizar datos y asistir al administrador en la toma de decisiones.

El sistema se diseñará para que pueda ser comercializado mediante suscripciones mensuales a diferentes empresas.

# 2. Problemática

Actualmente, muchas empresas distribuidoras reciben pedidos mediante WhatsApp, llamadas telefónicas, documentos y hojas de cálculo.

Esto genera problemas como:

- Digitación manual de pedidos.
- Errores en cantidades y productos.
- Pérdida de información.
- Duplicación de pedidos.
- Cálculo manual de compras.
- Elaboración manual de documentos para proveedores.
- Registro repetitivo de información contable.
- Dificultad para conocer las ganancias reales.
- Falta de información centralizada.

La aplicación buscará reducir estos problemas mediante la automatización y organización de los procesos empresariales.

# 3. Objetivos

## 3.1 Objetivo general

Desarrollar una aplicación web inteligente que permita gestionar y automatizar los procesos de pedidos, compras, inventario y facturación de empresas distribuidoras.

## 3.2 Objetivos específicos

1. Implementar un portal web para la recepción de pedidos.
2. Centralizar la administración de clientes, productos y proveedores.
3. Automatizar la consolidación de pedidos.
4. Generar órdenes de compra por proveedor.
5. Integrar el sistema con QuickBooks.
6. Incorporar un agente de inteligencia artificial.
7. Implementar mecanismos de seguridad y control de acceso.
8. Desarrollar un modelo de comercialización mediante suscripciones.
9. Garantizar el funcionamiento mediante pruebas automatizadas.
10. Publicar la aplicación en un entorno de producción.

# 4. Actores del sistema

## 4.1 Superadministrador

Propietario de la plataforma SaaS.

Funciones:

- Administrar empresas registradas.
- Administrar planes de suscripción.
- Consultar el estado de las suscripciones.
- Activar o suspender empresas.
- Supervisar el funcionamiento técnico.
- Gestionar configuraciones generales de la plataforma.

No deberá tener acceso indiscriminado a la información comercial de las empresas. Cualquier acceso excepcional de soporte deberá estar autorizado y auditado.

## 4.2 Administrador de empresa

Responsable principal de una distribuidora.

Funciones:

- Administrar empleados.
- Administrar clientes y proveedores.
- Gestionar productos y precios.
- Administrar pedidos.
- Consultar reportes.
- Configurar integraciones.
- Utilizar el agente de inteligencia artificial.
- Autorizar órdenes de compra y facturación.

## 4.3 Encargado de pedidos y compras

Empleado responsable de la operación diaria.

Funciones:

- Consultar pedidos.
- Registrar pedidos manuales.
- Revisar cantidades.
- Generar órdenes de compra.
- Enviar documentos a proveedores.
- Registrar productos recibidos.
- Preparar pedidos para despacho.

## 4.4 Cliente

Persona o empresa que compra productos.

Funciones:

- Iniciar sesión.
- Consultar el catálogo.
- Visualizar sus precios.
- Realizar pedidos.
- Consultar el historial.
- Descargar facturas disponibles.
- Consultar estados de entrega.

## 4.5 Proveedor

Persona o empresa encargada de suministrar productos.

Inicialmente recibirá las órdenes de compra mediante correo electrónico o WhatsApp. No será obligatorio desarrollar un portal de proveedores en la primera versión.

# 5. Requisitos funcionales

## Módulo 1. Autenticación y autorización

**RF-01:** El sistema deberá permitir el inicio de sesión mediante correo electrónico y contraseña.

**RF-02:** El sistema deberá almacenar las contraseñas mediante mecanismos seguros de hashing.

**RF-03:** El sistema deberá implementar autenticación mediante JWT y mecanismos seguros de renovación o finalización de sesión.

**RF-04:** El sistema deberá restringir las funcionalidades según los roles y permisos del usuario.

**RF-05:** El administrador podrá crear, editar, activar y desactivar usuarios de su empresa.

**RF-06:** El sistema deberá permitir la recuperación de contraseñas.

**RF-07:** Los usuarios solamente podrán consultar información correspondiente a la empresa y al cliente que tengan autorizados.

## Módulo 2. Gestión de empresas

**RF-08:** El sistema deberá permitir registrar empresas distribuidoras.

**RF-09:** Cada empresa podrá configurar su nombre comercial, identificación, logotipo, dirección y datos de contacto.

**RF-10:** Cada empresa podrá configurar sus horarios de recepción y cierre de pedidos.

**RF-11:** El sistema deberá mantener separados los datos de cada empresa.

**RF-12:** Las integraciones externas deberán configurarse independientemente para cada empresa.

## Módulo 3. Gestión de clientes

**RF-13:** El administrador podrá registrar, consultar, editar y desactivar clientes.

**RF-14:** El sistema deberá almacenar:

- Nombre o razón social.
- Identificación.
- Correo electrónico.
- Teléfono.
- Direcciones de entrega.
- Condición de pago.
- Estado del cliente.

**RF-15:** El administrador podrá asignar precios personalizados por cliente.

**RF-16:** El sistema deberá permitir consultar el historial de pedidos y facturas de cada cliente.

**RF-17:** El sistema deberá impedir que un cliente desactivado realice nuevos pedidos.

## Módulo 4. Gestión de productos

**RF-18:** El administrador podrá registrar, consultar, editar y desactivar productos.

**RF-19:** Cada producto deberá contener:

- Código.
- Nombre.
- Descripción.
- Categoría.
- Imagen.
- Estado.
- Presentaciones disponibles.
- Precio de venta.
- Información tributaria aplicable.

**RF-20:** El sistema deberá permitir administrar categorías de productos.

**RF-21:** El sistema deberá permitir administrar unidades de medida.

Ejemplos:

- Kilogramos.
- Gramos.
- Unidades.
- Cajas.
- Bandejas.
- Rollos.
- Sacos.
- Litros.

**RF-22:** Un producto podrá comercializarse mediante diferentes presentaciones.

**RF-23:** El sistema deberá permitir cantidades decimales cuando la unidad de medida lo permita.

**RF-24:** Los productos desactivados no deberán estar disponibles para nuevos pedidos.

**RF-25:** El sistema deberá permitir búsquedas y filtros de productos.

## Módulo 5. Gestión de precios

**RF-26:** El administrador podrá establecer precios generales de venta.

**RF-27:** El administrador podrá asignar precios especiales a determinados clientes.

**RF-28:** El sistema deberá permitir registrar costos de compra según el proveedor y la presentación.

**RF-29:** El sistema deberá mantener un historial de cambios de precios.

**RF-30:** Los cambios de precio no deberán modificar los importes de pedidos históricos.

**RF-31:** El sistema deberá advertir cuando un precio de venta sea inferior al costo de compra conocido.

## Módulo 6. Gestión de proveedores

**RF-32:** El administrador podrá registrar, consultar, editar y desactivar proveedores.

**RF-33:** Cada proveedor deberá contener:

- Nombre o razón social.
- Identificación.
- Teléfono.
- Correo electrónico.
- Dirección.
- Medio de comunicación preferido.
- Estado.

**RF-34:** Un proveedor podrá suministrar múltiples productos.

**RF-35:** Un producto podrá tener múltiples proveedores.

**RF-36:** El administrador podrá asignar proveedores principales y alternativos.

**RF-37:** El sistema deberá permitir consultar los costos de los productos ofrecidos por cada proveedor.

**RF-38:** El sistema deberá permitir consultar el historial de órdenes de compra.

## Módulo 7. Portal de clientes

**RF-39:** El cliente deberá visualizar un catálogo de productos disponibles.

**RF-40:** El catálogo deberá mostrar los precios correspondientes al cliente autenticado.

**RF-41:** El cliente podrá agregar productos a un carrito de compras.

**RF-42:** El cliente podrá modificar las cantidades y eliminar productos del carrito.

**RF-43:** El sistema deberá calcular automáticamente los importes del pedido.

**RF-44:** El cliente podrá seleccionar una fecha y dirección de entrega permitidas.

**RF-45:** El cliente podrá agregar observaciones al pedido.

**RF-46:** El sistema deberá validar el pedido antes de confirmarlo.

**RF-47:** El cliente recibirá una confirmación del pedido registrado.

**RF-48:** El cliente podrá consultar el estado de sus pedidos.

**RF-49:** El cliente podrá repetir un pedido anterior utilizando los precios y productos actualmente disponibles.

**RF-50:** El cliente podrá descargar las facturas emitidas correspondientes a sus compras.

## Módulo 8. Gestión de pedidos

**RF-51:** El encargado podrá consultar todos los pedidos de su empresa.

**RF-52:** El encargado podrá registrar pedidos manualmente en nombre de un cliente.

**RF-53:** El sistema deberá permitir filtrar pedidos por cliente, fecha y estado.

**RF-54:** El encargado podrá modificar o cancelar pedidos cuando las reglas del negocio lo permitan.

**RF-55:** El sistema deberá registrar un historial de cambios de estado.

**RF-56:** Cada pedido deberá tener un identificador único dentro de su empresa.

**RF-57:** El sistema deberá evitar registros duplicados provocados por reintentos o solicitudes repetidas.

**RF-58:** El sistema deberá conservar las cantidades solicitadas y las cantidades realmente preparadas.

**RF-59:** El sistema deberá permitir cerrar la recepción de pedidos para una fecha de entrega.

### Estados propuestos del pedido

- Pendiente.
- Confirmado.
- En preparación.
- Listo para despacho.
- En reparto.
- Entregado.
- Cancelado.

Los estados de facturación, pago y sincronización deberán administrarse independientemente del estado del pedido.

## Módulo 9. Gestión de inventario

**RF-60:** El sistema deberá registrar las existencias de productos.

**RF-61:** El encargado podrá registrar entradas y salidas de inventario.

**RF-62:** El encargado podrá registrar pérdidas, desperdicios y ajustes.

**RF-63:** El sistema deberá mantener un historial de movimientos.

**RF-64:** El sistema deberá permitir consultar las existencias disponibles y las cantidades reservadas.

**RF-65:** El sistema deberá identificar los productos que requieren reposición.

**RF-66:** Los movimientos deberán registrar fecha, cantidad, motivo y usuario responsable.

## Módulo 10. Órdenes de compra

**RF-67:** El sistema deberá consolidar los pedidos confirmados correspondientes a una fecha de entrega.

**RF-68:** El sistema deberá agrupar las cantidades necesarias de cada producto.

**RF-69:** El sistema deberá considerar el inventario disponible y las cantidades reservadas.

**RF-70:** El sistema deberá asignar las compras a los proveedores configurados.

**RF-71:** El encargado podrá revisar y modificar las asignaciones antes de aprobarlas.

**RF-72:** El sistema deberá advertir cuando un producto no tenga proveedor asignado.

**RF-73:** El sistema deberá generar una orden de compra por proveedor.

**RF-74:** El encargado podrá descargar cada orden en formato PDF.

**RF-75:** El sistema deberá permitir descargar todas las órdenes correspondientes a una fecha.

**RF-76:** El encargado podrá aprobar y enviar varias órdenes mediante una sola acción.

**RF-77:** El sistema deberá permitir enviar órdenes mediante correo electrónico.

**RF-78:** El sistema deberá permitir el envío mediante una integración oficial de WhatsApp cuando esté disponible y configurada.

**RF-79:** El sistema deberá registrar el resultado de cada envío.

**RF-80:** El encargado podrá reintentar los envíos fallidos individualmente.

**RF-81:** El sistema deberá evitar la duplicación de órdenes y controlar las modificaciones posteriores al envío.

**RF-82:** El encargado podrá registrar las cantidades realmente recibidas de cada proveedor.

### Contenido del PDF

- Logotipo de la distribuidora.
- Número de orden.
- Fecha de generación.
- Fecha de entrega solicitada.
- Información del proveedor.
- Código y nombre de los productos.
- Cantidad.
- Unidad de medida.
- Observaciones.

Los costos de compra podrán incluirse según la configuración de la empresa.

## Módulo 11. Preparación y despacho

**RF-83:** El sistema deberá generar listas de preparación por cliente.

**RF-84:** El encargado podrá registrar las cantidades preparadas.

**RF-85:** El sistema deberá identificar productos faltantes.

**RF-86:** El encargado podrá marcar un pedido como listo para despacho.

**RF-87:** El encargado podrá actualizar el estado de entrega.

**RF-88:** El sistema deberá conservar un historial del despacho.

## Módulo 12. Integración con QuickBooks

**RF-89:** El administrador podrá conectar su cuenta de QuickBooks mediante el mecanismo de autorización correspondiente.

**RF-90:** El sistema deberá relacionar los clientes locales con los clientes de QuickBooks.

**RF-91:** El sistema deberá relacionar los productos locales con los productos de QuickBooks.

**RF-92:** El sistema deberá permitir generar las transacciones de facturación correspondientes.

**RF-93:** El sistema deberá conservar el identificador de la transacción externa.

**RF-94:** El sistema deberá registrar los errores de sincronización.

**RF-95:** El sistema deberá permitir reintentar sincronizaciones fallidas.

**RF-96:** El sistema deberá impedir la creación de facturas duplicadas.

**RF-97:** El administrador podrá consultar el estado de la integración.

**RF-98:** El sistema deberá proteger las credenciales y los tokens de acceso.

La primera integración se diseñará para QuickBooks Online, sujeta a verificar la edición utilizada por la empresa piloto y los permisos disponibles.

La facturación electrónica de Costa Rica deberá validarse mediante una integración fiscal compatible. Una transacción registrada en QuickBooks no se considerará automáticamente un comprobante electrónico fiscal válido.

## Módulo 13. Dashboard y reportes

**RF-99:** El administrador deberá visualizar un resumen general de la operación.

**RF-100:** El dashboard deberá mostrar indicadores como:

- Ventas.
- Cantidad de pedidos.
- Clientes activos.
- Productos vendidos.
- Compras pendientes.
- Facturas pendientes.
- Errores de sincronización.
- Margen bruto estimado.

**RF-101:** El sistema deberá permitir filtrar indicadores por fechas.

**RF-102:** El sistema deberá mostrar gráficos de ventas.

**RF-103:** El sistema deberá identificar los productos más vendidos.

**RF-104:** El sistema deberá permitir comparar ventas y costos.

**RF-105:** El sistema deberá permitir exportar reportes relevantes a Excel o PDF.

Los reportes deberán distinguir entre ventas facturadas, dinero recibido y ganancias estimadas.

## Módulo 14. Agente de inteligencia artificial

**RF-106:** El sistema deberá incorporar un agente de IA accesible desde el panel administrativo.

**RF-107:** El agente deberá interpretar preguntas escritas en lenguaje natural.

**RF-108:** El agente deberá consultar información real de la empresa mediante herramientas autorizadas.

**RF-109:** El agente deberá permitir consultar:

- Ventas.
- Pedidos pendientes.
- Existencias.
- Productos más vendidos.
- Costos de proveedores.
- Compras necesarias.
- Facturas pendientes.

**RF-110:** El agente podrá analizar diferencias de costos y recomendar alternativas de compra.

**RF-111:** El agente podrá identificar posibles anomalías o problemas utilizando los datos y las reglas disponibles.

**RF-112:** El agente deberá permitir interpretar pedidos escritos en lenguaje natural.

**RF-113:** Los productos interpretados deberán compararse con el catálogo real.

**RF-114:** El agente deberá solicitar aclaraciones cuando no pueda identificar correctamente un producto o cantidad.

**RF-115:** El agente podrá preparar borradores de pedidos y órdenes de compra.

**RF-116:** Las acciones críticas deberán requerir confirmación humana.

**RF-117:** El agente deberá respetar los permisos del usuario autenticado.

**RF-118:** El sistema deberá registrar las acciones realizadas mediante el agente.

**RF-119:** El sistema deberá controlar el consumo y los costos de inteligencia artificial.

El agente no tendrá acceso directo e ilimitado a la base de datos. Deberá utilizar funciones controladas del backend y no podrá inventar datos, precios ni cantidades para ejecutar operaciones.

## Módulo 15. Suscripciones y comercialización

**RF-120:** El sistema deberá permitir administrar planes de suscripción.

**RF-121:** Cada empresa deberá tener una suscripción asociada.

**RF-122:** El sistema deberá controlar las fechas de vencimiento.

**RF-123:** El sistema deberá permitir pagos mediante una pasarela compatible con Costa Rica.

**RF-124:** El sistema deberá procesar las notificaciones de pago mediante webhooks verificados.

**RF-125:** El sistema deberá mantener un historial de pagos de suscripciones.

**RF-126:** El sistema deberá controlar los límites establecidos por cada plan.

**RF-127:** El sistema deberá restringir el acceso según el estado de la suscripción, sin eliminar los datos de la empresa.

**RF-128:** El superadministrador podrá administrar las suscripciones.

Los pagos de suscripciones a la plataforma serán independientes de los pagos que realicen los clientes de las distribuidoras.

## Módulo 16. Auditoría y notificaciones

**RF-129:** El sistema deberá registrar las operaciones administrativas importantes.

**RF-130:** Los registros de auditoría deberán contener usuario, empresa, fecha, acción y referencia al registro afectado.

**RF-131:** El sistema deberá generar notificaciones sobre pedidos, compras y errores importantes.

**RF-132:** El sistema deberá permitir consultar las notificaciones pendientes.

**RF-133:** Los registros de auditoría deberán estar protegidos contra modificaciones no autorizadas.

# 6. Requisitos no funcionales

**RNF-01. Seguridad:** Todas las conexiones de producción deberán utilizar HTTPS.

**RNF-02. Contraseñas:** No deberán almacenarse contraseñas en texto plano.

**RNF-03. Credenciales:** Las claves de APIs y tokens no deberán almacenarse en el código fuente ni publicarse en GitHub.

**RNF-04. Usabilidad:** La interfaz deberá ser sencilla, consistente y fácil de utilizar.

**RNF-05. Diseño responsive:** La aplicación deberá funcionar desde computadoras, tabletas y celulares.

**RNF-06. Accesibilidad:** Los formularios deberán incorporar etiquetas, navegación mediante teclado y mensajes de error comprensibles.

**RNF-07. Rendimiento:** Se establecerá como objetivo inicial que las consultas habituales respondan en menos de dos segundos bajo una carga previamente definida.

**RNF-08. Escalabilidad:** La aplicación deberá permitir incorporar nuevas empresas y funcionalidades.

**RNF-09. Mantenibilidad:** El código deberá organizarse mediante responsabilidades claramente separadas.

**RNF-10. Integridad:** Las operaciones críticas deberán utilizar mecanismos que garanticen la consistencia de los datos.

**RNF-11. Disponibilidad:** El sistema deberá contar con monitoreo y procedimientos de recuperación.

**RNF-12. Respaldos:** Se deberán realizar copias de seguridad y comprobar su restauración.

**RNF-13. Pruebas:** Las funcionalidades críticas deberán contar con pruebas automatizadas.

**RNF-14. Documentación:** La API deberá contar con documentación actualizada.

**RNF-15. Privacidad:** El sistema deberá proteger los datos personales y comerciales de las empresas.

**RNF-16. Precisión:** Los cálculos monetarios y las cantidades deberán utilizar tipos de datos decimales adecuados.

**RNF-17. Resiliencia:** Los fallos de servicios externos no deberán provocar la pérdida de pedidos registrados.

**RNF-18. Localización:** El sistema deberá manejar inicialmente colones costarricenses, idioma español y horarios de Costa Rica.

# 7. Reglas de negocio

1. Un cliente desactivado no podrá registrar pedidos.
2. Un producto desactivado no podrá agregarse a nuevos pedidos.
3. Las cantidades deberán ser mayores que cero.
4. Las unidades discretas no deberán admitir cantidades fraccionarias, salvo configuración justificada.
5. Las conversiones entre presentaciones deberán estar definidas explícitamente.
6. El precio personalizado tendrá prioridad sobre el precio general cuando sea aplicable.
7. El backend será responsable de calcular y validar los importes.
8. Un cambio de precio no afectará los pedidos históricos.
9. Los pedidos cancelados no deberán incluirse en las órdenes de compra.
10. Los pedidos deberán respetar los horarios de cierre configurados.
11. Los pedidos solamente podrán modificarse según su estado.
12. Las compras deberán considerar únicamente el inventario realmente disponible.
13. No se deberán sumar cantidades con unidades incompatibles.
14. Los productos sin proveedor deberán resolverse antes de aprobar las órdenes correspondientes.
15. Una orden enviada no podrá modificarse silenciosamente. Deberá existir un proceso de corrección o revisión.
16. Una factura no deberá generarse dos veces por el mismo concepto debido a errores o reintentos.
17. Las cantidades definitivas deberán verificarse antes de emitir la factura cuando corresponda.
18. La inteligencia artificial no podrá aprobar acciones críticas sin autorización.
19. Ninguna empresa podrá consultar o modificar información de otra empresa sin autorización.
20. Los registros relacionados con transacciones históricas deberán conservarse. Se utilizará desactivación cuando corresponda en lugar de eliminarlos.
21. Los fallos de QuickBooks no deberán eliminar ni revertir automáticamente los pedidos locales.
22. Los fallos de envío deberán permitir reintentos controlados.
23. Los movimientos de inventario deberán mantener trazabilidad.
24. Las acciones administrativas críticas deberán registrarse en auditoría.

# 8. Flujo principal del negocio

## Etapa 1. Recepción de pedidos

El cliente selecciona los productos, especifica cantidades, selecciona la fecha de entrega y confirma su pedido.

## Etapa 2. Cierre diario

El encargado cierra la recepción de pedidos correspondientes a una fecha de entrega.

## Etapa 3. Consolidación

El sistema suma las cantidades de los pedidos confirmados, verifica las unidades y calcula las necesidades de compra considerando el inventario disponible.

## Etapa 4. Generación de compras

El sistema distribuye los productos entre los proveedores correspondientes y genera las órdenes de compra.

## Etapa 5. Envío

El encargado revisa las órdenes y autoriza su envío.

## Etapa 6. Recepción

Se registran los productos realmente entregados por los proveedores.

## Etapa 7. Preparación

Se preparan los pedidos de los clientes y se verifican las cantidades definitivas.

## Etapa 8. Facturación

Se realiza la facturación en el momento correspondiente según las condiciones comerciales y fiscales aplicables.

## Etapa 9. Despacho

Se entregan los pedidos y se actualizan sus estados.

## Etapa 10. Análisis

El administrador consulta reportes y utiliza el agente de inteligencia artificial para analizar la operación.

# 9. Tecnologías propuestas

| Área                      | Tecnología                                      |
| ------------------------- | ----------------------------------------------- |
| Lenguaje principal        | C#                                              |
| Backend                   | ASP.NET Core Web API                            |
| Frontend                  | React con Vite                                  |
| Estilos                   | Tailwind CSS                                    |
| Base de datos             | SQL Server                                      |
| ORM                       | Entity Framework Core                           |
| Autenticación             | JWT                                             |
| Integraciones externas    | OAuth 2.0 cuando corresponda                    |
| Inteligencia artificial   | OpenAI API                                      |
| Contabilidad              | QuickBooks API                                  |
| Documentación API         | OpenAPI y Scalar                                |
| Pruebas backend           | xUnit                                           |
| Pruebas frontend          | Playwright                                      |
| Calidad de código         | SonarQube                                       |
| Control de versiones      | Git y GitHub                                    |
| Contenedores              | Docker                                          |
| Integración continua      | GitHub Actions                                  |
| Infraestructura propuesta | Azure                                           |
| Pagos                     | Pasarela compatible con Costa Rica              |
| Generación de PDF         | Biblioteca .NET con licencia comercial adecuada |

Las versiones, servicios y bibliotecas definitivas deberán seleccionarse y justificarse durante el desarrollo.

# 10. Arquitectura propuesta

Se utilizará inicialmente una arquitectura de monolito modular por capas.

## Domain

Contendrá las entidades, reglas fundamentales del negocio y conceptos propios del dominio.

## Application

Contendrá los casos de uso, DTO, interfaces, validaciones y lógica de aplicación.

## Infrastructure

Contendrá la persistencia de datos, Entity Framework Core y las implementaciones de servicios externos.

## API

Contendrá los controladores o endpoints, autenticación, configuración y manejo de solicitudes HTTP.

## Frontend

Contendrá las páginas, componentes, rutas, formularios, servicios y estados de la interfaz.

## Tests

Contendrá las pruebas unitarias, de integración y de extremo a extremo según corresponda.

No se utilizarán microservicios inicialmente, debido a que aumentarían la complejidad sin una necesidad demostrada.

# 11. Entidades preliminares de la base de datos

## Seguridad y empresas

- Empresa.
- Usuario.
- Rol.
- Permiso.
- Suscripcion.
- Plan.
- PagoSuscripcion.

## Catálogo

- Producto.
- Categoria.
- UnidadMedida.
- ProductoPresentacion.
- PrecioCliente.
- HistorialPrecio.

## Clientes y proveedores

- Cliente.
- DireccionCliente.
- Proveedor.
- ProveedorProducto.

## Pedidos

- Pedido.
- DetallePedido.
- HistorialEstadoPedido.

## Compras e inventario

- OrdenCompra.
- DetalleOrdenCompra.
- RecepcionCompra.
- DetalleRecepcionCompra.
- Inventario.
- MovimientoInventario.

## Facturación e integraciones

- Factura.
- DetalleFactura.
- IntegracionExterna.
- RegistroSincronizacion.
- RegistroEnvio.

## Administración e inteligencia artificial

- Notificacion.
- Auditoria.
- ConversacionIA.
- RegistroAccionIA.

Esta lista es preliminar. Las tablas, relaciones, restricciones e índices definitivos deberán justificarse mediante el diseño de la base de datos.

# 12. Diseño de pantallas

## Portal público

- Página principal.
- Información del producto.
- Planes y precios.
- Inicio de sesión.
- Registro o solicitud de empresa.
- Recuperación de contraseña.

## Portal de clientes

- Inicio.
- Catálogo.
- Carrito.
- Confirmación de pedido.
- Mis pedidos.
- Detalle del pedido.
- Mis facturas.
- Perfil y direcciones.

## Panel administrativo

- Dashboard.
- Usuarios.
- Clientes.
- Productos.
- Categorías.
- Unidades de medida.
- Presentaciones.
- Precios.
- Proveedores.
- Pedidos.
- Inventario.
- Órdenes de compra.
- Recepción de productos.
- Preparación de pedidos.
- Despachos.
- Facturas.
- Reportes.
- Agente de IA.
- Notificaciones.
- Auditoría.
- Configuración.

## Panel del superadministrador

- Dashboard general.
- Empresas.
- Planes.
- Suscripciones.
- Pagos.
- Estado operativo de la plataforma.

# 13. Plan de entregas

## Avance 1. Análisis y diseño

Entregables:

- Enunciado definitivo.
- Requisitos funcionales y no funcionales.
- Historias de usuario.
- Casos de uso principales.
- Diagramas del flujo de negocio.
- Prototipos de pantallas.
- Product Backlog.
- Verificación de viabilidad de QuickBooks y facturación electrónica.

Criterio de aceptación: comprender el funcionamiento completo del negocio y definir el alcance antes de desarrollar la solución definitiva.

## Avance 2. Arquitectura y base de datos

Entregables:

- Repositorio GitHub.
- Diagrama entidad-relación.
- Diccionario de datos.
- Arquitectura del backend.
- Configuración de Entity Framework Core.
- Migraciones.
- Datos de prueba.

Criterio de aceptación: la aplicación deberá conectarse correctamente a la base de datos y mantener su integridad.

## Avance 3. Seguridad y mantenimiento administrativo

Entregables:

- Autenticación.
- Autorización.
- Gestión de empresas.
- Gestión de usuarios.
- Gestión de clientes.
- Gestión de productos.
- Gestión de proveedores.
- Gestión de unidades y precios.

Criterio de aceptación: cada rol deberá acceder únicamente a las operaciones y datos que tenga autorizados.

## Avance 4. Portal de clientes y pedidos

Entregables:

- Catálogo.
- Carrito de compras.
- Registro de pedidos.
- Historial.
- Administración de pedidos.
- Validaciones y estados.

Criterio de aceptación: un cliente deberá poder realizar un pedido completo desde el frontend y el administrador deberá poder visualizarlo.

## Avance 5. Compras e inventario

Entregables:

- Gestión de inventario.
- Consolidación de pedidos.
- Asignación de proveedores.
- Generación de PDF.
- Envío de órdenes.
- Recepción de productos.
- Preparación y despacho.

Criterio de aceptación: el sistema deberá transformar múltiples pedidos en órdenes de compra correctas, sin realizar sumas manuales.

## Avance 6. Integración contable

Entregables:

- Conexión con un entorno de prueba de QuickBooks.
- Asociación de clientes y productos.
- Registro de transacciones.
- Manejo de errores.
- Prevención de duplicados.
- Validación de la integración fiscal.

Criterio de aceptación: una operación válida deberá sincronizarse correctamente y los fallos deberán ser recuperables.

## Avance 7. Inteligencia artificial

Entregables:

- Integración con OpenAI.
- Interpretación de pedidos.
- Consultas empresariales.
- Herramientas del agente.
- Recomendaciones de compra.
- Confirmación de acciones.
- Registro y control de consumo.

Criterio de aceptación: el agente deberá responder utilizando información real del sistema y respetar los permisos del usuario.

## Avance 8. Suscripciones y publicación

Entregables:

- Planes.
- Suscripciones.
- Pasarela de pagos.
- Webhooks.
- Página comercial.
- Docker.
- CI/CD.
- Publicación en la nube.
- Configuración de respaldos y monitoreo.

Criterio de aceptación: una empresa deberá poder registrarse, contratar un plan y utilizar la plataforma de manera segura.

## Avance 9. Calidad y entrega final

Entregables:

- Pruebas unitarias.
- Pruebas de integración.
- Pruebas E2E.
- Análisis de calidad.
- Manual de usuario.
- Documentación técnica.
- Diagrama de arquitectura actualizado.
- Video demostrativo.
- README profesional en GitHub.
- Presentación y defensa del proyecto.

Las pruebas deberán desarrollarse durante todos los avances, no solamente al final.

# 14. Escenarios mínimos de prueba

| Código | Escenario                          | Resultado esperado                               |
| ------ | ---------------------------------- | ------------------------------------------------ |
| CP-01  | Credenciales incorrectas           | Acceso rechazado                                 |
| CP-02  | Usuario desactivado                | Acceso rechazado                                 |
| CP-03  | Acceso a datos de otra empresa     | Operación rechazada                              |
| CP-04  | Pedido con cantidad negativa       | Pedido rechazado                                 |
| CP-05  | Producto desactivado               | No permite agregarlo                             |
| CP-06  | Cliente con precio especial        | Aplica el precio correcto                        |
| CP-07  | Cambio de precio posterior         | Conserva el precio histórico                     |
| CP-08  | Consolidación de tres pedidos      | Calcula cantidades correctas                     |
| CP-09  | Producto sin proveedor             | Advierte y bloquea la aprobación correspondiente |
| CP-10  | Pedido cancelado                   | No se incluye en las compras                     |
| CP-11  | Unidades incompatibles             | No realiza una suma incorrecta                   |
| CP-12  | Generación de PDF                  | Información correcta por proveedor               |
| CP-13  | Fallo en envío de correo           | Registra error y permite reintento               |
| CP-14  | QuickBooks no disponible           | Conserva el pedido y registra error              |
| CP-15  | Reintento de facturación           | No genera duplicados                             |
| CP-16  | IA interpreta producto inexistente | Solicita revisión                                |
| CP-17  | IA intenta acción no autorizada    | Operación rechazada                              |
| CP-18  | Suscripción vencida                | Aplica la restricción configurada                |
| CP-19  | Webhook de pago repetido           | No duplica el pago                               |
| CP-20  | Restauración de respaldo           | Recupera los datos correctamente                 |

# 15. Criterios de evaluación personal

| Área                              |    Valor |
| --------------------------------- | -------: |
| Análisis y diseño                 |      10% |
| Arquitectura y base de datos      |      15% |
| Backend y reglas de negocio       |      20% |
| Frontend y experiencia de usuario |      15% |
| Integraciones y automatizaciones  |      15% |
| Agente de inteligencia artificial |      10% |
| Seguridad y pruebas               |      10% |
| Documentación y publicación       |       5% |
| **Total**                         | **100%** |

La comprensión del código será un requisito transversal y obligatorio.

No se considerará aprobada una funcionalidad únicamente porque funcione. El desarrollador deberá ser capaz de explicar su implementación, justificar las decisiones y realizar modificaciones sin depender completamente de herramientas de IA.

# 16. Alcance y restricciones

La primera versión funcional deberá concentrarse en el portal de clientes, mantenimiento administrativo, pedidos y consolidación de compras.

La integración con QuickBooks deberá investigarse tempranamente, aunque su implementación completa se realice en un avance posterior.

La automatización por WhatsApp, las suscripciones y el agente de IA se incorporarán progresivamente.

No se incluirán inicialmente:

- Aplicaciones móviles nativas.
- Microservicios.
- Entrenamiento de modelos propios de IA.
- Contabilidad completa desde cero.
- Sistema de planillas.
- Optimización avanzada de rutas.
- Portal independiente para proveedores.
- Procesamiento automático de tarjetas de los clientes de las distribuidoras.

Estas funcionalidades podrán evaluarse en futuras versiones.

# 17. Decisiones pendientes de validación

Antes de implementar las funcionalidades correspondientes, se deberá determinar:

- Qué versión de QuickBooks utiliza la primera empresa.
- Cómo se emiten actualmente las facturas electrónicas.
- Cómo se manejan las ventas a crédito.
- Cómo se registran los pagos de clientes.
- Cómo se seleccionan los proveedores.
- Cómo se manejan las conversiones de unidades y presentaciones.
- Cómo se controlan los inventarios.
- Cómo se gestionan los pedidos posteriores a la hora de cierre.
- Qué medios utilizan los proveedores para recibir órdenes.
- Qué pasarela de pagos utilizará la plataforma.

Estas decisiones deberán basarse en las necesidades reales de una distribuidora.

# 18. Resultado esperado

Al finalizar el proyecto, se deberá contar con una aplicación web publicada, documentada, segura y funcional que permita gestionar los procesos principales de una distribuidora, automatizar compras, integrar servicios externos e incorporar inteligencia artificial.

La aplicación deberá poder demostrarse ante reclutadores, potenciales clientes y profesionales de ingeniería de software.

El desarrollador deberá comprender y defender la totalidad de las funcionalidades implementadas.
