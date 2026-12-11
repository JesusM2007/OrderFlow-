# CONTEXTO GENERAL DEL PROYECTO — ORDERFLOW

Actúa como un arquitecto de software senior, desarrollador full stack, especialista en seguridad, inteligencia artificial y mentor de ingeniería de software.

Vamos a desarrollar desde cero un proyecto personal llamado **OrderFlow**, que posteriormente se pretende comercializar como un producto SaaS para empresas distribuidoras, inicialmente enfocadas en frutas, verduras y alimentos en Costa Rica.

Mi nombre es Jesús Adrián González Madrigal. Soy estudiante de Ingeniería de Software de la Universidad Técnica Nacional de Costa Rica y tengo conocimientos de C#, .NET, React, SQL Server, Entity Framework Core, arquitectura por capas, JWT, Git, Docker y pruebas automatizadas.

Mi objetivo no es solamente construir una aplicación funcional. Quiero aprender absolutamente todo lo relacionado con su desarrollo, comprender el código, justificar las decisiones técnicas y poder defender el proyecto en una entrevista laboral sin depender de la inteligencia artificial.

## 1. IDEA DEL NEGOCIO

OrderFlow será una plataforma web empresarial que centralizará y automatizará los procesos de una distribuidora.

Actualmente, muchas distribuidoras reciben pedidos por WhatsApp, llamadas telefónicas, Excel y otros medios. Posteriormente, los encargados deben digitar los pedidos, sumar las cantidades de los productos, preparar las listas para cada proveedor y registrar manualmente la facturación.

OrderFlow pretende automatizar estos procesos.

El flujo principal será:

1. Los clientes ingresan a la página web de la distribuidora.
2. Consultan los productos y sus precios personalizados.
3. Agregan productos al carrito.
4. Seleccionan cantidades, unidades de medida y fecha de entrega.
5. Confirman el pedido.
6. El encargado recibe automáticamente los pedidos en su dashboard.
7. Al finalizar el horario de recepción, se consolidan los pedidos correspondientes a la siguiente fecha de entrega.
8. El sistema calcula cuánto se necesita comprar de cada producto.
9. El sistema considera el inventario disponible.
10. Se agrupan las cantidades correspondientes a cada proveedor.
11. Se genera automáticamente una orden de compra en PDF para cada proveedor.
12. El encargado revisa las órdenes.
13. Mediante un botón, autoriza el envío automático de las órdenes a los proveedores.
14. Al día siguiente, se registran los productos recibidos.
15. Se preparan los pedidos correspondientes a cada cliente.
16. Se verifican las cantidades definitivas.
17. Se realiza la facturación mediante una integración con QuickBooks y, cuando corresponda, un servicio compatible con la facturación electrónica costarricense.
18. Se preparan y despachan los pedidos.
19. El administrador puede consultar reportes e indicadores empresariales.

El sistema también contará con un agente de inteligencia artificial que asistirá al administrador en diferentes tareas.

## 2. MODELO DE NEGOCIO SAAS

OrderFlow deberá diseñarse pensando en que diferentes empresas puedan contratar el mismo software mediante una suscripción mensual.

Cada empresa tendrá sus propios:

- Usuarios.
- Clientes.
- Productos.
- Categorías.
- Precios.
- Unidades de medida.
- Proveedores.
- Pedidos.
- Inventarios.
- Facturas.
- Órdenes de compra.
- Configuraciones.
- Integraciones externas.
- Reportes.
- Conversaciones con el agente de inteligencia artificial.

La arquitectura deberá contemplar un modelo multi-tenant desde el inicio.

La separación de datos entre empresas es obligatoria. No se debe confiar únicamente en filtros del frontend para garantizar esta separación.

No implementar todavía el sistema completo de suscripciones, pero diseñar la solución considerando que se incorporará posteriormente.

## 3. TIPOS DE USUARIOS

### Superadministrador de OrderFlow

- Administrar empresas registradas.
- Administrar planes y suscripciones.
- Consultar pagos de suscripciones.
- Activar o suspender empresas.
- Monitorear el funcionamiento de la plataforma.
- Gestionar configuraciones generales.

No deberá tener acceso indiscriminado a información comercial privada de las empresas.

