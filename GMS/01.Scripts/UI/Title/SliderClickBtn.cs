using UnityEngine;
using UnityEngine.UI;

namespace GMS
{
    public class SliderClickBtn : MonoBehaviour
    {
        public Slider mySlider;
        public float count;

        public void UpdateSlider()
        {
            mySlider.value += count;
        }


    }
}
