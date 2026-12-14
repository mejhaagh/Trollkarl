using System.Collections.Immutable;
using System.Reflection;

namespace Trollkarl.Model.Tests.Storage;

/// <summary>
/// Creates a record in which every field differs from its empty value, by calling each record's primary constructor
/// through reflection. Each string is the hash code of its own path in the record, so a value that ends up in the
/// wrong field is noticed too. Each number is one more than its item's position in the enclosing collection, so
/// dictionary keys are distinct and ids elsewhere refer to existing entries.
/// </summary>
internal static class MockRecord
{
    private const int DefaultCollectionSize = 2;

    public static T Create<T>()
        => (T)Create(typeof(T), typeof(T).Name, 1);

    private static object Create(Type type, string path, int number)
        => type switch
        {
            _ when type == typeof(string) => path.GetHashCode().ToString(),
            _ when type == typeof(bool) => true,
            _ when type == typeof(int) => number,
            { IsGenericType: true } when type.GetGenericTypeDefinition() == typeof(ImmutableHashSet<>)
                => CreateSet(type.GetGenericArguments()[0], path),
            { IsGenericType: true } when type.GetGenericTypeDefinition() == typeof(ImmutableDictionary<,>)
                => CreateDictionary(type.GetGenericArguments()[0], type.GetGenericArguments()[1], path),
            _ => CreateRecord(type, path, number),
        };

    private static object CreateSet(Type itemType, string path)
    {
        var items = CreateItems(itemType, index => Create(itemType, $"{path}[{index}]", index + 1));
        return CreateRange(typeof(ImmutableHashSet), items, itemType);
    }

    private static object CreateDictionary(Type keyType, Type valueType, string path)
    {
        var pairType = typeof(KeyValuePair<,>).MakeGenericType(keyType, valueType);
        var pairs = CreateItems(pairType, index => Activator.CreateInstance(
            pairType,
            Create(keyType, $"{path}.Keys[{index}]", index + 1),
            Create(valueType, $"{path}[{index}]", index + 1))!);
        return CreateRange(typeof(ImmutableDictionary), pairs, keyType, valueType);
    }

    private static object CreateRecord(Type type, string path, int number)
    {
        var constructor = PrimaryConstructorOf(type);
        object[] arguments = constructor
            .GetParameters()
            .Select(parameter => Create(parameter.ParameterType, $"{path}.{parameter.Name}", number))
            .ToArray();
        return constructor.Invoke(arguments);
    }

    private static Array CreateItems(Type itemType, Func<int, object> createItem)
    {
        var items = Array.CreateInstance(itemType, DefaultCollectionSize);
        Array.Copy(Enumerable.Range(0, DefaultCollectionSize).Select(createItem).ToArray(), items, DefaultCollectionSize);
        return items;
    }

    private static object CreateRange(Type factory, Array items, params Type[] typeArguments)
        => factory
            .GetMethods()
            .Single(method => method.Name == "CreateRange" && method.GetParameters().Length == 1)
            .MakeGenericMethod(typeArguments)
            .Invoke(null, [items])!;

    private static ConstructorInfo PrimaryConstructorOf(Type type)
        => type
            .GetConstructors()
            .Where(constructor => constructor.GetParameters().All(parameter => parameter.ParameterType != type))
            .MaxBy(constructor => constructor.GetParameters().Length)
            ?? throw new InvalidOperationException($"Add a way to create a filled {type.Name}.");
}
