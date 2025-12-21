using UnityEngine;

public class DistractionRobotPlayerDetector : MonoBehaviour
{
    [SerializeField] DistractionRobot dr;
    void OnTriggerEnter(Collider other)
    {        
        dr.PlayerNearEnemy(other);
    }
}
