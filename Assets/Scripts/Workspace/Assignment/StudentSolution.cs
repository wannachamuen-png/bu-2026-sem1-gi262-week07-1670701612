
using System;
using System.Collections.Generic;

namespace Assignment
{
    public class StudentSolution : IAssignment
    {
        #region Lecture

        // LCT01 : Sequential Search 1D Array
        public int LCT01_SequentialSearch1DArray()
        {
            int[] array = new int[] { 34, 21, 56, 12, 78, 90, 11, 23 };
            int target = 90;
            int index = -1;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target)
                {
                    index = i;
                    break;
                }
            }

            return index;
        }

        // LCT02 : Sequential Search 2D Array
        public int[] LCT02_SequentialSearch2DArray()
        {
            int[,] array = new int[,]
            {
                { 34, 21, 56 },
                { 12, 78, 90 },
                { 11, 23, 45 }
            };

            int target = 23;
            int row = -1;
            int col = -1;

            for (int r = 0; r < array.GetLength(0); r++)
            {
                for (int c = 0; c < array.GetLength(1); c++)
                {
                    if (array[r, c] == target)
                    {
                        row = r;
                        col = c;
                        break;
                    }
                }

                if (row != -1)
                {
                    break;
                }
            }

            return new int[] { row, col };
        }

        // LCT03 : Binary Search
        public int LCT03_BinarySearch()
        {
            int[] array = new int[] { 11, 12, 21, 23, 34, 45, 56, 78, 90 };
            int target = 23;
            int index = -1;

            int left = 0;
            int right = array.Length - 1;

            while (left <= right)
            {
                int mid = left + (right - left) / 2;

                if (array[mid] == target)
                {
                    index = mid;
                    break;
                }
                else if (array[mid] < target)
                {
                    left = mid + 1;
                }
                else
                {
                    right = mid - 1;
                }
            }

            return index;
        }

        #endregion


        #region Assignment

        // AS01 : Find First And Last Element Of Array
        public int[] AS01_FindFirstAndLastElementOfArray(int[] array, int target)
        {
            int first = -1;
            int last = -1;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] == target)
                {
                    if (first == -1)
                    {
                        first = i;
                    }

                    last = i;
                }
            }

            if (first == -1)
            {
                return new int[] { -1 };
            }

            return new int[] { first, last };
        }

        // AS02 : Find Max Less Than
        public int AS02_FindMaxLessThan(int[] array, int target)
        {
            int max = -1;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] < target && array[i] > max)
                {
                    max = array[i];
                }
            }

            return max;
        }

        // AS03 : Find Range
        public int[] AS03_FindRange(int[] array, int min, int max)
        {
            List<int> result = new List<int>();

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] >= min && array[i] <= max)
                {
                    result.Add(array[i]);
                }
            }

            return result.ToArray();
        }

        #endregion


        #region Extra

        // EX01 : Find Target Enemies
        public int[] EX01_FindTargetEnemies(int[] enemyHPs, int mana)
        {
            List<int> targets = new List<int>();

            for (int i = 0; i < enemyHPs.Length; i++)
            {
                if (enemyHPs[i] <= mana)
                {
                    mana -= enemyHPs[i];

                    targets.Add(enemyHPs[i]);
                }
            }

            return targets.ToArray();
        }

        #endregion
    }
}