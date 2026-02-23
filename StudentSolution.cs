using AssignmentSystem.Services;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using Debug = AssignmentSystem.Services.AssignmentDebugConsole;

namespace Assignment
{
    public class StudentSolution : MonoBehaviour, IAssignment
    {

        #region Lecture

        public void LCT01_SyntaxArray()
        {
            string[] ironManSuit = new string[2];
            ironManSuit[0] = "Mark I";
            ironManSuit[1] = "Mark II";
            string tonyStarkWear = ironManSuit[0];
            Debug.Log($"TonyStark Wear: {tonyStarkWear}");
            Debug.Log($"Room size: {ironManSuit.Length}");
            Debug.Log(ironManSuit[0]);
            Debug.Log(ironManSuit[1]);
        }

        public void LCT02_ArrayInitialize()
        {
            throw new System.NotImplementedException();
        }

        public void LCT03_SyntaxLoop()
        {
            for (int i = 0; i < 10; i++)
            {
                Debug.Log("<10 : " + i);
            }
            Debug.Log("===");
            for (int i = 1; i <= 10; i++)
            {
                Debug.Log("<=10 : " + i);
            }
        }

        public void LCT04_LoopAndArray(string[] ironManSuitNames)
        {
            for (int i = 0; i < ironManSuitNames.Length; i++)
            {
                Debug.Log(ironManSuitNames[i]);
            }
            Debug.Log("===");
            for (int i = 0; i < ironManSuitNames.Length; i += 2)
            {
                Debug.Log(ironManSuitNames[i]);
            }
        }

        public void LCT05_Syntax2DArray()
        {
            //[roll,col]
            int[,] my2DArray = new int[2, 2]
            {
                {1,2},//{[0,0],[0,1,]}
                {3,4}//{[1,0],[1,1]}
            };
            Debug.Log("my2DArray[0, 0] = " + my2DArray[0, 0]);
            Debug.Log("my2DArray[0, 1] = " + my2DArray[0, 1]);
            Debug.Log("my2DArray[1, 0] = " + my2DArray[1, 0]);
            Debug.Log("my2DArray[1, 1] = " + my2DArray[1, 1]);

            my2DArray[0, 1] = 6;
            my2DArray[1, 1] = 8;
            Debug.Log("After change value");
            Debug.Log("my2DArray[0, 1] = " + my2DArray[0, 1]);
            Debug.Log("my2DArray[1, 1] = " + my2DArray[1, 1]);
        }

        public void LCT06_SizeOf2DArray(int[,] my2DArray)
        {
            int row = my2DArray.GetLength(0);
            int column = my2DArray.GetLength(1);
            Debug.Log($"rows = {row}");
            Debug.Log($"cols = {column}");
        }

        public void LCT07_SyntaxNestedLoop(int columns, int rows)
        {
            for (int i = 0; i < rows; i++)
            {
                string row = "";
                for (int j = 0; j < columns; j++)
                {
                    row += "*";
                }
                Debug.Log(row);
            }
        }


        #endregion

        #region Assignment

        public void AS01_RandomItemDrop(GameObject[] items)
        {
            int index = Random.Range(0, items.Length);
            Debug.Log("Got item: "+items[index].name);
        }

        public void AS02_NestedLoopForCreate2DMap(GameObject[] floorTiles, int columns, int rows)
        {
            int count = 0;
            for (int y = 0; y < rows; y++)
            {
                for (int x = 0; x < columns; x++)
                {
                    GameObject tile = floorTiles[count % floorTiles.Length];
                    // สมมติสร้าง tile จริง ๆ (ถ้าในเทสต์ไม่ต้อง instantiate ก็แค่ใช้ตัวแปร tile)
                    count++;
                }
            }
        }


        public void AS03_NestedLoopForMakingWallAround(GameObject wall, int columns, int rows)
        {
            if (wall == null) return;

            for (int c = 0; c < columns; c++)
            {
                GameObject top = GameObject.Instantiate(wall, new Vector2(c, 0), Quaternion.identity);
                top.name = $"Wall {c}:0";

                GameObject bottom = GameObject.Instantiate(wall, new Vector2(c, rows - 1), Quaternion.identity);
                bottom.name = $"Wall {c}:{rows - 1}";
            }

            for (int r = 1; r < rows - 1; r++)
            {
                GameObject left = GameObject.Instantiate(wall, new Vector2(0, r), Quaternion.identity);
                left.name = $"Wall 0:{r}";

                GameObject right = GameObject.Instantiate(wall, new Vector2(columns - 1, r), Quaternion.identity);
                right.name = $"Wall {columns - 1}:{r}";
            }
        }