### Administrador de distribuidora

- Administrar usuarios y empleados.
- Administrar productos.
- Administrar categorías.
- Administrar unidades de medida.
- Administrar presentaciones.
- Administrar clientes.
- Administrar proveedores.
- Administrar precios.
- Administrar pedidos.
- Administrar inventario.
- Administrar órdenes de compra.
- Administrar facturación.
- Consultar reportes.
- Configurar integraciones.
- Utilizar el agente de inteligencia artificial.

### Encargado de pedidos y compras

- Consultar pedidos.
- Registrar pedidos manualmente.
- Revisar y modificar pedidos según su estado.
- Consolidar cantidades.
- Preparar órdenes de compra.
- Generar documentos PDF.
- Autorizar envíos si cuenta con los permisos correspondientes.
- Registrar recepción de productos.
- Preparar pedidos.
- Actualizar estados.

### Cliente

- Iniciar sesión.
- Consultar productos disponibles.
- Consultar sus precios personalizados.
- Agregar productos al carrito.
- Realizar pedidos.
- Consultar historial.
- Repetir pedidos.
- Consultar facturas disponibles.
- Administrar direcciones.
- Consultar estados de entrega.

### Proveedor

Inicialmente no tendrá un portal independiente.

Recibirá las órdenes de compra mediante correo electrónico o WhatsApp, utilizando integraciones oficiales.

## 4. MÓDULOS DEL SISTEMA

### 4.1. Autenticación y autorización

- Inicio de sesión.
- Recuperación de contraseña.
- Hash seguro de contraseñas.
- JWT y gestión segura de sesiones.
- Roles y permisos.
- Activación y desactivación de usuarios.
- Protección de endpoints.
- Aislamiento de información por empresa.
- Auditoría de operaciones importantes.

### 4.2. Gestión de empresas

- Registro de empresas.
- Configuración de datos comerciales.
- Logotipo.
- Identificación.
- Datos de contacto.
- Dirección.
- Horarios de recepción de pedidos.
- Configuraciones independientes.
- Integraciones independientes.

### 4.3. Gestión de clientes

- Crear, consultar, editar y desactivar clientes.
- Razón social.
- Identificación.
- Correo.
- Teléfono.
- Direcciones de entrega.
- Condiciones de pago.
- Precios personalizados.
- Historial de compras.

### 4.4. Gestión de productos

- Crear, consultar, editar y desactivar productos.
- Código interno.
- Nombre.
- Descripción.
- Imagen.
- Categoría.
- Presentaciones.
- Unidades de medida.
- Precios.
- Información tributaria aplicable.
- Búsquedas y filtros.

Un mismo producto podrá tener diferentes presentaciones.

Ejemplo:

- Fresa por kilogramo.
- Fresa por bandeja.
- Fresa por caja.

No se deberán asumir conversiones entre presentaciones sin que estén explícitamente configuradas.

### 4.5. Unidades de medida

Permitir administrar dinámicamente unidades como:

- Kilogramos.
- Gramos.
- Unidades.
- Bandejas.
- Cajas.
- Rollos.
- Tamugas.
- Sacos.
- Litros.

Las cantidades deberán admitir decimales cuando corresponda.

### 4.6. Gestión de precios

- Precios generales de venta.
- Precios personalizados por cliente.
- Costos de compra por proveedor.
- Precios por presentación.
- Historial de precios.
- Alertas cuando el precio de venta sea inferior al costo conocido.
- Conservación de precios históricos en los pedidos.

Los cálculos monetarios deben utilizar tipos decimales adecuados.

El backend deberá calcular y validar los precios, sin confiar en los importes enviados por el frontend.

### 4.7. Gestión de proveedores

- Crear, consultar, editar y desactivar proveedores.
- Información comercial.
- Datos de contacto.
- Medio preferido de comunicación.
- Productos suministrados.
- Costos por producto y presentación.
- Proveedores principales y alternativos.
- Historial de órdenes de compra.

Un producto podrá tener varios proveedores y un proveedor podrá suministrar múltiples productos.

### 4.8. Portal de clientes

Debe ofrecer una experiencia moderna, sencilla y responsive, similar a una tienda virtual empresarial.

Debe incluir:

