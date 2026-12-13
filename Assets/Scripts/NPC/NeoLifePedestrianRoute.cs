using UnityEngine;

namespace NeoLife.NPC
{
    public sealed class NeoLifePedestrianRoute : MonoBehaviour
    {
        [SerializeField] private Transform[] sidewalkPoints;
        [SerializeField] private bool loop = true;
        public int PointCount => sidewalkPoints == null ? 0 : sidewalkPoints.Length;
        public bool Loops => loop;
        public Transform GetPoint(int index)
        {
            if (sidewalkPoints == null || sidewalkPoints.Length == 0) return null;
            int safe = loop ? (index % sidewalkPoints.Length + sidewalkPoints.Length) % sidewalkPoints.Length
                : Mathf.Clamp(index, 0, sidewalkPoints.Length - 1);
            return sidewalkPoints[safe];
        }
    }
}