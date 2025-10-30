using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Exercise3 : MonoBehaviour
{
    [SerializeField] private int dimensioneArray;
    [SerializeField] private int valoreMinimo;
    [SerializeField] private int valoreMassimo;

    int[] GeneraArray(int dimensione, int minimo, int massimo)
    {
        int[] array = new int[dimensione];
        for (int i = 0; i < dimensione; i++)
        {
            array[i] = Random.Range(minimo, massimo);
        }
        return array;
    }

    void StampaArray(int[] array)
    {
        for (int i = 0; i < array.Length; i++)
        {
            Debug.Log(array[i]);
        }
    }

    int TrovaMinimo(int[] array)
    {
        int minimo = valoreMassimo;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < minimo)
            {
                minimo = array[i];
            }
        }
        return minimo;
    }

    int TrovaMassimo(int[] array)
    {
        int massimo = valoreMinimo;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] > massimo)
            {
                massimo = array[i];
            }
        }
        return massimo;
    }

    void TrovaMinimi2(int[] array)
    {
        int minimo = valoreMassimo;
        int minimo2 = valoreMassimo;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] < minimo)
            {
                minimo2 = minimo;
                minimo = array[i];
            }
            else if (array[i] < minimo2)
            {
                minimo2 = array[i];
            }
        }
        Debug.Log("I numeri minimi sono " + minimo +" e "+ minimo2);
    }

    void TrovaMassimi2(int[] array)
    {
        int massimo = valoreMinimo;
        int massimo2 = valoreMassimo;
        for (int i = 0; i < array.Length; i++)
        {
            if (array[i] > massimo)
            {
                massimo2 = massimo;
                massimo = array[i];
            }
            else if (array[i] > massimo2)
            {
                massimo2 = array[i];
            }
        }
        Debug.Log("I numeri massimi sono " + massimo + " e " +  massimo2);
    }


    void Start()
    {
        int[] array;
        array = GeneraArray(dimensioneArray, valoreMinimo, valoreMassimo);
        StampaArray(array);
        Debug.Log("il valore minimo e': " + TrovaMinimo(array));
        Debug.Log("il valore massimo e' " + TrovaMassimo(array));
        TrovaMinimi2(array);
        TrovaMassimi2(array);
    }
}