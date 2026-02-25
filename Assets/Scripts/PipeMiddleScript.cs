using UnityEngine;

public class PipeMiddleScript : MonoBehaviour
{
    public logicScript logic; 

    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<logicScript>();
    }

    private void OnTriggerEnter2D(Collider2D collision) 
    {
        if (collision.gameObject.layer == 3) 
        {
            logic.addScore(1);
        }
    }
}