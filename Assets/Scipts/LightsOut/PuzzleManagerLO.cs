using System;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleManagerLO : MonoBehaviour
{
    public Torch[,] torches = new Torch[5, 5];

    private bool[,] originalState = new bool[5, 5];
    public int randomRow;
    public int randomCol;

    public void ClickTorch(int row, int col)
    {
        ApplyMove(row, col);

        CheckWin();
    }

    void ToggleTorch(int row, int col)
    {
        if (row < 0 || row >= 5 || col < 0 || col >= 5)
        {
            return;
        }


        torches[row, col].Toggle();
    }

    void CheckWin()
    {
        foreach (Torch torch in torches)
        {
            if (torch.isOn)
            {
                return;
            }
            
        }
        Debug.Log("Puzzle Solved");
    }

    public void GenerateRandom(int moves)
    {
        foreach (Torch torch in torches)
        {
            if (torch.isOn)
            {
                torch.Toggle();
            }
        }

        for (int i = 0; i < moves; i++)
        {
            int randomRow = UnityEngine.Random.Range(0, 5);
            int randomCol = UnityEngine.Random.Range(0, 5);

            ApplyMove(randomRow, randomCol);
        }

        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                originalState[row, col] = torches[row, col].isOn;
            }
        }
    }

    public void ResetToOriginal()
    {
        for (int row = 0; row < 5; row++)
        {
            for (int col = 0; col < 5; col++)
            {
                if (torches[row, col].isOn != originalState[row, col])
                {
                    torches[row, col].Toggle();
                }
            }
        }

        Debug.Log("Puzzle Reset");
    }

    void ApplyMove(int row, int col)
    {
        ToggleTorch(row, col);

        ToggleTorch(row - 1, col);
        ToggleTorch(row + 1, col);
        ToggleTorch(row, col - 1);
        ToggleTorch(row, col + 1);
    }
}
