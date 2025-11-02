using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PageController : MonoBehaviour
{
    private Page openedPage;

    public void PageButton(Page page)
    {
        if (page == openedPage)
        {
            page.Close();
            openedPage = null;
            return;
        }

        if (openedPage) openedPage.Close();
        page.Open();
        openedPage = page;
    }

    public void PageClose(Page page)
    {
        page.Close();
        if (page == openedPage) openedPage = null;
    }
}
public class Page : MonoBehaviour
{
    public virtual void Open()
    {
        gameObject.SetActive(true);
    }
    public virtual void Close()
    {
        gameObject.SetActive(false);
    }
}
