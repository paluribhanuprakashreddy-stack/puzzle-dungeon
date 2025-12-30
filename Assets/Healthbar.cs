using UnityEngine;
using UnityEngine.UI;

public class Healthbar : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Slider slider;
    public Gradient gradient;

    public Image fill;


    public void Setmaxhealth(float health)
    {
        slider.maxValue = health;
        slider.value = health;

    }

    public void Sethealth(float health)
    {
        slider.value = health;

    }

public class HealthBarFollowCamera : MonoBehaviour
{
    void LateUpdate()
    {
        transform.forward = Camera.main.transform.forward;
    }
}
}
