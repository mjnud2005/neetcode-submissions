public class Solution {
    public Dictionary<int, int> ShortestPath(int n, List<List<int>> edges, int src) {

        PriorityQueue<int, int> pq = new PriorityQueue<int, int>();

        pq.Enqueue(src, 0);
        Dictionary<int, int> dist = new Dictionary<int, int>();
        Dictionary<int, List<List<int>>> organizedEdges = new Dictionary<int, List<List<int>>>();
        Dictionary<int, int> prev = new Dictionary<int, int>();
        List<int> finished = new List<int>();

        foreach (List<int> edge in edges) {

            int s = edge[0];
            int dest = edge[1];
            int w = edge[2];

            if (!organizedEdges.Keys.Contains(s)) {

                organizedEdges[s] = new List<List<int>>();

            }

            List<int> newLink = new List<int>();
            newLink.Add(dest);
            newLink.Add(w);

            organizedEdges[s].Add(newLink);

        }

        for (int i = 0; i < n; i++) {

            dist[i] = int.MaxValue;

        }

        dist[src] = 0;

        while (pq.Count != 0) {

            pq.TryDequeue(out int parent, out int pDist);

            finished.Add(parent);

            if (organizedEdges.Keys.Contains(parent)) {

                List<List<int>> children = organizedEdges[parent];

                foreach (List<int> child in children) {

                    int childNode = child[0];
                    int childDist = child[1];
                    // Console.WriteLine(childNode);
                    // Console.WriteLine(childDist);
                    

                    // Console.WriteLine("a child");

                    if (!finished.Contains(childNode)) {
                        // Console.WriteLine("not finished");
                        int newDist = dist[parent] + childDist;

                        if (newDist < dist[childNode]) {

                            dist[childNode] = newDist;
                            prev[childNode] = parent;

                            pq.Remove(childNode, out int o, out int p);
                            pq.Enqueue(childNode, newDist);

                        }

                    }                    
                }
            }

        }

        foreach (int c in dist.Keys) {
            if (dist[c] == int.MaxValue) {
                dist[c] = -1;
            }
        }

        return dist;

    }  

}
