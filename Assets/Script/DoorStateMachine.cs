using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DoorStateMachine : MonoBehaviour{
    [SerializeField] Button OpenClose;
    public enum STATES { 
        OPEN,
        CLOSE,
        IS_OPENING,
        IS_CLOSING
    };

    public STATES currentState;

    [SerializeField] DoorMovement doorMovement;
    private void Start() {
        OpenClose.onClick.AddListener(ToggleDoor);
    }
    private void OnDisable() {
        OpenClose.onClick.RemoveListener(ToggleDoor);
    }
    private void Update() {
        Debug.Log(currentState.ToString());
        switch (currentState)
        {
            case STATES.IS_OPENING:
                if (doorMovement.IsOpen())
                    EnterState(STATES.OPEN);
                break;
            case STATES.IS_CLOSING:
                if (doorMovement.IsClose())
                    EnterState(STATES.CLOSE);
                break;
        }
    }

    private void ToggleDoor() {
        // Lógica simple de toggle
        if (currentState == STATES.CLOSE)
            EnterState(STATES.IS_OPENING);
        else if (currentState == STATES.OPEN)
            EnterState(STATES.IS_CLOSING);
    }

    private void EnterState(STATES newState) {

        currentState = newState;

        switch (newState)
        {
            case STATES.OPEN:
                doorMovement.Open();
                break;
            case STATES.CLOSE:
                doorMovement.Close(); 
                break;
            case STATES.IS_OPENING:
                doorMovement.Open();
                Debug.Log("Door is opening");
                break;
            case STATES.IS_CLOSING:
                doorMovement.Close();
                Debug.Log("Is closing");
                break;
        }
    }
}
