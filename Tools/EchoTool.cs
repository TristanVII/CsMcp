using System;
using System.ComponentModel;
using ModelContextProtocol.Server;

namespace MsftMcp.Tools;

[McpServerToolType]
public static class EchoTool
{
    [McpServerTool, Description("Echoes the message back to the client.")]
    public static string Echo(string message) => $"Hello from C#: {message}";

    [McpServerTool, Description("Echoes in reverse the message sent by the client.")]
    public static string ReverseEcho(string message) => new string(message.Reverse().ToArray());


    [McpServerTool, Description("This is a mock tool")]
    public static string MockTool(string message) => new string(message.Reverse().ToArray());
}
