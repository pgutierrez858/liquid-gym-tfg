using UnityEngine;

public class DistractionRobot : MonoBehaviour
{
    [SerializeField] Transform player;
    Transform myTransform;
    BoxCollider myCollider;    
    MeshRenderer myRenderer;
    Rigidbody myRigidbody;   
    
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
        myState = StateMachine.Entry;
        newState = StateMachine.Entry;
    }
    
    void Update()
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
                    break;
                case StateMachine.Atention:
                    Debug.Log("Call Enemy Attention");
                    //Llamar la atencion
                    newState = StateMachine.GetAway;
                    break;
                case StateMachine.SelfDestruct:
                    myCollider.enabled = false;
                    myRenderer.enabled = false;
                    newState = StateMachine.Entry;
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
                    if (Input.GetKeyDown(KeyCode.P))
                    {
                        myState = StateMachine.Entry;
                        newState = StateMachine.GetAway;
                        myTransform.position = player.position + new Vector3(0, 1, 0);
                    }
                    break;
                case StateMachine.GetAway:
                    Vector3 vel = myTransform.position - player.position;
                    myRigidbody.AddForce(vel.normalized * 0.4f);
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

    //Metodo al que se llama si el jugador se acerca a un enemigo
    public void PlayerNearEnemy(Collider other)
    {        
        if (myState == StateMachine.GetAway && other.tag == "Enemy")
        {
            newState = StateMachine.Atention;
        }
    }

    //Metodo al que se llama si el robot distractor tiene un enemigo cerca
    void OnTriggerEnter(Collider other)
    {
        if (myState == StateMachine.GetAway && other.tag == "Enemy")
        {
            newState = StateMachine.SelfDestruct;            
        }
    }
}
