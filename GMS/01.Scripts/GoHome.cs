using UnityEngine;
using UnityEngine.SceneManagement;

namespace GMS
{
    public class GoHome : MonoBehaviour, IInteraction
    {
        public void Interaction()
        {
            SceneManager.LoadScene("InNoTutorialGameScene");
        }
    }
}
