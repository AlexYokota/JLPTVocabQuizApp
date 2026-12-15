using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.Xml;
using System.IO;





public class LoadXmlFile : MonoBehaviour
{
    public TextAsset xmlRawFile;
    public Text uiText;
    private List<string> IDList = new List<string>();
    public List<string> KanjiList = new List<string>();
    private List<string> FuriganaList = new List<string>();
    private List<string> RomajiList = new List<string>();
    private List<string> MeaningList = new List<string>();
    private List<string> JLPTList = new List<string>();

    private List<string> IDListQuiz = new List<string>();
    public List<string> KanjiListQuiz = new List<string>();
    private List<string> FuriganaListQuiz = new List<string>();
    private List<string> RomajiListQuiz = new List<string>();
    private List<string> MeaningListQuiz = new List<string>();
    private List<string> JLPTListQuiz = new List<string>();

    public Button AnswerButton1;
    public Button AnswerButton2;
    public Button AnswerButton3;
    public Button AnswerButton4;
    public Button AnswerButton5;
    public int RangeMin;
    public int RangeMax;
    public Text MinValue;
    public Text MaxValue;
    public GameObject MenuPanel;
    public GameObject QuizPanel;
    public GameObject ShowVocPanel;
    public Text AttemptsDd;
    int Attempts=10;
    int AttemptsDone=0;
    public Text Attempted;
    public Text CorrectGuesses;
    int CorrectGuess;
    public Text WrongGuesses;
    int WrongGuess;
    public Text Percentage;
    float perc;
    float correctf;
    float wrongf;
    public Toggle CustomRange;
    public Toggle N5;
    public Toggle N4;
    public Toggle N3;
    public Toggle N2;
    public Toggle N1;
    public InputField MinValueField;
    public InputField MaxValueField;
    private int FirstIndex;
    private int LastIndex;
    private int RandomNumber;
    public Toggle KanjiToMeaning;
    public Toggle FuriganaToggle;
    public Toggle RomajiToggle;
    private string KaFuRo;

    public Text KanjiText;
    public Text FuriganaText;
    public Text RomajiText;
    public Text MeaningText;
    private ColorBlock OldColor;
    public ColorBlock GreenColor;
    public ColorBlock RedColor;

    public Text PreFabText4;
    public Transform Field;

    int CorrectBtn;
    Button CorrectButton;

    // Start is called before the first frame update
    void Start()
    {
        string data = xmlRawFile.text;
        parseXmlFile(data);
    }

    private void FixedUpdate()
    {
        Attempted.text = AttemptsDone + " / " + Attempts;
        CorrectGuesses.text = CorrectGuess.ToString();
        WrongGuesses.text = WrongGuess.ToString();
        if (CorrectGuess >= 1)
        {
            wrongf = WrongGuess;
            correctf = CorrectGuess;
            perc = (correctf) / (correctf+wrongf) * 100;
            perc = Mathf.Round(perc * 100f) / 100f;
            Percentage.text = perc + "%";
        }

    }

