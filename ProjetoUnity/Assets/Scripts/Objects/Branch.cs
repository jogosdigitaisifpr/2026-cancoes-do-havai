using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Branch : MonoBehaviour
{
    public List<Branch> Branches = new List<Branch>();
    private Collider2D playerCol;
    void Start()
    {
        playerCol = PathFinder.instance.playerCol;
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(col == playerCol)
        {
            PathFinder.playerBranch = this;
            PathFinder.lastBranch = this;
        }
        if(col.gameObject.tag == "Cat")
        {
            if(col.gameObject.GetComponent<Cat>())
                col.gameObject.GetComponent<Cat>().actualBranch = this;
            if(col.gameObject.GetComponent<Kitten>())
                col.gameObject.GetComponent<Kitten>().actualBranch = this;
        }
        if (col.gameObject.tag == "Rat")
        {
            col.gameObject.GetComponent<Rat>().actualBranch = this;
        }
    }

    void OnTriggerExit2D(Collider2D col)
    {
        if(col.gameObject.tag == "Rat")
        {
            col.gameObject.GetComponent<Rat>().actualBranch = null;
        }
        if(col == playerCol)
        {
            PathFinder.playerBranch = null;
        }
    }
}
