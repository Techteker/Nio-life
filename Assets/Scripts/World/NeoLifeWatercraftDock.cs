using UnityEngine;

namespace NeoLife.World
{
    /// <summary>Dock marker for boat parking, boarding and safe disembark placement.</summary>
    public sealed class NeoLifeWatercraftDock : MonoBehaviour
    {
        [SerializeField] private string dockId = "neo_city_marina";
        [SerializeField] private string displayName = "Neo City Marina";
        [SerializeField] private Transform boardingPoint;
        [SerializeField] private Transform[] connectedDocks;

        public string DockId => dockId;
        public string DisplayName => displayName;
        public Transform BoardingPoint => boardingPoint != null ? boardingPoint : transform;
        public int ConnectionCount => connectedDocks == null ? 0 : connectedDocks.Length;

        public Transform GetConnection(int index)
        {
            if (connectedDocks == null || index < 0 || index >= connectedDocks.Length) return null;
            return connectedDocks[index];
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.2f, 0.85f, 0.95f, 1f);
            Gizmos.DrawWireSphere(BoardingPoint.position, 1f);
            if (connectedDocks == null) return;
            foreach (Transform dock in connectedDocks)
                if (dock != null) Gizmos.DrawLine(BoardingPoint.position, dock.position);
        }
    }
}