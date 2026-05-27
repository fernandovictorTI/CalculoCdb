using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace CalculoCDB.Application;

[ExcludeFromCodeCoverage]
public static class ApplicationAssemblyReference
{
    public static readonly Assembly Assembly = typeof(ApplicationAssemblyReference).Assembly;
}
