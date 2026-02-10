using System;

namespace Casino
{
    public class CasinoEventModel
    {
        public event Action StartPlacement;
        public event Action StopPlacement;

        public void InvokeStartPlacement()
        {
            StartPlacement?.Invoke();
        }

        public void InvokeStopPlacement()
        {
            StopPlacement?.Invoke();
        }
    }
}