    void parseXmlFile(string xmlData)
    {
        XmlDocument xmlDoc = new XmlDocument();
        xmlDoc.Load(new StringReader(xmlData));

        string xmlPathPattern = "//data-set/data";
        XmlNodeList myNodeList = xmlDoc.SelectNodes(xmlPathPattern);
        foreach(XmlNode node in myNodeList)
        {

            IDList.Add(node.FirstChild.InnerXml);
            KanjiList.Add(node.SelectSingleNode("Kanji").InnerXml);
            FuriganaList.Add(node.SelectSingleNode("Furigana").InnerXml);
            RomajiList.Add(node.SelectSingleNode("Romaji").InnerXml);
            MeaningList.Add(node.SelectSingleNode("Meaning").InnerXml);
            JLPTList.Add(node.LastChild.InnerXml);

        }
        
    }
    public void ExitQuiz()
    {
        Application.Quit();
    }
    public void CallQuestion()
    {
            RandomNumber = Random.Range(0, KanjiListQuiz.Count);


        CorrectBtn = Random.Range(1, 6);
        CorrectButton = GameObject.Find("AnswerButton" + CorrectBtn).GetComponent<Button>();
        CorrectButton.tag = "Correct";
        KaFuRo = KanjiListQuiz[RandomNumber];
            if (FuriganaToggle.isOn == true)
            {
                KaFuRo = KaFuRo + " / " + FuriganaListQuiz[RandomNumber];
            }
            if (RomajiToggle.isOn == true)
            {
                KaFuRo = KaFuRo + " / " + RomajiListQuiz[RandomNumber];
            }

        if (KanjiToMeaning.isOn == true)
        {
            
            uiText.text =  KaFuRo;
            CorrectButton.GetComponentInChildren<Text>().text = MeaningListQuiz[RandomNumber];
            for (int i = 1; i <= 5; i++)
            {
                if (GameObject.Find("AnswerButton" + i).GetComponent<Button>().tag == "Wrong")
                {
                    GameObject.Find("AnswerButton" + i).GetComponent<Button>().GetComponentInChildren<Text>().text = MeaningList[Random.Range(1, MeaningList.Count)];
                }
            }
        }
        else
        {
            
            uiText.text = MeaningListQuiz[RandomNumber];
            CorrectButton.GetComponentInChildren<Text>().text = KaFuRo; 
            for (int i = 1; i <= 5; i++)
            {
                if (GameObject.Find("AnswerButton" + i).GetComponent<Button>().tag == "Wrong")
                {
                    int randomnr = Random.Range(1, KanjiList.Count);
                    KaFuRo = KanjiList[randomnr];
                    if (FuriganaToggle.isOn == true)
                    {
                        KaFuRo = KaFuRo + " / " + FuriganaList[randomnr];
                    }
                    if (RomajiToggle.isOn == true)
                    {
                        KaFuRo = KaFuRo + " / " + RomajiList[randomnr];
                    }
                    GameObject.Find("AnswerButton" + i).GetComponent<Button>().GetComponentInChildren<Text>().text = KaFuRo;
                }
            }
        }



        KanjiListQuiz.RemoveAt(RandomNumber);
        FuriganaListQuiz.RemoveAt(RandomNumber);
        RomajiListQuiz.RemoveAt(RandomNumber);
        MeaningListQuiz.RemoveAt(RandomNumber);
        AttemptsDone++;

    }

    public void CheckAnswer()
    {
        
        if (UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.tag == "Correct")
        {
            CorrectGuess++;
            OldColor = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>().colors;
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>().colors = GreenColor;

        }
        else if (UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.tag == "Wrong")
        {
            WrongGuess++;
            OldColor = UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>().colors;
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.GetComponent<Button>().colors = RedColor;
            CorrectButton.colors = GreenColor;
        }
        NextQ();
        
        
            
        



    }

    public void NextQ()
    {
        if (UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject.tag == "Checked")
        {
            AnswerButton1.colors = OldColor;
            AnswerButton2.colors = OldColor;
            AnswerButton3.colors = OldColor;
            AnswerButton4.colors = OldColor;
            AnswerButton5.colors = OldColor;

            AnswerButton1.tag = "Wrong";
            AnswerButton2.tag = "Wrong";
            AnswerButton3.tag = "Wrong";
            AnswerButton4.tag = "Wrong";
            AnswerButton5.tag = "Wrong";
            Quiz();
            
        }
        else
        {
            AnswerButton1.tag = "Checked";
            AnswerButton2.tag = "Checked";
            AnswerButton3.tag = "Checked";
            AnswerButton4.tag = "Checked";
            AnswerButton5.tag = "Checked";
        }
    }

    public void Quiz()
    {
    if (AttemptsDone < Attempts)
        {
            CallQuestion();
        }
        else
        {
            AnswerButton1.interactable = false;
            AnswerButton2.interactable = false;
            AnswerButton3.interactable = false;
            AnswerButton4.interactable = false;
            AnswerButton5.interactable = false;
        }
    }

    public void RangeToggle()
    {
        
        if (CustomRange.isOn == true)
        {
            N5.isOn = false;
            N4.isOn = false;
            N3.isOn = false;
            N2.isOn = false;
            N1.isOn = false;
            N5.interactable = false;
            N4.interactable = false;
            N3.interactable = false;
            N2.interactable = false;
            N1.interactable = false;
            MinValueField.interactable = true;
            MaxValueField.interactable = true;
            RangeMin = int.Parse(MinValue.text);
            RangeMax = int.Parse(MaxValue.text);

        }
        else
        {
            N5.interactable = true;
            N4.interactable = true;
            N3.interactable = true;
            N2.interactable = true;
            N1.interactable = true;
            MinValueField.interactable = false;
            MaxValueField.interactable = false;
        }
    }


