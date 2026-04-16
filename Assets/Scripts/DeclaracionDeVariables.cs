using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeclaracionDeVariables : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
         int entero = 42;
        float flotante = 3.14f;
        string texto = "Hola soy sebi";
        bool booleano = true;

        Debug.Log("int: " + entero);
        Debug.Log("float: " + flotante);
        Debug.Log("string: " + texto);
        Debug.Log("bool: " + booleano);



    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
