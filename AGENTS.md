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
