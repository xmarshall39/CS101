using UnityEngine;
using System.Collections.Generic;

public class StockSelect : MonoBehaviour
{
    public List<GameObject> stockList; // 5 elements
    
    //public Transform stockContainer;

    public int currentStock = 3;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SelectStock(currentStock);
        /*
        stockList = new List<GameObject>();
        for (int i = 0; i < stockContainer.childCount; ++i)
        {
            stockList.Add(stockContainer.GetChild(i).gameObject);
        }
        */
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SelectStock(int optionIndex)
    {
        if (optionIndex > stockList.Count)
        {
            optionIndex = stockList.Count;
        }
        if (optionIndex < 1)
        {
            optionIndex = 1;
        }

        //my totally correct way of doing this :>
        if (optionIndex == 1)
        {

            stockList[0].SetActive(true);
            stockList[1].SetActive(false);
            stockList[2].SetActive(false);
            stockList[3].SetActive(false);
            stockList[4].SetActive(false);
        }
        if (optionIndex == 2)
        {
            stockList[0].SetActive(true);
            stockList[1].SetActive(true);
            stockList[2].SetActive(false);
            stockList[3].SetActive(false);
            stockList[4].SetActive(false);
        }
        if (optionIndex == 3)
        { 
            for (int i = 0; i < 5; ++i)
            {
                stockList[i].SetActive(i < 3);
            }
        }
        if (optionIndex == 4)
        {
            stockList[0].SetActive(true);
            stockList[1].SetActive(true);
            stockList[2].SetActive(true);
            stockList[3].SetActive(true);
            stockList[4].SetActive(false);
        }
        if (optionIndex == 5)
        {
            stockList[0].SetActive(true);
            stockList[1].SetActive(true);
            stockList[2].SetActive(true);
            stockList[3].SetActive(true);
            stockList[4].SetActive(true);
        }
        currentStock = optionIndex;
    }
    public void IncreaseStock()
    {
        SelectStock(currentStock + 1);
    }
    public void DecreaseStock()
    {
        SelectStock(currentStock - 1);
    }
}
