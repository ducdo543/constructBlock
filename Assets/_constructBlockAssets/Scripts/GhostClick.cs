using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class GhostClick : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private GameObject realObject;

    private void Start()
    {
        realObject.GetComponent<RealObject>().DisableObject();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        // enable the real object when clicked
        realObject.GetComponent<RealObject>().EnableObject();
        gameObject.SetActive(false);

        // hint UI
        UIManager.Instance.ShowHintForNextObj();

        // play sound effect
        AudioManager.Instance.PlaySound(AudioManager.SoundType.NormalTap);
    }
}
    
    