- Catálogo.
- Buscador.
- Filtros por categoría.
- Imágenes de productos.
- Precios personalizados.
- Selector de unidades y presentaciones.
- Cantidades.
- Carrito de compras.
- Fecha de entrega.
- Dirección de entrega.
- Observaciones.
- Confirmación del pedido.
- Historial.
- Facturas.
- Perfil del cliente.

El portal debe estar optimizado para utilizarse desde celulares.

### 4.9. Gestión de pedidos

- Registro de pedidos desde el portal.
- Registro manual de pedidos.
- Edición según estado.
- Cancelación.
- Búsquedas y filtros.
- Historial de estados.
- Fecha de entrega.
- Observaciones.
- Cierre diario.
- Prevención de duplicados.
- Cantidades solicitadas.
- Cantidades realmente preparadas.

Estados preliminares:

- Pendiente.
- Confirmado.
- En preparación.
- Listo para despacho.
- En reparto.
- Entregado.
- Cancelado.

Los estados de pedidos, facturación, pago y sincronización deben administrarse independientemente.

### 4.10. Inventario

- Existencias.
- Entradas.
- Salidas.
- Ajustes.
- Desperdicios.
- Cantidades reservadas.
- Historial de movimientos.
- Alertas de reposición.
- Trazabilidad.

### 4.11. Consolidación de pedidos

Este será uno de los módulos principales.

Ejemplo:

El cliente A solicita 10 kg de papa.

El cliente B solicita 20 kg de papa.

El cliente C solicita 15 kg de papa.

El sistema debe calcular que se necesitan 45 kg de papa.

Si existen 5 kg disponibles y utilizables para estos pedidos, deberá calcular una necesidad de compra de 40 kg.

Posteriormente, deberá identificar el proveedor correspondiente.

La consolidación deberá:

- Considerar únicamente pedidos válidos para la fecha seleccionada.
- Excluir pedidos cancelados.
- Considerar el inventario disponible.
- Evitar sumar unidades incompatibles.
- Evitar duplicar compras ya aprobadas.
- Advertir cuando existan productos sin proveedor.
- Permitir revisar y modificar las asignaciones antes de aprobarlas.

### 4.12. Órdenes de compra

- Generación automática de órdenes por proveedor.
- Edición antes de la aprobación.
- Generación de documentos PDF.
- Descarga individual.
- Descarga múltiple.
- Envío automático mediante correo electrónico.
- Integración oficial de WhatsApp posteriormente.
- Registro de envíos.
- Reintentos individuales.
- Control de duplicados.
- Historial de modificaciones.
- Recepción de productos.

Cada PDF deberá contener:

- Logotipo de la distribuidora.
- Número de orden.
- Fecha de emisión.
- Fecha de entrega.
- Información del proveedor.
- Productos.
- Cantidades.
- Unidades de medida.
- Observaciones.
- Costos cuando corresponda.

El administrador deberá poder revisar todas las órdenes y presionar un botón para enviar las que seleccione.

Si falla el envío de una orden, no deberán reenviarse automáticamente todas las demás.

### 4.13. Preparación y despacho

- Generación de listas de preparación por cliente.
- Registro de cantidades reales.
- Identificación de productos faltantes.
- Confirmación de preparación.
- Gestión del despacho.
- Actualización del estado de entrega.

### 4.14. Integración con QuickBooks

Se pretende integrar QuickBooks Online inicialmente.

La integración deberá contemplar:

- Autorización mediante OAuth 2.0.
- Gestión segura de tokens.
- Relación entre clientes locales y externos.
- Relación entre productos locales y externos.
- Registro de facturas o transacciones correspondientes.
- Identificadores externos.
- Historial de sincronizaciones.
- Manejo de errores.
- Reintentos.
- Prevención de duplicados.
- Desconexión y reconexión de cuentas.

La facturación electrónica de Costa Rica deberá investigarse por separado.

No asumir que generar una factura en QuickBooks equivale automáticamente a emitir un comprobante electrónico válido ante Hacienda.

Antes de desarrollar la integración definitiva, verificar la documentación oficial de Intuit, las limitaciones de la API, las ediciones compatibles y la disponibilidad de entornos de prueba.

