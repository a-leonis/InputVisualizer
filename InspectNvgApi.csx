// Script to inspect nvgsharp API
#r "C:\Users\Kacey\.nuget\packages\nvgsharp\0.6.3\lib\netstandard2.0\NvgSharp.dll"

using System.Reflection;
using NvgSharp;

var asm = typeof(NvgContext).Module.Assembly;
var types = asm.GetTypes();

foreach (var t in types)
{
    Console.WriteLine("=== Type: " + t.Name + " ===");
    foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.Instance))
    {
        Console.WriteLine("  INST: " + m.Name);
    }
    foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.Static))
    {
        Console.WriteLine("  STAT: " + m.Name);
    }
}