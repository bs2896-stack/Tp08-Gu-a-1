using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CalculosPersonalizados : MonoBehaviour
{
    public float num1 = 0f;
    public float num2 = 0f;
    // Start is called before the first frame update
    void Start()
    {
          float resultado;

        resultado = num1 + num2;
        Debug.Log("El resultado de la suma entre " + num1 + " y " + num2 + " es: " + resultado);

        resultado = num1 - num2;
        Debug.Log("El resultado de la resta entre " + num1 + " y " + num2 + " es: " + resultado);

        resultado = num1 * num2;
        Debug.Log("El resultado de la multiplicación entre " + num1 + " y " + num2 + " es: " + resultado);

        resultado = num1 / num2;
        Debug.Log("El resultado de la división entre " + num1 + " y " + num2 + " es: " + resultado);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
