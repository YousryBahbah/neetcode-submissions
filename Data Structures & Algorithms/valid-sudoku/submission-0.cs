public class Solution {
    public bool IsValidSudoku(char[][] board) {
        //my code from my first time 

        int r_max = 8; 
        int c_max = 8; 

        //Check every row
        for (int i = 0; i <= r_max;i++)
        {
            HashSet<char> chars = new HashSet<char>();
            for(int j =0;  j <= c_max;j++)
            {
                if (board[i][j] == '.')
                {
                    continue;
                }
                if (!chars.Add(board[i][j]))
                {
                    return false;
                }
            }

        }
        //Check every column
        for (int i = 0; i <= c_max;i++)
        {
            HashSet<char> chars = new HashSet<char>();
            for(int j =0;  j <= r_max;j++)
            {
                if (board[j][i] == '.')
                {
                    continue;
                }
                if (!chars.Add(board[j][i]))
                {
                    return false;
                }
            }

        }

        //check every box
        for (int i = 0; i <= 6; i+=3)
        {
            for(int j = 0; j <= 6; j+=3)
            {
                
                int i_box_max = i + 2;
                int j_box_max = j + 2;

                //Hashset
                HashSet<char> chars = new HashSet<char>();

                for(int i2 = i; i2 <= i_box_max;i2++)
                {
                    for(int j2 = j; j2 <= j_box_max; j2++)
                    {
                        if (board[i2][j2] == '.')
                        {
                            continue;
                        }
                        if (!chars.Add(board[i2][j2]))
                        {
                            return false;
                        }
                    }
                }
            }
        }
        return true;
    }
}
