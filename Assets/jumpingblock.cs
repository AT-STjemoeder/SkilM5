using UnityEngine;

public class jumpingblock : MonoBehaviour
{
    [SerializeField] Transform Block;
    [SerializeField] Vector3 gravityBegin = new Vector3(0, -1, 0);
    [SerializeField] Vector3 velocityBegin = new Vector3(0, 3, 0);
    float ybegin;
    Vector3 velocity;
    Vector3 gravity;
    enum State {ground, airborne }
    State mystate = State.ground;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ybegin = Block.position.y;
        velocity = velocityBegin;
    }

    // Update is called once per frame
    void Update()
    {
        if (mystate == State.ground) 
        { 
            velocity = Vector3.zero;
            gravity = Vector3.zero;
            if (Input.GetKeyDown(KeyCode.Space))
            {
                velocity = velocityBegin;
                gravity = gravityBegin;
                mystate = State.airborne;
            }
        }
        if (mystate == State.airborne) 
        {
            if(Block.position.y  < ybegin)
            {
                mystate = State.ground;
                velocity = Vector3.zero;
                gravity = Vector3.zero;


            }
        }
        Block.position += velocity * Time.deltaTime;
        velocity += gravity * Time.deltaTime;
    }
}
