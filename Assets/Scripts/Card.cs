using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] string CardName;
    [SerializeField] string Description;
    [SerializeField] Collider2D CardCollider;
    [SerializeField] VisualMove VisualMove;
    [SerializeField] SpriteRenderer SelectedBackground;
    public Move Move { get; private set; }
    private bool isDragging = false;
    private Vector3 dragOffset;
    private bool isSelected = false;

    public void UpdateText(Move move)
    {
        VisualMove.UpdateText(move);
    }

    public void Initialize(Move moveData)
    {
        this.Move = moveData;
        this.CardName = moveData.Name;
        this.Description = $"Power: {moveData.Power}\nAccuracy: {moveData.Accuracy}%\nPP: {moveData.PP}\nType: {moveData.Type}";
    }
    
    // Update is called once per frame
    void Update()
    {
        HandleDragInput();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        TurnManager.instance.OnCardSelected(this);
        UpdateText(Move); // Update the card text after selection (e.g., to reflect PP changes)
    }

    public void OnRightClick()
    {
        Select();
    }

    public void Unselect()
    {
        isSelected = false;
        SelectedBackground.enabled = false; // Hide the selected background
    }

    public void Select()
    {
        isSelected = true;
        SelectedBackground.enabled = true; // Show the selected background
    }

    void HandleDragInput()
    {
        // Get mouse position in world space
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f; // Set Z distance for 3D to 2D conversion
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(mousePos);
        
        // Check for mouse down
        if (Input.GetMouseButtonDown(2))
        {
            if (IsMouseOverCard(worldMousePos))
            {
                isDragging = true;
                dragOffset = transform.position - worldMousePos;
            }
        }
        
        // Check for mouse up
        if (Input.GetMouseButtonUp(2))
        {
            isDragging = false;
        }
        
        // Drag the card
        if (isDragging)
        {
            Vector3 newPosition = worldMousePos + dragOffset;
            newPosition.z = transform.position.z; // Maintain Z position
            transform.position = newPosition;
        }
    }
    
    bool IsMouseOverCard(Vector3 worldMousePos)
    {
        return CardCollider.OverlapPoint(worldMousePos);
    }
}
