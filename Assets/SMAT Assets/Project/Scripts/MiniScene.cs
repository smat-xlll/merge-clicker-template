using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class MiniScene : MonoBehaviour
{
    [SerializeField] private GameObject worldContent;
    [SerializeField] private GameObject canvasContent;


    public void Open()
    {
        ChangeContentActive(true);
    }
    public void Close()
    {
        ChangeContentActive(false);
    }


    private void ChangeContentActive(bool active)
    {
        worldContent.SetActive(active);
        canvasContent.SetActive(active);
    }
}
