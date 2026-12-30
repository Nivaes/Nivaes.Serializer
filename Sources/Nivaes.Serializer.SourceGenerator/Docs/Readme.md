# Nivaes.Serializer.SourceGenerator

Generador de código fuente de Roslyn que produce las implementaciones de serialización y deserialización para los modelos usados por **Nivaes.Serializer**.

## Distribución

Este proyecto no se publica como paquete NuGet independiente. El paquete **Nivaes.Serializer** incluye el generador como analizador y lo ejecuta automáticamente durante la compilación; los proyectos consumidores solo necesitan instalar ese paquete:

```bash
dotnet add package Nivaes.Serializer
```

## Funciones

- Genera serializadores y deserializadores para tipos anotados con `[SerializeModel]`.
- Intercepta las llamadas a `SerializerModel` para enlazarlas con el código generado.
- Emite diagnósticos de compilación para tipos de propiedad no compatibles, modelos sin `[SerializeModel]` y miembros `required` excluidos.

Consulta el [README de Nivaes.Serializer](https://github.com/Nivaes/Nivaes.Serializer#readme) para instrucciones de instalación, ejemplos y limitaciones de los modelos admitidos.
