using System.Collections.Immutable;
using System.Reflection;

namespace Trollkarl.Model.Tests.Storage;

/// <summary>
/// Creates a record in which every field differs from its empty value, by calling each record's primary constructor
/// through reflection. Each string is the hash code of its own path in the record, so a value that ends up in the
/// wrong field is noticed too.
/// </summary>
internal static class MockRecord
{
    private const int DefaultCollectionSize = 2;

    public static T Create<T>()
        => (T)Create(typeof(T), typeof(T).Name);

    private static object Create(Type type, string path)
        => type switch
        {
            _ when type == typeof(string) => path.GetHashCode().ToString(),
            _ when type == typeof(bool) => true,
            _ when type == typeof(int) => 1,
            { IsGenericType: true } when type.GetGenericTypeDefinition() == typeof(ImmutableList<>)
                => CreateCollection(typeof(ImmutableList), type.GetGenericArguments()[0], path),
            { IsGenericType: true } when type.GetGenericTypeDefinition() == typeof(ImmutableHashSet<>)
                => CreateCollection(typeof(ImmutableHashSet), type.GetGenericArguments()[0], path),
            _ => CreateRecord(type, path),
        };

    private static object CreateCollection(Type factory, Type itemType, string path)
    {
        var items = Array.CreateInstance(itemType, DefaultCollectionSize);
        foreach (int index in Enumerable.Range(0, DefaultCollectionSize))
            items.SetValue(Create(itemType, $"{path}[{index}]"), index);

        return factory
            .GetMethods()
            .Single(method => method.Name == "CreateRange" && method.GetParameters().Length == 1)
            .MakeGenericMethod(itemType)
            .Invoke(null, [items])!;
    }

    private static object CreateRecord(Type type, string path)
    {
        var constructor = PrimaryConstructorOf(type);
        object[] arguments = constructor
            .GetParameters()
            .Select(parameter => Create(parameter.ParameterType, $"{path}.{parameter.Name}"))
            .ToArray();
        return constructor.Invoke(arguments);
    }

    private static ConstructorInfo PrimaryConstructorOf(Type type)
        => type
            .GetConstructors()
            .Where(constructor => constructor.GetParameters().All(parameter => parameter.ParameterType != type))
            .MaxBy(constructor => constructor.GetParameters().Length)
            ?? throw new InvalidOperationException($"Add a way to create a filled {type.Name}.");
}
