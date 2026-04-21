using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIDesafio : MonoBehaviour
{
    public int num1 = 5;
    public int num2 = 3;
    public int resultado;
    // Start is called before the first frame update
    void Start()
    {
        calculo();
    }
    public void calculo() {
            resultado = num1 + num2;
            Debug.Log(resultado);
        }
}
