using System.Collections.Generic;
using UnityEngine;

namespace LiquidSnake.Enemies
{
    public class Waypoint : MonoBehaviour
    {
        [Header("Waypoint Settings")]
        public GameObject nextWaypoint;   // The next waypoint in the path
        public float waitingTime = 1f;    // Time to wait at the waypoint

        [Header("Rotation Settings")]
        public List<Vector3> rotations = new List<Vector3> {
            new Vector3(0f, -45f, 0f),
            new Vector3(0f, 90f, 0f),
            new Vector3(0f, -45f, 0f)
        };   // List of rotations in degrees (Vector3 format)

        [Header("Gizmo Settings")]
        public Color gizmoColor = Color.green;  // Color of the waypoint's forward arrow
        public float gizmoArrowLength = 1f;     // Length of the forward arrow
        public float verticalOffset = 1f;      // Height from which we wish to draw the arrow 

        // Draw Gizmos in the editor to visualize the waypoint and its forward direction
        private void OnDrawGizmos()
        {
            // Set the Gizmo color
            Gizmos.color = gizmoColor;

            // Draw an arrow to indicate the forward direction of the waypoint
            DrawArrow(transform.position, transform.forward, gizmoArrowLength);
        }

        // Utility method to draw an arrow using Gizmos
        private void DrawArrow(Vector3 position, Vector3 direction, float length)
        {
            Vector3 pos = position + Vector3.up * verticalOffset;
            Gizmos.DrawRay(pos, direction * length);
            Vector3 right = Quaternion.LookRotation(direction) * Quaternion.Euler(0, 150, 0) * Vector3.forward;
            Vector3 left = Quaternion.LookRotation(direction) * Quaternion.Euler(0, -150, 0) * Vector3.forward;
            Gizmos.DrawRay(pos + direction * length, right * 0.25f);
            Gizmos.DrawRay(pos + direction * length, left * 0.25f);
        }
    }

} // namespace LiquidSnake.Enemies
