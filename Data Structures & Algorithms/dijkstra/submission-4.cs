public class Solution {
    public Dictionary<int, int> ShortestPath(int n, List<List<int>> edges, int src) {

        Dictionary<int, List<int[]>> organizedEdges = new Dictionary<int, List<int[]>>();

        for (int i = 0; i < n; i++) {

            organizedEdges[i] = new List<int[]>();

        }

        PriorityQueue<int, int> pq = new PriorityQueue<int, int>();

        pq.Enqueue(src, 0);
        Dictionary<int, int> dist = new Dictionary<int, int>();

        foreach (List<int> edge in edges) {

            int s = edge[0];
            int dest = edge[1];
            int w = edge[2];

            organizedEdges[s].Add(new int[] {dest, w});

        }

        while (pq.Count != 0) {

            pq.TryDequeue(out int parent, out int pDist);

            if (dist.ContainsKey(parent)) continue;

            dist[parent] = pDist;

            foreach (int[] edge in organizedEdges[parent]) {

                int child = edge[0];
                int childDist = edge[1];

                if (!dist.ContainsKey(child)) {
                    pq.Enqueue(child, pDist + childDist);
                }
            }
        }

        for (int i = 0; i < n; i++) {
            if (!dist.ContainsKey(i)) {
                dist[i] = -1;
            }
        }

        return dist;

    }  

}
