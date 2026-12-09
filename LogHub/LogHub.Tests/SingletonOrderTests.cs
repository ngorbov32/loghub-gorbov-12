using LogHub.Core.Configuration;
using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace LogHub.Tests;

public sealed class AlphabeticalOrderer : ITestCaseOrderer
{
    public IEnumerable<TTestCase> OrderTestCases<TTestCase>(
        IEnumerable<TTestCase> testCases)
        where TTestCase : ITestCase
    {
        return testCases.OrderBy(
            test => test.TestMethod.Method.Name,
            StringComparer.Ordinal);
    }
}

[TestCaseOrderer(
    "LogHub.Tests.AlphabeticalOrderer",
    "LogHub.Tests")]
public class SingletonOrderTests
{
    [Fact]
    public void A_ChangesGlobalState()
    {
        ClassicConfigService.Instance()
            .SetValue("order-profile", "file");

        Assert.Equal("file",
            ClassicConfigService.Instance()
                .GetValue("order-profile"));
    }

    [Fact(Skip = "Демонстрация зависимости тестов от глобального состояния Singleton")]
    public void B_ExpectsCleanState()
    {
        Assert.Null(
            ClassicConfigService.Instance()
                .GetValue("order-profile"));
    }
}
