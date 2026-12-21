// AI-assisted: written with Codex: tests for the saved settings; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using NUnit.Framework;
using UnityEngine;
using WhereIsDave.UI;

namespace WhereIsDave.Tests
{
    public sealed class GamePreferencesTests
    {
        [Test] public void PreferencesClampAndReload()
        {
            string[] keys={"WhereIsDave.Volume","WhereIsDave.LookScale","WhereIsDave.FullScreen"};
            float music=GamePreferences.Music,effects=GamePreferences.Effects;
            var had=new[]{PlayerPrefs.HasKey(keys[0]),PlayerPrefs.HasKey(keys[1]),PlayerPrefs.HasKey(keys[2])};
            float volume=PlayerPrefs.GetFloat(keys[0]);
            float look=PlayerPrefs.GetFloat(keys[1]);
            int screen=PlayerPrefs.GetInt(keys[2]);
            try
            {
                GamePreferences.Apply(-1,.4f,3,4,true);
                GamePreferences.ApplySaved();
                Assert.AreEqual(0,GamePreferences.Volume);
                Assert.AreEqual(0,AudioListener.volume);
                Assert.AreEqual(.4f,GamePreferences.Music);
                Assert.AreEqual(1,GamePreferences.Effects);
                Assert.AreEqual(GamePreferences.MaxLook,GamePreferences.LookScale);
                Assert.IsTrue(GamePreferences.FullScreen);
            }
            finally
            {
                PlayerPrefs.SetFloat("WhereIsDave.Music",music);
                PlayerPrefs.SetFloat("WhereIsDave.Effects",effects);
                if(had[0])PlayerPrefs.SetFloat(keys[0],volume);else PlayerPrefs.DeleteKey(keys[0]);
                if(had[1])PlayerPrefs.SetFloat(keys[1],look);else PlayerPrefs.DeleteKey(keys[1]);
                if(had[2])PlayerPrefs.SetInt(keys[2],screen);else PlayerPrefs.DeleteKey(keys[2]);
                PlayerPrefs.Save();
                GamePreferences.ApplySaved();
            }
        }
    }
}