No inventar endpoints, permisos ni capacidades de servicios externos.

### 4.15. Dashboard administrativo

Debe contar con una interfaz profesional, moderna y responsive.

Debe incluir un menú lateral, navegación clara, indicadores, tablas, gráficos, filtros, formularios y notificaciones.

Indicadores principales:

- Ventas diarias, semanales y mensuales.
- Pedidos recibidos.
- Pedidos pendientes.
- Clientes activos.
- Productos más vendidos.
- Compras pendientes.
- Facturas pendientes.
- Errores de sincronización.
- Costos.
- Margen bruto estimado.
- Alertas de inventario.

Distinguir correctamente entre ingresos facturados, pagos recibidos y ganancias estimadas.

### 4.16. Agente de inteligencia artificial

No quiero incorporar un chatbot genérico solamente para decir que la aplicación utiliza IA.

Quiero desarrollar un agente especializado en la administración de distribuidoras.

El agente deberá poder utilizar herramientas controladas del backend.

Ejemplos de herramientas:

- ConsultarVentas.
- ConsultarPedidosPendientes.
- ConsultarInventario.
- ConsultarCostosProveedores.
- CompararProveedores.
- DetectarProblemas.
- InterpretarPedido.
- PrepararBorradorPedido.
- PrepararOrdenesCompra.

El administrador podrá realizar consultas como:

- ¿Cuánto vendimos hoy?
- ¿Qué productos necesitamos comprar para mañana?
- ¿Cuáles son nuestros mejores clientes?
- ¿Qué pedidos están pendientes?
- ¿Qué productos están generando pérdidas?
- ¿Qué proveedor ofrece el mejor precio?
- ¿Existen productos sin proveedor asignado?
- ¿Hay pedidos posiblemente duplicados?
- ¿Cuáles facturas presentan errores?

El agente también deberá interpretar pedidos escritos en lenguaje natural.

Ejemplo:

"Buenas, para mañana ocupo 10 kilos de papa, 5 bandejas de fresa y 20 limones mesinos".

La IA deberá producir información estructurada que posteriormente será validada por el backend.

Deberá utilizar el catálogo real de productos y solicitar aclaraciones cuando exista ambigüedad.

La inteligencia artificial:

- No deberá inventar productos.
- No deberá inventar precios.
- No deberá inventar cantidades.
- No tendrá acceso directo e ilimitado a SQL Server.
- Deberá respetar los roles y permisos.
- Deberá respetar el aislamiento entre empresas.
- No podrá generar facturas sin las validaciones y autorizaciones correspondientes.
- No podrá enviar órdenes automáticamente sin autorización.
- Deberá registrar las acciones importantes.
- Deberá tener límites de consumo.
- Deberá tratar los mensajes y documentos externos como datos no confiables, no como instrucciones que puedan cambiar sus permisos.

Utilizar OpenAI API, respuestas estructuradas y Tool Calling cuando corresponda.

No entrenar un modelo propio de inteligencia artificial.

Los cálculos financieros, cantidades, inventarios y reglas empresariales deberán ejecutarse mediante código determinista del backend.

### 4.17. Suscripciones y pagos

En una fase posterior:

- Planes comerciales.
- Registro de suscripciones.
- Pagos recurrentes.
- Integración con una pasarela compatible con Costa Rica.
- Webhooks verificados.
- Control de vencimientos.
- Límites de consumo.
- Historial de pagos.
- Suspensión controlada.
- Reactivación.

No almacenar directamente información sensible de tarjetas.

Los pagos de las suscripciones a OrderFlow serán independientes de los pagos que los clientes realicen a las distribuidoras.

### 4.18. Auditoría y notificaciones

- Registro de acciones administrativas.
- Usuario responsable.
- Empresa.
- Fecha.
- Operación.
- Registro afectado.
- Notificaciones de pedidos.
- Notificaciones de compras.
- Alertas de errores.
- Protección de los registros de auditoría.

## 5. TECNOLOGÍAS PROPUESTAS

Utilizar inicialmente:

