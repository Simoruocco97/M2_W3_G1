using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;

public class Exercise2 : MonoBehaviour
{
    [SerializeField] private int number;
    [SerializeField] private int baseNumber;
    [SerializeField] private int multiple;

    bool IsEven(int a)
    {
        bool check;
        if (a % 2 == 0)
        {
            check = true;
        }
        else
        {
            check = false;
        }
        return check;
    }

    bool IsMultipleOf(int a, int b) 
    {
        bool check;
        if (b % a == 0)
        {
            check = true;
        }
        else
        {
            check = false;
        }
        return check;
    }

    void Start()
    {
        if (IsEven(number) == true)
        {
            Debug.Log(number + " e' un numero pari");
        }
        else
        {
            Debug.Log(number + " e' un numero dispari");
        }

        if (IsMultipleOf(number, multiple) == true)
        {
            Debug.Log(baseNumber + " e' un multiplo di " + multiple);
        }
        else
        {
            Debug.Log(baseNumber + " non e' un multiplo di " + multiple);
        }
    }
}