using UnityEngine;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;

public class PathFinder : MonoBehaviour
{
    [NonSerialized] static public Branch playerBranch = null, lastBranch = null;
    public static PathFinder instance;
    public PolygonCollider2D playerCol;
    IDictionary<Branch, Branch> branchParents;

    void Awake()
    {
        instance = this;
    }

    public IList<Branch> FindShortestPath(Branch actual)
    {
        branchParents = new Dictionary<Branch,Branch>();
        IList<Branch> path = new List<Branch> ();
        Branch goal;
        goal = FindShortestPathBFS(actual, lastBranch);
        if(goal == actual)
        {
            return null;
        }

        Branch curr = goal;
        while (curr != actual)
        {
            path.Add(curr);
            curr = branchParents[curr];
        }
        return path;
    }

    Branch FindShortestPathBFS(Branch start, Branch finish)
    {
        //IList<Branch> jumpableBranchsOfCurrent = start.Branches;
        Queue<Branch> queue = new Queue<Branch>();
        HashSet<Branch> exploredBranchs = new HashSet<Branch>();
        queue.Enqueue (start);

        while(queue.Count != 0)
        {
            Branch currentBranch = queue.Dequeue();

            if(currentBranch == finish)
            {
                return currentBranch;
            }

            IList<Branch> walkableBranchs = currentBranch.Branches;
            
            foreach(Branch branch in walkableBranchs)
            {
                if (!exploredBranchs.Contains(branch))
                {
                    exploredBranchs.Add(branch);
                    branchParents.Add(branch, currentBranch);
                    queue.Enqueue(branch);
                }
            }
        }
        return start;
    }
}