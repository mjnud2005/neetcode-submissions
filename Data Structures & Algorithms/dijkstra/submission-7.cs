public class Solution {
    public Dictionary<int, int> ShortestPath(int n, List<List<int>> edges, int src) {

        List<int[]>[] organizedEdges = new List<int[]>[n];

        for (int i = 0; i < n; i++) {

            organizedEdges[i] = new List<int[]>();

        }

        PriorityQueue<int, int> pq = new PriorityQueue<int, int>();

        pq.Enqueue(src, 0);
        Dictionary<int, int> dist = new Dictionary<int, int>(n);

        foreach (List<int> edge in edges) {

            organizedEdges[edge[0]].Add(new int[2] {edge[1], edge[2]});

        }

        while (pq.Count != 0) {

            pq.TryDequeue(out int parent, out int pDist);

            if (dist.ContainsKey(parent)) continue;

            dist[parent] = pDist;

            foreach (int[] edge in organizedEdges[parent]) {

                int child = edge[0];

                if (dist.ContainsKey(child)) continue;

                // int child = edge[0];
                // int childDist = edge[1];

                pq.Enqueue(child, pDist + edge[1]);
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
