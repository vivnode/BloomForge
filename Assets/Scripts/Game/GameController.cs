using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using BloomForge.Core;


namespace BloomForge.Game
{
    /* GameController connects SlotMachine to the scene; it builds the machine when the game starts, passes the Spin 
     * button click to it, and colors the 15 cells with the result.
     * It only displays outcomes and visuals for the player; SlotMachine decides every one of them, never this script. */
    public class GameController : MonoBehaviour
    {
        // these get filled in by dragging objects in the Inspector
        [SerializeField] private Image[] cells;      // the 15 Cell images, in Hierarchy order
        [SerializeField] private TMP_Text balanceText;
        [SerializeField] private TMP_Text winText;
        [SerializeField] private Button spinButton;

        private SlotMachine _machine;

        // Unity calls Start once, when the scene begins
        private void Start()
        {
            // build the engine parts first, then pass them into the machine that needs them
            ReelSet reelSet = new ReelSet(ReelStrips.Rtp94);
            SpinEvaluator evaluator = new SpinEvaluator(new Paytable());
            IRandom random = new SeededRandom(Environment.TickCount);

            _machine = new SlotMachine(reelSet, evaluator, random, 1000);
            // when the player clicks Spin, run OnSpinClicked
            spinButton.onClick.AddListener(OnSpinClicked);
            RefreshTexts();
        }

        private void OnSpinClicked()
        {
            // the button is disabled when the player can't afford a spin, but check again to be safe
            if (!_machine.CanSpin)
            {
                return;
            }
            // the machine decides the outcome; everything after this line only displays it
            SpinResult result = _machine.Spin();
            ShowGrid(result.Grid);
            winText.text = "Win: " + result.TotalCredits;
            RefreshTexts();
        }

        private void ShowGrid(Symbol[,] grid)
        {
            // loop through every reel and row of the grid, and color the matching cell
            for (int r = 0; r < Paylines.ReelCount; r++)
            {
                for (int row = 0; row < Paylines.RowCount; row++)
                {
                    // cells are laid out left to right, then down, so this turns (reel, row) into one position
                    int index = row * Paylines.ReelCount + r;
                    cells[index].color = ColorFor(grid[r, row]);
                }
            }
        }

        private void RefreshTexts()
        {
            balanceText.text = "Balance: " + _machine.Balance;
            spinButton.interactable = _machine.CanSpin;
        }

        // placeholder colors until the Procreate art is ready
        private static Color ColorFor(Symbol symbol)
        {
            // one clearly different color per symbol, so every symbol is easy to tell apart on screen
            switch (symbol)
            {
                case Symbol.Sun: return Color.yellow;
                case Symbol.Fertilizer: return new Color(0.6f, 0.2f, 0.8f); // purple
                case Symbol.Flower: return new Color(1f, 0.4f, 0.7f); // pink
                case Symbol.Butterfly: return Color.cyan;
                case Symbol.Mushroom: return new Color32(139, 90, 43, 255); // brown
                case Symbol.Acorn: return Color.red;
                case Symbol.Leaf: return Color.green;
                default: return Color.white;
            }
        }
    }
}