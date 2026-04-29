using UnityEngine;

namespace GMS
{
    public class SoundFeedback : MonoBehaviour
    {
        [SerializeField] private SoundSo _soundSo;

        public void SoundPlay()
        {
            //CISSoundManager.Instance.PlaySound(_soundSo.soundName);
        }
    }
}
