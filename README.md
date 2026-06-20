# FiVi — File Viewer (Console)

**Author:** M. Emre TURHAN (meturhan@hotmail.com)  
**Year:** ~2008–2009  
**Language:** C# (.NET 2.0)  
**Platform:** Console Application

## Overview

FiVi (**Fi**le **Vi**ewer) is a C# console application that reads and displays formatted records from structured binary data files. It uses the `Format_Oku` class (borrowed from [RaFiGe](https://github.com/meturhan/rafige-random-generator)) to parse the format specification, then seeks to the requested record and displays each field's value in both decoded text and hexadecimal form.

## How It Works

### Command-Line Usage
```
FiVi.exe <format_file> <data_file> <record_index>
```

| Argument | Description |
|----------|-------------|
| `format_file` | Path to the format specification text file |
| `data_file` | Path to the binary data file |
| `record_index` | Zero-based index of the record to view |

### Format Specification

CSV-like format file where each line defines a field:
```
Gamer,String,10,4-6,"******"
Score,Integer,5,10000-1000000
Date,String,10,"2008****##"
```

Each field: `Name,Type,Size,Range,Pattern`

### Reading Algorithm

1. **Parse format file** using `RaFiGe.Format_Oku.oku()` which returns a `string[,]` matrix
2. **Calculate total record size** by summing all field sizes
3. **Seek** to the target record: `record_index * record_size`
4. **Read the entire record** into a byte array in one shot
5. **Extract each field** by slicing the byte array at the appropriate offsets:
   - **String fields**: Convert each byte to a char using `Array.ConvertAll<byte, char>`, display as a string, and also show hex representation
   - **Integer fields**: Use unsafe code with a `void*` / `int*` pointer cast to reinterpret the byte array as an integer, display both decimal and hex values

### Unsafe Code Note

The integer field extraction uses C# unsafe code (`unsafe` context with pointers). The byte array is pinned with `fixed`, then a pointer to the first byte is cast to `int*` to read the raw binary integer value. This requires the `/unsafe` compiler flag.

## Key Classes

### Format_Oku (`Format_Oku.cs`)
Inherited from the RaFiGe namespace. Reads a format file and returns a 2D string matrix with field definitions.

**Methods:**
- `oku(string dosya_adi)` — Reads format file, returns `string[,]` with fields: name, type, size, range, pattern

### Program (`Program.cs`)
Main entry point with the following flow:
1. Parse format file
2. Read target record into byte array
3. For each field, extract bytes and display as text + hex
4. Close file stream

## Example

```
FiVi.exe format_file.txt data_file.dat 0
```

Output for a "Gamer" field:
```
Player123
48-65-6C-6C-6F...
```

## How to Build

Open `FiVi.sln` in Visual Studio 2005/2008 or later. Build with the `/unsafe` flag enabled (Project Properties → Build → Allow unsafe code). Target framework: .NET 2.0.

## See Also

- [rafige-random-generator](https://github.com/meturhan/rafige-random-generator) — Generates the data files FiVi reads; source of the `Format_Oku` class
- [dosya-oku-reader](https://github.com/meturhan/dosya-oku-reader) — C++ equivalent of this file reader
- [dosya-1-generator](https://github.com/meturhan/dosya-1-generator) — C++ data file generator
