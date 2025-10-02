using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class UIElementDragger : MonoBehaviour {

    public const string DRAGGABLE_TAG = "UIDraggable";

    private bool dragging = false;

    private Vector2 originalPosition;
    private Transform objectToDrag;
    private Image objectToDragImage;
    public static int finishPoint;
    private int pointOfOneMove;

    List<RaycastResult> hitObjects = new List<RaycastResult>();
    List <List<List<int> > > sortStepsForAllLines;
    System.Random random;
    List<GameObject> blocks;
    List<GameObject> nextBlocks;
    List<int> prevList;
    int prevAlgo;
    AudioClip winClip;
    AudioClip gameOverClip;
    AudioClip correctMoveClip;
    AudioClip wrongMoveClip;
    AudioClip sortedClip;

    AudioSource audioSource;
    float shakeAmount;
    float shareOffset;

    #region Monobehaviour API
    void Start()
    {
        random = new System.Random();
        blocks = new List<GameObject>();
        nextBlocks = new List<GameObject>();
        sortStepsForAllLines = new List<List<List<int> > >();   

        finishPoint = 100;
        pointOfOneMove = 10;
        PointScript.pointValue = 0;

        var numbers = Enumerable.Range(1, 6);
        var shuffle = numbers.OrderBy(a => random.NextDouble());
        prevList = shuffle.ToList();

        // Already Sorted Bug Solution
        while( IsSorted(prevList) )
        {
            shuffle = numbers.OrderBy(a => random.NextDouble());
            prevList = shuffle.ToList();
        }

        var algos = Enumerable.Range(1, 3); // 1-> Selection, 2->Insertion, 3->Bubble
        var shuffleAlgos = algos.OrderBy(a => random.NextDouble());
        List<int> randListAlgos = shuffleAlgos.ToList();
        
        if(ChangeScene.level == 1)
            prevAlgo = 1;
        else if(ChangeScene.level == 2)
            prevAlgo = 2;
        else if(ChangeScene.level == 3)
            prevAlgo = 3;
        else
            prevAlgo = randListAlgos[0];

        audioSource = GetComponent<AudioSource>();

        winClip = (AudioClip) Resources.Load("Sounds/win");
        gameOverClip = Resources.Load<AudioClip>("Sounds/gameOver");
        correctMoveClip = (AudioClip) Resources.Load("Sounds/correctMove");
        wrongMoveClip = Resources.Load<AudioClip>("Sounds/wrongMove");
        sortedClip = Resources.Load<AudioClip>("Sounds/sorted");

        InvokeRepeating("CreateBlocks", 0, 7);
        InvokeRepeating("CreateNextLine", 0, 7);
        InvokeRepeating("UpdateBlocks", 0, 7);
        InvokeRepeating("UpdateOriginalPosition", 0, 7);
    }
    void Update ()
    {
		if (Input.GetMouseButtonDown(0) && Time.timeScale > 0)
        {
            objectToDrag = GetDraggableTransformUnderMouse();

            if (objectToDrag != null)
            {
                dragging = true;

                objectToDrag.SetAsLastSibling();

                originalPosition = objectToDrag.position;
                objectToDragImage = objectToDrag.GetComponent<Image>();
                objectToDragImage.raycastTarget = false;
            }
        }

        if (dragging)
        {
            objectToDrag.position = Input.mousePosition;
        }

        if (Input.GetMouseButtonUp(0))
        {
            if (objectToDrag != null)
            {
                var objectToReplace = GetDraggableTransformUnderMouse();

                if (objectToReplace != null && originalPosition.y == objectToReplace.position.y)
                {
                    Vector2 dragIndex = FindLineAndIndexOfBlock(objectToDrag);
                    Vector2 replaceIndex = FindLineAndIndexOfBlock(objectToReplace);
                    
                    if(CheckSortStep(dragIndex, replaceIndex))
                    {
                        objectToDrag.position = objectToReplace.position;
                        objectToReplace.position = originalPosition;

                        int sortedLine = CheckLineSorted();
                        GameObject temp = blocks[(int)(dragIndex.x*6 + dragIndex.y)];
                        blocks[(int)(dragIndex.x*6 + dragIndex.y)] = blocks[(int)(replaceIndex.x*6 + replaceIndex.y)];
                        blocks[(int)(replaceIndex.x*6 + replaceIndex.y)] = temp;

                        if(sortedLine > -1)
                        {
                            PointScript.pointValue += pointOfOneMove;
                            audioSource.PlayOneShot(sortedClip);
                            RemoveSortedLine(sortedLine);
                            if(PointScript.pointValue >= finishPoint)
                            {
                                SceneManager.LoadScene(5);
                            }       
                        }
                        else
                        {
                            audioSource.PlayOneShot(correctMoveClip);
                        }
                    }
                    else
                    {
                        if(PointScript.pointValue > 0)
                            PointScript.pointValue -= 10;
                        if(finishPoint > 10)
                        {
                            finishPoint -= pointOfOneMove;
                            pointOfOneMove -=1;
                        }
                            
                        
                        audioSource.PlayOneShot(wrongMoveClip);
                        objectToDrag.position = originalPosition;
                    }
                }
                else
                {
                    audioSource.PlayOneShot(wrongMoveClip);
                    objectToDrag.position = originalPosition;
                }
                

                objectToDragImage.raycastTarget = true;
                objectToDrag = null;
            }

            dragging = false;
        }
	}

    private GameObject GetObjectUnderMouse()
    {
        var pointer = new PointerEventData(EventSystem.current);
        pointer.position = Input.mousePosition;
        EventSystem.current.RaycastAll(pointer, hitObjects);

        if (hitObjects.Count <= 0)
        {
            return null;
        }

        return hitObjects.First().gameObject;        
    }

    private Transform GetDraggableTransformUnderMouse()
    {
        var clickedObject = GetObjectUnderMouse();

        // get top level object hit
        if (clickedObject != null && clickedObject.tag == DRAGGABLE_TAG)
        {
            return clickedObject.transform;
        }

        return null;
    }

    void UpdateOriginalPosition()
    {
        originalPosition = new Vector2(originalPosition.x, originalPosition.y + 150);
    }

    void CreateBlocks()
    {
        //Random for numbers
        List<int> randList = new List<int>(prevList);

        var numbers = Enumerable.Range(1, 6);
        var shuffle = numbers.OrderBy(a => random.NextDouble());
        prevList = shuffle.ToList();

        // Already Sorted Bug Solution
        while( IsSorted(prevList) )
        {
            shuffle = numbers.OrderBy(a => random.NextDouble());
            prevList = shuffle.ToList();
        }

        //Random for algorithms
        int currentAlgo = prevAlgo;
        var algos = Enumerable.Range(1, 3); // 1-> Selection, 2->Insertion, 3->Bubble
        var shuffleAlgos = algos.OrderBy(a => random.NextDouble());
        List<int> randListAlgos = shuffleAlgos.ToList();

        if(ChangeScene.level == 1)
            prevAlgo = 1;
        else if(ChangeScene.level == 2)
            prevAlgo = 2;
        else if(ChangeScene.level == 3)
            prevAlgo = 3;
        else
            prevAlgo = randListAlgos[0];

        string sortColorString = "";
    
        List<int> randListDeepCopy = new List<int>(randList);
        List<List <int> > sortSteps = new List<List <int> >();
        
        if(currentAlgo == 1)
        {
            sortSteps.Clear();
            sortSteps = SelectionSort(randListDeepCopy);
            sortColorString = "-Number-PNGRed";
        }
            
        else if(currentAlgo == 2)
        {
            sortSteps.Clear();
            sortSteps = InsertionSort(randListDeepCopy);
            sortColorString = "-Number-PNGGreen";
        }
        else if(currentAlgo == 3)
        {
            sortSteps.Clear();
            sortSteps = BubbleSort(randListDeepCopy);
            sortColorString = "-Number-PNGRedPurple";
        }

        if(blocks.Count > 35)
        {
            Debug.Log("Game Over!");
            CancelInvoke();
            SceneManager.LoadScene(2);
        }

        blocks.Add(CreateBlock("Image1", -375f, -600f, randList[0].ToString() + sortColorString, "UIDraggable"));
        blocks.Add(CreateBlock("Image2", -225f, -600f, randList[1].ToString() + sortColorString, "UIDraggable"));
        blocks.Add(CreateBlock("Image3",  -75f, -600f, randList[2].ToString() + sortColorString, "UIDraggable"));
        blocks.Add(CreateBlock("Image4",   75f, -600f, randList[3].ToString() + sortColorString, "UIDraggable"));
        blocks.Add(CreateBlock("Image5",  225f, -600f, randList[4].ToString() + sortColorString, "UIDraggable"));
        blocks.Add(CreateBlock("Image6",  375f, -600f, randList[5].ToString() + sortColorString, "UIDraggable"));
        
        sortStepsForAllLines.Add(sortSteps);
        if(randList[0] == 1 && currentAlgo == 1)
            sortStepsForAllLines[blocks.Count/6 - 1].Remove(sortStepsForAllLines[blocks.Count/6 - 1][0]);
        if(currentAlgo == 2 && randList[0] < randList[1])
            sortStepsForAllLines[blocks.Count/6 - 1].Remove(sortStepsForAllLines[blocks.Count/6 - 1][0]);
    }

    void CreateNextLine()
    {
        string sortColorString = "";
        foreach (var item in nextBlocks)
        {
            Destroy(item);
        }
        if(prevAlgo == 1)
        {
            sortColorString = "-Number-PNGRed";
        }
            
        else if(prevAlgo == 2)
        {
            sortColorString = "-Number-PNGGreen";
        }
        else if(prevAlgo == 3)
        {
            sortColorString = "-Number-PNGRedPurple";
        }

        nextBlocks.Add(CreateBlock("Image1", -375f, -680f, prevList[0].ToString() + sortColorString, "Untagged"));
        nextBlocks.Add(CreateBlock("Image2", -225f, -680f, prevList[1].ToString() + sortColorString, "Untagged"));
        nextBlocks.Add(CreateBlock("Image3",  -75f, -680f, prevList[2].ToString() + sortColorString, "Untagged"));
        nextBlocks.Add(CreateBlock("Image4",   75f, -680f, prevList[3].ToString() + sortColorString, "Untagged"));
        nextBlocks.Add(CreateBlock("Image5",  225f, -680f, prevList[4].ToString() + sortColorString, "Untagged"));
        nextBlocks.Add(CreateBlock("Image6",  375f, -680f, prevList[5].ToString() + sortColorString, "Untagged"));
    }

    GameObject CreateBlock(string objectName, float xPos, float yPos, string spriteName, string objectTag)
    {
        Canvas canvas = FindObjectOfType<Canvas>();
        
        GameObject imgObject = new GameObject(objectName);
        RectTransform trans = imgObject.AddComponent<RectTransform>();
        trans.transform.SetParent(canvas.transform); // setting parent
        trans.localScale = Vector3.one;
        trans.anchoredPosition = new Vector2(xPos, yPos); // setting position, will be on center
        trans.sizeDelta= new Vector2(120, 120); // custom size
        Image image = imgObject.AddComponent<Image>();
        image.sprite = Resources.Load<Sprite>(spriteName);
        imgObject.gameObject.tag = objectTag;
        imgObject.transform.SetParent(canvas.transform);

        return imgObject;
    }

    void UpdateBlocks()
    {
        foreach (var block in blocks)
        {
            block.GetComponent<RectTransform>().anchoredPosition = new Vector2(block.GetComponent<RectTransform>().anchoredPosition.x, block.GetComponent<RectTransform>().anchoredPosition.y + 150);
        }
    }

    int CheckLineSorted()
    {
        for (int i = 0; i < blocks.Count/6; i++)
        {
            int sortCount = 0;
            for (int j = 0; j < 6; j++)
            {
                int currentNumber = (blocks[i*6 + j].GetComponent<Image>().sprite.ToString()[0]) - 48;
                int positionNumber = (int)(blocks[i*6 + j].GetComponent<RectTransform>().anchoredPosition.x -75f) / 150 + 4;
                if(currentNumber == positionNumber)
                {
                    sortCount++;
                }
            }

            if(sortCount == 6)
            {
                return i;
            }
        }

        return -1;
    }

    void RemoveSortedLine(int line)
    {
        for (int i = 0; i < 6; i++)
        {
            GameObject temp = blocks[line*6];
            blocks.Remove(blocks[line*6]);
            Destroy(temp.gameObject);
        }

        sortStepsForAllLines.Remove(sortStepsForAllLines[line]);
        
        for (int i = 0; i < blocks.Count/6; i++)
        {
            
            for (int j = 0; j < 6; j++)
            {
                blocks[i*6 + j].GetComponent<RectTransform>().anchoredPosition = new Vector2(blocks[i*6 + j].GetComponent<RectTransform>().anchoredPosition.x, -450f + 150f*((blocks.Count/6) - i - 1));
            }
        }
    }

    public List<List<int>> SelectionSort(List<int> input)
    {
        List<List<int>> retVal = new List<List<int>>();
        List<List<int>> retVal2 = new List<List<int>>();
        
        int temp, smallest;

        for (int i = 0; i < input.Count - 1; i++)
        {
                
            smallest = i;
            for (int j = i; j < input.Count; j++)
            {
                if ((int)input[j] < (int)input[smallest])
                {
                    smallest = j;
                }
            }

            temp = (int)input[smallest];
            input[smallest] = input[i];
            input[i] = temp;

            List<int> tempArr = new List<int>(input);

            retVal.Add(tempArr);
        }

        var result = retVal.Distinct(new CusComparer());

        return result.ToList();
    }

    public List<List<int>> InsertionSort(List<int> input)
    {
        List<List<int>> retVal = new List<List<int>>();

        int i, j, val, flag;
        
        for (i = 1; i < input.Count; i++)
        {
            val = input[i];
            flag = 0;

            for ( j = i -1; j >= 0 && flag != 1;)
            {
                if (val < input[j])
                {
                    input[j + 1] = input[j];
                    j--;
                    input[j + 1] = val;
                }
                else flag = 1;
                List<int> tempArr = new List<int>(input);
                retVal.Add(tempArr);
            }     
        }

        var result = retVal.Distinct(new CusComparer());
        return result.ToList();
    }

    public List<List<int>> BubbleSort(List<int> input)
    {
        List<List<int>> retVal = new List<List<int>>();

        int i, j;

        for(i = 0; i < input.Count - 1; i++)
        { 
            for (j = 0; j < input.Count - i - 1; j++)
            {
                if (input[j] > input[j + 1])
                {
                    // swap temp and arr[i] 
                    int temp = input[j];
                    input[j] = input[j + 1];
                    input[j + 1] = temp;
                    List<int> tempArr = new List<int>(input);
                    retVal.Add(tempArr);
                }
            }
        }

        var result = retVal.Distinct(new CusComparer());
        return result.ToList();
    }

    public Vector2 FindLineAndIndexOfBlock(Transform block)
    {
        for (int i = 0; i < blocks.Count/6; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                if (blocks[i*6 + j].transform == block) 
                {
                    Vector2 retVal = new Vector2(i,j);
                    return retVal;
                }

            }
        }
        return new Vector2(-1,-1);// For any error return -1
    }

    bool CheckSortStep(Vector2 dragIndex, Vector2 replaceIndex)
    {
        int sortCount = 0;

        List<int> temp = new List<int>();
        
        for (int i = 0; i < 6; i++)
        {
            int positionNumber = (blocks[((int)dragIndex.x)*6 + i].GetComponent<Image>().sprite.ToString()[0]) - 48;

            if(positionNumber == blocks[(int)dragIndex.x * 6 + (int)dragIndex.y].GetComponent<Image>().sprite.ToString()[0] - 48)
            {
                temp.Add(blocks[(int)replaceIndex.x * 6 + (int)replaceIndex.y].GetComponent<Image>().sprite.ToString()[0] - 48);
            }
            else if(positionNumber == blocks[(int)replaceIndex.x * 6 + (int)replaceIndex.y].GetComponent<Image>().sprite.ToString()[0] - 48)
            {
                temp.Add(blocks[(int)dragIndex.x * 6 + (int)dragIndex.y].GetComponent<Image>().sprite.ToString()[0] - 48);
            }
            else
            {
                temp.Add(positionNumber);
            }
        }

        for (int j = 0; j < sortStepsForAllLines.Count; j++)
        {
            sortCount = 0;
            for (int i = 0; i < 6; i++)
            {
                if(sortStepsForAllLines.Count > (int)dragIndex.x && sortStepsForAllLines[(int)dragIndex.x].Count > j )
                {
                    if(temp[i] == sortStepsForAllLines[(int)dragIndex.x][j][i])
                    {
                        sortCount++;
                    }
                }
                else
                {
                    return false;
                }
            }

            if(sortCount == 6)
            {
                for (int i = 0; i <= j; i++)
                    sortStepsForAllLines[(int)dragIndex.x].Remove(sortStepsForAllLines[(int)dragIndex.x][0]);
                    
                return true;
            }
        }
        return false;
    }

    public bool IsSorted(List<int> arr)
    {
        for (int i = 1; i < arr.Count; i++)
        {
            if (arr[i - 1] > arr[i])
            {
                return false;
            }
        }
        return true;
    }

    #endregion
}

public class CusComparer : IEqualityComparer<List<int>>
{
    public bool Equals(List<int> x, List<int> y)
    {
        return x.SequenceEqual(y);
    }

    public int GetHashCode(List<int> obj)
    {
        int hashCode = 0;

        for (var index = 0; index < obj.Count; index++)
        {
            hashCode ^= new {Index = index, Item = obj[index]}.GetHashCode();
        }

        return hashCode;
    }
}
