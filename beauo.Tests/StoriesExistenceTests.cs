using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace beauo.Tests;

[TestClass]
public class StoriesExistenceTests
{
    [TestMethod]
    public void AllPublicComponentsHaveStories()
    {
        string solutionRoot = Path.GetFullPath(Path.Combine("..", ""));
        string projectRoot = Path.Combine(solutionRoot, "beauo");
        IEnumerable<string> components = Directory.GetFiles(Path.Combine(projectRoot, "Components"), "*.razor", SearchOption.AllDirectories)
            .Select(p => Path.GetRelativePath(projectRoot, p).Replace("\', " / '))
            .Where(p => !p.Contains("/Internal/") && !p.Contains("\\Internal\\"))
            .ToList();

        string storiesRoot = Path.Combine(solutionRoot, "beauo.stories", "Stories");
        var stories = Directory.GetFiles(storiesRoot, "*.stories.razor", SearchOption.AllDirectories)
            .Select(p => Path.GetFileNameWithoutExtension(p).Replace(".stories", ""))
            .ToHashSet();

        var missing = components.Where(c =>
        {
            string file = Path.GetFileNameWithoutExtension(c);
            return !stories.Contains(file);
        }).ToList();

        missing.Count.ShouldBe(0, "Missing stories for components: " + string.Join(", ", missing));
    }
}