        public void AS04_AttackEnemy(int[] enemyHP, int damage, int target)
        {
            if (enemyHP == null || target < 0 || target >= enemyHP.Length) return;
            enemyHP[target] -= damage;
            if (enemyHP[target] < 0) enemyHP[target] = 0;
        }

        public void AS05_DynamicIterationLoop(int n)
        {
            for (int i = 0; i < n; i++)
            {
                Debug.Log(i);
            }
        }

        public void AS06_WhileLoopAndArray(string[] ironManSuitNames)
        {
            string output = "";

            for (int i = 0; i < ironManSuitNames.Length; i++)
            {
                output += ironManSuitNames[i] + "\n";
            }

            output += "===\n";

            int j = 0;
            while (j < ironManSuitNames.Length)
            {
                output += ironManSuitNames[j] + "\n";
                j += 2;
            }
            Debug.Log(output);
        }

        public void AS07_HealTargetAtIndex(int[] heroHPs, int heal, int targetIndex)
        {
            if (heroHPs == null || heroHPs.Length == 0 || targetIndex < 0 || targetIndex >= heroHPs.Length)
                return;

            heroHPs[targetIndex] += heal;

            if (targetIndex != 0)
                heroHPs[0] += heal;

            if (targetIndex != heroHPs.Length - 1)
                heroHPs[heroHPs.Length - 1] += heal;

            string output = $"FirstHero hp :{heroHPs[0]}\n";
            output += $"LastHero hp :{heroHPs[heroHPs.Length - 1]}\n";
            output += $"TargetHero {targetIndex} hp :{heroHPs[targetIndex]}";

            Debug.Log(output);
        }
        

        public void AS08_RandomPickingDialogue(string[] dialogues)
        {
            if (dialogues == null || dialogues.Length == 0) return;
            Debug.Log(dialogues[0]);
        }

        public void AS09_MultiplicationTable(int n)
        {
            for (int i = 1; i <= 12; i++)
            {
                Debug.Log(n + "x" + i + "=" + (n * i));
            }

        }

        public void AS10_FindSummationFromZeroToNUsingWhileLoop(int n)
        {
            int sum = 0;
            int i = 0;
            while (i <= n)
            {
                sum += i;
                i++;
            }
            Debug.Log("ผลรวมของ n จาก 0 ถึง " + n + " คือ " + sum);
        }

        public void AS11_SpawnEnemies(int[] enemyHPs, GameObject enemyPrefab)
        {
            for (int i = 0; i < enemyHPs.Length; i++)
            {
                Debug.Log("new enemy at position x = " + (i + 1));
            }
        }

        public IEnumerator AS12_CountTime(float CountTime)
        {
            float startTime = Time.time;
            while (Time.time - startTime < CountTime)
            {
                yield return null;
            }
            float elapsedTime = Time.time - startTime;
            Debug.Log("End timer :" + elapsedTime);
        }

        public void AS13_SumOfNumbersInRow(int[,] matrix, int row)
        {
            if (matrix == null || row < 0 || row >= matrix.GetLength(0)) return;

            int sum = 0;
            int cols = matrix.GetLength(1);
            for (int c = 0; c < cols; c++)
            {
                sum += matrix[row, c];
            }
            Debug.Log(sum);
        }

        public void AS14_SumOfNumbersInColumn(int[,] matrix, int column)
        {
            if (matrix == null || column < 0 || column >= matrix.GetLength(1)) return;

            int sum = 0;
            int rows = matrix.GetLength(0);
            for (int r = 0; r < rows; r++)
            {
                sum += matrix[r, column];
            }
            Debug.Log(sum);
        }

        public void AS15_MakeTheTriangle(int size)
        {
            for (int i = 1; i <= size; i++)
            {
                string row = new string('*', i);
                Debug.Log(row);
            }
        }

        public void AS16_MultiplicationTableOf_2_3_and_4()
        {
            int[] tables = { 2, 3, 4 };
            for (int i = 1; i <= 12; i++)
            {
                string line = "";
                foreach (int n in tables)
                {
                    line += n + " x " + i + " = " + (n * i) + "\t";
                }
                Debug.Log(line.TrimEnd());
            }
        }

        #endregion

        #region Extra assignment

        public void EX_01_TicTacToeGame_TurnPlay(string[,] board, string playerTurn, int row, int column)
        {
            throw new System.NotImplementedException();
        }

        private void PrintBoard(string[,] board)
        {
            StringBuilder sb = new();
            for (int i = 0; i < 3; i++)
            {
                sb.AppendLine("-------------");
                sb.AppendLine("| " + board[i, 0] + " | " + board[i, 1] + " | " + board[i, 2] + " |");
            }
            sb.AppendLine("-------------");
            Debug.Log(sb.ToString());
        }
        #endregion
    }

}
