# Estado de OrderFlow

## Base disponible

- `README.md` contiene el enunciado oficial con los requisitos del proyecto.
- `docs/CONTEXTO_ORDERFLOW.md` conserva el contexto original del producto y la metodología de aprendizaje. `AGENTS.md` contiene las instrucciones que Codex debe aplicar al trabajar en el repositorio.
- El backend tiene una solución ASP.NET Core sobre .NET 10 con los cuatro proyectos directamente dentro de `backend/`. La solución compiló sin errores ni advertencias después de mover los proyectos. El endpoint `/api/health` respondió `200 Healthy` antes de ese cambio de rutas.
- El frontend tiene una página inicial y una estructura base con React, JavaScript, Vite y Tailwind CSS. Se verificó la compilación de producción.
- `OrderFlow.Domain` contiene el modelo inicial de pedidos. Una empresa tiene clientes, categorías y unidades. Cada cliente puede tener varias direcciones y pedidos. Una categoría agrupa productos y cada producto puede tener varias presentaciones. Un precio personalizado vincula cliente y presentación. Cada detalle vincula un pedido con una presentación y conserva el precio unitario aplicado. Referencias del enunciado: RF-08, RF-11, RF-13 a RF-30, RF-43 a RF-46 y RNF-16.
- La solución compiló con 0 errores y 0 advertencias tras agregar las entidades. Una verificación temporal ejecutó 14 comprobaciones de dominio, entre ellas cálculo de subtotales, conservación de precios, cantidades, estados de activación y rechazo de relaciones entre empresas o clientes incorrectos.
- `ProductoPresentacion` reutiliza `CambiarPrecioGeneral()` al crearse. El backend compiló con 0 errores y 0 advertencias, y pasaron 19 comprobaciones de dominio, incluidas las de precio cero, rechazo de negativos y conservación del precio anterior.
- `RegistrarCategoria` implementa en Application el alta del RF-20. Valida el DTO y guarda una categoría para la empresa autorizada a través de `IRegistroCategorias`. Compiló el backend y pasaron ocho comprobaciones con un adaptador temporal.

## Pendiente

- El Avance 1 de análisis y diseño sigue pendiente de cierre. La primera entrega de entidades cubre el catálogo y la composición de un pedido pendiente.
- Por definir con Jesús: campos completos de empresa, cliente y catálogo, impuestos, horarios de cierre, transiciones e historial del pedido, cantidades preparadas, numeración e idempotencia. Quedan pendientes las entidades de identidad, proveedores, inventario, compras, facturación, integraciones, auditoría y suscripciones.
- El mapeo de EF Core, las restricciones de SQL Server y la autorización por empresa se abordarán cuando se autoricen esas etapas.
- Para exponer el alta de categorías por HTTP quedan pendientes el adaptador de persistencia y la obtención de la empresa desde el contexto autorizado.