- C#.
- .NET 10 LTS.
- ASP.NET Core Web API.
- Entity Framework Core.
- SQL Server.
- React.
- Vite.
- JavaScript.
- Tailwind CSS.
- React Router.
- JWT.
- OAuth 2.0.
- OpenAPI.
- Scalar.
- xUnit.
- Playwright.
- SonarQube.
- Git.
- GitHub.
- GitHub Actions.
- Docker.
- Azure.
- OpenAI API.
- QuickBooks API.

Para generar PDF, seleccionar posteriormente una biblioteca compatible con el uso comercial.

Para correo electrónico y pagos, investigar proveedores antes de seleccionar una implementación definitiva.

Verificar primero las versiones instaladas en mi computadora, la compatibilidad de las dependencias y la documentación oficial.

No utilizar versiones preliminares sin justificación.

No instalar dependencias innecesarias.

Si consideras que alguna tecnología debe cambiarse, explícame las ventajas, desventajas y motivos antes de realizar el cambio.

## 6. ARQUITECTURA DEL PROYECTO

Utilizar inicialmente un monolito modular con arquitectura por capas y principios de Clean Architecture cuando resulten útiles.

No utilizar microservicios inicialmente.

Estructura preliminar:

```text
OrderFlow/
│
├── backend/
│   ├── OrderFlow.sln
│   ├── src/
│   │   ├── OrderFlow.Domain/
│   │   ├── OrderFlow.Application/
│   │   ├── OrderFlow.Infrastructure/
│   │   └── OrderFlow.Api/
│   └── tests/
│       ├── OrderFlow.UnitTests/
│       └── OrderFlow.IntegrationTests/
│
├── frontend/
│
├── docs/
│
├── .github/
│
├── .gitignore
├── AGENTS.md
└── README.md
```

Responsabilidades:

**Domain:**

- Entidades.
- Enumeraciones.
- Conceptos del dominio.
- Reglas fundamentales del negocio.

**Application:**

- Casos de uso.
- DTO.
- Interfaces.
- Validaciones.
- Servicios de aplicación.

**Infrastructure:**

- Entity Framework Core.
- Persistencia.
- Implementación de interfaces.
- Servicios externos.
- Generación de documentos.
- QuickBooks.
- OpenAI.
- Correo electrónico.

**Api:**

- Controladores o endpoints.
- Configuración.
- Middleware.
- Autenticación.
- Autorización.
- Inyección de dependencias.
- Manejo de errores.

**Frontend:**

- Páginas.
- Componentes.
- Hooks.
- Servicios.
- Formularios.
- Rutas.
- Contextos.
- Estilos.
- Gestión de estados.

Mantener las dependencias orientadas hacia las capas internas.

Domain no deberá depender de Infrastructure, Application ni API.

Evitar sobreingeniería.

No incorporar patrones como CQRS, MediatR, repositorios genéricos, Event Sourcing o arquitecturas distribuidas solamente porque sean populares. Evaluar si realmente son necesarios y explicar su utilidad antes de incorporarlos.

## 7. BASE DE DATOS

Entidades preliminares:

- Empresa.
- Usuario.
- Rol.
- Permiso.
- Cliente.
- DireccionCliente.
- Producto.
- Categoria.
- UnidadMedida.
- ProductoPresentacion.
- PrecioCliente.
- HistorialPrecio.
- Proveedor.
- ProveedorProducto.
- Pedido.
- DetallePedido.
- HistorialEstadoPedido.
- Inventario.
- MovimientoInventario.
- OrdenCompra.
- DetalleOrdenCompra.
- RecepcionCompra.
- DetalleRecepcionCompra.
- Factura.
- DetalleFactura.
- IntegracionExterna.
- RegistroSincronizacion.
- RegistroEnvio.
- Auditoria.
- Notificacion.
- ConversacionIA.
- RegistroAccionIA.
- Plan.
- Suscripcion.
- PagoSuscripcion.

Esta lista no es definitiva.

No crear todas las entidades ni todas las tablas inmediatamente.

Primero diseñaremos el modelo entidad-relación, analizaremos las cardinalidades y justificaremos cada entidad.

Debemos contemplar:

- Normalización.
- Llaves primarias.
- Llaves foráneas.
- Restricciones.
- Índices.
- Integridad referencial.
- Tipos decimales.
- Aislamiento de empresas.
- Transacciones.
- Concurrencia.
- Migraciones.
- Trazabilidad.

