# LazyDataReader

[![NuGet](https://img.shields.io/nuget/v/budul.LazyDataReader.svg)](https://www.nuget.org/packages/budul.LazyDataReader)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

XML reader on top of `XmlSerializer` that copes with files not matching the schema strictly: missing or additional namespaces, unknown attributes and decimal commas.

## Installation

```
dotnet add package budul.LazyDataReader
```

Target framework: net10.0.

## Usage

```csharp
using LazyDataReader;

// Ignore the namespaces of the file, map all elements to the namespace of the class
var railML = Reader.GetFromFile<RailML2.RailML>(
    path: "Example.xml",
    classNamespace: "http://www.railml.org/schemas/2013");

// Keep selected foreign namespaces
var netex = Reader.GetFromFile<NeTEx.Light.PublicationDeliveryStructure>(
    path: "Line.xml",
    classNamespace: "http://www.netex.org.uk/netex",
    additionalNamespaces: ["http://www.opengis.net/gml/3.2"]);

// Remove unknown markup before deserialization
var custom = Reader.GetFromFile<RailML2.RailML>(
    path: "Custom.xml",
    classNamespace: "http://www.railml.org/schemas/2013",
    removalPatterns: @"xsi:type=""rhb[^""]*""");

// Decimal commas between digits
var rinf = Reader.GetFromFile<RINF.RINFData>(
    path: "Rinf.xml",
    replaceCommaInNumbers: true);

// From text instead of file
var data = Reader.GetFromText<MyType>(xml);
```

| Parameter | Effect |
|---|---|
| `classNamespace` | Namespace of the target class. All elements of the file are read as if they were in this namespace, attributes get none. Without it, namespaces are ignored completely. |
| `additionalNamespaces` | Namespaces of the file that are kept unchanged. |
| `removalPatterns` | Regular expressions applied to every start tag (markup beginning with `<`), matches are removed. |
| `replaceCommaInNumbers` | Replaces every comma between two digits with a dot, in the whole document including text and attribute values. |
| `encoding` | Detected automatically (UTF.Unknown) if omitted. |

## Migration

### 2.x to 3.0.0

- `netstandard2.0` and `netstandard2.1` are no longer supported, the package targets net10.0 only. Stay on 2.x for older targets.
- DTD processing is ignored and external resolvers are disabled. Files with a `<!DOCTYPE>` are read without evaluating it.
- Read errors are reported as `InvalidDataException` instead of `ApplicationException`.

## Build and test

```
dotnet build
dotnet test
```

Requires Visual Studio 2026 or the .NET 10 SDK (see `global.json`). Tests run on xUnit v3 with Microsoft.Testing.Platform.

## License

MIT, see [LICENSE](LICENSE).
