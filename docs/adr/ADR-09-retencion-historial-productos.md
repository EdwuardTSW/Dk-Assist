# ADR-09: Retencion de historial de productos

## Estado

Aceptada para la etapa actual.

## Decision

Un producto con movimientos de stock, items de pedidos o items de cotizaciones no se elimina. Las relaciones mantienen `DeleteBehavior.Restrict` y la aplicacion muestra un mensaje seguro para conservar el historial.

## Siguiente etapa

Evaluar borrado logico mediante un estado `Activo` cuando exista un requisito de ocultar productos sin perder su historial. Esta etapa no agrega ese campo ni modifica datos existentes.
