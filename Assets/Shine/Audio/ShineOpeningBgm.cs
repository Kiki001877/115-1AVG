using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public static class ShineOpeningBgm
{
    private static AudioSource source;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartForScene(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartForScene(scene);
    }

    private static void StartForScene(Scene scene)
    {
        if (scene.name != "Shine" || source != null)
            return;
        var clip = Resources.Load<AudioClip>("Shine/Sound/BGM/BGM1_Opening");
        if (clip == null)
        {
            Debug.LogWarning("Opening BGM1 could not be loaded.");
            return;
        }
        var player = new GameObject("Opening BGM1");
        SceneManager.MoveGameObjectToScene(player, scene);
        source = player.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = true;
        source.spatialBlend = 0f;
        source.clip = clip;
        foreach (var mixer in Resources.FindObjectsOfTypeAll<AudioMixer>())
        {
            if (mixer.name != "Shine AudioMixer")
                continue;
            var groups = mixer.FindMatchingGroups("BGM");
            if (groups.Length > 0)
                source.outputAudioMixerGroup = groups[0];
            break;
        }
        source.Play();
    }
}
