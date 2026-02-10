using UnityEngine;

namespace Casino.Settings
{
    [CreateAssetMenu(fileName = "NewNPCSettings", menuName = "Casino/NPC Guest - settings")]
    public class NPCGuestSettings : ScriptableObject
    {
        [Header("💵 Финансовые параметры (WalletController)")]
        [Tooltip("Начальный бюджет гостя, с которым он входит в казино")]
        public int InitialBudget = 500;

        [Tooltip("Минимальный размер ставки, который гость готов делать")]
        public int MinBetLimit = 5;


        [Header("💧 Скорость роста потребностей (NeedsController)")]
        [Tooltip("Скорость роста Голода в секунду")]
        public float HungerRate = 0.5f;

        [Tooltip("Скорость роста желания в Туалет в секунду")]
        public float BladderRate = 0.8f;

        [Tooltip("Скорость роста Скуки в секунду")]
        public float BoredomRate = 2.0f;

        [Tooltip("Начальное значение Скуки при входе")]
        [Range(0f, 100f)]
        public float InitialBoredom = 50f;


        [Header("⏳ Параметры поведения")]
        [Tooltip("Максимальное время, которое гость готов стоять в очереди")]
        public int MaxPatience = 45;

        [Tooltip("Минимальная граница, которую гость готов преодолеть, чтобы найти цель")]
        public float SearchDistanceThreshold = 10f;

        [Tooltip("Максимальное время, которое гость готов провести в казино, если не проиграет/не насытится.")]
        public float MaxTimeInCasino = 1800f;

        [Tooltip("Максимальное время, которое гость готов провести в очереди.")]
        public float MaxTimeInQueue = 40f;


        [Header("🏃 Параметры Движения")]
        [Tooltip("Базовая скорость ходьбы.")]
        public float MoveSpeed = 3.5f;

        [Tooltip("Скорость поворота (градусы в секунду).")]
        public float AngularSpeed = 120f;
    }
}