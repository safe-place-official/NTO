using UnityEngine;
using UnityEngine.SceneManagement;

namespace RadiationSim.MainMenu
{
    public class ChangeScenes : MonoBehaviour
    {
        public void ChangeScenesFunc(int buildIndex)
        {
            SceneManager.LoadScene(buildIndex);
        }
    }
}