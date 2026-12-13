using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using System.Linq;

public class ItemPick : MonoBehaviour
{
    
    [SerializeField] private PlayerStats _playerStats;
    [SerializeField] public List<Item> AllItems = new List<Item>();
    private Item[] _pickedItems = new Item[3];
    [SerializeField]private Image[] _pickedItemsImages = new Image[3];
    [SerializeField]private TextMeshProUGUI[] _pickedItemsNames = new TextMeshProUGUI[3];
    [SerializeField]private TextMeshProUGUI[] _pickedItemsDescriptions = new TextMeshProUGUI[3];
    [SerializeField] private TextMeshProUGUI _stageText;

    [SerializeField] private EventHandler _eventHandler;
    [SerializeField] private MissleLauncher _missleLauncher;
    [SerializeField] private GameObject _endScreen;
    [SerializeField] private GameObject _missileScreen;

    private int _stage = 1;

    public void LevelEnd()
    {
        _stage++;
        if (_stage == 2)
        {
            _missleLauncher.StageReached();
            _missileScreen.SetActive(true);
        }
        else
        {
            _endScreen.SetActive(true);
        }
        RandomizeItems();
        _stageText.text = ("Stage: " + _stage);
    }

    private void RandomizeItems()
    {
        for (int i = 0; i < 3; i++)
        {
            List<Item> _possibleItems = AllItems.Except(_pickedItems.ToArray()).ToList();
            _pickedItems[i] = (_possibleItems[Random.Range(0, _possibleItems.Count)]);
            _pickedItemsImages[i].sprite = _pickedItems[i].sprite;
            _pickedItemsNames[i].text = _pickedItems[i].Name;
            _pickedItemsDescriptions[i].text = _pickedItems[i].Description;
        }
    }

    public void Select(int num)
    {
        _pickedItems[num].Initialize(_playerStats);
        _pickedItems[num].Select();
        _eventHandler.InvokeLevelRestart();
        _endScreen.SetActive(false);

    }
    private void OnEnable()
    {
        _eventHandler.OnLevelEnd += LevelEnd;
    }
    private void OnDisable()
    {
        _eventHandler.OnLevelEnd -= LevelEnd;
    }
}