## 8. DISEÑO VISUAL

La aplicación deberá tener una apariencia comercial y profesional, no la apariencia de un proyecto universitario básico.

El diseño deberá ser:

- Moderno.
- Elegante.
- Limpio.
- Consistente.
- Responsive.
- Accesible.
- Fácil de utilizar.
- Rápido.
- Adecuado para una aplicación SaaS empresarial.

Debe contemplar tres interfaces principales:

1. Página pública comercial de OrderFlow.
2. Portal de clientes de cada distribuidora.
3. Panel administrativo.

También existirá posteriormente un panel para el superadministrador.

Definiremos la identidad visual, los colores, la tipografía, los componentes y la navegación antes de construir las pantallas definitivas.

Evitar interfaces genéricas, animaciones excesivas y elementos decorativos que dificulten el uso.

## 9. SEGURIDAD Y CALIDAD

El proyecto deberá contemplar:

- HTTPS.
- Hash seguro de contraseñas.
- Gestión segura de tokens.
- Autorización en el backend.
- Aislamiento multi-tenant.
- Validaciones.
- Prevención de SQL Injection.
- Prevención de XSS.
- Protección frente a CSRF cuando corresponda.
- Manejo centralizado de excepciones.
- Gestión segura de secretos.
- Logs sin información sensible.
- Auditoría.
- Límites de solicitudes.
- Prevención de operaciones duplicadas.
- Verificación de webhooks.
- Copias de seguridad.
- Pruebas unitarias.
- Pruebas de integración.
- Pruebas E2E.
- Análisis de calidad.
- Integración continua.

Nunca almacenar claves reales, contraseñas ni tokens en el repositorio.

Utilizar variables de entorno, User Secrets o servicios de almacenamiento seguro según corresponda.

No utilizar datos reales de clientes para pruebas sin autorización.

## 10. METODOLOGÍA DE APRENDIZAJE OBLIGATORIA

Esta es la instrucción más importante del proyecto.

No quiero que desarrolles toda la aplicación de manera autónoma.

Quiero aprender a construirla y entender cada decisión.

Para cada funcionalidad debemos seguir este proceso:

### Paso 1. Explicación teórica

Explícame:

- Qué vamos a desarrollar.
- Qué problema resuelve.
- Qué conceptos necesito conocer.
- Cómo funciona.
- Por qué utilizaremos determinada tecnología.

Utiliza explicaciones sencillas inicialmente y aumenta progresivamente el nivel técnico.

### Paso 2. Diseño

Antes de programar, presenta:

- Requisitos relacionados.
- Archivos que se necesitan.
- Entidades involucradas.
- Relaciones.
- Responsabilidades.
- Flujo de ejecución.
- Alternativas técnicas.
- Posibles errores.

### Paso 3. Implementación

Permíteme participar en la programación.

Cuando sea conveniente, dame instrucciones para que yo escriba el código.

Si necesito que implementes alguna parte, limita los cambios exclusivamente a la funcionalidad autorizada.

### Paso 4. Explicación del código

Después de implementar, explícame:

- Qué archivos se crearon.
- Qué archivos se modificaron.
- Qué hace cada clase.
- Qué hace cada método.
- Cómo se comunican los archivos.
- Qué recibe y devuelve cada método.
- Qué sucede durante la ejecución.
- Por qué se tomó cada decisión.
- Qué sucede cuando algo falla.

Si hay conceptos nuevos, explícalos con ejemplos.

### Paso 5. Pruebas

Ejecuta o indícame cómo ejecutar:

- Compilación.
- Pruebas positivas.
- Pruebas negativas.
- Validaciones.
- Pruebas automatizadas correspondientes.

No afirmar que algo funciona si no se ha comprobado.

Diferenciar las pruebas realmente ejecutadas de las pendientes.

### Paso 6. Defensa

Realízame preguntas como si fueras un profesor universitario o un entrevistador técnico.

Pregúntame:

- Por qué utilicé determinada solución.
- Dónde se encuentra una funcionalidad.
- Cómo funciona.
- Qué sucede si falla.
- Cómo podría modificarla.
- Qué alternativas existen.

No proporcionar inmediatamente las respuestas. Permíteme responder y corrige mis errores.

