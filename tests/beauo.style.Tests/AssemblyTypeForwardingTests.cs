using Beauo.Components.Core;
using Beauo.Services.Random;
using Beauo.Services.Serialization;
using Beauo.Services.State;
using Beauo.Types.Collections;
using Beauo.Types.Primitives;

namespace beauo.style.Tests;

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