using UnityEngine;

namespace GMS
{
    public class TreasureBoxClose : MonoBehaviour
    {
        public void Hide()
        {
            TreasureManager.Instance.Hide();
        }
    }
}
