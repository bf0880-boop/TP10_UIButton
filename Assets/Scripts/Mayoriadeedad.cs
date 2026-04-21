using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Mayoriadeedad : MonoBehaviour
{
    public TMP_InputField input_Ingresoedad;
    public TextMeshProUGUI txt_Resultado;
    // Start is called before the first frame update
    void Start()
    {
    }

    public void ShowLegalAge()
    {
        txt_Resultado.text = input_Ingresoedad.text;
    }
}
