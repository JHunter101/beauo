using Beauo.Collections;
using Beauo.Components;
using Beauo.Primitives;
using Beauo.Random;
using Beauo.Serialization;
using Beauo.State;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Beauo.Tests;

[TestClass]
public sealed class AssemblyTypeForwardingTests
{
    [TestMethod]
    public void MovedPublicTypesAreForwardedFromBeauoAssembly()
    {
        Type[] forwardedTypes = typeof(BeauoReactiveComponent).Assembly.GetForwardedTypes();
        Type[] expectedTypes =
        [
            typeof(Bag<>),
            typeof(Deck<>),
            typeof(CodeRegistry<>),
            typeof(ICodeDisplayable),
            typeof(SmartEnum<>),
            typeof(IRandomSource),
            typeof(RandomSourceExtensions),
            typeof(SeededRandom),
            typeof(SmartEnumJsonConverterFactory),
            typeof(IStateNotifier),
            typeof(IStatePersistence<>),
            typeof(PersistedStorePayload<>),
            typeof(LogEntry),
            typeof(ObservableStore<>),
            typeof(PendingItem<,>)
        ];

        foreach (Type expectedType in expectedTypes)
        {
            CollectionAssert.Contains(forwardedTypes, expectedType);
        }
    }
}
