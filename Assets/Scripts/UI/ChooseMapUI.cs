using UnityEngine;
using UnityEngine.UIElements;
using System.Collections.Generic;
using TheConquerors.Client.Data;
using TheConquerors.Shared.Network;
using System.Runtime.CompilerServices;
using TheConquerors.Client.Network;

public class ChooseMapUI : MonoBehaviour
{
    public UIDocument uiDocument;
    [SerializeField] private string MapContainer = "MapButtons";

    private void Start()
    {
        VisualElement root = uiDocument.rootVisualElement;
        VisualElement buttonContainer = root.Q<VisualElement>(MapContainer);

        buttonContainer.contentContainer.style.flexDirection = FlexDirection.Row;
        buttonContainer.contentContainer.style.flexWrap = Wrap.Wrap;
        buttonContainer.contentContainer.style.justifyContent = Justify.FlexStart;
        buttonContainer.Clear();

        foreach (var (k, v) in GameData.mapDataMap)
        {
            Debug.Log(k + " " + v.fileName + " " + v.spritePath);
            Sprite mapSprite = Resources.Load<Sprite>(v.spritePath);
            if (mapSprite == null) continue;

            Button newButton = new Button();
            newButton.text = v.name;
            newButton.style.color = new StyleColor(Color.white);
            newButton.style.fontSize = 22;
            newButton.style.unityFontStyleAndWeight = FontStyle.Bold;
            VisualElement mapCell = new VisualElement();
            mapCell.style.flexDirection = FlexDirection.Column;
            mapCell.style.alignItems = Align.Center;
            mapCell.style.marginRight = 5;
            mapCell.style.marginBottom = 5;

            if (mapSprite != null)
            {
                // For making button
                if (mapSprite != null)
                {
                    newButton.style.backgroundImage = new StyleBackground(mapSprite);
                    newButton.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(BackgroundSizeType.Contain));

                    float spriteWidth = 120f;
                    float spriteHeight = 120f;
                    float uiScale = 2f; // Button Size
                    newButton.style.width = spriteWidth * uiScale;
                    newButton.style.height = spriteHeight * uiScale;
                    newButton.style.marginLeft = 150;
                    newButton.style.marginRight = 150;
                    newButton.style.marginTop = 150;
                    newButton.style.marginBottom = 150;
                    newButton.style.position = Position.Relative;
                    newButton.style.backgroundColor = new StyleColor(new Color(0f, 0f, 0f, 0f));
                }
                else
                {
                    Debug.LogWarning($"Sprite for {mapSprite} is missing!");
                }
            }
            Button ChoosenMap = newButton;
            buttonContainer.Add(newButton);

            ChoosenMap.clicked += () =>
            {
                GameClientManager.client.SendPacket(new CreateSceneReq
                {
                    MapId = k,
                    GameModeType = ClientGameConstants.GAME_MODE_TYPE,
                    AiId = (GameClientManager.client.session.isAIEnabled) ? ClientGameConstants.AI_ID : 0
                });
            };
        }
    }
}