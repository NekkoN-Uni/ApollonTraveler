using UnityEngine;

public class InfoTourLKW : MonoBehaviour
{
    public GameObject dtcoInfoFeld;
    public GameObject dtco;
    public GameObject dtcoMarkiert;

    public GameObject zweitesInfoFeld;
    public GameObject zweitesXX;
    public GameObject zweitesMarkiertXX;


    public void dtcoInfos()
    {
        dtco.SetActive(false);
        dtcoMarkiert.SetActive(true);
        dtcoInfoFeld.SetActive(true);
    }

    public void zweiteInfos()
    {
        dtco.SetActive(true);
        dtcoMarkiert.SetActive(false);
        dtcoInfoFeld.SetActive(false);

        zweitesInfoFeld.SetActive(true);
        zweitesMarkiertXX.SetActive(true);
    }

}
