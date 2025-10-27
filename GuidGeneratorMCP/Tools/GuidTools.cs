using System.ComponentModel;
using ModelContextProtocol.Server;

namespace GuidGeneratorMCP.Tools;

[McpServerToolType]
public sealed class GuidTools
{
    [McpServerTool, Description("Generate a new GUID.")]
    public static string GenerateGuid()
    {
        return Guid.CreateVersion7().ToString();
    }

    [McpServerTool, Description("Generate multiple GUIDs.")]
    public static string[] GenerateMultipleGuids(int count)
    {
        var guids = new string[count];
        for (int i = 0; i < count; i++)
        {
            guids[i] = Guid.CreateVersion7().ToString();
        }
        return guids;
    }
}