// AI-assisted: written with Codex: saved volume, camera and screen settings; later changed with Claude (Opus 5.5). See Docs/prompt_log.md.
using UnityEngine;

namespace WhereIsDave.UI
{
    public static class GamePreferences
    {
        const string VolumeKey="WhereIsDave.Volume";
        const string MusicKey="WhereIsDave.Music";
        const string EffectsKey="WhereIsDave.Effects";
        const string LookKey="WhereIsDave.LookScale";
        const string ScreenKey="WhereIsDave.FullScreen";
        public const float MinLook=.4f, MaxLook=2f;
        public static float Volume {get;private set;}=1;
        /// <summary>Music and effects have their own level under the master volume.</summary>
        public static float Music {get;private set;}=1;
        public static float Effects {get;private set;}=1;
        public static float LookScale {get;private set;}=1;
        public static bool FullScreen {get;private set;}

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void ApplySaved()
        {
            Volume=Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey,1));
            Music=Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey,1));
            Effects=Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey,1));
            LookScale=Mathf.Clamp(PlayerPrefs.GetFloat(LookKey,1),MinLook,MaxLook);
            FullScreen=PlayerPrefs.GetInt(ScreenKey,Screen.fullScreen?1:0)!=0;
            AudioListener.volume=Volume;
            if(!Application.isEditor)Screen.fullScreen=FullScreen;
        }

        public static void Apply(float volume,float music,float effects,float lookScale,bool fullScreen)
        {
            Music=Mathf.Clamp01(music);
            Effects=Mathf.Clamp01(effects);
            PlayerPrefs.SetFloat(MusicKey,Music);
            PlayerPrefs.SetFloat(EffectsKey,Effects);
            Volume=Mathf.Clamp01(volume);
            LookScale=Mathf.Clamp(lookScale,MinLook,MaxLook);
            FullScreen=fullScreen;
            PlayerPrefs.SetFloat(VolumeKey,Volume);
            PlayerPrefs.SetFloat(LookKey,LookScale);
            PlayerPrefs.SetInt(ScreenKey,FullScreen?1:0);
            AudioListener.volume=Volume;
            if(!Application.isEditor)Screen.fullScreen=FullScreen;
            PlayerPrefs.Save();
        }
    }
}
