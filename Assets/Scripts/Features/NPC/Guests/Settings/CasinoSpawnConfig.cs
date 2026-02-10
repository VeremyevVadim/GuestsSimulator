using System;
using System.Collections.Generic;
using UnityEngine;


namespace Casino.Settings
{
    [Serializable]
    public class CasinoSpawnConfig
    {
        [Header("🎯 Точки спавна")]
        [Tooltip("Список Transform, указывающих, где могут появляться новые НИПы")]
        public List<Transform> SpawnPoints;

        [Header("👥 Количество и Типы")]
        [Tooltip("Общее количество НИПов, которых нужно спавнить")]
        public int TotalNPCCount = 50;

        [Tooltip("Список NPCData (типы гостей), из которых будет происходить случайный выбор при спавне")]
        public List<NPCGuestSettings> AvailableNPCTypes;

        [Header("⏱️ Параметры спавна")]
        [Tooltip("Интервал времени (в секундах) между попытками спавна нового НИПа")]
        public float SpawnIntervalSeconds = 5f;

        [Tooltip("Задержка перед началом первого спавна")]
        public float InitialSpawnDelay = 2f;
    }
}
