using UnityEngine;
using UnityEngine.UI;
using RadiationSim.Visualization;

namespace RadiationSim.UI
{
    public class PauseButton : MonoBehaviour
    {
        public SimulationRunner Runner;
        public Image IconImage;
        public Sprite PauseSprite;
        public Sprite PlaySprite;

        void Update()
        {
            if (Runner == null || IconImage == null) return;
            IconImage.sprite = Runner.Paused ? PlaySprite : PauseSprite;
        }

        public void OnClick()
        {
            Runner.Paused = !Runner.Paused;
        }
    }
}