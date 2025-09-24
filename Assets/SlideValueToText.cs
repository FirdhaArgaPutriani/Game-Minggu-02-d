using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class SlideValueToText : MonoBehaviour
{
    public Slider sliderUI;
    private Text textSliderValue;
    
    // Start is called before the first frame update
    void Start()
    {
        textSliderValue = GetComponent<Text>();
        ShowSliderValue();
    }

    public void ShowSliderValue()
    {
        string sliderMessage = "Slider value = " + sliderUI.value;
        textSliderValue.text = sliderMessage;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
