using TMPro;
using UnityEngine;

namespace UI
{
    public class OutlineTextCopy : MonoBehaviour
    {
        [SerializeField] private TMP_Text targetText;
        [SerializeField] private TMP_Text outlineText;

        private void Update()
        {
            outlineText.text = targetText.text;
        }
    }
}