public class Solution {

    public int MaxProfit(int[] prices) {

        int n = prices.Length;

        int b = 0;
        int s = 1;
        int profit = 0;

        while (s < n) {
            if (prices[s] > prices[b]) {
                int potential = prices[s] - prices[b];
                if (potential > profit) profit = potential;
            } 
            else b = s;

            s++;

        }

        return profit;
        
    }
}