    public void StartQuiz()
    {
        MenuPanel.SetActive(false);
        QuizPanel.SetActive(true);
        AnswerButton1.interactable = true;
        AnswerButton2.interactable = true;
        AnswerButton3.interactable = true;
        AnswerButton4.interactable = true;
        AnswerButton5.interactable = true;
        //RangeMin = int.Parse(MinValue.text);
        //RangeMax = int.Parse(MaxValue.text);
        if (N5.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N5"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N5"));

            for (int i = FirstIndex; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
            
        }
        if (N4.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N4"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N4"));

            for (int i = FirstIndex; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
        }
        if (N3.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N3"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N3"));

            for (int i = FirstIndex; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
        }
        if (N2.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N2"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N2"));

            for (int i = FirstIndex; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
        }
        if (N1.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N1"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N1"));

            for (int i = FirstIndex; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
        }
        if (CustomRange.isOn == true)
        {
			RangeMin = int.Parse(MinValue.text);
    		RangeMax = int.Parse(MaxValue.text);
            if (RangeMax - RangeMin < Attempts)
            {
                RangeMax = Mathf.Min(RangeMax, KanjiList.Count - 1);
            }


            for (int i = RangeMin; i <= RangeMax; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);

                
            }
        }
      

        Quiz();
    }

    public void BackToMenu()
    {

        MenuPanel.SetActive(true);
        QuizPanel.SetActive(false);
        KanjiListQuiz.Clear();
        FuriganaListQuiz.Clear();
        RomajiListQuiz.Clear();
        MeaningListQuiz.Clear();
        AnswerButton1.tag = "Wrong";
        AnswerButton2.tag = "Wrong";
        AnswerButton3.tag = "Wrong";
        AnswerButton4.tag = "Wrong";
        AnswerButton5.tag = "Wrong";
        AnswerButton1.colors = OldColor;
        AnswerButton2.colors = OldColor;
        AnswerButton3.colors = OldColor;
        AnswerButton4.colors = OldColor;
        AnswerButton5.colors = OldColor;
        AttemptsDone = 0;
        CorrectGuess = 0;
        WrongGuess = 0;
     
    }
    public void BackToMenu2()
    {
        MenuPanel.SetActive(true);
        ShowVocPanel.SetActive(false);
        foreach (Transform child in Field.transform)
        {
            GameObject.Destroy(child.gameObject);
        }
        KanjiListQuiz.Clear();
        FuriganaListQuiz.Clear();
        RomajiListQuiz.Clear();
        MeaningListQuiz.Clear();
        
    }
    public void SetAttempts()
    {
        Attempts = int.Parse(AttemptsDd.text);
        
    }

    public void ShowElements()
    {
        MenuPanel.SetActive(false);
        ShowVocPanel.SetActive(true);
        
        if (N5.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N5"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N5"));

            for (int i = FirstIndex-1; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }

        }
        if (N4.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N4"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N4"));

            for (int i = FirstIndex-1; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
        }
        if (N3.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N3"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N3"));

            for (int i = FirstIndex-1; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
        }
        if (N2.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N2"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N2"));

            for (int i = FirstIndex-1; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
        }
        if (N1.isOn == true)
        {
            FirstIndex = JLPTList.FindIndex(x => x.Contains("N1"));
            LastIndex = JLPTList.FindLastIndex(x => x.Contains("N1"));

            for (int i = FirstIndex-1; i <= LastIndex; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);
            }
        }
        if (CustomRange.isOn == true)
        {
            RangeMin = int.Parse(MinValue.text);
            RangeMax = int.Parse(MaxValue.text);
            for (int i = RangeMin-1; i <= RangeMax; i++)
            {
                KanjiListQuiz.Add(KanjiList[i]);
                FuriganaListQuiz.Add(FuriganaList[i]);
                RomajiListQuiz.Add(RomajiList[i]);
                MeaningListQuiz.Add(MeaningList[i]);


            }
        }
        for (int i = 1; i <= KanjiListQuiz.Count; i++)
        {
            Text text = Instantiate(PreFabText4);
            text.transform.SetParent(Field, false);
            text.text = KanjiListQuiz[i];
            Text text2 = Instantiate(PreFabText4);
            text2.transform.SetParent(Field, false);
            text2.text = FuriganaListQuiz[i];
            Text text3 = Instantiate(PreFabText4);
            text3.transform.SetParent(Field, false);
            text3.text = RomajiListQuiz[i];
            Text text4 = Instantiate(PreFabText4);
            text4.transform.SetParent(Field, false);
            text4.text = MeaningListQuiz[i];
        }


    }
    
}
