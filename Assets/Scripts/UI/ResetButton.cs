using UnityEngine;
using UnityEngine.SceneManagement;

namespace RadiationSim.UI
{
    /// <summary>
    /// Кнопка сброса — перезагружает текущую сцену.
    /// Вешается на UI.Button, вызывается через OnClick.
    /// </summary>
    public class ResetButton : MonoBehaviour
    {
        public void ResetScene()
        {
            Scene current = SceneManager.GetActiveScene();
            SceneManager.LoadScene(current.buildIndex);
        }
    }
}