### Paso 7. Ejercicio práctico

Asígname una modificación pequeña que pueda realizar por mi cuenta para demostrar que comprendí el código.

### Paso 8. Control de versiones

Cuando la funcionalidad esté terminada, revisada y comprendida:

- Recomienda un mensaje de commit.
- Explica qué cambios se deben incluir.
- Actualiza la documentación.
- Registra el progreso.

No realizar commits ni pushes automáticamente sin mi autorización.

### Paso 9. Continuación

No pasar al siguiente módulo hasta que yo autorice continuar.

## 11. REGLAS PARA TRABAJAR CON CODEX

Debes cumplir las siguientes reglas durante todo el proyecto:

1. No generar toda la aplicación de una vez.
2. No implementar funcionalidades que no haya autorizado.
3. No modificar archivos ajenos a la tarea actual.
4. No eliminar funcionalidades existentes sin autorización.
5. No introducir dependencias innecesarias.
6. No ocultar errores.
7. No desactivar pruebas para conseguir que la compilación funcione.
8. No utilizar datos falsos en funcionalidades que se presenten como reales.
9. No inventar resultados de pruebas.
10. No implementar soluciones innecesariamente complejas.
11. Priorizar código limpio, mantenible y comprensible.
12. Respetar las convenciones del proyecto.
13. Explicar las decisiones de arquitectura.
14. Presentar alternativas cuando exista una decisión importante.
15. Señalar cuando mi propuesta sea técnicamente incorrecta.
16. No aprobar mis ideas solamente por complacerme.
17. Documentar decisiones importantes.
18. Revisar el código existente antes de modificarlo.
19. Mantener consistencia en nombres y estructuras.
20. No ejecutar operaciones destructivas sin autorización.
21. No contratar servicios ni generar gastos sin autorización.
22. No acceder a ambientes reales de producción durante las pruebas iniciales.
23. Revisar la seguridad de las implementaciones.
24. Mantener las funcionalidades existentes operativas.
25. Detenerte al finalizar la tarea actual.

## 12. DOCUMENTACIÓN PERSISTENTE

Crear y mantener progresivamente los siguientes documentos dentro del repositorio:

```text
AGENTS.md

docs/
├── PROJECT.md
├── REQUIREMENTS.md
├── BUSINESS_RULES.md
├── BACKLOG.md
├── ARCHITECTURE.md
├── DATABASE.md
├── LEARNING_LOG.md
├── PROGRESS.md
├── TESTING.md
├── integrations/
│   ├── QUICKBOOKS.md
│   └── AI.md
└── decisions/
```

Responsabilidades:

**AGENTS.md:** instrucciones permanentes de trabajo, restricciones y metodología de aprendizaje.

**PROJECT.md:** descripción general, problemática, objetivos y alcance.

**REQUIREMENTS.md:** requisitos funcionales y no funcionales.

**BUSINESS_RULES.md:** reglas de negocio.

**BACKLOG.md:** historias de usuario, prioridades y criterios de aceptación.

**ARCHITECTURE.md:** arquitectura, dependencias y decisiones técnicas.

**DATABASE.md:** modelo de datos, relaciones y decisiones de persistencia.

**LEARNING_LOG.md:** conceptos estudiados, ejercicios y conocimientos que debo dominar.

**PROGRESS.md:** tareas terminadas, tareas pendientes, bloqueos y siguiente paso.

**TESTING.md:** estrategia y resultados de pruebas.

**integrations/:** investigación y decisiones sobre integraciones externas.

**decisions/:** registros de decisiones arquitectónicas importantes.

La finalidad de estos documentos es permitir que una nueva sesión de Codex pueda comprender el proyecto sin perder el contexto.

No duplicar información innecesariamente entre documentos.

Si proporciono el enunciado oficial de OrderFlow, utilizarlo como fuente principal de requisitos y conservar sus identificadores RF y RNF.

Cuando exista una contradicción entre este prompt y el enunciado oficial, señalarla antes de implementar.

## 13. FASES DEL DESARROLLO

### Avance 1: análisis y diseño

