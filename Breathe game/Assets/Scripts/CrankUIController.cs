using System;
using UnityEngine;
using UnityEngine.UI;

public class CrankUIController : MonoBehaviour
{
    public Image crankImage;
    CrankController crankLogic;
    public string respectiveCrank;
    
    private void Start()
    {
        crankLogic = GameObject.Find(respectiveCrank).gameObject.GetComponent<CrankController>();
    }

    private void Update()
    {
        crankImage.fillAmount = crankLogic.fillAmount;
    }
}