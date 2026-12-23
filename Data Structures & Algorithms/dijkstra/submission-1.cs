public class Solution {
    public Dictionary<int, int> ShortestPath(int n, List<List<int>> edges, int src) {

        List<int> pq = new List<int>();

        pq.Add(src);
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

        while (pq.Any()) {

            int parent = pq.MinBy(k => dist[k]);
            
            pq.Remove(parent);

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

                        }

                    }

                    if (!pq.Contains(childNode)) {

                        pq.Add(childNode);
                        // Console.WriteLine("added child");

                    }

                }
            }

        }

        return dist;

    }  

}
