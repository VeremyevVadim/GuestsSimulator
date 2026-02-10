using UnityEngine;

namespace Casino.Settings
{
    [CreateAssetMenu(fileName = "InteractibleObjectSettings", menuName = "Casino/Interactible object/Settings")]
    public class InteractableObjectSettings : ScriptableObject
    {
        [Tooltip("Цена за использование")]
        public int Cost = 0;

        [Tooltip("Время, в течении которого НИП будет использовать сервис")]
        public float ServiceDurationSeconds = 5f;

        [Tooltip("Максимальное количество человек в очереди")]
        public int MaxQueueSize = 3;

        [Tooltip("Кол-во очков нужды, которое будет восстановлено")]
        public int NeedRefillAmount = 100;
    }
}
