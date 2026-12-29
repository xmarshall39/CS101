using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;


public class CharacterSelectManager : MonoBehaviour
{

    /*Singleton
    // Static Instance - This is what we access from everywhere
    // Duplicate Deletion - Make sure only ONE instance exists
    // Assign Instance Early - This object should be initialized as early as possible
    */

    private static CharacterSelectManager _instance;
    public static CharacterSelectManager Instance { get => _instance; }


    private void Awake()
    {
        if (_instance != null)
        {
            Destroy(this.gameObject);
        }
        else
        {
            _instance = this;
        }
    }

    [HideInInspector]
    public CharacterTileInfo selectedCharacter = null;

    enum Difficulty
    {
        VeryEasy,
        Easy,
        Normal,
        Hard,
        VeryHard
    }

    public List<Color> difficultyColors;

    public int stockAmount;

    public Animator readyOverlay;

    public int totalHighScore;
    public TextMeshProUGUI highScoreText;
    public TextMeshProUGUI totalHighScoreText;
    public TextMeshProUGUI charText;

    public AudioSource charAnnouncementsource;
    public GameObject charModelRotate;
    public AudioSource soundTracksource;
    public Image charSymbol;
    private CharacterTileInfo[] characterTiles;

    public PlayerPuckMovement LilpuckState;
    public void SelectCharacter(CharacterTileInfo character)
    {
        charModelRotate = character.charModel;
        if (false)
        {
            // open doors
        }

        else
        {
            /*
              then selectedCharacter = character
                place the playerPuck
                change cursor icons
                play readyOverlay
                flashCharacterTile
                Spin Character
                play Character Name Audio
                change:
                    scores
                    names
                    levels (PlasticGui known level by default)
                    stock amount (PlasticGui known stock by default)
            */

            highScoreText.text = pad_an_int(character.highScore, 8);
            //highScoreText.text = character.highScore.ToString();
            charText.text = character.charName;

            charAnnouncementsource.clip = character.charAnnounced;
            charAnnouncementsource.Play();
            charModelRotate = character.charModel;
            for (int i = 0; i < characterTiles.Length; i++)
            {
                if (characterTiles[i] != character)
                {
                    characterTiles[i].charModel.SetActive(false);
                }

                else
                {
                    charModelRotate.SetActive(true);
                }
            }
            charSymbol.sprite = character.charIcon;
            
        }

    }
    static string pad_an_int(int N, int P)
    {
        string s = "{0:";
        for (int i = 0; i < P; i++)
        {
            s += "0";
        }
        s += "}";

        // use of string.Format() method
        string value = string.Format(s, N);

        // return output
        return value;
    }

    public void HoverCharacter(CharacterTileInfo character)
    {
        charModelRotate = character.charModel;
        character.charModel.SetActive(true);
        charSymbol.sprite = character.charIcon;
        highScoreText.text = pad_an_int(character.highScore, 8);
        charText.text = character.charName;


        //for each model in charactermodels
        // turn off model, except the one you hover on
        for (int i = 0; i < characterTiles.Length; i++)
        {
            if (characterTiles[i] != character)
            {
                characterTiles[i].charModel.SetActive(false);
            }

        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        characterTiles = FindObjectsByType<CharacterTileInfo>(FindObjectsSortMode.InstanceID);
    }

    // Update is called once per frame
    void Update()
    {
        bool isInsideGrid = false;
        foreach (CharacterTileInfo button in characterTiles)
        {
            if (button.isHoverOver)
            {
                isInsideGrid = true;
            }
        }

        if (!isInsideGrid || LilpuckState.currentState == PuckState.Hidden)
        {
            charModelRotate.SetActive(false);
        }

        else if (isInsideGrid)
        {
            charModelRotate.SetActive(true);
        }
    }
}
