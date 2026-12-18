using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class btnTransition : MonoBehaviour
{
#if UNITY_EDITOR
    [SerializeField] private UnityEditor.SceneAsset sceneToLoadAsset;
#endif

    [SerializeField] private string sceneToLoadName;

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (sceneToLoadAsset != null)
        {
            sceneToLoadName = sceneToLoadAsset.name;
        }
    }
#endif

    public void LoadScene()
    {
        if (string.IsNullOrWhiteSpace(sceneToLoadName))
        {
            Debug.LogWarning("No scene has been assigned to btnTransition.", this);
            return;
        }

        SceneManager.LoadScene(sceneToLoadName);
    }

    public void Quit()
    {
        AudioManger.instance.musicSource.Stop();
        AudioManger.instance.musicSource.Play();
#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#endif
        Application.Quit();
    }
}
