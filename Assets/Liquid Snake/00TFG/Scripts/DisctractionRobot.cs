using UnityEngine;

public class DisctractionRobot : MonoBehaviour
{
    [SerializeField] Transform player;
    Transform myTransform;
    BoxCollider myCollider;
    MeshRenderer myRenderer;
    Rigidbody myRigidbody;
    bool active;
    
    enum StateMachine { Entry, GetAway, Atention, SelfDestruct};
    StateMachine myState;
    StateMachine newState;

    void Start()
    {
        myTransform = GetComponent<Transform>();
        myCollider = GetComponent<BoxCollider>();
        myRenderer = GetComponent<MeshRenderer>();
        myRigidbody = GetComponent<Rigidbody>();
        
        myCollider.enabled = false;
        myRenderer.enabled = false;
        active = false;
    }
    
    void Update()
    {
        if (active)
        {
            if (myState != newState)
            {
                myState = newState;
                switch (myState)
                {
                    case StateMachine.Entry:
                        break;
                    case StateMachine.GetAway:
                        myCollider.enabled = true;
                        myRenderer.enabled = true;
                        myTransform.position = player.position + new Vector3(0,1,0);
                        break;
                    case StateMachine.Atention:
                        break;
                    case StateMachine.SelfDestruct:
                        break;
                    default:
                        break;
                }
            }
            else
            {
                switch (myState)
                {
                    case StateMachine.Entry:
                        break;
                    case StateMachine.GetAway:
                        if (Input.GetKeyDown(KeyCode.P))
                        {
                            newState = StateMachine.Atention;                            
                        }
                        else
                        {
                            Vector3 vel = myTransform.position - player.position;
                            myRigidbody.AddForce(vel.normalized * 0.4f);
                        }
                        break;
                    case StateMachine.Atention:
                        break;
                    case StateMachine.SelfDestruct:
                        break;
                    default:
                        break;
                }
            }
        }
        else
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                myState = StateMachine.Entry;
                newState = StateMachine.GetAway;
                active = true;
            }
        }
    }
}
