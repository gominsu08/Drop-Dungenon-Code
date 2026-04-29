using BIS.Inputs;
using UnityEngine;

namespace GMS
{
    public class Shop : MonoBehaviour, IInteraction
    {
        [SerializeField] private ShopManager _shopManager;
        [SerializeField] private PlayerInputSO _inputSO;

        public void Show()
        {
            _shopManager.Show();
            _inputSO.SetActiveConsole(BIS.Define.EInputType.Player, false);
        }

        public void Interaction()
        {
            Show();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.U))
            {
                Interaction();
            }
        }

    }
}
