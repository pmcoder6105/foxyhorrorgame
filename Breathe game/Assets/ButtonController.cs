using UnityEngine;

public class ButtonController : MonoBehaviour
{

    [SerializeField] private GameObject lineHolder;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ButtonHoverEvent()
    {
        lineHolder.SetActive(true);
    }

    public void ButtonUnhoverEvent()
    {
        lineHolder.SetActive(false);
    }
}
