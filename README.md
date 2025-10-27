![GUID Generator MCP Server Banner](Docs/github-header-banner.png)
# GUID Generator MCP Server

A Model Context Protocol (MCP) server that provides GUID generation tools. This server generates Version 7 GUIDs, which are time-ordered and ideal for use as database keys and distributed system identifiers.

## Features

This MCP server provides two tools:

- **generate_guid**: Generate a single Version 7 GUID
- **generate_multiple_guids**: Generate multiple Version 7 GUIDs at once

### Why Version 7 GUIDs?

Version 7 GUIDs combine the benefits of:
- Time-based ordering (useful for database indexing)
- High entropy random components (ensuring uniqueness)
- Better database performance compared to random UUIDs

## Requirements

- .NET 9.0 SDK or later

## Running the Server

To run the server manually:

```bash
dotnet run --project GuidGeneratorMCP/GuidGeneratorMCP.csproj
```

## Configuration

### Claude Code

To use this server with Claude Code, add the following configuration to your Claude Code settings:

**File: `~/.config/claude-code/config.json`** (Linux/macOS) or `%APPDATA%\claude-code\config.json` (Windows)

```json
{
  "mcpServers": {
    "guid-generator": {
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "/absolute/path/to/GuidGeneratorMCP/GuidGeneratorMCP/GuidGeneratorMCP.csproj"
      ]
    }
  }
}
```

Replace `/absolute/path/to/GuidGeneratorMCP` with the actual path to your project directory.

## Usage Examples

Once configured, you can use the tools through your MCP client:

### Generate a Single GUID

```
Can you generate a GUID for me?
```

The server will return a Version 7 GUID like: `018f3e7c-8f9a-7123-9abc-def012345678`

### Generate Multiple GUIDs

```
Generate 5 GUIDs for me
```

The server will return an array of 5 GUIDs:
```
[
  "018f3e7c-8f9a-7123-9abc-def012345678",
  "018f3e7c-8f9b-7234-abcd-ef0123456789",
  "018f3e7c-8f9c-7345-bcde-f01234567890",
  "018f3e7c-8f9d-7456-cdef-012345678901",
  "018f3e7c-8f9e-7567-def0-123456789012"
]
```

## Project Structure

```
GuidGeneratorMCP/
├── GuidGeneratorMCP/
│   ├── Program.cs              # MCP server configuration and startup
│   ├── Tools/
│   │   └── GuidTools.cs        # GUID generation tool implementations
│   └── GuidGeneratorMCP.csproj # Project file
└── README.md                   # This file
```

## Technical Details

### Dependencies

- **ModelContextProtocol** (v0.4.0-preview.3): Core MCP server functionality
- **Microsoft.Extensions.Hosting** (v9.0.10): Host infrastructure for the server
- **Microsoft.AspNetCore.OpenApi** (v9.0.2): OpenAPI support

### Transport

This server uses the stdio transport mechanism, which means it communicates via standard input/output streams. This makes it easy to integrate with various MCP clients without requiring network configuration.

## Development

To modify or extend the server:

1. Add new tools to `Tools/GuidTools.cs` or create new tool classes
2. Mark tool methods with `[McpServerTool]` and `[Description]` attributes
3. Rebuild the project with `dotnet build`

Example of adding a new tool:

```csharp
[McpServerTool, Description("Generate a GUID in uppercase format.")]
public static string GenerateUppercaseGuid()
{
    return Guid.CreateVersion7().ToString().ToUpperInvariant();
}
```