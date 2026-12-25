using System.ComponentModel;
using System.Net.NetworkInformation;
using ModelContextProtocol.Server;

[McpServerToolType]
public static class EchoTool
{
  [McpServerTool, Description("Echoes the message to stdout")]
  public static string Echo(string message) => $"Hello from C#: {message}";

  [McpServerTool, Description("Echoes the reversed message to stdout")]
  public static string ReverseEcho(string message) => new string(message.Reverse().ToArray());
}