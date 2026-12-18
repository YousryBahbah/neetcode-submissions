public class Solution {
    public bool IsValidSudoku(char[][] board) {
        //after some cleanup
        //Check every row
        for (int i = 0; i <= 8;i++)
        {
            HashSet<char> chars = new HashSet<char>();
            for(int j =0;  j <= 8;j++)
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
        for (int i = 0; i <= 8;i++)
        {
            HashSet<char> chars = new HashSet<char>();
            for(int j =0;  j <= 8;j++)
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
            
                //Hashset
                HashSet<char> chars = new HashSet<char>();

                for(int i2 = i; i2 <= i+2 ;i2++)
                {
                    for(int j2 = j; j2 <= j+2; j2++)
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
