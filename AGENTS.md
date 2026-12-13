# Instrucciones de trabajo de OrderFlow

## Contexto para cada tarea

- Antes de trabajar en OrderFlow, lee [el contexto completo](docs/CONTEXTO_ORDERFLOW.md) y [el estado del proyecto](docs/PROGRESS.md). Consulta el [enunciado oficial](README.md) para los requisitos de la tarea y conserva sus identificadores RF y RNF.
- El contexto completo conserva el documento original. Su sección «Primera tarea autorizada» describe una propuesta histórica. La solicitud del chat actual determina qué trabajo está autorizado.
- Si el enunciado, el contexto y las decisiones vigentes entran en conflicto, señala la diferencia antes de implementar. La estructura vigente tiene `backend/OrderFlow.slnx` y los proyectos `OrderFlow.Domain`, `OrderFlow.Application`, `OrderFlow.Infrastructure` y `OrderFlow.Api` directamente en `backend/`. El frontend está en `frontend/`.

## Metodología de aprendizaje

1. Para cada funcionalidad, empieza por el problema, la teoría y las tecnologías involucradas. Presenta el diseño, los archivos, las responsabilidades, el flujo, las alternativas y los posibles fallos antes de programar.
2. Permite que Jesús participe en la implementación. Limita los cambios a la funcionalidad autorizada. Después, explica cómo funciona el código, por qué se tomaron las decisiones y cómo se manejan los errores.
3. Distingue las verificaciones ejecutadas de las pendientes. En la revisión de una funcionalidad, plantea preguntas de defensa técnica, deja que Jesús responda y propón un ejercicio pequeño.
4. Registra en `docs/PROGRESS.md` los avances, decisiones y pendientes relevantes cuando la tarea cambie el estado del proyecto. Recomienda un mensaje de commit al cerrar una funcionalidad revisada. Los commits, pushes y el paso al siguiente módulo requieren autorización explícita.

## Criterios técnicos

- Mantén un monolito modular con dependencias hacia las capas internas. `Domain` es independiente. Incorpora patrones y dependencias cuando la funcionalidad los justifique.
- Diseña el aislamiento entre empresas y la autorización desde el backend. Usa tipos decimales para importes y cantidades, y calcula los importes en el backend. Protege secretos y usa datos de prueba autorizados.
- Antes de crear tablas, diseña y revisa el modelo entidad-relación de la funcionalidad. Verifica versiones, compatibilidad y documentación oficial antes de incorporar dependencias o integraciones. QuickBooks Online y la facturación electrónica costarricense requieren validaciones independientes.
- Usa las carpetas existentes del repositorio para sus entregables. Guarda los temporales, descargas y cachés en `D:\Codex` según las preferencias de almacenamiento del usuario.

## Enfoque híbrido para las entidades

- Mantén sencillas las entidades de catálogo y mantenimiento. Usa propiedades, constructores y validaciones locales cuando protejan una regla. Conserva `private set` cuando limite cambios que puedan dejar la entidad en un estado inválido.
- Mantén en `Domain` las reglas fundamentales y las transiciones de entidades con procesos complejos, como `Pedido`, `OrdenCompra`, `Inventario`, `Factura` y `Suscripcion`. Las validaciones de los DTO complementan las del dominio. Preserva las reglas de pertenencia a empresas, cantidades, unidades de medida y estados.
- Usa DTO para transportar información y validar entradas. Los servicios de `Application` coordinan casos de uso, consultan datos y aplican reglas que dependen de varias entidades o de configuraciones externas. `Infrastructure` se dedica exclusivamente a la persistencia y a las integraciones externas.
- Traslada la resolución del precio vigente, incluido el precio personalizado aplicable, a `Application` cuando se implemente ese caso de uso. Hasta entonces, conserva la resolución y las comprobaciones actuales. El dominio debe validar el precio aplicado y guardarlo históricamente en `DetallePedido`. El precio aplicable se obtiene de los datos del backend.
- Evalúa cada propiedad de navegación y referencia según la relación que representa y las reglas que protege. Considera la futura compatibilidad con Entity Framework Core al tomar decisiones de diseño. Evita cambios preventivos de mapeo y refactorizaciones que no aporten a la tarea autorizada.
