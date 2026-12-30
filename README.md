# Nivaes.Serializer

Serializador binario para .NET. Genera el código de serialización y deserialización durante la compilación mediante un generador de código fuente incluido en el paquete NuGet.

## Paquetes

Instala **Nivaes.Serializer** para usar la biblioteca y su generador integrado. `Nivaes.Serializer.SourceGenerator` es un proyecto interno del repositorio y no se publica como paquete NuGet independiente.

## Características

- Serializa, deserializa y clona modelos con una API sencilla.
- Genera código para clases y estructuras anotadas con `[SerializeModel]`.
- Admite tipos primitivos, enumeraciones, arreglos, colecciones y otros modelos serializables.
- Admite referencias anidadas y circulares, además de tipos unión.
- Permite excluir propiedades con `[SerializeIgnore]`.
- Incluye sobrecargas para el despacho dinámico por identificador o tipo registrado.

## Instalación

Agrega el paquete NuGet al proyecto:

```bash
dotnet add package Nivaes.Serializer
```

El proyecto consumidor debe tener como destino `net11.0`.

## Uso rápido

Anota el modelo con `[SerializeModel]`. El generador crea la implementación necesaria durante la compilación:

```csharp
using Nivaes.Serializer;

var person = new Person { Name = "Ada", Age = 36 };

ReadOnlySpan<byte> data = SerializerModel.Serialize(person);
Person? copy = SerializerModel.Deserialize<Person>(data);
Person? clone = SerializerModel.Clone(person);

[SerializeModel]
public class Person
{
	public required string Name { get; set; }
	public int Age { get; set; }
}
```

## Serialización dinámica

Para serializar un modelo cuyo tipo se conoce en tiempo de ejecución, regístralo antes de usar las sobrecargas dinámicas:

```csharp
uint id = SerializerModel.GetIdClass<Person>();
SerializerModel.Register<Person>();

object value = new Person { Name = "Ada", Age = 36 };
ReadOnlySpan<byte> data = SerializerModel.Serialize(id, value);
Person? copy = (Person?)SerializerModel.Deserialize(id, data);
```

También puedes despachar por tipo con `SerializerModel.Serialize(typeof(Person), value)` y `SerializerModel.Deserialize(typeof(Person), data)`. El modelo debe estar registrado en ambos casos. `GetIdClass<T>()` devuelve el identificador asociado al tipo; `GetIdClass(Type)` permite obtenerlo a partir de un `Type` en tiempo de ejecución.

## Selección de propiedades

Se serializan las propiedades públicas de instancia con getter y setter públicos, incluidas las heredadas. Para excluir una propiedad, usa `[SerializeIgnore]`:

```csharp
[SerializeModel]
public class Account
{
	public required string Name { get; set; }

	[SerializeIgnore]
	public string? TemporaryValue { get; set; }
}
```

Los tipos de las propiedades deben ser compatibles con el generador. Actualmente no se generan modelos anotados que sean genéricos o anidados. El generador informa de tipos de propiedad no compatibles y de miembros `required` excluidos mediante diagnósticos de compilación.

## Desarrollo

Para ejecutar las pruebas desde la raíz del repositorio:

```bash
dotnet test
```

## Integración continua

![CI](https://github.com/Nivaes/Nivaes.Serializer/workflows/CI/badge.svg) ![Build Release](https://github.com/Nivaes/Nivaes.Serializer/workflows/Build%20Release/badge.svg) [![Publish Release](https://github.com/Nivaes/Nivaes.Serializer/actions/workflows/publish_release.yaml/badge.svg)](https://github.com/Nivaes/Nivaes.Serializer/actions/workflows/publish_release.yaml)
