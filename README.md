# decode-cbor

A command-line utility that decodes Base64-encoded CBOR data in the `rawData` field of JSON records and saves the result as a human-readable JSON file.

## Purpose

ATD device data files contain a `rawData` field encoded as Base64 CBOR. This utility decodes that field and replaces it with a plain JSON object, making the data easy to read and inspect.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Build

```bash
dotnet build
```

## Usage

```bash
dotnet run --project DecodeCbor.csproj -- --input <path-to-json-file>
```

Or using the short form:

```bash
dotnet run --project DecodeCbor.csproj -- -i <path-to-json-file>
```

## Output

The decoded file is saved to the `decode\` folder inside the project directory. The output filename is derived from the input filename with `_decode` appended before the extension.

**Example:**

| Input | Output |
|---|---|
| `c:\data\Raw_ATD_Data_EFD-00000_2025-10-06.json` | `decode\Raw_ATD_Data_EFD-00000_2025-10-06_decode.json` |
| `c:\data\data.json` | `decode\data_decode.json` |


## Input format

The utility accepts two JSON input formats:

- **JSON array** — a file containing a top-level array of records:
  ```json
  [
    { "rawData": "...", ... },
    { "rawData": "...", ... }
  ]
  ```

- **Concatenated / NDJSON** — a file containing multiple JSON objects without a wrapping array (the utility wraps them automatically):
  ```json
  { "rawData": "...", ... }
  { "rawData": "...", ... }
  ```

## Examples

Decode a single file:

```bash
dotnet run --project DecodeCbor.csproj -- --input "c:\Andersen\ind\Raw_ATD_Data_EFD-00000_2025-10-06.json"
```

Decode another file using the short flag:

```bash
dotnet run --project DecodeCbor.csproj -- -i "c:\Andersen\ind\data.json"
```
