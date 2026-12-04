using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MaterialColorChanger : MonoBehaviour
{
    [SerializeField] protected Material m_Material;
    [SerializeField] protected Slider sliderRed, sliderGreen, sliderBlue;
    [SerializeField] protected Image image;
    [SerializeField] protected Button colorChangeButton;
    [SerializeField] protected Color color;
    [SerializeField] protected float timeToChange = 3f; 

    // Start is called before the first frame update
    void Start()
    {
        sliderRed?.onValueChanged.AddListener(UpdateRed); // "?." odpowiada sprawdzeniu czy element istnieje
        //innymi s³owy if(sliderRed!=null) {sliderRed.onValueChanged.AddListener(UpdateRed) }
        sliderGreen?.onValueChanged.AddListener(UpdateGreen);
        sliderBlue?.onValueChanged.AddListener(UpdateBlue);
        if(sliderBlue && sliderGreen && sliderRed)
        {
            if (m_Material)
            {
                sliderRed.value = m_Material.color.r;
                sliderGreen.value = m_Material.color.g;
                sliderBlue.value = m_Material.color.b;
            }
            color= new Color(sliderRed.value, sliderGreen.value, sliderBlue.value, 1f);
            image.color = color;
        }
        colorChangeButton?.onClick.AddListener(InitializeColorChange);
    }

    private void InitializeColorChange()
    {
        StartCoroutine(ActualColorChange());
    }
    IEnumerator ActualColorChange()
    {
        float timePassed = 0;
        while (timePassed < timeToChange)
        {
            Color currentColor = Color.Lerp(m_Material.color, color, timePassed/timeToChange);
            m_Material.color = currentColor;
            yield return new WaitForEndOfFrame();
            timePassed += Time.deltaTime;
        }
    }

    private void UpdateBlue(float arg0)
    {
        color.b= arg0;
        image.color=color;
    }

    private void UpdateGreen(float arg0)
    {
        color.g = arg0;
        image.color=color;
    }

    private void UpdateRed(float arg0)
    {
        color.r = arg0;
        image.color=color;
    }
    

    // Update is called once per frame
    void Update()
    {
        
    }
}
