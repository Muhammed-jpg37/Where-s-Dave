// AI-assisted: written with Claude (Opus 5.5): keeps the language model off during tests. See Docs/prompt_log.md.
using NUnit.Framework;
using WhereIsDave.Investigation;

namespace WhereIsDave.Tests
{
    /// <summary>Automated runs never start the local language model; tests plug in their own replies. The intro would stop time, so it is off too.</summary>
    [SetUpFixture]
    public sealed class NoLocalModelInTests
    {
        [OneTimeSetUp] public void Off() => LocalDialogue.Enabled = WhereIsDave.UI.StoryIntro.Enabled = false;
        [OneTimeTearDown] public void On() => LocalDialogue.Enabled = WhereIsDave.UI.StoryIntro.Enabled = true;
    }
}