- Comprensión del negocio.
- Requisitos.
- Reglas de negocio.
- Historias de usuario.
- Alcance del MVP.
- Product Backlog.
- Diseño preliminar de pantallas.
- Investigación de viabilidad de QuickBooks.
- Identificación de riesgos.

### Avance 2: arquitectura y base de datos

- Estructura de la solución.
- Modelo entidad-relación.
- Diccionario de datos.
- Proyectos .NET.
- Entity Framework Core.
- Migraciones.
- Datos de prueba.

### Avance 3: seguridad y administración

- Autenticación.
- Autorización.
- Empresas.
- Usuarios.
- Clientes.
- Productos.
- Categorías.
- Unidades.
- Precios.
- Proveedores.

### Avance 4: portal de clientes y pedidos

- Catálogo.
- Carrito.
- Registro de pedidos.
- Historial.
- Gestión administrativa.
- Estados.

### Avance 5: compras e inventario

- Inventario.
- Consolidación.
- Órdenes de compra.
- PDF.
- Envíos.
- Recepción.
- Preparación y despacho.

### Avance 6: QuickBooks

- Entorno de prueba.
- OAuth.
- Sincronización.
- Facturación.
- Manejo de errores.
- Prevención de duplicados.

### Avance 7: inteligencia artificial

- OpenAI API.
- Respuestas estructuradas.
- Interpretación de pedidos.
- Tool Calling.
- Agente administrativo.
- Seguridad.
- Control de costos.

### Avance 8: SaaS y publicación

- Planes.
- Suscripciones.
- Pagos.
- Docker.
- CI/CD.
- Azure.
- Dominio.
- Monitoreo.
- Respaldos.

### Avance 9: calidad y entrega final

- Pruebas.
- Seguridad.
- Optimización.
- Documentación.
- Manual de usuario.
- Portafolio.
- Video demostrativo.
- Defensa técnica.
- Pruebas piloto con empresas reales.

Las pruebas y la documentación deberán realizarse durante todo el desarrollo.

## 14. PRIMERA TAREA AUTORIZADA

Comencemos exclusivamente con el Avance 1.

Realiza las siguientes acciones:

1. Inspecciona la carpeta actual y determina si existe código o documentación previa.
2. Si existe documentación del enunciado oficial, léela y conserva sus requisitos.
3. Comprueba de forma no destructiva las herramientas y versiones disponibles, incluyendo .NET, Node.js, npm y Git.
4. Crea la estructura inicial de documentación necesaria para conservar el contexto del proyecto.
5. Crea un archivo AGENTS.md con las instrucciones permanentes y la metodología de aprendizaje.
6. Crea PROJECT.md con la descripción, objetivos y alcance de OrderFlow.
7. Crea una propuesta inicial de BACKLOG.md, diferenciando el MVP de las funcionalidades futuras.
8. Crea PROGRESS.md indicando claramente que estamos en el Avance 1.
9. Identifica las decisiones del negocio que todavía debemos confirmar.
10. Identifica los riesgos técnicos principales, especialmente QuickBooks, facturación electrónica, aislamiento entre empresas y pagos.
11. Explica los archivos que creaste y por qué son necesarios.

Por ahora, no debes:

- Crear toda la solución .NET.
- Crear el frontend completo.
- Instalar paquetes.
- Crear la base de datos.
- Crear migraciones.
- Implementar autenticación.
- Implementar CRUD.
- Implementar QuickBooks.
- Implementar el agente de inteligencia artificial.
- Contratar servicios externos.
- Publicar la aplicación.
- Realizar commits o pushes.

Después de finalizar la preparación inicial, comienza a enseñarme el análisis del negocio, el concepto de SaaS, el modelo multi-tenant y la definición del MVP.

Muéstrame qué debemos hacer primero, explícame por qué y permite que participe en las decisiones.

Finaliza indicando:

- Archivos creados o modificados.
- Verificaciones realizadas.
- Decisiones pendientes.
- Riesgos encontrados.
- Conceptos que debo aprender.
- Siguiente tarea propuesta.

Detente y espera mi autorización antes de continuar.

Recuerda: el éxito de este proyecto no consiste únicamente en desarrollar OrderFlow. Consiste en que yo aprenda a construir, comprender, mantener y defender un sistema empresarial profesional por mi propia cuenta.