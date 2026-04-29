using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UAPT.UI;

namespace GMS
{
    public class TitleUI : MonoBehaviour
    {
        [SerializeField] private RectTransform _targetRect;
        [SerializeField] private TextMeshProUGUI _targetText;
        [SerializeField] private RectTransform _settingUI;

        public float startPosition;
        public float endPosition;
        public float time;

        public string tutorialSceneName;
        public string inSceneName;

        public Color startColor;
        public Color endColor;

        private void Awake()
        {
            FixedScreen.FixedScreenSet();
            PlayerPrefs.SetFloat("Time", 0);

        }

        public void SettingUIActive()
        {
            _settingUI.gameObject.SetActive(true);
        }

        public void Hide()
        {
            _settingUI.gameObject?.SetActive(false);
        }

        public void SizeUp()
        {
            _targetText.DOColor(endColor, time);
            _targetRect.DOScale(endPosition, time);
        }

        public void SizeDown()
        {
            _targetText.DOColor(startColor, time);
            _targetRect.DOScale(startPosition, time);
        }

        public void SceneChange()
        {
            if (SaveDataManager.Instance.isFirst)
            {
                SceneManager.LoadScene(tutorialSceneName);
                SaveDataManager.Instance.isFirst = false;
            }
            else
            {
                SceneManager.LoadScene(inSceneName);
            }
        }

        public void GameEixt()
        {
            Application.Quit();
        }
    }
}
