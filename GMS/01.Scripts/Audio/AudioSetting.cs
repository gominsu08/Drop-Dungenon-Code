using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace GMS
{
    public class AudioSetting : MonoBehaviour
    {
        [SerializeField] private Slider _masterVolumSlider;
        [SerializeField] private Slider _musicVolumSlider;
        [SerializeField] private Slider _vfxVolumSlider;

        private void Start()
        {

            _vfxVolumSlider.onValueChanged.AddListener((value) =>
            {
                SoundManager.Instance.VolumeSetSFX(value);
            });

            _musicVolumSlider.onValueChanged.AddListener((value) =>
            {
                SoundManager.Instance.VolumeSetMusic(value);

            });

            _masterVolumSlider.onValueChanged.AddListener((value) =>
            {
                SoundManager.Instance.VolumeSetMaster(value);

            });
        }

    }
}
