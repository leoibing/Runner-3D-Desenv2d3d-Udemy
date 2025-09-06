using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPos; //pos inicial do fundo
    private float repeatWitdh; //largura da tela

    void Start()
    {
        startPos = transform.position;
        repeatWitdh = GetComponent<BoxCollider>().size.x / 2;
    }

    void Update()
    {
        if(transform.position.x < startPos.x - repeatWitdh)
        {
            transform.position = startPos;
        }
    }
}
