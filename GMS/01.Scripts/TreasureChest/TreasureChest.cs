using BIS.Inputs;
using UnityEngine;

namespace GMS
{
    public class TreasureChest : MonoBehaviour, IInteraction
    {
        [SerializeField] private Sprite _openSprite;
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Animator _animator;
        [SerializeField] private PlayerInputSO _inputSO;
        private bool _isOpen = false;

        public void Show()
        {
            TreasureManager.Instance.Show();
            _spriteRenderer.sprite = _openSprite;
        }

        public void Interaction()
        {
            if (_isOpen) return;
            
            _inputSO.SetActiveConsole(BIS.Define.EInputType.Player, false);

            _animator.Play("BoxOpen");
            //CISSoundManager.Instance.PlaySound("OpenDoor");

            _isOpen = true;
        }

        private void Update()
        {
   
        }
    }
}
