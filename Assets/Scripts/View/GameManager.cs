using AlvaroPerez.MergeFactories.DataModel;
using AlvaroPerez.MergeFactories.Model;
using System;
using System.Collections;
using UnityEngine;

namespace AlvaroPerez.MergeFactories.View
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private BoardDefinition boardDefinition = null;
        [SerializeField] private ViewManager viewManager = null;

        private Board board = null;

        private string savedBoardString;
        private ModelClassLibrary modelLibrary;

        public Board Board => board;

        private void Start()
        {
            if (boardDefinition == null)
            {
                Debug.LogError("Running without a board!");
                return;
            }

            var size = boardDefinition.Size;
            var board = new Board(size.x, size.y);
            OnBoardCreated(board);
            modelLibrary = boardDefinition.PopulateBoard(board);
        }

        private void OnBoardCreated(Board board)
        {
            this.board = board;
            viewManager.Board = board;
            viewManager.Setup();
        }

        private void OnDestroy()
        {
            viewManager.TearDown();
        }

        private void Update()
        {
            if (board != null)
            {
                board.Tick(Time.deltaTime);

                if (Input.GetKeyDown(KeyCode.Q))
                {
                    Save();
                }

                if (Input.GetKeyDown(KeyCode.W))
                {
                    Load();
                }
            }
        }

        private void Load()
        {
            if (string.IsNullOrEmpty(savedBoardString))
            {
                return;
            }

            if (modelLibrary == null)
            {
                Debug.LogError("Cannot load without the model library!");
                return;
            }

            var previousBoard = board;
            try
            {
                viewManager.TearDown();
                Board.Deserialize(savedBoardString, modelLibrary?.ItemClassesByTypeId, OnBoardCreated);
            }
            catch
            {
                viewManager.TearDown();
                OnBoardCreated(board);
                throw;
            }
        }

        private void Save()
        {
            savedBoardString = Board.Serialize();
            Debug.Log(savedBoardString);
        }
    }
}
