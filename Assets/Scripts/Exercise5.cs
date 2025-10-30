using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Exercise5 : MonoBehaviour
{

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

    int[] CambiaDimensioneArray(int[] array, int dim)       
    {
        int[] arraynew = new int[dim];
        if (dim < array.Length)
        {
            for (int i = 0; i < dim; i++)                  
            {
                arraynew[i] = array[i];
            }
            return arraynew;
        }
        else if (dim > array.Length)
        {
            for (int i = 0; i < dim; i++)
            {
                if (i < array.Length)
                {
                    arraynew[i] = array[i];
                }
                else
                {
                    arraynew[i] = 0;
                }
            }
            return arraynew;
        }
        return array;
    }

    void Start()
    {
        int[] array;
        array = GeneraArray(8, 1, 10);
        StampaArray(array);
        array = CambiaDimensioneArray(array, 5);
        Debug.Log("nuovo array");
        StampaArray(array);
        Debug.Log("Ora proviamo l'altra funzione");
        array = CambiaDimensioneArray(array, 10);
        StampaArray(array);
    }
}
