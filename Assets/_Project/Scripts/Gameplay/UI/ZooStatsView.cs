using _Project.Scripts.Gameplay.World;
using Reflex.Attributes;
using TMPro;
using UnityEngine;

namespace _Project.Scripts.Gameplay.UI
{
    public class ZooStatsView : MonoBehaviour
    {
        [SerializeField] private TMP_Text deadPreyCounter;
        [SerializeField] private TMP_Text deadPredatorCounter;

        private ZooStatsService _zooStatsService;

        [Inject]
        private void Inject(ZooStatsService zooStatsService)
        {
            _zooStatsService = zooStatsService;
        }

        private void Update()
        {
            deadPreyCounter.SetText("Dead PREY count: {0}", _zooStatsService.DeadPreyCount);
            deadPredatorCounter.SetText("Dead PREDATOR count: {0}", _zooStatsService.DeadPredatorCount);
        }
    }
}
