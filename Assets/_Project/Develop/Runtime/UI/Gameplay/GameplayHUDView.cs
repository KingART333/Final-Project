using Assets._Project.Develop.Runtime.UI.CommonViews;
using TMPro;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class GameplayHUDView : MonoBehaviour
    {
        [field: SerializeField] public BarWithText BuildingHealth { get; private set; }
        [field: SerializeField] public TMP_Text Wave { get; private set; }
        [field: SerializeField] public TMP_Text Hint { get; private set; }
        [field: SerializeField] public TMP_Text Gold { get; private set; }
    }
}